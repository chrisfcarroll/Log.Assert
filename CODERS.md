# CODERS.md

[README.md](README.md): Log.Assert and Serilog.Assert add assertion-style application 
logging to ILogger.

## Two projects, One Codebase

Two NuGet packages are produced from the source files, `Log.Assert` (Microsoft.
Extensions.Logging) and `Serilog.Assert` (Serilog). The pieces that make this work are:

1. **Two `.csproj` files** -- `Log.Assert.csproj` and `Serilog.Assert.csproj` both 
   live in `Log.Assert/`.

2. **`Directory.Build.props`** -- Separates `obj/` and `bin/` output per project name
   so the two builds don't collide.

3. **Preprocessor symbols** -- `Log.Assert.csproj` defines `EXTENSIONS_LOGGING`;
   `Serilog.Assert.csproj` defines `SERILOG`. Shared code uses `#if EXTENSIONS_LOGGING` /
   `#elif SERILOG` for the handful of differences (namespace; Trace vs Verbose;
   Critical vs Fatal).

4. **`Usings.cs`** -- A single file with `#if`/`#elif` blocks include a `LogLevel` 
   alias so that Serilog's `LogEventLevel` can be referred to as `LogLevel` everywhere.

5. `MsExtensionsCompat.cs` allow extensions.logging to use Serilog's shorter
   `log.Level()` naming.

6. **`<Compile Remove>`** -- Each `.csproj` excludes the other's framework-specific
   files.

## Coding and Comment Style

Less is More. XML docs are required on every public member, but tell the consuming 
developer things they don't know, not things they can already see from the names.
No comment is better than verbose comment. 

This project differs from [dotnet/runtime coding style](https://github.
com/dotnet/runtime/blob/main/docs/coding-guidelines/coding-style.md), in the following 
ways (see `.editorconfig`):

| Area                               | This repo                                                  |
|------------------------------------|------------------------------------------------------------|
| **Accessibility modifiers**        | Omit when default                                          |
| **var usage**                      | Prefer `var` everywhere                                    |
| **Private instance fields**        | `camelCase` not `_camelCase`                               |
| **Private static fields**          | `camelCase`                                                |
| **Private static readonly fields** | `PascalCase` or `camelCase`                                |
| **Private properties**             | `PascalCase` or `camelCase`                                |
| **Single-line if**                 | Allowed on same line when body is a single short statement |
| **Redundant parentheses**          | Can omit when unnecessary                                  |

## conventional commit style

<type>:<filescope>:optional-very-brief-explanation of sub-type.

#### Some files define what type of commit they are because the file has a universal purpose
- .editorconfig = docs
- .editorconfig = docs
-  README.md = docs
-  AGENTS.md = docs
- .gitignore = config
- .gitattributes = config
- .gitattributes = config
-  openapi.yml = docs 
-  appsettings.json = config

For these files, a single word commit is acceptable. But if the change is 
unexpected or remarkable, then the very brief explanation must tell us the 
remarkable truth.

#### feature commits change behaviour
- feat: it's done
- wip: it's getting there
- change: the requirement has changed
- tweak: non-requirement behaviour has changed
- fix: I fix something broken

#### tidy commits don't change behaviour
- tidy: I tidied some code
- typo: I fixed a typo
- rename: it was a rename
- design: we thought of a better design
- simplify: we found a simpler way
- refactor: if you really can't describe it better

#### doc commits include comments and any human-readable document.
- docs

#### nfr commits change nfrs and deployments
- config:
- build:
- logging
- monitoring: If it's different to logging
- there are many more nfrs.
- version: output version has changed, ready for push or deploy


#### test commits are both scope and type

- tests: I added or changed some tests or test infrastructure.
- testcases: I got or changes some test cases
- tests/<othercommittype> the <othercommittype> is relevant only to tests

#### others
- versionbump: A dependency version has changed

There is no such thing as a chore commit.

### File Scope

briefly name the one or two or three most important files changed. If it's a whole
directly name the directory. Use globs if useful.
