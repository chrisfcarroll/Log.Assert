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
   so the two builds don't collide. (btw, the output paths start with `..` )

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

The only goal of style rules is readability. Scratching the tidiness itch is not a goal. 
Syntax cannot always determine what is most readable, so syntax-based linting is not
an infallible oracle.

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

For these files, a one-word commit is often enough. If the change is unexpected or remarkable, 
then the commit template becomes <filename-implying-type>:very-brief-clarification

#### feature commits change behaviour
- feat: it's a feature and it's done
- wip: it will be a feature when it's done
- change: the requirement has changed
- tweak: non-requirement behaviour has changed
- ui: we changed the ui 
- db: we changed the db
- fix: we fixed something broken
- assets: we added or changed some assets

#### tidy commits don't change behaviour
- tidy: Any code change doesn't change behaviour or doc change that doesn't change meaning
- typo: it was (spelt|spelled) wrong
- rename: we found a better name
- design: we thought of a better design
- domain: we made the domain model more correct
- simplify: we found a simpler way
- move: we found a better place
- delete: we made it redundant
- refactor: if none of the above categories work and 'tidy' seems an understatement.

#### doc commits include comments and any human-readable document.
- docs

#### nfr commits change nfrs and deployments

- config: We added or corrected or improved the config
- secrets: We added or corrected or improved config related to secrets (but we didn't check any secrets in to this repo, obviously)
- ci: we improved the ci setup
- build:
- version: output artefact version has changed, ready for push or deploy
- security:
- logging:
- monitoring: if it's different to logging
- init: we created a new repo
- ... there are many more nfrs.
- <nfrtype>/<othercommittype>: the <othercommittype> is relevant only to the <nfrtype>

#### test commits can be both type and scope

- tests: I added or changed some tests or test infrastructure.
- testcases: we got or changed some test cases
- testdata: we got a load of testdata from somewhere
- tests/<othercommittype>: the <othercommittype> is relevant only to tests

#### tools, other dependencies, other problems
- versionbump: A dependency version has changed
- tool: we added a tool, or the tool added or changed files
- merge: we manually fixed a merge
- revert: we manually reverted something
- (default git comments for merge and revert are accepted as-is)
- tryfix: One of a series of commits in which we are trying to fix something broken but don't yet know if it is fixed.


There is no such thing as a chore commit. Bitrot is an inverse metaphor, it's
the world that changed, not the code.

#### Some of the above commit types imply a logical scope

In this case, a double commit type is acceptable.

- tests/tidy: we tidied the tests
- ui/fix: the fix was in the ui
- domain/tweak: the tweak was in the domain model
- ci/tryfix:this is the nth commit of a series of attempts to debug the pipeline.yml
- db/wip: this db change is part of a feature.

Still include filescope if saying 'ui' or `tests` doesn't narrow it down enough.

### File Scope

briefly name the one, or two, or three most important files changed. Globs and/or 
Directory names are acceptable for bulk changes. Ignore the fact that some changes 
cascade to other files, name the file where the change originates.

#### Two Purposes in One Commit

Well, if you must. Text after a pipe ‘|’ is a second commit message  

1. |text1:text2:text3
    - can only mean another <type>:<filescope>:optional-very-brief-clarification
2. |text1:text2
    - either text1 is a <type> and text2 is a <filescope> 
    - or text1 is a <filescope> and text2 is an optional-very-brief-clarification
    - or if you cannot tell which it is, then it can't be a valid ccc message.
3. |text
    - can only mean that \<type>:\<filescope> are the same and `text` is a
      second <optional-very-brief-clarification>.
