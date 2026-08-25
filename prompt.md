CODERS.md
README.md
There seems to me a problem in the codebase. In an application I use

log.MeWarning(state,"label")

The application uses extensions logging with provider Serilog. In the log lines, instead of label=state, I see state=state. The label seems to me lost. Can you create a failing test, and fix it?