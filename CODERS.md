# CODERS.md

[README.md](README.md): Log.Assert and Serilog.Assert add assertion-style application 
logging to ILogger.

## Design

It's a bunch of extension methods. There is no domain model and almost no logic.

## Two Projects, One Codebase

Two NuGet packages are produced from the source files, `Log.Assert` (Microsoft.
Extensions.Logging) and `Serilog.Assert` (Serilog). The pieces that make this work are:

1. **`.csproj` files** `Log.Assert.csproj` and `Serilog.Assert.csproj` both 
   live in `Log.Assert/`.

2. **`Directory.Build.props`** — Separates `obj/` and `bin/` output per project name
   so the two builds don't collide.

3. **Preprocessor symbols** — `Log.Assert.csproj` defines `EXTENSIONS_LOGGING`;
   `Serilog.Assert.csproj` defines `SERILOG`. Shared code uses `#if EXTENSIONS_LOGGING` /
   `#elif SERILOG` for the handful of differences (namespace; Trace vs Verbose;
   Critical vs Fatal).

4. **`Usings.cs`** — A single file with `#if`/`#elif` blocks include a `LogLevel` 
   alias so that Serilog's `LogEventLevel` can be referred to as `LogLevel` everywhere.

5. `MsExtensionsCompat.cs` allow extensions.logging to use Serilog's shorter
   `log.Level()` naming.

6. **`<Compile Remove>`** — Each `.csproj` excludes the other's framework-specific
   files.

## Coding and Comment Style

Less is More. XML docs are required on every public member, but only tell the 
developer things they don't know, not things they can already see from the names.
No comment is better than verbose comment.

This project differs from [dotnet/runtime coding style](https://github.
com/dotnet/runtime/blob/main/docs/coding-guidelines/coding-style.md), in the following 
ways, in `.editorconfig`:

| Style                              | This repo                                                  |
|------------------------------------|------------------------------------------------------------|
| **Accessibility modifiers**        | Omit when default                                          |
| **var usage**                      | Prefer `var` everywhere                                    |
| **Private instance fields**        | `camelCase` not `_camelCase`                               |
| **Private static fields**          | `camelCase`                                                |
| **Private static readonly fields** | `PascalCase` or `camelCase`                                |
| **Private properties**             | `PascalCase` or `camelCase`                                |
| **Single-line if**                 | Allowed on same line when body is a single short statement |
| **Redundant parentheses**          | May omit when unnecessary                                  |

The only goal of style rules is readability. Syntax cannot always determine what is most readable. 
Scratching the tidiness itch is not a goal.

## chris's conventional commit style

`<type>:<filescope>:optional-very-brief-clarification`

This is experimental. I hypothesize that
1. most pre-defined commit \<type>s answer **why** better than your prose description.
2. \<filescope> is a better record of scope than your prose description.
3. point 2 works because you sweated over naming things and ensured they apply the ronseal principle.
4. optional-very-brief-clarification can clarify when <type> doesn't say enough.

#### Some filescopes define what type of commit they are because the file has a universal purpose
-  README.md = docs
-  AGENTS.md = docs
- .editorconfig = docs
-  azure-pipelines.yml = build
- .gitignore = config
-  openapi.yml = docs 
-  appsettings.json = config

For these files, a one-word commit is good. But if the change is 
unexpected or remarkable, then the very brief explanation must tell us the 
remarkable truth.

#### feature commits change behaviour
- feat: it's a feature and it's done
- wip: it will be a feature when it's done
- change: the requirement has changed
- tweak: non-requirement behaviour has changed
- fix: I fix something broken

#### tidy commits don't change behaviour
- tidy: Anything 
- typo: I fixed a typo
- rename: it was a rename
- design: we thought of a better design
- simplify: we found a simpler way
- refactor: if not of the above categories work and 'tidy' seems wrong.

#### doc commits include comments and any human-readable document.
- docs

#### nfr commits change nfrs and deployments
- config:
- build:
- logging:
- monitoring: If it's different to logging
- there are many more nfrs.
- version: output artefact version has changed, ready for push or deploy


#### test commits are both scope and type

- tests: I added or changed some tests or test infrastructure.
- testcases: I got or changes some test cases
- tests/<othercommittype> the <othercommittype> is relevant only to tests

#### others
- versionbump: A dependency version has changed

There is no such thing as a chore commit. Bitrot is an inverse metaphor, it's
the world that changed, not the code.

### File Scope

briefly name the one, or two, or three most important files changed. Globs are
acceptable. Directory names are acceptable for bulk changes. Ignore the fact 
that some changes cascade to other files, name the file where the change originates.

#### Two Purposes in One Commit

Well, if you must. Text after a pipe ‘|’ is a second commit message  

1. |text1:text2:text3
    - can only mean another <type>:<filescope>:<optional-very-brief-clarification>
2. |text1:text2
    - either text1 is a <type> and text2 is a <filescope> 
    - or text1 is a <filescope> and text2 is a <optional-very-brief-clarification>
    - or if you cannot tell which it is, then it can't be a valid ccc message.
3. |text
    - can only mean that \<type>:\<filescope> are the same and `text` is a
      second <optional-very-brief-clarification>.
