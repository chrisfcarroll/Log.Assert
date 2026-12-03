# Codebase Review — v0.7

Overall, this is a focused, well-motivated library with a clean dual-package setup (`Log.Assert` for `Microsoft.Extensions.Logging` and `Serilog.Assert` for Serilog), zero compiler warnings across all target frameworks, and passing tests on `net10.0`, `net5.0`, and `net48`.

Below is a review of the **goals**, **API & implementation**, **documentation**, and **repo hygiene**, ordered roughly by impact.

---

## 1. Goals & Design Assessment

The stated goal—*sleeker, developer-discoverable, assertion-style structured logging on `ILogger` using `[CallerArgumentExpression]` and `[CallerMemberName]`*—is genuinely useful and well served by keeping the core thin.

There are three areas where the current implementation pulls against those goals:

1. **Production-safe performance vs. eager `object? usefulState` evaluation**: `README.md` argues that passing assertions cost nanoseconds. That holds for `log.Assert(a > b)`, but whenever callers pass `new { a, b }`, a `ValueTuple` `(a, b)` (boxed to `object?`), or an interpolated string as `usefulState`, the allocation/boxing/evaluation runs **even when the assertion passes or the log level is disabled**.
2. **Privacy/masking via `ILoggable` is bypassed inside anonymous objects**: Anonymous-type expansion (`Log.Assert/StructuredState.cs`) reads property values directly without calling `ForLoggingState(...)`, so `log.Me(new { User = sensitiveUser })` skips `sensitiveUser.ForLogging()` and logs/destructures the raw object.
3. **Discoverability vs. IntelliSense pollution**: `Log.Assert/ILoggable.cs` defines an unconstrained extension method `public static object? ForLogging<T>(this T state)`, which adds `.ForLogging()` to *every* expression of *every* type in any file importing `Log.Assert` / `Serilog.Assert`—and forces duplicate `List<T>` overloads in `ForLoggingExtensions` just to beat generic type inference on `ForLogging<T>(this T)`.

---

## 2. API & Implementation Findings

### Bugs & Sharp Edges

- **`LogIfNot` logs the same message as `LogIf`**: `Log.Assert/LogIfNot.cs` reuses `TemplateStrings.conditional` / `conditionalWithLine` (`"{Action}:{Condition}:{Label}{State}"`). Thus `log.IfNot(orderReady)` when `false` emits `ProcessOrder:orderReady:`—indistinguishable in logs from `log.If(orderReady)` when `true`. Consider dedicated `ConditionalNot` / `ConditionalNotWithLine` templates (e.g., `"{Action}:Not {Condition}:{Label}{State}"` or `"!({Condition})"`).
- **`FatalThenThrow` is missing `[DoesNotReturn]`**: `Log.Assert/LogException.cs` omits `[DoesNotReturn]` on `FatalThenThrow`, unlike `CriticalThenThrow` and `ExceptionAndThrow`. Serilog callers lose definite-assignment / reachability analysis after `log.FatalThenThrow(ex)`.
- **`BoolString` contradicts its own doc & breaks `AssertNotNull` symmetry**:
  - `Log.Assert/BoolString.cs` documents itself as *"implicitly convertible to either of the boolean or the string"*, yet there is no `implicit operator string(BoolString)`—only `bool`.
  - Because `Log.Assert/LogAssert.NotNull.cs` overloads `AssertNotNull(string?)` to return `BoolString` while `Log.Assert/LogAssert.cs` defines `AssertNotNull<T>(T?)` returning `T`:
    - `Foo x = log.AssertNotNull(foo);` compiles, `if (log.AssertNotNull(foo))` does **not**.
    - `if (log.AssertNotNull(str))` compiles, `string x = log.AssertNotNull(str);` does **not**.
  - Adding `implicit operator string(BoolString)` fixes the string assignment half, though the deeper split between `T` and `BoolString` return types is still surprising. Also, `[NotNull] string? it` on non-throwing `AssertNotNull(string?)` tells Roslyn `it` is non-null even in the `false` branch of `if (!log.AssertNotNull(s))`.
- **Custom templates + anonymous objects can mismatch placeholder counts**: `Log.Assert/StructuredState.cs` only replaces literal `"{Label}{@State}"` or `"{Label}{State}"`. If a user customizes `TemplateStrings.Me = "{MethodName}({Title}{Info})"` (the exact example in `README.md`) and logs an anonymous object, `Replace` is a no-op while `args` is sized for the anonymous object's properties instead of `(Title, Info)`. Check whether the template actually contains `{Label}{@State}` or `{Label}{State}` before expanding, and fall back to the non-expanded path if not.
- **Anonymous objects skip `ForLogging()` (and MEL's `ToString()` try/catch)**: In `Log.Assert/StructuredState.cs`, wrap `info.Properties[i].GetValue(usefulState)` in `ForLoggingState(...)` so `ILoggable` masking and safe `ToString()` work uniformly everywhere.
- **`TryInvokeInstanceForLogging` ignores explicit `ILoggable` implementations and always uses reflection**: In `Log.Assert/ILoggable.cs`, adding a fast path `if (obj is ILoggable loggableObj) { loggable = loggableObj.ForLogging(); return true; }` before reflection handles explicit interface implementations and eliminates `MethodInfo.Invoke` overhead for `ILoggable` types.

### API Design & Consistency Improvements

- **Wrong exception type for `AssertNotNullElseThrow` and `PostconditionNotNullElseThrow`**: `Log.Assert/LogAssertElseThrow.cs` throws `ArgumentNullException` for all three `*NotNullElseThrow` methods. That fits `PreconditionNotNullElseThrow`, but throwing `ArgumentNullException` for a failed **postcondition** or internal **assertion** is misleading; `AssertionFailedException` / `PostconditionFailedException` (or `*NotNull*` subclasses) would match `AssertElseThrow` / `PostconditionElseThrow`.
- **Missing `[DoesNotReturnIf]` annotations**:
  - `AssertElseThrow`, `PreconditionElseThrow`, `PostconditionElseThrow` (`Log.Assert/LogAssertElseThrow.cs`) should annotate the `bool` parameter with `[DoesNotReturnIf(false)]` so the compiler narrows nullability afterward (e.g. `log.PreconditionElseThrow(x != null); x.DoWork();`).
  - `ExceptionAndThrowIf` (`Log.Assert/LogException.cs`) should annotate `bool condition` with `[DoesNotReturnIf(true)]`.
- **Method-matrix asymmetries & naming drift**:
  - `MeWarning` (`Log.Assert/LogMe.cs`) vs. `WarnIf` / `WarnIfNot` (`Log.Assert/LogIf.cs`, `Log.Assert/LogIfNot.cs`).
  - `MeCritical` / `MeFatal` don't exist, even though `CriticalIf`/`FatalIf` and `CriticalIfNot`/`FatalIfNot` do.
  - `AssertNotNullOrEmptyElseThrow` / `AssertNotNullOrWhitespaceElseThrow` (and Pre/Post variants) don't exist in `Log.Assert/LogAssertElseThrow.cs`.
  - `ExceptionAndThrow` vs. `CriticalThenThrow` / `FatalThenThrow` ("And" vs. "Then", and missing "Exception" in the latter).
- **Inconsistent `IsEnabled` checks**: `LogIf`, `LogIfNot`, `LogMe`, and `LogException.Exception`/`ExceptionIf`/`ExceptionAndThrowIf` guard with `log.IsEnabled(...)` before expanding templates/reflection, whereas `LogAssert`, `LogAssert.NotNull`, `LogAssertElseThrow`, and `ExceptionAndThrow`/`CriticalThenThrow`/`FatalThenThrow` do not.
- **Double `ToString()` on MEL**: `Log.Assert/StructuredState.cs` calls `usefulState.ToString()` purely to test whether it throws, discards the result, and returns `usefulState` so MEL calls `ToString()` a second time when formatting.
- **`StateLabelIfHelpful` edge cases**: `Log.Assert/LogAssert.Internal.cs` trims `"` and checks `label.Trim('"') == s`. This fails to suppress verbatim/interpolated string literals (`@"foo"` -> `@"foo=foo`), and conversely suppresses an actual variable name if its value happens to equal its identifier (e.g. `var status = "status"; log.Me(status);`).
- **Performance / allocation suggestion for `usefulState`**: Adding lazy overloads (`Func<object?> usefulState`)—or splitting 1-arg `Assert(bool)` + generic `Assert<TState>(bool, TState)`—would make passing assertions truly zero-allocation even when callers pass tuples or expensive diagnostic state.
- **`TemplateStrings` silent failure on bad config**: Setters in `Log.Assert/TemplateStrings.cs` silently ignore `null` or strings > 400 chars. Throwing `ArgumentNullException` / `ArgumentOutOfRangeException` fails fast during startup rather than silently logging the wrong template in production.

---

## 3. Documentation Review

- **Example output in `README.md` has several inaccuracies**:
  - Postcondition output line shows `ERR] GoBang:Postcondition Failed:0 <= guess && guess <= graphemes.LengthInTextElements`, which is a copy-paste of the precondition expression; the postcondition in the code sample is `remainder.Length < target.Length`.
  - `log.Me()` output is shown as `INF] GoBang`, whereas `TemplateStrings.Defaults.Me` (`"{Action}({Label}{State})"`) actually outputs `GoBang()`.
  - Empty-state assertion output lines omit trailing `:` on two lines and include it on one; all three templates end with `:{Label}{State}`, so empty state produces a trailing `:`.
  - The code sample calls `log.PreconditionNotNull(target);` a second time right before `Postcondition` (and `target` is already non-nullable `string` in the signature).
- **State output formatting in `README.md`** ("Logging additional usefulState") shows colons (`"MethodName:(this,that,other)=..."`, `"MethodName:Comment ..."`), whereas `TemplateStrings.Defaults.Me` uses parentheses (`MethodName((this,that,other)=...)`, `MethodName(Comment ...)`).
- **Typo**: `README.md` has `"additonal"`.
- **Undocumented public features in `README.md`**:
  - `ILoggable`, `ForLogging()`, and `ForLoggingExtensions`.
  - The `{Line}` structured property logged by `*Debug`, `*Trace`, and `*Verbose` methods is missing from the "Structured Logging Properties" list.
  - The custom exception types (`AssertionFailedException`, `PreconditionFailedException`, `PostconditionFailedException`) and `ArgumentNullException` thrown by `*ElseThrow` methods.
  - `BoolString` return values on string `NotNull` methods, and the fact that passing an explicit `label` with an anonymous object is ignored.
- **Stale XML doc references**: `Log.Assert/TemplateStrings.cs` references `MeCriticalExceptionThenExitProcessWithCode()` and `MeFatalExceptionThenExitProcessWithCode()` (the `Me` prefix was removed).
- **Duplicated & drifting NuGet `<PackageDescription>`**: Both `Log.Assert/Log.Assert.csproj` and `Log.Assert/Serilog.Assert.csproj` inline an older copy of `README.md` (missing `MeDebug`/`MeWarning`/`MeError`, `*NotNullOrEmpty`, `*NotNullOrWhitespace`, and `UseDefaultsHintedToDestructureState` in the Serilog copy). Since `<PackageReadmeFile>README.md</PackageReadmeFile>` is already configured, trimming `<PackageDescription>` to a 2–3 sentence summary avoids ongoing doc drift.
- **Minor drift in `HumansAndAgents.md`**: Item 6 states each `.csproj` uses `<Compile Remove>` to exclude framework-specific files, but only the test `.csproj` files do; the library `.csproj` files use `#if` inside `MsExtensionsCompat.cs`.

---

## 4. Code & Repository Hygiene

- **Dead internal code**: `PoorFormat`, `MessageThrew`, and `MessageWasFalse` in `Log.Assert/LogAssert.Internal.cs` are completely unreferenced anywhere in the repo.
- **Stray / stale files**:
  - `Log.Assert/polyfill/CodeAnalysisAttributes.cs.orig` (merge/diff leftover).
  - `prompt.md` (empty 0-byte file in repo root).
  - `Log.Assert.sln.DotSettings.user` (per-user ReSharper settings).
  - `Log.Assert.slnx` still lists `CODERS.md`, which was replaced by `HumansAndAgents.md`.
- **Duplicate tests**: `Log.Assert.Tests/StructuredStateNegativeTests.cs` duplicates four test methods verbatim from `Log.Assert.Tests/StructuredStateTests.cs` (only `Me_StateWhoseToStringThrows_DoesNotThrow` is unique).
- **Test gaps**:
  - `net45` test runs report `No test is available` under `dotnet test` (silently skipping execution while succeeding with exit code 0).
  - No tests currently cover `LogAssert` / `LogAssertElseThrow` with `IsEnabled(LogLevel.Error) == false`, anonymous objects containing `ILoggable` or throwing `ToString()`, or custom templates combined with anonymous objects.
