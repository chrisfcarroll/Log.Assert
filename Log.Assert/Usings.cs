global using System.Runtime.CompilerServices;

#if EXTENSIONS_LOGGING
global using Microsoft.Extensions.Logging;

#elif SERILOG

global using LogLevel = Serilog.Events.LogEventLevel;

#endif