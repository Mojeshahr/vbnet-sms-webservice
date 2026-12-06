# Contributing

Maintainer notes for this repository: the rules that keep it consistent with the
other repositories in this organisation and with the documentation site.

If you came here to use this repository rather than change it, read `AGENTS.md`
instead.

## Rule one: no dependencies, but one project file

An example runs on a stock .NET SDK and nothing else. `HttpClient` and
`System.Text.Json` are both in the base class library, so there is no NuGet
package and nothing to restore beyond the framework itself.

VB is still the one language here that needs a project file. It has no
equivalent of C# file-based apps: `dotnet run some.vb` is not a thing, and the
compiler wants a project for every line it builds. So `run.vbproj` sits in the
root and does exactly one job, compiling the file you name:

```bash
dotnet run -p:Example=examples/v4/get-account-info.vb
```

Two properties in it are load-bearing. `EnableDefaultCompileItems` is off,
because with it on MSBuild picks up all examples at once and their
modules named `Program` collide with BC30179. `RootNamespace` is empty, because
VB prefixes the project name onto every type, which would make the entry point
`run.Program` and leave `StartupObject` pointing at nothing.

The no-dependency rule also rules out helpers from this repository. There is no
shared client class here and there should not be one: a method defined in
`Utils/` means nothing to somebody reading the file on the documentation site.
The examples do not depend on `run.vbproj` either. Each one is a whole module
and drops into any console project unchanged.

## Rule two: Main stays synchronous, and the body stays awaitable

VB has no async entry point. `Main` cannot be `Async`, and `Await` is only legal
inside an `Async` method, so every example is a synchronous `Main` that calls one
async function named after the service method:

```vb
Function Main() As Integer
    Return GetAccountInfo().GetAwaiter().GetResult()
End Function
```

That shape is deliberate and worth defending. The alternative drops the second
function and blocks at each call site instead, which puts
`GetAwaiter().GetResult()` twice into every POST example. Most VB.NET code in
the world is WinForms or ASP.NET, and in both of those that call deadlocks on
the captured synchronization context. A reader pasting the body into an
`Async Sub Button_Click` should get working code, not a hang.

So `GetAwaiter().GetResult()` appears exactly once per file, at the console
entry point, which is the one place it is safe. Everything below it uses
`Await`.

## Rule three: both Option statements go inside the marked region

Every example opens with these two lines, above the imports:

```vb
Option Strict On
Option Infer On
```

`Option Strict On` is the obvious one. `Option Infer On` is there because plenty
of VB projects, especially ones carried forward from .NET Framework, have infer
turned off at the project level, and under `Option Strict On` that turns every
`Dim x = ...` in these files into a compile error. A file-level `Option`
statement overrides the project setting, so the two lines together make a
snippet that compiles wherever it is pasted.

Both lines sit below `docs:start` for the same reason. The reader on the
documentation site should get a whole compilable file, not a fragment.

## Rule four: the examples are the documentation

Each file carries `' docs:start` and `' docs:end`. The region between them is
lifted verbatim into the method's page on docs.payam-resan.com, so it is read by
people who have never seen this repository.

Two consequences:

- **Full-line comments are stripped** when the region is lifted, and for this
  language the marker is the apostrophe. Anything the reader must see has to be
  code. The `success` check is an `If`, not a note.
- The file name matches the reference page slug exactly: `send-bulk.vb`,
  `status-by-user-trace-id.vb`. A path with two variants gets two files, the
  plain name for `POST` and a `-get` suffix for `GET`.

File names are flat on purpose. The generator looks for `examples/v4/<slug>.vb`
(and `examples/v3/<slug>.vb` for V3) and cannot express a folder in between, so
no example gets its own directory, no matter how convenient that would be for
a project file per example.

The API reference is available at [docs.payam-resan.com](https://docs.payam-resan.com).

## Rule five: check success, and check it is there at all

V4 uses `success`, `errorCode`, `error`, `moreInfo` and `result`. V3 uses
`Success`, `ErrorCode`, `Error` and `Result`. Every operation documents HTTP
`200`, `429` and `default` responses; HTTP errors may lack the normal envelope.
HTTP `200` alone does not prove that the operation succeeded.

```vb
' Wrong: a body with no success field sails straight through this.
If response?("success")?.GetValue(Of Boolean)() <> True Then

' Right.
Dim success = response?("success")
If success Is Nothing OrElse Not success.GetValue(Of Boolean)() Then
    Console.Error.WriteLine($"...")
    Return 1
End If
```

A route or server error can return a body containing only `Message`. Do not
read result fields before checking success. Preserve V4's string ids and exact
field casing, including the uppercase parameters in the two GET variants.
Every request sends the HTTP header `source-app: fsc-vbnet`.

The complete V4 and V3 operation tables live in [README.en.md](README.en.md)
and [README.md](README.md). Keep both tables aligned with the corresponding
version's example files and specification. Lead usage instructions with V4;
label V3 material as compatibility reference.

## Rule six: build the body with a collection initializer

VB cannot use the C# indexer initializer, but `JsonObject` takes a `From`
initializer and the implicit conversions to `JsonNode` come along for the ride:

```vb
Dim payload As New JsonObject From {
    {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
    {"recipients", New JsonArray(
        New JsonObject From {{"destination", 9121112222L}, {"userTraceId", "1001"}})}
}
```

An array of primitives is the exception: wrap each value in `JsonValue.Create`,
the way `ids` and `parameters` do. Keep V4 message, tracking, group and
campaign ids as strings; phone numbers and sender lines remain `Long` values.

## Rule seven: a version is a folder

A new service version means a new `examples/v<n>/`. No file inside an existing
version folder is moved or renamed; older versions still have users.

## Secrets

The key comes from `PAYAM_RESAN_API_KEY` in the environment. No key, no real
phone number and no customer name goes into a file here, not even a dead one.
Example numbers are `9121112222` upward and the example key is
`123456-XXXXXXXXXXXXXXX`.

## Layout

| Path | What it holds |
|---|---|
| [examples/v4/](examples/v4/) | 26 standalone examples for the recommended version |
| [examples/v3/](examples/v3/) | 13 standalone examples for compatibility |
| `run.vbproj` | the runner, and the only file here that is not an example |
| `.env.example` | the environment variables the examples read |

## Before every commit

Run each file. There is no compile-only check worth trusting, because the
failures that matter are the runtime ones.

Use the .NET 10 SDK. Run copies of the examples against their sandbox URLs,
leaving production URLs in the repository:

```bash
#!/bin/sh
set -eu
export PAYAM_RESAN_API_KEY=123456-XXXXXXXXXXXXXXX
export PAYAM_RESAN_SENDER=30004040
# Sandbox sample ids; use real ids only when working with production.
export PAYAM_RESAN_GROUP_ID=510000000000000001
export PAYAM_RESAN_CAMPAIGN_ID=520000000000000001
sandbox_dir=$(mktemp -d)
trap 'rm -rf "$sandbox_dir"' EXIT

for version in v4 v3; do
    mkdir -p "$sandbox_dir/$version"
    for file in examples/"$version"/*.vb; do
        name=${file##*/}
        if [ "$version/$name" = v4/send-multiple.vb ]; then
            echo "SKIP $file: unavailable in sandbox; validate locally"
            continue
        fi
        copy="$sandbox_dir/$version/$name"
        sed -e 's#/uapi/v4/#/uapi/v4/sandbox/#g' \
            -e 's#/api/V3/#/api/V3SandBox/#g' "$file" > "$copy"
        dotnet run --project run.vbproj -p:Example="$copy" -v quiet
    done
done
```

Sandbox responses are simulated. They do not verify production keys, permissions
or delivery. `SendMultiple` is unavailable in the V4 sandbox; compile it and
validate its request and response with a local fixture instead. Do not treat
HTTP `404` or `405` as a passing check. V3 `TokenList` returns simulated templates.
No production sends are needed for these checks.

## Git

Semantic messages, `type(scope): subject`, with no explanatory body and no
attribution trailer. Commits here are authored as Payam Resan.
