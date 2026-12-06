<div align="center">

<a href="https://payam-resan.com">
  <img src=".github/assets/logo.svg" width="64" height="64" alt="Payam Resan">
</a>

<h1>VB.NET examples for the Payam Resan SMS web service</h1>

Talk to the <a href="https://payam-resan.com"><b>Payam Resan SMS panel</b></a> from VB.NET<br>
One runnable file per API method, with no dependencies<br>
V4 is recommended for new integrations; V3 remains available for compatibility

[![API](https://img.shields.io/badge/API-V4%20%26%20V3-0a7cbd)](https://payam-resan.com)
[![.NET](https://img.shields.io/badge/.NET-10-512bd4)](https://dotnet.microsoft.com)
[![Dependencies](https://img.shields.io/badge/dependencies-none-2ea44f)](#quick-start)
[![License](https://img.shields.io/badge/license-MIT-6e7781)](LICENSE)

<a href="README.md">فارسی</a> · <b>English</b>

</div>

<sub>Looking for another language? The same examples exist for the others at
[github.com/Mojeshahr](https://github.com/Mojeshahr).</sub>

---

[V4 methods](#v4-methods) · [V3 compatibility reference](#v3-methods)

<a id="quick-start"></a>

## Quick start (V4 — recommended)

```bash
git clone https://github.com/Mojeshahr/vbnet-sms-webservice.git
cd vbnet-sms-webservice
cp .env.example .env
```

Open `.env` and set the API key and sender line from your account panel:

```ini
PAYAM_RESAN_API_KEY=123456-XXXXXXXXXXXXXXX
PAYAM_RESAN_SENDER=30004040
```

The examples read environment variables; they do not load `.env` automatically.
Export the values in the same terminal, then check your connection:

```bash
set -a
. ./.env
set +a

dotnet run -p:Example=examples/v4/get-account-info.vb
```

This method sends nothing and spends no credit. If it prints your balance and
allowed sender lines, the connection works. Each V4 example uses the production
base URL `https://www.payam-resan.com/uapi/v4`.

**Requires** the .NET 10 SDK. No NuGet package is needed: the examples use only
`HttpClient` and `System.Text.Json`, both part of the framework.

Before running a sending example, replace its sample recipients, text and values.
Production sends spend credit; phonebook operations change account data.

---

## Which V4 method do I want

| If you want to… | Use |
|---|---|
| send one text to several people with tracking ids | `Send` or `SendBulk` |
| send a different text to each recipient | `SendMultiple` |
| send a 4–8 digit code without a dedicated template | `SendOtp` |
| read a code through a voice call, including to a landline | `SendVoiceOtp` |
| send an approved template to one number | `SendTokenSingle` |
| send template values in one semicolon-separated string | `SendTokenSingleConcatParam` |
| send a template with tracking ids or different values per recipient | `SendTokenMulti` |
| estimate the cost of a campaign before sending | `campaign/draft` |

`Send` and `SendBulk` both use POST with the same request and response schemas.
Both accept multiple recipients with individual tracking ids; the specification
documents no behavioral difference beyond their endpoint paths. Prefer POST for
template sending as well, to keep the key and template values out of URLs.

---

<a id="v4-methods"></a>

## The V4 methods — recommended

The 26 standalone examples in [examples/v4/](examples/v4/) cover every V4 operation,
including both GET variants. Each file is a complete `Module Program`.

For templates, set `PAYAM_RESAN_TEMPLATE_KEY` to an approved key from `GetToken`.
For contact changes, set `PAYAM_RESAN_GROUP_ID` to an existing group id. For draft
finalization and campaign reports, set `PAYAM_RESAN_CAMPAIGN_ID` to a campaign id.
These settings are listed in [.env.example](.env.example).

| Example | HTTP and path | What it does |
|---|---|---|
| [get-account-info.vb](examples/v4/get-account-info.vb) | `POST /GetAccountInfo` | Balance and allowed sender lines |
| [send.vb](examples/v4/send.vb) | `POST /Send` | One text to recipients with tracking ids |
| [send-bulk.vb](examples/v4/send-bulk.vb) | `POST /SendBulk` | One text to many recipients |
| [send-multiple.vb](examples/v4/send-multiple.vb) | `POST /SendMultiple` | A different text per recipient |
| [send-otp.vb](examples/v4/send-otp.vb) | `POST /SendOtp` | A 4–8 digit SMS code without a dedicated template |
| [send-voice-otp.vb](examples/v4/send-voice-otp.vb) | `POST /SendVoiceOtp` | A 4–8 digit code by voice; also accepts landlines |
| [send-token-multi.vb](examples/v4/send-token-multi.vb) | `POST /SendTokenMulti` | One approved template to several recipients |
| [send-token-single.vb](examples/v4/send-token-single.vb) | `POST /SendTokenSingle` | A template with individual parameters |
| [send-token-single-get.vb](examples/v4/send-token-single-get.vb) | `GET /SendTokenSingle` | The same, with query parameters |
| [send-token-single-concat-param.vb](examples/v4/send-token-single-concat-param.vb) | `POST /SendTokenSingleConcatParam` | A template with semicolon-separated parameters |
| [send-token-single-concat-param-get.vb](examples/v4/send-token-single-concat-param-get.vb) | `GET /SendTokenSingleConcatParam` | The same, with query parameters |
| [get-token.vb](examples/v4/get-token.vb) | `POST /GetToken` | Templates and approval statuses; does not generate a login token |
| [status-by-id.vb](examples/v4/status-by-id.vb) | `POST /StatusById` | Delivery status by message ids |
| [status-by-user-trace-id.vb](examples/v4/status-by-user-trace-id.vb) | `POST /StatusByUserTraceId` | Delivery status by your tracking ids |
| [get-inbox.vb](examples/v4/get-inbox.vb) | `POST /GetInbox` | Unread messages; returned messages are marked read |
| [phonebook-groups.vb](examples/v4/phonebook-groups.vb) | `POST /phonebook/groups` | List phonebook groups |
| [phonebook-group.vb](examples/v4/phonebook-group.vb) | `POST /phonebook/group` | Create a group |
| [phonebook-group-with-contacts.vb](examples/v4/phonebook-group-with-contacts.vb) | `POST /phonebook/group-with-contacts` | Create a group with contacts |
| [phonebook-contacts.vb](examples/v4/phonebook-contacts.vb) | `POST /phonebook/contacts` | Add or update group contacts |
| [phonebook-contacts-remove.vb](examples/v4/phonebook-contacts-remove.vb) | `POST /phonebook/contacts/remove` | Remove group contacts |
| [campaign-draft.vb](examples/v4/campaign-draft.vb) | `POST /campaign/draft` | Create a draft and cost estimate without sending |
| [campaign-draft-finalize.vb](examples/v4/campaign-draft-finalize.vb) | `POST /campaign/draft/finalize` | Finalize a draft for sending |
| [campaign-submit.vb](examples/v4/campaign-submit.vb) | `POST /campaign/submit` | Create and finalize a campaign in one request |
| [campaign-get.vb](examples/v4/campaign-get.vb) | `POST /campaign/get` | Campaign progress and costs |
| [campaign-search.vb](examples/v4/campaign-search.vb) | `POST /campaign/search` | Search campaigns, one page at a time |
| [campaign-recipients.vb](examples/v4/campaign-recipients.vb) | `POST /campaign/recipients` | Campaign recipients and their statuses, one page at a time |

### V4 requests and responses

POST JSON uses `apiKey`, `templateKey`, `destination`, `p1`–`p10` or `p`.
The two GET variants use `ApiKey`, `TemplateKey`, `Destination`, `P1`–`P10` or `P`.
Keep this spelling and casing. Every example sends the optional HTTP header
`source-app: fsc-vbnet`.

HTTP `200` alone does not mean success. Check `success` before reading `result`;
failures contain `errorCode`, `error` and sometimes `moreInfo`. HTTP `429` and other
HTTP errors may lack the usual JSON envelope. API error `20` (`OtpApiLimitReached`)
means the account's daily/nightly OTP quota is exhausted; HTTP `429` is request
throttling. V3's error-code meanings do not apply to V4.

Keep message, tracking, group and campaign ids as strings, including the `ids`
and `userTraceIds` arrays. Phone numbers and sender lines remain `Long` values.
Use a unique `userTraceId` where supported and check `StatusByUserTraceId` after
an uncertain outcome before resending. The two single-template methods have no
tracking-id input; use `SendTokenMulti` for a template with tracking, even for one
recipient. Poll delivery statuses `0`, `1`, `2`, `3` and `10` again later, with a
few minutes between requests; `8` means the id was not found. Branch on
`statusCode`, not the Persian `status` text.

`GetToken` lists templates; it does not generate login tokens. Template `status`
values are `1` pending, `2` approved, `3` rejected and `4` permanently rejected.
Template sending selects its sender line from the approved template, so the
single-template requests do not take a `sender` field.
`GetInbox` marks returned messages as read: run it in a background job and persist
the messages immediately. The sender field is `from`; inbox `time` uses
`yyyy-MM-dd HH:mm:ss` in Tehran local time.

Phonebook contacts are matched by `mobile`. Adding an existing number updates
its details. To replace a number, add the new contact successfully before removing
the old one. Inspect the returned row `errors` even when `success` is true.
`phonebook/groups` returns metadata and counts; there is no contact-list endpoint.

### V4 campaigns and scheduling

Timestamps use Tehran local time (`UTC+03:30`), without `Z` or an offset.
For `date-time-local` fields use `YYYY-MM-DDTHH:mm:ss`, with optional fractional
seconds. Request `sendTime: null` means immediate sending.

`campaign/draft` estimates costs without sending. A failed draft finalization
retains the draft; a failed `campaign/submit` deletes it. A missing response
`scheduledAt` does not by itself prove immediate sending; check campaign status.
Amounts are in rials, and `reducedCredit` is deducted credit minus refunded credit.
`createdAt` is the creation time, not the requested sending time.

Search and recipient reports return `items`, `page`, `totalPages` and `totalCount`.
Start at page `1` and stop at `totalPages`; the server sets page size. Wait for
`recipientsSeeded: true` before requesting recipients. Campaign recipient statuses
use a separate table from delivery statuses. Completed processing does not prove
every recipient received the message. Search lists campaigns created through the
API, which may not include every campaign created in the account panel.

### V4 checks without production sends

Copy the selected example and replace `https://www.payam-resan.com/uapi/v4` with
`https://www.payam-resan.com/uapi/v4/sandbox` in its request URL. Run the copy with
the same runner and environment variables:

```bash
dotnet run -p:Example=/absolute/path/to/copied-example.vb
```

The sandbox sends no real messages and spends no credit. `SendMultiple` is not
supported there; HTTP `404` or `405` is a failed check, not a successful send.
Sandbox success does not verify production credentials, permissions or delivery.

---

<a id="v3-methods"></a>

## The V3 methods — compatibility reference

V3 remains available for existing integrations. For new work, use V4 above.
V3 requests use `https://www.payam-resan.com/api/V3`, fields such as `ApiKey` and
`TemplateKey`, and numeric `Long` message/tracking ids. Template parameters
retain lowercase `p1`–`p10` or `p`. Each example also sends
`source-app: fsc-vbnet` as an HTTP header.

```bash
dotnet run -p:Example=examples/v3/account-info.vb
```

| Example | HTTP and path | What it does |
|---|---|---|
| [account-info.vb](examples/v3/account-info.vb) | `POST /AccountInfo` | Balance and active sender lines |
| [send.vb](examples/v3/send.vb) | `GET /Send` | One text to one or more numbers, over GET |
| [send-bulk.vb](examples/v3/send-bulk.vb) | `POST /SendBulk` | One text to many recipients, with tracking ids |
| [send-multiple.vb](examples/v3/send-multiple.vb) | `POST /SendMultiple` | A different text per recipient |
| [send-token-single.vb](examples/v3/send-token-single.vb) | `POST /SendTokenSingle` | Send a template to one number |
| [send-token-single-get.vb](examples/v3/send-token-single-get.vb) | `GET /SendTokenSingle` | The same, over GET |
| [send-token-single-concat-param.vb](examples/v3/send-token-single-concat-param.vb) | `POST /SendTokenSingleConcatParam` | Send a template with its parameters in one string |
| [send-token-single-concat-param-get.vb](examples/v3/send-token-single-concat-param-get.vb) | `GET /SendTokenSingleConcatParam` | The same, over GET |
| [send-token-multi.vb](examples/v3/send-token-multi.vb) | `POST /SendTokenMulti` | One template, many recipients |
| [token-list.vb](examples/v3/token-list.vb) | `POST /TokenList` | Your templates and their approval status |
| [status-by-id.vb](examples/v3/status-by-id.vb) | `POST /StatusById` | Delivery status by the service's id |
| [status-by-user-trace-id.vb](examples/v3/status-by-user-trace-id.vb) | `POST /StatusByUserTraceId` | Delivery status by your own id |
| [get-inbox.vb](examples/v3/get-inbox.vb) | `POST /GetInbox` | Messages people sent to your lines |

V3 `Send` is GET with comma-separated recipients. Prefer `SendBulk` in production
for its POST body and per-recipient `UserTraceId`. The bulk, multiple and
multi-template methods accept at most 99 recipients per request.
`SendTokenSingleConcatParam` takes placeholder values in one semicolon-separated
`p` string, in placeholder order, instead of individual `p1`–`p10` fields.

Check V3 `Success`, `ErrorCode`, `Error` and `Result`; HTTP `200` alone does not
prove success, and HTTP errors may lack the envelope. V3 API error `20` means too
many requests. After a timeout, check `StatusByUserTraceId` before resending;
status `8` means the id was not found. Poll statuses `0`, `1`, `2`, `3` and `10`
again later. `SendTokenSingle` and `SendTokenSingleConcatParam` have no tracking-id
input. Template statuses are `1` pending, `2` approved and `3` rejected.

V3 `GetInbox` permanently removes returned messages; save them immediately in a
background job. Its sender field is `Form`. For safe checks, replace `/api/V3/`
with `/api/V3SandBox/` in a copy. Sandbox templates, balance and sender lines are
simulated, and it accepts the example key; use production to verify real account
information.

---

## Using the examples in your own project

### 1. Copy the example

Each file is independent of this repository. Copy the async function into your
service and keep its `Await` calls. In WinForms, await it from an
`Async Sub Button_Click`; in WPF or ASP.NET, await it from the appropriate handler.

VB cannot use an async `Main`, so the console wrapper calls
`GetAwaiter().GetResult()` exactly once. Keep that blocking call at the console
entry point; do not move it into a UI or web request handler.

### 2. Take only the request shape

If your project already has an HTTP client, copy the V4 JSON body and response
checks. Keep string ids, numeric phone numbers and exact field casing. If using
typed classes, map V4 JSON names explicitly:

```vb
Imports System.Text.Json.Serialization

Public Class SendResult
    <JsonPropertyName("id")>
    Public Property Id As String
    <JsonPropertyName("userTraceId")>
    Public Property UserTraceId As String
    <JsonPropertyName("parts")>
    Public Property Parts As Integer
    <JsonPropertyName("credit")>
    Public Property Credit As Decimal
End Class

Public Class SendResponse
    <JsonPropertyName("success")>
    Public Property Success As Boolean
    <JsonPropertyName("errorCode")>
    Public Property ErrorCode As Integer?
    <JsonPropertyName("error")>
    Public Property [Error] As String
    <JsonPropertyName("moreInfo")>
    Public Property MoreInfo As String
    <JsonPropertyName("result")>
    Public Property Result As SendResult()
End Class
```

The brackets around `[Error]` are required: `Error` is a VB keyword.

### Runtime and runner

VB needs a project file to compile. [run.vbproj](run.vbproj) compiles exactly the
single example selected by `-p:Example=...`; each example itself is a complete
module that can be used in another console project.

The examples are built on .NET 10. On .NET Framework 4.8, install
`System.Text.Json` through NuGet because it is not included in that framework.

---

## Things that will save you time

Keep `Option Strict On` and `Option Infer On` at the top of the copied file.
Projects that disable inference otherwise fail to compile `Dim x = ...` under
strict typing.

Check that the `success` field exists before reading its Boolean value. In VB,
a nullable comparison such as `If response?("success")?.GetValue(Of Boolean)() <> True`
can let a missing field through. Keep the two-step check used in these examples.

Use phone numbers such as `9121112222` or `989121112222`, without a leading zero
or `+`. Keep the `L` suffix on numeric phone literals so they do not overflow
`Integer`. `FormUrlEncodedContent` already encodes GET parameters once; do not
call `UrlEncode` beforehand.

## Keeping the key safe

The key belongs in a server environment variable. Never commit it, embed it in
browser JavaScript, or ship it in a desktop/mobile assembly: compiled strings
are readable. A desktop app should call a server you control that holds the key.
Prefer POST to keep secrets out of URLs and logs. If a key leaks, revoke it in
the panel and issue a new one.

---

## Layout

| Path | What it holds |
|---|---|
| [examples/v4/](examples/v4/) | 26 standalone examples for the recommended API version |
| [examples/v3/](examples/v3/) | 13 standalone examples for compatibility |
| [run.vbproj](run.vbproj) | Runner for one selected example |
| [.env.example](.env.example) | Environment variable template |

Versioned directories keep V4 and V3 examples separate.

---

## Documentation and support

The full guide to the web service is at
[docs.payam-resan.com](https://docs.payam-resan.com), and the machine-readable
OpenAPI description is in
[sms-webservice-spec](https://github.com/Mojeshahr/sms-webservice-spec).

Question or bug? [Open an issue](https://github.com/Mojeshahr/vbnet-sms-webservice/issues)
or contact [support](https://payam-resan.com).

## License

Released under the MIT license. Full text in [`LICENSE`](LICENSE).

<br>
<div align="center">
  <sub>
    <img src=".github/assets/logo.svg" width="16" height="16" alt="" align="top">
    &nbsp;<b>Payam Resan SMS Panel - Moje Shahr</b>&nbsp;
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset=".github/assets/mojeshahr-dark.svg">
      <img src=".github/assets/mojeshahr-light.svg" width="16" height="16" alt="" align="top">
    </picture>
  </sub>
  <br>
  <sub>
    <a href="https://payam-resan.com">payam-resan.com</a>
    &nbsp;·&nbsp;
    <a href="https://mojeshahr.ir">mojeshahr.ir</a>
  </sub>
</div>
