# Codebase Review — v0.7 Part 2 (API-Breaking & Contract-Changing Proposals)

This document lists the remaining recommendations from `Review-0.7.md` that would **break source/binary compatibility** or **change documented/observable contracts** (log output format, exception types, structured property types, or overload resolution). None of these have been applied yet — please review and decide which ones you want for a future release (e.g., `0.8` or `1.0`).

---

## 1. [Implemented] Give `LogIfNot` its own message templates (`ConditionalNot` / `ConditionalNotWithLine`)

- **Current behavior**: `LogIfNot` (`IfNot`, `WarnIfNot`, `DebugIfNot`, etc.) reuses `TemplateStrings.Conditional` (`"{Action}:{Condition}:{Label}{State}"`) and `TemplateStrings.ConditionalWithLine`. As a result, `log.IfNot(orderReady)` when `false` logs `ProcessOrder:orderReady:` — identical to `log.If(orderReady)` when `true`.
- **Why it is breaking**:
  - Changes the rendered log message for all `LogIfNot` calls (affecting log parsers / alerts).
  - Callers who customized `TemplateStrings.Conditional` expecting it to apply to `LogIfNot` too (as currently documented in `TemplateStrings.Conditional`'s XML doc) would need to update `TemplateStrings.ConditionalNot` as well.
- **Suggested change**:
  - Add `TemplateStrings.ConditionalNot` (default e.g. `"{Action}:!({Condition}):{Label}{State}"` or `"{Action}:Not {Condition}:{Label}{State}"`) and `TemplateStrings.ConditionalNotWithLine`, with corresponding constants in `Defaults` and `DefaultsHintedToDestructureState`, wired into `UseDefaults()` / `UseDefaultsHintedToDestructureState()`.

---

## 2. [Implemented — Option A + `out` + `where T : struct`] Unify `AssertNotNull<T>` vs. `AssertNotNull(string?)`, `BoolString`, and `[NotNull]` contracts

- **Current behavior**:
  - `AssertNotNull<T>(T?)` returns `T`, whereas `AssertNotNull(string?)` (and `PreconditionNotNull`/`PostconditionNotNull` for `string?`) returns `BoolString`.
  - Consequently, `if (log.AssertNotNull(str))` compiles, while `if (log.AssertNotNull(foo))` does not.
  - All non-throwing `*NotNull*` methods annotate `[NotNull]` on the `it` parameter even though they **do not throw** on null. For `if (!log.AssertNotNull(str)) { /* Roslyn thinks str is non-null here! */ }`, the compiler's nullability analysis is inverted in the failure branch.
- **Why it is breaking**: Changing return types, removing `BoolString`, or tightening nullability attributes breaks callers relying on the current return type or warning suppression.
- **Options**:
  - **Option A (cleanest)**: Make all non-throwing `*NotNull*` methods return `bool` with `[NotNullWhen(true)]` on `it` (and retire `BoolString`), reserving `T` return values with `[NotNull]` for `*NotNullElseThrow<T>` (which actually guarantees non-null on return).
  - **Option B**: Remove the `string?` overload of `AssertNotNull`/`PreconditionNotNull`/`PostconditionNotNull` so `AssertNotNull<T>` handles `string` uniformly (returning `string`), and change `*NotNullOrEmpty` / `*NotNullOrWhitespace` to return `bool` with `[NotNullWhen(true)]`.
  - **Option C**: Keep `BoolString` (now implicitly convertible to both `bool` and `string`), but replace `[NotNull]` with `[NotNullWhen(true)]` (if returning `bool`) or document explicitly that `[NotNull]` is a deliberate `!`-suppression escape hatch.

---

## 3. [Implemented] Fix exception types on `AssertNotNullElseThrow` & `PostconditionNotNullElseThrow` (and complete the `*ElseThrow` matrix)

- **Current behavior**:
  - `AssertNotNullElseThrow`, `PreconditionNotNullElseThrow`, and `PostconditionNotNullElseThrow` all throw `ArgumentNullException`.
  - While `ArgumentNullException` makes sense for `PreconditionNotNullElseThrow` (validating an incoming argument), throwing `ArgumentNullException` for a failed **postcondition** or internal **assertion** is misleading — the failing value is typically internal state or a return value.
  - There are also no `*NotNullOrEmptyElseThrow` or `*NotNullOrWhitespaceElseThrow` variants.
- **Why it is breaking**: Callers catching `ArgumentNullException` from `AssertNotNullElseThrow` or `PostconditionNotNullElseThrow` would break if those methods switch to `AssertionFailedException` / `PostconditionFailedException`.
- **Suggested change**:
  - Keep `ArgumentNullException` on `PreconditionNotNullElseThrow`.
  - Throw `AssertionFailedException` from `AssertNotNullElseThrow` and `PostconditionFailedException` from `PostconditionNotNullElseThrow` (or dedicated subclasses).
  - Add the missing `AssertNotNullOrEmptyElseThrow`, `AssertNotNullOrWhitespaceElseThrow`, `PreconditionNotNullOrEmptyElseThrow`, `PreconditionNotNullOrWhitespaceElseThrow`, `PostconditionNotNullOrEmptyElseThrow`, and `PostconditionNotNullOrWhitespaceElseThrow` using the chosen exception-type convention.

=> Don't keep AssertionFailedException(string? message) constructor. We are still in version 0.x-pre1 exactly because we want to achieve the best possible API and that trumps backwards compatibility until version 1.0

---

## 4. [Implemented — Option B] Remove or scope the unconstrained `ForLogging<T>(this T state)` extension method

- **Current behavior**: `LoggableState.ForLogging<T>(this T state)` is a public extension method on unconstrained `T` in the root namespace (`Log.Assert` / `Serilog.Assert`).
  - It adds `.ForLogging()` to IntelliSense on **every** expression of **every** type in any file importing the namespace.
  - Because `ForLogging<T>(this T)` is a closer generic match than `ForLogging<T>(this IList<T>)`, `ForLoggingExtensions` had to duplicate overloads for `List<T>` — and arrays (`T[]`), `IReadOnlyList<T>`, `Collection<T>`, etc. still bind to the generic `ForLogging<T>(this T)` instead of `IList<T>`.
- **Why it is breaking**: Breaks any consumer calling `anything.ForLogging()` directly without importing a sub-namespace.
- **Options**:
  - **Option A**: Make `LoggableState.ForLogging<T>(this T)` `internal` (callers implement `ILoggable` or `ForLogging()` on their own types, and `Log.Assert` invokes it automatically). Then replace the duplicated `IList<T>` / `List<T>` methods in `ForLoggingExtensions` with `IReadOnlyCollection<T>` / `IEnumerable<T>`.
  - **Option B**: Move `LoggableState` into an opt-in sub-namespace (e.g., `Log.Assert.Formatting` / `Serilog.Assert.Formatting`).

  ⇒ Choose option B.

---

## 5. [Implemented] Align naming inconsistencies across method families and template constants

- **Current inconsistencies**:
  - `LogMe.MeWarning` uses `Warning`, while `LogIf.WarnIf` / `LogIfNot.WarnIfNot` use `Warn`.
  - `LogException` mixes `ExceptionAndThrow`, `CriticalThenThrow` / `FatalThenThrow` ("And" vs. "Then", omitting "Exception"), and `CriticalExceptionThenExitProcessWithCode` / `FatalExceptionThenExitProcessWithCode`.
  - `TemplateStrings.Defaults.MeException` vs. `TemplateStrings.Exception`.
- **Why it is breaking**: Renaming public methods or constants breaks existing call sites (unless the old names are kept temporarily with `[Obsolete]`).
- **Suggested change**: Pick one convention (e.g., `WarningIf` / `WarningIfNot` or `MeWarn`; `CriticalExceptionAndThrow` / `FatalExceptionAndThrow`) and optionally keep `[Obsolete]` forwarding shims for one minor version before removing.

=> Let's use Warn, not Warning. I have not understood what you say about LogException.


---

## 6. [Implemented — logs Error via `Serilog.Log.Logger`; silent no-op on MEL] Fail fast in `TemplateStrings` setters instead of silently ignoring invalid values

- **Current behavior**: Assigning `null` or a string longer than 400 characters to any `TemplateStrings.*` property is silently ignored.
- **Why it is breaking**: Any code or test relying on invalid assignments being a silent no-op would instead throw `ArgumentNullException` / `ArgumentOutOfRangeException`.
- **Suggested change**: Throw `ArgumentNullException` for `null` and `ArgumentOutOfRangeException` for `Length > 400` so startup misconfiguration is caught immediately.

=> Disagree. Logging add-ons should not fail fast. However in the Serilog project, where you have access to a global static Logger, you can log Errors when an invalid assignment is made. For MEL, it will have to remain silent no-op.

---

## 7. [Implemented — `<TState>` on all TFMs, `Func<TState>` on .NET 9+] Add zero-allocation / lazy `usefulState` overloads (`Func<object?>` or generic `<TState>`)

- **Current behavior**: `usefulState` is eagerly evaluated as `object?`. On the passing hot path (`log.Assert(ok, new { a, b })` or `log.Assert(ok, (a, b))`), the anonymous object is allocated or the `ValueTuple` is boxed **even though nothing is logged**.
- **Why it is breaking / risky**:
  - Adding `Func<object?>` overloads alongside `object?` can introduce overload resolution ambiguity for callers passing `null` literals or delegate/method-group arguments.
  - Replacing optional `object? usefulState = null` with a parameterless overload `Assert(bool, ...)` plus a generic `Assert<TState>(bool, TState usefulState, ...)` changes binary signatures and can affect callers using named optional arguments.
- **Suggested change**: Evaluate adding `Func<object?>` lazy overloads (with `[OverloadResolutionPriority]` on .NET 9+ or distinct naming/constraints) or splitting 1-arg `Assert(bool)` + generic `Assert<TState>(bool, TState)` in a major/minor API revision, backed by `Log.Assert.Benchmarks`.

=> Yes, add generic <TState> overloads to avoid boxing and allocations on the passing hot path.
=> If [OverloadResolutionPriority] will resolve the ambiguity, then yes, add Func<...> overload only for targets where  is available.

---

## 8. [Implemented] Restrict `StateLabelIfHelpful` string-equality suppression to string literals

- **Current behavior**: `StateLabelIfHelpful` suppresses the label whenever `subject is string s && trimmed == s`. For `var status = "status"; log.Me(status);`, the variable name `status=` is suppressed because the runtime string value happens to equal the variable name.
- **Why it is breaking**: `StateLabelIfHelpful`'s XML doc explicitly specifies that matching an unquoted `label` against a string `subject` suppresses the label (e.g. `log.Me("Comment", label: "Comment")`), so changing this alters documented behavior for explicit labels.
- **Suggested change**: Decide whether suppression should apply only when `label` looks like a string literal (`"..."`, `@"..."`, `"""..."""`), or keep the current behavior.

=> question: is it possibly to resolve this issue by adding overloads with one less parameter? Instead of (object? usefulState, string label), an overload for just (string comment). then all the string-equality suppression code can be removed. I think the comment should go to structured props as the Label property, rather than add a new property? We can explain that in the xml doc.

---

## 9. [Kept as-is] Avoid double `ToString()` on `Microsoft.Extensions.Logging`

- **Current behavior**: In `StructuredState.ForLoggingState` (`#if EXTENSIONS_LOGGING`), `usefulState.ToString()` is called inside a `try/catch` purely to guard against throwing `ToString()` implementations; the returned string is discarded, and `usefulState` itself is passed to `ILogger.Log(...)` (which calls `ToString()` a second time when formatting).
- **Why it is breaking to change naively**: Returning the already-computed `string` for non-destructuring `{State}` templates would change `Properties["State"]` from the typed object (e.g. `(42, "hello")` or a POCO) to `string`, breaking structured MEL providers (OpenTelemetry, JSON console, etc.) and existing tests (`If_ValueTuple_LogsAsSingleStateProperty`, `UseDefaultsHinted_Mel_PassesObjectAsAtState`).
- **Suggested change**: Keep current behavior unless you explicitly decide non-`{@State}` MEL logs should store `string` in `Properties["State"]`, or only guard inside a custom wrapper struct implementing `ToString()` safely (note: a wrapper struct would also change `Properties["State"].GetType()`).

=> To me this sounds like we don't have a good solution to the double ToString() we can best keep it?

---

## 10. [Kept EOL TFMs; fixed `net45` test discovery] Clean up EOL target frameworks (`net45`, `netstandard1.6`, `net5.0`, `net6.0`)

- **Current behavior**: Both packages target `net10.0;net8.0;net6.0;net5.0;netstandard2.1;netstandard2.0;netstandard1.6;net45`. Meanwhile, `net45` in the test projects discovers 0 tests under `dotnet test` (passing vacuously without executing any assertions).
- **Why it is breaking**: Dropping `net45`, `netstandard1.6`, `net5.0`, or `net6.0` removes direct TFM builds for legacy consumers (note: `net5.0`/`net6.0` consumers still resolve `netstandard2.1`/`netstandard2.0` cleanly, whereas `net45`/`netstandard1.6` consumers would lose compatibility).
- **Suggested change**: Consider trimming `<TargetFrameworks>` to actively supported targets (e.g. `net10.0;net8.0;netstandard2.0` plus `net462` or `net48` if .NET Framework is still needed) and ensuring every test TFM actually runs tests in CI.

=> Disagree. I want to support EOl targets even if MS doesn't. However, can you work out why net45 tests discover 0 tests, how can I fix that? I thought net45 and net48 were available as Nuget downloads?