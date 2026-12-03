[README.md](README.md): Log.Assert and Serilog.Assert add assertion-style application
logging to ILogger.

## Design

It's a bunch of extension methods. There is no domain model and almost no logic.

The important thing is to maintain a simple, ‘obvious’, and developer-discoverable
interface on ILogger objects.

## Two Projects, One Codebase

Two NuGet packages are produced from the source files, `Log.Assert` (Microsoft.
Extensions.Logging) and `Serilog.Assert` (Serilog). The pieces that make this work are:

1. **`.csproj` files** `Log.Assert.csproj` and `Serilog.Assert.csproj` both
   live in `Log.Assert/`.

2. **`Directory.Build.props`** — Separates `obj/` and `bin/` output per project name
   so the two builds don't collide. (btw, the output paths start with `..` )

3. **Preprocessor symbols** — `Log.Assert.csproj` defines `EXTENSIONS_LOGGING`;
   `Serilog.Assert.csproj` defines `SERILOG`. Shared code uses `#if EXTENSIONS_LOGGING` /
   `#elif SERILOG` for the handful of differences (namespace; Trace vs Verbose;
   Critical vs Fatal).

4. **`Usings.cs`** — A single file with `#if`/`#elif` blocks include a `LogLevel`
   alias so that Serilog's `LogEventLevel` can be referred to as `LogLevel` everywhere.

5. `MsExtensionsCompat.cs` allow extensions.logging to use Serilog's shorter
   `log.Level()` naming.

6. **`<Compile Remove>`** — Each test `.csproj` excludes the other's framework-specific
   test files (the library `.csproj` files use `#if` inside `MsExtensionsCompat.cs`).

## Comment and Commit Style

Read and use https://bit.ly/ccccagentsmd#file-commentandcommitstyle-md

## Coding Style

This project differs from [dotnet/runtime coding style](https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/coding-style.md), in the following ways, in `.editorconfig`:

| Style                              | This repo                                                  |
|------------------------------------|------------------------------------------------------------|
| **Accessibility modifiers**        | Omit when default                                          |
| **var usage**                      | Prefer `var` everywhere                                    |
| **Private instance fields**        | `camelCase` not `_camelCase`                               |
| **Private static fields**          | `camelCase`                                                |
| **Private static readonly fields** | `PascalCase` or `camelCase`                                |
| **Private properties**             | `PascalCase` or `camelCase`                                |
| **Single-line if,try,catch**       | Allowed on same line when body is a single short statement |
| **Redundant parentheses**          | May omit when unnecessary                                  |

The `internal` accessibility modifier is used to make code elements available to test and diagnostic code.
Projects usually have the [assembly:InternalsVisibleTo()] attribute.