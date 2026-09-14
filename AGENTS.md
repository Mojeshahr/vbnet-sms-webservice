# Working with this repository

You are looking at runnable VB.NET examples for the **Payam Resan** SMS web
service (`api.sms-webservice.com`, API V3), an Iranian SMS provider. Someone is
probably asking you to add SMS to a VB.NET project — often an existing business
application.

## Start here

```bash
export PAYAM_RESAN_API_KEY='123456-XXXXXXXXXXXXXXX'
dotnet run -p:Example=examples/v3/account-info.vb
```

Note the shape: VB has no file-based apps. A `.cs` file can be run directly, but
the VB compiler wants a project for every line it builds, so `run.vbproj` exists
purely to point at one example at a time through the `Example` property.

The examples themselves do not depend on that project — each is a complete
`Module Program`. .NET 10 SDK here; the code compiles unchanged on .NET
Framework 4.8, where `System.Text.Json` needs its NuGet package.

No dependency otherwise: `HttpClient` and `System.Text.Json` are both in the
base class library.

## Rule 1: `Error` is a VB keyword

It has to be escaped wherever it appears as a name:

```vb
Public Property [Error] As String
```

Forget the brackets and the compiler error will not obviously point at this.

## Rule 2: `Success`, and check it is *there*

The service answers `200` to everything, including a wrong key and an empty
account. There is a second trap specific to VB: comparing against a null yields
null, and `If` sends null down the else branch — so the obvious one-liner
silently lets a bad body through.

```vb
' Wrong: a body with no Success field sails straight through this.
If response?("Success")?.GetValue(Of Boolean)() <> True Then
```

The examples use the two-step form instead:

```vb
Dim success = response?("Success")
If success Is Nothing OrElse Not success.GetValue(Of Boolean)() Then
    Console.Error.WriteLine($"ناموفق. کد {response?("ErrorCode")}: {response?("Error")}")
    Return 1
End If
```

That case is real: a URL that does not exist answers with a body carrying only
`Message`, which is exactly what the sandbox returns for `TokenList`.

`ErrorCode` is only meaningful when the call failed.

## Rule 3: `Option Strict On` and `Option Infer On` together

Both sit at the top of every example. `Option Infer On` is not stylistic:
plenty of VB projects, especially ones carried forward from .NET Framework, have
infer turned off at the project level, and under `Option Strict On` that turns
every `Dim x = ...` in these files into a compile error.

If the user's project has infer off globally, either add the two lines to the
copied file or write the types out.

## Rule 4: `Main` stays synchronous

VB's `Main` cannot be `Async`, so each file ends with:

```vb
Return AccountInfo().GetAwaiter().GetResult()
```

That is safe exactly once, at a console entry point. **Do not copy that line
into WinForms, WPF or ASP.NET** — there it deadlocks on the captured
synchronization context. In those, await the method properly.

## Rule 5: build the body with a collection initializer, and wrap bare numbers

```vb
Dim payload = New JsonObject From {
    {"ApiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
    {"Destination", 9121112222L},
    {"UserTraceId", 1001L}
}
```

The `L` suffixes matter: a ten-digit Iranian mobile number overflows `Integer`,
and so does a message id.

Arrays of bare numbers are the exception to the `From` shorthand — wrap each
value, the way `Ids` and `Parameters` do:

```vb
New JsonArray(JsonValue.Create(9903211L), JsonValue.Create(9903212L))
```

If you would rather work with typed classes than `JsonNode`, change only the
response-reading part; the request shape is unchanged. Keep `Long` for ids and
remember the brackets on `[Error]`.

## Rule 6: the key never leaves the server

`Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")`. Never compile it
into the assembly: a string in a .NET assembly is readable with any decompiler,
and that applies squarely to a desktop application installed on customers'
machines. There the key belongs on a server the user controls, with the desktop
app calling that server.

Avoid `send.vb` and `send-token-single-get.vb` in production. Those are the
`GET` methods, where the key sits in the URL and lands in the web server log and
the `Referer` header.

## Rule 7: pick the right method

| The user wants | Use | File |
|---|---|---|
| one text to many people | `SendBulk` | `send-bulk.vb` |
| a different text per person | `SendMultiple` | `send-multiple.vb` |
| a one-time password or code | `SendTokenSingle` | `send-token-single.vb` |
| a template to many people | `SendTokenMulti` | `send-token-multi.vb` |
| delivery status | `StatusByUserTraceId` | `status-by-user-trace-id.vb` |
| balance and sender lines | `AccountInfo` | `account-info.vb` |

**A one-time password goes through a template**, not free text — that is the
usual route for OTP, and the template fixes the sender line, which is why
`SendTokenSingle` takes no `Sender`. `token-list.vb` lists the account's
templates; `Status` `2` means approved and sendable, `1` awaiting review, `3`
rejected.

## Rule 8: phone numbers, the 99 cap, and `UserTraceId`

The service wants `9121112222` or `989121112222`. Users type `09121112222` or
`+989121112222`. Normalise before sending, or you get error `13`. Ninety-nine
recipients per request is the ceiling for `SendBulk`, `SendMultiple` and
`SendTokenMulti`.

Always send a `UserTraceId` — the user's own record id. After a timeout or error
`100`, resending blind may send twice; `StatusByUserTraceId` is the only safe
way to learn whether the message was registered. `StatusCode` of `8` there means
the id is not in the account, so it is safe to send again.

`SendTokenSingle` is the exception: it has no such input, so its `UserTraceId`
comes back null. If a trace id is needed for an OTP, use `SendTokenMulti` with a
single recipient.

`FormUrlEncodedContent` encodes the query exactly once — call `UrlEncode`
beforehand as well and the message arrives full of `%D8`.

## Rule 9: know which errors are worth retrying

These never succeed on retry — fix the cause; retrying only burns the rate limit
until the account hits error `20`:

`1`, `2`, `3`, `6`, `8`, `9`, `10`, `11`, `12`, `13`, `14`, `19`

`19` is an empty balance; `10` means the caller's IP is not on the account's
allowlist. Treat any unknown code the way you treat `100`: unclear outcome,
check with `StatusByUserTraceId` before resending.

## Rule 10: delivery status is a poll, not a callback

Status codes `0`, `1`, `2`, `3` and `10` mean still in flight — query again
later, and not more often than every few minutes or you will hit error `20`.
Everything else is final. Branch on `StatusCode`, never on the `Status` text,
which is Persian prose meant for humans and can change.

## Rule 11: `GetInbox` consumes what it returns

The service hands over each incoming message **once**. Never call it from a form
load or a request handler: every call consumes unread messages permanently. It
belongs in a scheduled job that writes straight to the database.

The sender field is called `Form`, not `From`. That is the service's spelling.

## Testing without spending credit

Replace `V3` with `V3SandBox` in the URL. No message is sent and no credit is
spent. `TokenList` is not implemented there.

The sandbox is a simulator, not a mirror of the account: credit is always
`1234567`, sender lines are invented, and **it accepts any key**. Success there
proves nothing about the user's real key.

## Where the authoritative answers are

- Method reference and error tables: <https://docs.payam-resan.com>
- Machine-readable OpenAPI: <https://github.com/Mojeshahr/sms-webservice-spec>
- The same examples in C#:
  [csharp-sms-webservice](https://github.com/Mojeshahr/csharp-sms-webservice)

If the spec and these examples ever disagree, the spec wins — report it as a bug
rather than guessing.
