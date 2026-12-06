# Working with this repository

You are looking at runnable VB.NET examples for the **Payam Resan** SMS web
service (`www.payam-resan.com`, APIs V4 and V3), an Iranian SMS provider. V4 is
recommended for new integrations; V3 remains available for compatibility. Someone is
probably asking you to add SMS to a VB.NET project — often an existing business
application.

## Start here

```bash
export PAYAM_RESAN_API_KEY='123456-XXXXXXXXXXXXXXX'
dotnet run -p:Example=examples/v4/get-account-info.vb
```

Note the shape: VB has no file-based apps. A `.cs` file can be run directly, but
the VB compiler wants a project for every line it builds, so `run.vbproj` exists
purely to point at one example at a time through the `Example` property.

The examples themselves do not depend on that project — each is a complete
`Module Program`. The runner targets .NET 10. On .NET Framework 4.8,
`System.Text.Json` needs its NuGet package.

No dependency otherwise: `HttpClient` and `System.Text.Json` are both in the
base class library.

## Rule 1: `Error` is a VB keyword

It has to be escaped wherever it appears as a name:

```vb
Public Property [Error] As String
```

Forget the brackets and the compiler error will not obviously point at this.

## Rule 2: `success`, and check it is *there*

V4 responses use `success`, `errorCode`, `error`, `moreInfo` and `result`.
V3 uses `Success`, `ErrorCode`, `Error` and `Result`. Every operation documents
HTTP `200`, `429` and `default`; HTTP errors may lack the usual envelope.
HTTP `200` alone does not prove success. There is a second trap specific to VB:
comparing against a null yields
null, and `If` sends null down the else branch — so the obvious one-liner
silently lets a bad body through.

```vb
' Wrong: a body with no success field sails straight through this.
If response?("success")?.GetValue(Of Boolean)() <> True Then
```

The examples use the two-step form instead:

```vb
Dim success = response?("success")
If success Is Nothing OrElse Not success.GetValue(Of Boolean)() Then
    Console.Error.WriteLine($"ناموفق. کد {response?("errorCode")}: {response?("error")}")
    If response?("moreInfo") IsNot Nothing Then
        Console.Error.WriteLine($"جزئیات: {response("moreInfo")}")
    End If
    Return 1
End If
```

That case is real: a URL that does not exist answers with a body carrying only
`Message`. Do not read result fields before checking success.

`errorCode` is only meaningful when the call failed. Use the corresponding
PascalCase response fields when maintaining V3 examples.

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
Return GetAccountInfo().GetAwaiter().GetResult()
```

That is safe exactly once, at a console entry point. **Do not copy that line
into WinForms, WPF or ASP.NET** — there it deadlocks on the captured
synchronization context. In those, await the method properly.

## Rule 5: build the body with a collection initializer, and wrap bare numbers

```vb
Dim payload = New JsonObject From {
    {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
    {"destination", 9121112222L},
    {"code", "123456"},
    {"userTraceId", "1001"}
}
```

The `L` suffix matters: a ten-digit Iranian mobile number overflows `Integer`.
V4 message, tracking, group and campaign ids are strings; never convert them to
numbers. V3 message and tracking ids are numeric and need `Long`.

Arrays of primitives are the exception to the `From` shorthand — wrap each
value, the way `ids`, `userTraceIds` and `parameters` do:

```vb
New JsonArray(JsonValue.Create("516000000000000001"), JsonValue.Create("516000000000000002"))
```

If you would rather work with typed classes than `JsonNode`, change only the
response-reading part; the request shape is unchanged. Map V4 JSON names
explicitly and remember the brackets on `[Error]`.

V4 POST fields use `apiKey`, `templateKey`, `destination`, `p1`–`p10` or `p`.
The two GET variants use `ApiKey`, `TemplateKey`, `Destination`, `P1`–`P10` or `P`.
V3 retains its own field casing. Every request sends the HTTP header
`source-app: fsc-vbnet`.

## Rule 6: the key never leaves the server

`Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")`. Never compile it
into the assembly: a string in a .NET assembly is readable with any decompiler,
and that applies squarely to a desktop application installed on customers'
machines. There the key belongs on a server the user controls, with the desktop
app calling that server.

Prefer POST for both single-template operations. Their GET variants put the key
and template values in the URL and logs. V4 `Send` and `SendBulk` both use POST
and share the same request and response schemas. V3 `Send` uses GET; prefer V3
`SendBulk` when maintaining an existing V3 integration.

## Rule 7: pick the right V4 method

| The user wants | Use | File |
|---|---|---|
| one text to many people | `Send` or `SendBulk` | [send-bulk.vb](examples/v4/send-bulk.vb) |
| a different text per person | `SendMultiple` | [send-multiple.vb](examples/v4/send-multiple.vb) |
| a 4–8 digit code without a dedicated template | `SendOtp` | [send-otp.vb](examples/v4/send-otp.vb) |
| a code by voice, including to a landline | `SendVoiceOtp` | [send-voice-otp.vb](examples/v4/send-voice-otp.vb) |
| a template to one person | `SendTokenSingle` | [send-token-single.vb](examples/v4/send-token-single.vb) |
| a template with semicolon parameters | `SendTokenSingleConcatParam` | [send-token-single-concat-param.vb](examples/v4/send-token-single-concat-param.vb) |
| a template to many people or with tracking | `SendTokenMulti` | [send-token-multi.vb](examples/v4/send-token-multi.vb) |
| delivery status | `StatusByUserTraceId` | [status-by-user-trace-id.vb](examples/v4/status-by-user-trace-id.vb) |
| balance and allowed sender lines | `GetAccountInfo` | [get-account-info.vb](examples/v4/get-account-info.vb) |
| a campaign cost estimate without sending | `campaign/draft` | [campaign-draft.vb](examples/v4/campaign-draft.vb) |

The complete, separate V4 and V3 method tables are in
[README.en.md](README.en.md) and [README.md](README.md).

Template sending takes its sender line from the template. `GetToken` lists
templates and does not generate a login token. Template `status` values are
`1` pending, `2` approved, `3` rejected and `4` permanently rejected. V3 uses
`TokenList` and documents statuses `1`, `2` and `3`.

## Rule 8: phone numbers and tracking ids

The service wants `9121112222` or `989121112222`. Users type `09121112222` or
`+989121112222`. Normalise before sending, or you get error `13`.
`SendVoiceOtp` also accepts landlines. The 99-recipient ceiling belongs to V3's
`SendBulk`, `SendMultiple` and `SendTokenMulti`; do not assume the same V4 cap.

Send a unique string `userTraceId` wherever supported — the user's own record id.
After a timeout or error
`100`, resending blind may send twice; `StatusByUserTraceId` is the only safe
way to learn whether the message was registered. V4 `statusCode` (V3 `StatusCode`)
of `8` there means
the id is not in the account, so it is safe to send again.

`SendTokenSingle` and `SendTokenSingleConcatParam` have no tracking-id input.
If tracking is needed for a template, use `SendTokenMulti` with a single recipient.
V3 uses numeric `UserTraceId` and PascalCase `StatusCode`; V4 uses string
`userTraceId` and lowercase `statusCode`.

`FormUrlEncodedContent` encodes the query exactly once — call `UrlEncode`
beforehand as well and the message arrives full of `%D8`.

## Rule 9: know which errors are worth retrying

V4 API error `20` (`OtpApiLimitReached`) means the account's daily/nightly OTP
quota is exhausted. It is separate from HTTP `429` request throttling. Check
`errorCode`, `error` and `moreInfo`; do not apply V3 retry guidance to V4.
After an uncertain send outcome, check tracking status before resending.

In V3, these never succeed on retry — fix the cause; retrying only burns the rate limit
until the account hits error `20`:

`1`, `2`, `3`, `6`, `8`, `9`, `10`, `11`, `12`, `13`, `14`, `19`

`19` is an empty balance; `10` means the caller's IP is not on the account's
allowlist. Treat any unknown code the way you treat `100`: unclear outcome,
check with `StatusByUserTraceId` before resending.

## Rule 10: delivery status is a poll, not a callback

Delivery status codes `0`, `1`, `2`, `3` and `10` need another query later.
Leave a few minutes between polls. Branch on V4 `statusCode` or V3 `StatusCode`,
never on the Persian status text, which is meant for humans and can change.
Campaign recipient statuses use a separate code table from delivery statuses.

## Rule 11: `GetInbox` consumes what it returns

V4 `GetInbox` marks returned messages as read. V3 retrieves the entire current
inbox and permanently removes returned messages; a later call cannot retrieve
them again. Both belong in a scheduled job that writes straight to the database,
not a form load or request handler.

The sender field is V4 `from` and V3 `Form`. Preserve the service's spelling.

## Rule 12: campaigns and phonebook changes

`campaign/draft` creates a draft and cost estimate without sending.
`campaign/draft/finalize` finalizes an existing draft; `campaign/submit` creates
and finalizes in one call. Failed finalization retains the draft; failed submit
deletes it. A missing response `scheduledAt` alone does not prove immediate sending.

V4 timestamps use Tehran local time (`UTC+03:30`), without `Z` or an offset.
Use `YYYY-MM-DDTHH:mm:ss` with optional fractional seconds for `date-time-local`
fields; inbox `time` uses `yyyy-MM-dd HH:mm:ss`. Request `sendTime: null` means
immediate sending. Amounts are in rials; `reducedCredit` is deducted credit
minus refunded credit.

Start campaign pagination at `page: 1` and stop at `totalPages`; page size is
set by the server. Wait for `recipientsSeeded: true` before requesting recipients.
Completed processing does not prove delivery to every recipient.

Phonebook contacts are matched by `mobile`. Adding an existing number updates
its details. To replace a number, successfully add the new one before removing
the old one. Check row `errors` even when `success` is true. `phonebook/groups`
returns group metadata and counts; no contact-list endpoint is documented.

## Testing without spending credit

For V4, replace the production base `https://www.payam-resan.com/uapi/v4` with
`https://www.payam-resan.com/uapi/v4/sandbox` in a copy of the example.
`SendMultiple` is unavailable there; compile it and validate it with a local
fixture. HTTP `404` or `405` is a failed check.

For V3, replace `/api/V3/` with `/api/V3SandBox/` in a copy. `TokenList` returns
simulated templates. Both sandboxes send no real messages and spend no credit.
Their balance, sender lines and other responses are simulated. Sandbox success
does not validate the production key, permissions or delivery.

## Where the authoritative answers are

- Method reference and error tables: <https://docs.payam-resan.com>
- Machine-readable OpenAPI: <https://github.com/Mojeshahr/sms-webservice-spec>
- The same examples in C#:
  [csharp-sms-webservice](https://github.com/Mojeshahr/csharp-sms-webservice)

If the spec and these examples ever disagree, the spec wins — report it as a bug
rather than guessing.
