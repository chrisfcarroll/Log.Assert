## `log.Assert( less is "More." )`

[Log.Assert](https://www.nuget.org/packages/Log.Assert) and [Serilog.Assert](https://www.nuget.org/packages/Serilog.Assert) add both _sleeker_ logging and _assertion-style_ logging to ILogger.

```csharp
// A rather verbose example
public string LogALotBang(string target, int guess)
{
    log.Me();
    log.PreconditionNotNull(target);

    var graphemes = new StringInfo(target??"");
    log.Assert(graphemes.LengthInTextElements > 0);
    log.Precondition(0 <= guess && guess <= graphemes.LengthInTextElements);

    log.ExceptionThenThrowIf(
        graphemes.SubstringByTextElements(guess,1) is "💥",
        new ApplicationException("bang!"));

    var remainder = Remove(graphemes,guess);
   
    log.DebugIf(remainder.Length == 0,"TBC:is this permitted?");
    log.If(graphemes.LengthInTextElements > 0,
              (target,guess,graphemes.LengthInTextElements),
              label: "Remaining after Removal");

    log.Postcondition(remainder.Length < target.Length);
    log.Me(remainder);
    return remainder;
}
```
## What is Logged?

- All methods log the current method or member name.
- Assertions, Pre-, and Post-Conditions log _nothing at all_ if they pass.
- Assertions, Pre-, and Post-Conditions log the literal failed expression if they fail.
- log.If() methods log _nothing at all_ if the condition is false
- log.If() methods log the literal condition expression if it is true
- log.IfNot() methods log _nothing at all_ if the condition is true, and log `!(<condition>)` if it is false
- All methods log optional additional information or structured properties.
 
## Do log.Assertions throw?

**No**, they log. Traditionally, assertions are stripped out for release, and take effect
only when code is compiled in debug mode. Log.Assert strongly encourages you to instead 
keep the assertions and log those failures.

We also provide `ElseThrow` variants that log at Error and then throw on failure:
- `AssertElseThrow()`, `AssertNotNullOrEmptyElseThrow()`, `AssertNotNullOrWhitespaceElseThrow()` throw `AssertionFailedException` (or subclass `AssertionNotNullFailedException` when a value is null)
- `AssertNotNullElseThrow()` throws `AssertionNotNullFailedException` (subclass of `AssertionFailedException`)
- `PreconditionElseThrow()` throws `PreconditionFailedException` (subclass of `AssertionFailedException`)
- `PreconditionNotNullElseThrow()`, `PreconditionNotNullOrEmptyElseThrow()`, `PreconditionNotNullOrWhitespaceElseThrow()` throw `ArgumentNullException` when null, or `ArgumentException` when empty/whitespace
- `PostconditionElseThrow()`, `PostconditionNotNullOrEmptyElseThrow()`, `PostconditionNotNullOrWhitespaceElseThrow()` throw `PostconditionFailedException` (or subclass `PostconditionNotNullFailedException` when a value is null)
- `PostconditionNotNullElseThrow()` throws `PostconditionNotNullFailedException` (subclass of `PostconditionFailedException`)

`AssertionFailedException` and its subclasses capture `Expression` (via `[CallerArgumentExpression]`) and `Value` (sanitized via `ILoggable.ForLogging()` if defined), exposing both as properties and in `Message`.

### Do I have to use pre- and post-conditions everywhere now?

No, you don't. On the other hand, get ahead of the trend.

## Example output

Depending on your logger configuration, the default templates output something like:
```
[INF] LogALotBang
[ERR] LogALotBang:Precondition Not Null Failed:target
[ERR] LogALotBang:Assertion Failed:graphemes.LengthInTextElements > 0:
[ERR] LogALotBang:Precondition Failed:0 <= guess && guess <= graphemes.LengthInTextElements
[INF] LogALotBang:graphemes.LengthInTextElements > 0:Remaining after Removal=(12🍾4💥, 1, 5)
[ERR] LogALotBang:Postcondition Failed:remainder.Length < target.Length
[INF] LogALotBang(remainder=1🍾4💥)
```
## Structured Logging Properties

The default properties sent to structured logging are:

- All methods log the current method or member name as a string `{Action}`.
- Debug, Trace, and Verbose methods (`MeDebug`, `MeTrace`/`MeVerbose`, `DebugIf`, `TraceIf`/`VerboseIf`, `DebugIfNot`, `TraceIfNot`/`VerboseIfNot`) also log the caller line number as an int `{Line}`.
- Assertions, Pre-, and Post-Conditions log their `{Assertion}` as a literal code string. NotNull assertions log their `{Subject}` as a literal code string.
- log.If() and log.IfNot() methods log their `{Condition}` as a literal code string 
- All methods log optional usefulState as an object `{State}` and a string `{Label}`
- Exceptions log `{Exception}` just as the frameworks normally do.
- To have Serilog or NLog destructure `{State}` when used with Microsoft.Extensions.Logging and Log.Assert:
  - call `TemplateStrings.UseDefaultsHintedToDestructureState()` at startup. It sets the default
  templates to use `{@State}` instead of `{State}`. Serilog.Assert does this by default.

`{State}` is the only complex property, everything else is a string (except `{Line}`, which is an `int`).

Automatic `{Action}` and `{Label}` values can be overridden inline: 

```csharp
log.Me(state, label:"Not the auto-generated label", action:"Not the method name")
```

### Log Multiple Additional Structured Properties by Passing an Anonymous Object

If you pass an **anonymous object** as `usefulState`, each of its properties is logged as a
separate named structured logging property, searchable and filterable in your log aggregator:

```csharp
log.If(orderReady, new { OrderId = order.Id, CustomerId = customer.Id });
// Structured properties: {Action}, {Condition}, {OrderId}, {CustomerId}

log.Assert(balance >= 0, new { AccountId = id, Balance = balance });
// On failure, structured properties: {Action}, {Assertion}, {AccountId}, {Balance}

log.Me(new { RequestId = correlationId, Elapsed = sw.ElapsedMilliseconds });
// Structured properties: {Action}, {RequestId}, {Elapsed}
```

Example output:
```
INF] ProcessOrder:orderReady:OrderId=ORD-123, CustomerId=42
ERR] Withdraw:Assertion Failed:balance >= 0:AccountId=acct-7, Balance=-5
INF] HandleRequest(RequestId=corr-abc, Elapsed=47)
```

Otherwise, if `usefulState` is anything but an anonymous object, it will be logged as a single 
property with the name **State**, and the label will be logged as a string property 
with the name **Label**. (When an anonymous object is passed with a default template, any explicit `label` is ignored because each property is already named.)

To avoid structured properties, use a ValueTuple instead:

```csharp
log.Me( (something, otherthing, morethings) );
```

### Changing the Template Strings and Structured Property Names

To change the message templates, and the property names used for structured logging,
set the properties of the static class [TemplateStrings](./Log.Assert/TemplateStrings.cs) to the strings 
and property names you want.

For instance if you set 
```
TemplateStrings.Me = "{MethodName}({Title}{Info})";
```
Then `log.Me(param1)` will result in structured logging properties:
```csharp
{MethodName} = "<Method or member name>"
{Title} = "param1"
{Info} = <value of param1>
```
instead of the default `{Action}`,`{Label}`,`{State}`.

The default template strings are stored as constants in `TemplateStrings.Defaults` and `TemplateStrings.DefaultsHintedToDestructureState`

### Log Level
- Assertions, Pre-, and Post-Conditions log at level **Error**.
- Other methods default to logging at level **Information**, with named methods 
  for other log levels (see the full list below).
- Exceptions log at level **Error** by default.

# All Methods

All methods accept an optional additional `usefulState` parameter, and an optional label for it.
Non-throwing `NotNull` / `NotNullOrEmpty` / `NotNullOrWhitespace` assertions return `bool` with `[NotNullWhen(true)]` flow analysis, and also provide `out` overloads (`if (log.AssertNotNull(GetValue(), out var value))`) including `Nullable<T>` struct unwrapping (`int?` → `int`).

```
log.Me()
log.MeDebug()
log.MeTrace()    //Log.Assert
log.MeVerbose()  //Serilog.Assert
log.MeWarn()
log.MeError()
log.MeCritical() //Log.Assert
log.MeFatal()    //Serilog.Assert

log.Assert()
log.AssertNotNull()
log.AssertNotNullOrEmpty()
log.AssertNotNullOrWhitespace()

log.Precondition()
log.PreconditionNotNull()
log.PreconditionNotNullOrEmpty()
log.PreconditionNotNullOrWhitespace()

log.Postcondition()
log.PostconditionNotNull()
log.PostconditionNotNullOrEmpty()
log.PostconditionNotNullOrWhitespace()

log.AssertElseThrow()
log.AssertNotNullElseThrow()
log.AssertNotNullOrEmptyElseThrow()
log.AssertNotNullOrWhitespaceElseThrow()

log.PreconditionElseThrow()
log.PreconditionNotNullElseThrow()
log.PreconditionNotNullOrEmptyElseThrow()
log.PreconditionNotNullOrWhitespaceElseThrow()

log.PostconditionElseThrow()
log.PostconditionNotNullElseThrow()
log.PostconditionNotNullOrEmptyElseThrow()
log.PostconditionNotNullOrWhitespaceElseThrow()
log.If()
log.InformationIf()
log.DebugIf()
log.TraceIf()   //in Log.Assert
log.VerboseIf() //in Serilog.Assert
log.WarnIf()
log.ErrorIf()
log.CriticalIf() //in Log.Assert
log.FatalIf()    //in Serilog.Assert

log.IfNot()
log.InformationIfNot()
log.DebugIfNot()
log.TraceIfNot()    //in Log.Assert
log.VerboseIfNot()  //in Serilog.Assert
log.WarnIfNot()
log.ErrorIfNot()
log.CriticalIfNot() //in Log.Assert
log.FatalIfNot()    //in Serilog.Assert

log.Exception()
log.ExceptionIf()
log.ExceptionThenThrow()
log.ExceptionThenThrowIf()
log.CriticalExceptionThenThrow()              //Log.Assert
log.CriticalExceptionThenExitProcessWithCode() //Log.Assert
log.FatalExceptionThenThrow()                 //Serilog.Assert
log.FatalExceptionThenExitProcessWithCode()   //Serilog.Assert
```

## Logging additional usefulState

```csharp
//Use a ValueTuple or anonymous object to log multiple items of additional state 
log.Me( (this,that,other) );

// By default the log line will auto-label the state:
"MethodName((this,that,other)=(value1,value2,value3))"

// You can explicitly label the state:
log.Me( (this,that,other), "Checkpoints 1 to 3")
"MethodName(Checkpoints 1 to 3=(value1,value2,value3))"

// additional state can be just a comment:
log.Me("Comment ...")
"MethodName(Comment ...)"
```

### Customizing State with `ILoggable` and `ForLogging()`

To mask sensitive data or limit what gets logged for a type, implement `ILoggable` (or add a public parameterless `ForLogging()` method returning `object?`). Log.Assert calls `ForLogging()` automatically both when the object is passed directly as `usefulState` and when it appears as a property on an anonymous object:

```csharp
public class UserCredentials : ILoggable
{
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public object ForLogging() => new { UserName, Password = "***" };
}
```

For `IList<T>` and `IDictionary<K, V>`, `ForLoggingExtensions` also provides `ForLogging(maxItemsToShow)` and `ForLogging(projection, maxItemsToShow)` (including `(k, v) => ...` for dictionaries) to log a count and a bounded preview of items. If you want the fallback `ForLogging()` extension method on arbitrary types, opt in by importing `Log.Assert.Formatting` (or `Serilog.Assert.Formatting`).

### What about performance?

For applications where the billionths of a second it takes to compute an 
assertion success are more critical than visibility of assertion failures, then 
you will not want to use logging assertions, you can use traditional assertions 
instead. Almost no software falls into this category.

Generic `<TState>` overloads avoid boxing value types (such as `int` or `ValueTuple`) on passing assertions and disabled log levels. On .NET 9+, lazy `Func<TState>` overloads also let you defer expensive diagnostic state construction (such as `() => new { a, b }`) until an assertion actually fails or a log level is enabled.

#### Billionth of a second?

I reckon a typical boolean assertion in a hotspot in a running program won't go beyond 
your processor's L2 cache, so we're talking clock cycles — nanoseconds, not milliseconds.

### Reference and Inspiration

Logging production assertion failures can be an eye-opener. Jim Coplien made this point some years ago in his paper, Most Unit Testing is Waste. Why would you test _only_ in a unit test run? Test in production too, it's what the pros do. (I offer no opinion on whether his title is statistically true. Obviously none of _my_ unit tests are waste, because I deleted the pointless ones).

Proofs of program correctness have not been as fashionable as automated testing for the past thirty years. Now is your chance to join the trendsetters.
