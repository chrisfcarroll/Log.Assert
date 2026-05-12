## `log.Assert(less is "more. More useful logging with less code." )`

Log.Assert and Serilog.Assert add assertion-style application logging to ILogger.

```
public string GoBang(string target, int guess)
{
    log.Me( (target,guess) );
    log.PreconditionNotNull(target);

    var graphemes = new StringInfo(target??"");
    log.Assert(graphemes.LengthInTextElements > 0);
    log.Precondition(0 <= guess && guess <= graphemes.LengthInTextElements);

    log.ExceptionAndThrowIf(
        graphemes.SubstringByTextElements(guess,1) is "💥",
        new ApplicationException("bang!"));

    var remainder = Remove(graphemes,guess);
   
    log.DebugIf(remainder.Length == 0,"TBC:is this permitted?");
    log.If(graphemes.LengthInTextElements > 0,
              helpfulInformation: (target,guess,graphemes.LengthInTextElements),
              label: "Remaining after Removal");

    log.PreconditionNotNull(target);
    log.Postcondition(remainder.Length < target.Length);
    log.Me(remainder);
    return remainder;
}
```
## What is Logged?

- All methods log the current method or member name.
- Assertions, Pre-, and Post-Conditions log nothing at all if they pass.
- Assertions, Pre-, and Post-Conditions log the literal failed expression if they fail.
- log.If() logs nothing at all if the condition is false
- log.If() logs the literal condition expression if it is true
- All methods can log additional information, either auto-labelled or explicitly labelled.
 
## Do Assertions throw?

No, they log. Traditionally, assertions have run only when code is compiled in debug mode, and are stripped out for release. Log.Assert strongly encourages you to instead keep the assertions and log the failures.

### Do I have to use pre- and post-condition logging everywhere now?

No, you don't.

## Example output

Depending on your logger template configuration:
```
[INF] GoBang((target,guess)=(12🍾4💥, 1))
[ERR] GoBang:Precondition Not Null Failed:target:
[ERR] GoBang:Assertion Failed:graphemes.LengthInTextElements > 0:
[ERR] GoBang:Precondition Failed:0 <= guess && guess <= graphemes.LengthInTextElements
[INF] GoBang:graphemes.LengthInTextElements > 0:Remaining after Removal:(12🍾4💥, 1, 5)
[ERR] GoBang:Postcondition Failed:0 <= guess && guess <= graphemes.LengthInTextElements
[INF] GoBang(remainder=1🍾4💥)
```
### Structured Logging

The custom properties provided to structured logging are:

- All methods log the current method or member name as a string `{Action}`
- Assertions, Pre-, and Post-Conditions log their `{Assertion}` as a literal code string
- log.If() and log.IfNot() log their `{Condition}` as a literal code string 
- All methods log optional helpfulInformation as an object `{@State}` and a string `{Label}`
- Exceptions log {Exception} just as the frameworks normally do.

So {State} is the only complex property. 
The {Action} string can be overridden: 
- `log.Me(action:"Overridden name")`

Preconditions and postconditions count as assertions not as conditions.

To change the message templates, and the property names used for structured logging,
set field values on the [TemplateStringss](./Log.Assert/TemplateStrings.cs) static class.

### Log Level
- Assertions, Pre-, and Post-Conditions log at level Error.
- Other methods default to logging at level Information, with named overload versions for other log levels.
- Exceptions log at level Error by default.

# All Methods

All methods accept an optional additonal helpfulInformation parameter, and an optional label for it.

```
log.Me()
log.MeDebug()
log.MeTrace()   //Log.Assert
log.MeVerbose() //Serilog.Assert
log.MeWarning()
log.MeError()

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

log.PreconditionElseThrow()
log.PreconditionNotNullElseThrow()

log.PostconditionElseThrow()
log.PostconditionNotNullElseThrow()

log.If()
log.InformationIf()
log.DebugIf()
log.TraceIf()   //Log.Assert
log.VerboseIf() //Serilog.Assert
log.WarnIf()
log.ErrorIf()
log.CriticalIf() //Log.Assert
log.FatalIf()    //Serilog.Assert

log.IfNot()
log.InformationIfNot()
log.DebugIfNot()
log.TraceIfNot()    //Log.Assert
log.VerboseIfNot()  //Serilog.Assert
log.WarnIfNot()
log.ErrorIfNot()
log.CriticalIfNot() //Log.Assert
log.FatalIfNot()    //Serilog.Assert

log.Exception()
log.ExceptionIf()
log.ExceptionAndThrow()
log.ExceptionAndThrowIf()
log.CriticalThenThrow()                       //Log.Assert
log.CriticalExceptionThenExitProcessWithCode() //Log.Assert
log.FatalThenThrow()                          //Serilog.Assert
log.FatalExceptionThenExitProcessWithCode()   //Serilog.Assert
```

## Logging additional helpfulInformation

```
//log multiple items of additional state in a ValueTuple or anonymous object.
log.Me( (this,that,other) );

// By default the log line will auto-label the state:
"MethodName:(this,that,other)=(value1,value2,value3)"

// You can explicitly label the state:
log.Me( (this,that,other), "Checkpoints 1 to 3")
"MethodName:Checkpoints 1 to 3=(value1,value2,value3)"

// additional state can be just a comment:
log.Me("Comment ...")
"MethodName:Comment"
```

### What about performance?

For applications where the billionths of a second it takes to compute an assertion success are more critical than knowing about assertion failures, then you will not want to use logged assertions, you can use traditional assertions instead. I mention in passing that programs running on virtual infrastructure or making network calls don't fall into that category.

#### Billionth of a second?

I reckon a typical boolean assertion in a hotspot in a running program won't go beyond your processor's L1 cache, so we're talking clock cycles not milliseconds.

### Reference and Inspiration

The point that logging production assertion failures can be an eye-opener was made some years ago in Jim Coplien's paper, Most Unit Testing is Waste. Why would you test _only_ in a unit test run? Test in production too, it's what the pros do. (I offer no opinion on whether his title is statistically true. Obviously none of _my_ unit tests are waste, because I deleted all the pointless ones).

Proofs of program correctness have not been as fashionable as automated testing for the past thirty years. Now is your change to join the trendsetters before everyone is doing it.
