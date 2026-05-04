global using TestBase;

#if EXTENSIONS_LOGGING
global using Microsoft.Extensions.Logging;
global using Log.Assert;

#elif SERILOG
global using Serilog;
global using Serilog.Assert;
global using LogLevel = Serilog.Events.LogEventLevel;

#endif
