#if EXTENSIONS_LOGGING
namespace Log.Assert.Tests;
#elif SERILOG
namespace Serilog.Assert.Tests;
#endif

public class ReadMeCodeSampleCompiles
{
    TestLogger logged = null!;
    ILogger log = null!;

    [SetUp]
    public void SetUp()
    {
        logged = new TestLogger();
        log = logged.Log;
    }

    [Test]
    public void LastUpdated2026May21()
    {
        log.Me();
        log.MeDebug();
        #if EXTENSIONS_LOGGING
        log.MeTrace();  //Log.Assert
        #elif SERILOG
        log.MeVerbose(); //Serilog.Assert
        #endif
        log.MeWarning();
        log.MeError();
        #if EXTENSIONS_LOGGING
        log.MeCritical(); //Log.Assert
        #elif SERILOG
        log.MeFatal();    //Serilog.Assert
        #endif

        log.Assert(1==2);
        log.AssertNotNull(null as string);
        log.AssertNotNullOrEmpty("");
        log.AssertNotNullOrWhitespace(" ");

        log.Precondition(false);
        log.PreconditionNotNull(null as string);
        log.PreconditionNotNullOrEmpty("");
        log.PreconditionNotNullOrWhitespace(" ");

        log.Postcondition(false);
        log.PostconditionNotNull(null as string);
        log.PostconditionNotNullOrEmpty("");
        log.PostconditionNotNullOrWhitespace(" ");

        log.AssertElseThrow(true);
        log.AssertNotNullElseThrow("");

        log.PreconditionElseThrow(true);
        log.PreconditionNotNullElseThrow("");

        log.PostconditionElseThrow(true);
        log.PostconditionNotNullElseThrow("");

        log.If(false,"helpful");
        log.InformationIf(false, "helpful");
        log.DebugIf(false, "helpful");
        #if EXTENSIONS_LOGGING
        log.TraceIf(false);   //Log.Assert
        #elif SERILOG
        log.VerboseIf(false); //Serilog.Assert
        #endif
        log.WarnIf(false);
        log.ErrorIf(false);
        #if EXTENSIONS_LOGGING
        log.CriticalIf(false); //Log.Assert
        #elif SERILOG
        log.FatalIf(false);    //Serilog.Assert
        #endif

        log.IfNot(false);
        log.InformationIfNot(false);
        log.DebugIfNot(false);
        #if EXTENSIONS_LOGGING
        log.TraceIfNot(false);   //Log.Assert
        #elif SERILOG
        log.VerboseIfNot(false);  //Serilog.Assert
        #endif
        log.WarnIfNot(false);
        log.ErrorIfNot(false);
        #if EXTENSIONS_LOGGING
        log.CriticalIfNot(false); //Log.Assert
        #elif SERILOG
        log.FatalIfNot(false);    //Serilog.Assert
        #endif
        var ex = new Exception("Doomed for some specific reason");
        log.Exception(ex,"doom");
        log.ExceptionIf(false, ex, "doom");
        Should.Throw<Exception>(() =>
        {
            log.ExceptionAndThrow(ex);
        });
        Should.Throw<Exception>(() =>
        {
            log.ExceptionAndThrowIf(true,ex);
        });
        #if EXTENSIONS_LOGGING
        Should.Throw<Exception>(() =>
        {
            log.CriticalThenThrow(ex);                       //Log.Assert
            log.CriticalExceptionThenExitProcessWithCode(ex,1); //Log.Assert
        });
        #elif SERILOG
        Should.Throw<Exception>(() =>
        {
            log.FatalThenThrow(ex); //Serilog.Assert
            log.FatalExceptionThenExitProcessWithCode(ex,1); //Serilog.Assert
        });
        #endif
    }
}
