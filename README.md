<div align="center">

<a href="https://payam-resan.com">
  <img src=".github/assets/logo.svg" width="64" height="64" alt="پیام رسان">
</a>

<h1>نمونه‌کدهای VB.NET وب‌سرویس پیام رسان</h1>

اتصال به وب‌سرویس <a href="https://payam-resan.com"><b>پنل پیامکی پیام رسان</b></a> با VB.NET و دات‌نت<br>
یک فایل قابل اجرا به‌ازای هر متد سرویس، بدون هیچ وابستگی<br>
نسخه ۴ برای اتصال‌های تازه پیشنهاد می‌شود؛ نسخه ۳ برای سازگاری موجود است

[![API](https://img.shields.io/badge/API-V4%20%26%20V3-0a7cbd)](https://payam-resan.com)
[![.NET](https://img.shields.io/badge/.NET-10-512bd4)](https://dotnet.microsoft.com)
[![Dependencies](https://img.shields.io/badge/dependencies-none-2ea44f)](#شروع-سریع)
[![License](https://img.shields.io/badge/license-MIT-6e7781)](LICENSE)

<b>فارسی</b> · <a href="README.en.md">English</a>

</div>

<sub>دنبال زبان دیگری هستید؟ همین نمونه‌ها برای زبان‌های دیگر هم در
[github.com/Mojeshahr](https://github.com/Mojeshahr) هست.</sub>

---

[متدهای نسخه ۴](#v4-methods) · [مرجع سازگاری نسخه ۳](#v3-methods)

<a id="شروع-سریع"></a>

## شروع سریع (نسخه ۴ — پیشنهادی)

```bash
git clone https://github.com/Mojeshahr/vbnet-sms-webservice.git
cd vbnet-sms-webservice
cp .env.example .env
```

در فایل `.env`، کلید API و خط فرستنده حساب خود را از پنل وارد کنید:

```ini
PAYAM_RESAN_API_KEY=123456-XXXXXXXXXXXXXXX
PAYAM_RESAN_SENDER=30004040
```

نمونه‌ها متغیرهای محیطی را می‌خوانند و فایل `.env` را خودکار بارگذاری نمی‌کنند.
مقادیر را در همان ترمینال وارد محیط کنید و سپس اتصال را بسنجید:

```bash
set -a
. ./.env
set +a

dotnet run -p:Example=examples/v4/get-account-info.vb
```

این متد چیزی ارسال نمی‌کند و اعتباری مصرف نمی‌کند. اگر اعتبار و خطوط مجاز را
نمایش داد، اتصال برقرار است. پایه نشانی عملیاتی نسخه ۴ در هر نمونه
`https://www.payam-resan.com/uapi/v4` است.

**پیش‌نیاز:** SDK دات‌نت ۱۰. بسته‌ای از NuGet لازم نیست؛ `HttpClient` و
`System.Text.Json` هر دو در خود دات‌نت هستند.

پیش از اجرای نمونه ارسال، شماره‌ها، متن و مقادیر نمونه را عوض کنید. ارسال
عملیاتی اعتبار مصرف می‌کند و عملیات دفترچه تلفن اطلاعات حساب را تغییر می‌دهد.

---

## کدام متد نسخه ۴ را انتخاب کنم

<div dir="rtl">

| اگر می‌خواهید… | متد |
|---|---|
| یک متن به چند نفر با شناسه پی‌گیری بفرستید | `Send` یا `SendBulk` |
| متن جدا برای هر گیرنده بفرستید | `SendMultiple` |
| کد ۴ تا ۸ رقمی بدون قالب اختصاصی بفرستید | `SendOtp` |
| کد را با تماس صوتی، حتی به شماره ثابت بخوانید | `SendVoiceOtp` |
| قالب تأییدشده به یک شماره بفرستید | `SendTokenSingle` |
| مقادیر قالب را در یک رشته با جداکننده نقطه‌ویرگول بفرستید | `SendTokenSingleConcatParam` |
| قالب با شناسه پی‌گیری یا مقادیر متفاوت برای هر گیرنده بفرستید | `SendTokenMulti` |
| هزینه کمپین را پیش از ارسال برآورد کنید | `campaign/draft` |

</div>

در نسخه ۴، `Send` و `SendBulk` هر دو POST و دارای مدل درخواست و پاسخ یکسان‌اند.
هر دو چند گیرنده با شناسه پی‌گیری جداگانه می‌پذیرند؛ مشخصات تفاوت رفتاری دیگری
جز مسیر متد تعریف نکرده است. برای ارسال قالب نیز POST را ترجیح بدهید تا کلید
و مقادیر قالب در نشانی قرار نگیرند.

---

<a id="v4-methods"></a>

## متدهای نسخه ۴ — پیشنهادی

پوشه [examples/v4/](examples/v4/) شامل ۲۶ نمونه مستقل برای تمام عملیات نسخه ۴،
از جمله هر دو واریانت GET است. هر فایل یک `Module Program` کامل است.

برای قالب‌ها، `PAYAM_RESAN_TEMPLATE_KEY` را با کلید تأییدشده از `GetToken` تنظیم
کنید. برای تغییر مخاطبان، شناسه گروه موجود را در `PAYAM_RESAN_GROUP_ID` بگذارید.
برای نهایی‌سازی پیش‌نویس و گزارش‌ها، `PAYAM_RESAN_CAMPAIGN_ID` را تنظیم کنید.
این تنظیمات در [.env.example](.env.example) آمده‌اند.

<div dir="rtl">

| نمونه | روش HTTP و مسیر | کار |
|---|---|---|
| [get-account-info.vb](examples/v4/get-account-info.vb) | `POST /GetAccountInfo` | اعتبار و خطوط مجاز |
| [send.vb](examples/v4/send.vb) | `POST /Send` | یک متن به گیرندگان با شناسه پی‌گیری |
| [send-bulk.vb](examples/v4/send-bulk.vb) | `POST /SendBulk` | یک متن به چند گیرنده |
| [send-multiple.vb](examples/v4/send-multiple.vb) | `POST /SendMultiple` | متن متفاوت برای هر گیرنده |
| [send-otp.vb](examples/v4/send-otp.vb) | `POST /SendOtp` | کد پیامکی ۴ تا ۸ رقمی بدون قالب اختصاصی |
| [send-voice-otp.vb](examples/v4/send-voice-otp.vb) | `POST /SendVoiceOtp` | کد ۴ تا ۸ رقمی با تماس صوتی؛ شماره ثابت هم پذیرفته می‌شود |
| [send-token-multi.vb](examples/v4/send-token-multi.vb) | `POST /SendTokenMulti` | یک قالب تأییدشده برای چند گیرنده |
| [send-token-single.vb](examples/v4/send-token-single.vb) | `POST /SendTokenSingle` | قالب با پارامترهای جداگانه |
| [send-token-single-get.vb](examples/v4/send-token-single-get.vb) | `GET /SendTokenSingle` | همان، با پارامترهای نشانی |
| [send-token-single-concat-param.vb](examples/v4/send-token-single-concat-param.vb) | `POST /SendTokenSingleConcatParam` | قالب با پارامترهای جداشده با نقطه‌ویرگول |
| [send-token-single-concat-param-get.vb](examples/v4/send-token-single-concat-param-get.vb) | `GET /SendTokenSingleConcatParam` | همان، با پارامترهای نشانی |
| [get-token.vb](examples/v4/get-token.vb) | `POST /GetToken` | فهرست قالب‌ها و وضعیت تأیید؛ توکن ورود تولید نمی‌کند |
| [status-by-id.vb](examples/v4/status-by-id.vb) | `POST /StatusById` | وضعیت تحویل با شناسه پیام‌ها |
| [status-by-user-trace-id.vb](examples/v4/status-by-user-trace-id.vb) | `POST /StatusByUserTraceId` | وضعیت تحویل با شناسه‌های پی‌گیری شما |
| [get-inbox.vb](examples/v4/get-inbox.vb) | `POST /GetInbox` | پیام‌های خوانده‌نشده؛ پیام‌های برگشتی خوانده‌شده می‌شوند |
| [phonebook-groups.vb](examples/v4/phonebook-groups.vb) | `POST /phonebook/groups` | فهرست گروه‌های دفترچه تلفن |
| [phonebook-group.vb](examples/v4/phonebook-group.vb) | `POST /phonebook/group` | ساخت گروه |
| [phonebook-group-with-contacts.vb](examples/v4/phonebook-group-with-contacts.vb) | `POST /phonebook/group-with-contacts` | ساخت گروه همراه مخاطبان |
| [phonebook-contacts.vb](examples/v4/phonebook-contacts.vb) | `POST /phonebook/contacts` | افزودن یا ویرایش مخاطبان گروه |
| [phonebook-contacts-remove.vb](examples/v4/phonebook-contacts-remove.vb) | `POST /phonebook/contacts/remove` | حذف مخاطبان گروه |
| [campaign-draft.vb](examples/v4/campaign-draft.vb) | `POST /campaign/draft` | پیش‌نویس و برآورد هزینه بدون ارسال |
| [campaign-draft-finalize.vb](examples/v4/campaign-draft-finalize.vb) | `POST /campaign/draft/finalize` | نهایی‌سازی پیش‌نویس برای ارسال |
| [campaign-submit.vb](examples/v4/campaign-submit.vb) | `POST /campaign/submit` | ساخت و نهایی‌سازی کمپین در یک درخواست |
| [campaign-get.vb](examples/v4/campaign-get.vb) | `POST /campaign/get` | پیشرفت و هزینه کمپین |
| [campaign-search.vb](examples/v4/campaign-search.vb) | `POST /campaign/search` | جست‌وجوی صفحه‌به‌صفحه کمپین‌ها |
| [campaign-recipients.vb](examples/v4/campaign-recipients.vb) | `POST /campaign/recipients` | گیرندگان و وضعیت آن‌ها، صفحه‌به‌صفحه |

</div>

### درخواست و پاسخ نسخه ۴

در JSON متدهای POST، نام‌ها `apiKey`، `templateKey`، `destination`، `p1` تا `p10`
یا `p` هستند. دو واریانت GET از `ApiKey`، `TemplateKey`، `Destination`، `P1` تا
`P10` یا `P` استفاده می‌کنند. بزرگی و کوچکی حروف را رعایت کنید. تمام نمونه‌ها
هدر اختیاری `source-app: fsc-vbnet` را می‌فرستند.

دریافت HTTP `200` به‌تنهایی نشانه موفقیت نیست. پیش از خواندن `result`، مقدار
`success` را بررسی کنید؛ خطاها `errorCode`، `error` و گاهی `moreInfo` دارند.
پاسخ‌های HTTP `429` و سایر خطاهای HTTP ممکن است پاکت JSON معمول را نداشته باشند.
خطای API برابر `20` با نام `OtpApiLimitReached` مربوط به سهمیه روزانه/شبانه OTP
حساب است؛ HTTP `429` محدودیت نرخ درخواست است. معنی کدهای نسخه ۳ را به نسخه ۴
تعمیم ندهید.

شناسه پیام، پی‌گیری، گروه و کمپین را رشته نگه دارید؛ آرایه‌های `ids` و
`userTraceIds` نیز رشته‌اند. شماره تلفن و خط فرستنده همچنان از نوع `Long` هستند.
هرجا پشتیبانی می‌شود، `userTraceId` یکتا بفرستید و پس از نتیجه نامشخص، پیش از
ارسال دوباره با `StatusByUserTraceId` استعلام کنید. دو متد قالب تکی ورودی شناسه
پی‌گیری ندارند؛ برای آن از `SendTokenMulti`، حتی با یک گیرنده، استفاده کنید.
وضعیت‌های تحویل `0`، `1`، `2`، `3` و `10` را چند دقیقه بعد دوباره بپرسید؛ `8`
یعنی شناسه پیدا نشده است. شرط را روی `statusCode` بگذارید، نه متن فارسی `status`.

`GetToken` فهرست قالب‌ها را می‌دهد و توکن ورود تولید نمی‌کند. وضعیت قالب:
`1` در انتظار بررسی، `2` تأییدشده، `3` ردشده و `4` رد دائمی.
در ارسال قالب، خط فرستنده از قالب تأییدشده انتخاب می‌شود؛ بنابراین درخواست‌های
قالب تکی فیلد `sender` نمی‌گیرند.
متد `GetInbox` پیام‌های بازگشتی را خوانده‌شده می‌کند؛ در کار پس‌زمینه اجرا کنید
و بلافاصله ذخیره‌شان کنید. نام فرستنده `from` است و `time` با قالب
`yyyy-MM-dd HH:mm:ss` به وقت تهران برمی‌گردد.

ملاک تطبیق مخاطب در دفترچه تلفن `mobile` است؛ شماره موجود ویرایش و شماره تازه
اضافه می‌شود. برای تغییر شماره، ابتدا شماره تازه را با موفقیت اضافه و سپس
قبلی را حذف کنید. حتی در پاسخ موفق، خطاهای ردیف‌ها در `errors` را بررسی کنید.
متد `phonebook/groups` اطلاعات گروه و تعداد را می‌دهد؛ متد فهرست مخاطبان در
مشخصات تعریف نشده است.

### کمپین و زمان‌بندی نسخه ۴

زمان‌ها به وقت محلی تهران (`UTC+03:30`)، بدون `Z` یا offset هستند. فیلدهای
`date-time-local` قالب `YYYY-MM-DDTHH:mm:ss` با اعشار اختیاری ثانیه دارند.
در درخواست، `sendTime: null` یعنی ارسال فوری.

متد `campaign/draft` بدون ارسال، هزینه را برآورد می‌کند. خطای نهایی‌سازی،
پیش‌نویس را نگه می‌دارد؛ خطای `campaign/submit` آن را حذف می‌کند. نبودن
`scheduledAt` در پاسخ به‌تنهایی ارسال فوری را ثابت نمی‌کند؛ وضعیت را هم بخوانید.
مبلغ‌ها به ریال‌اند و `reducedCredit` مبلغ کسرشده منهای مبلغ برگشتی است.
فیلد `createdAt` زمان ساخت کمپین است، نه زمان ارسال درخواستی.

گزارش جست‌وجو و گیرندگان شامل `items`، `page`، `totalPages` و `totalCount` است.
از صفحه `1` تا `totalPages` پیش بروید؛ اندازه صفحه را سرور تعیین می‌کند.
پیش از دریافت گیرندگان منتظر `recipientsSeeded: true` بمانید. وضعیت گیرنده
کمپین جدول جداگانه‌ای از وضعیت تحویل دارد. پایان پردازش به معنی دریافت پیام
توسط همه گیرندگان نیست. جست‌وجو کمپین‌های ساخته‌شده با API را نشان می‌دهد و
لزوماً شامل همه کمپین‌های پنل نیست.

### آزمون نسخه ۴ بدون ارسال عملیاتی

یک کپی از نمونه بسازید و در نشانی درخواست، پایه
`https://www.payam-resan.com/uapi/v4` را به
`https://www.payam-resan.com/uapi/v4/sandbox` تغییر دهید. کپی را با همان
اجراکننده و متغیرهای محیطی اجرا کنید:

```bash
dotnet run -p:Example=/absolute/path/to/copied-example.vb
```

سرور آزمایشی پیام واقعی نمی‌فرستد و اعتباری مصرف نمی‌کند. `SendMultiple` در آن
ارائه نمی‌شود؛ HTTP `404` یا `405` آزمون موفق نیست. موفقیت آزمایشی اعتبار کلید
عملیاتی، مجوزها یا تحویل واقعی را تأیید نمی‌کند.

---

<a id="v3-methods"></a>

## متدهای نسخه ۳ — مرجع سازگاری

نسخه ۳ برای اتصال‌های موجود در دسترس است. برای کار تازه نسخه ۴ را انتخاب کنید.
پایه درخواست نسخه ۳، `https://www.payam-resan.com/api/V3` است؛ فیلدهایی مانند
`ApiKey` و `TemplateKey` با حروف بزرگ آغاز می‌شوند و شناسه پیام و پی‌گیری عددی
از نوع `Long` است. پارامترهای قالب همچنان `p1` تا `p10` یا `p` با حروف کوچک‌اند.
تمام نمونه‌ها هدر `source-app: fsc-vbnet` را نیز می‌فرستند.

```bash
dotnet run -p:Example=examples/v3/account-info.vb
```

<div dir="rtl">

| نمونه | روش HTTP و مسیر | کار |
|---|---|---|
| [account-info.vb](examples/v3/account-info.vb) | `POST /AccountInfo` | اعتبار و خطوط فعال |
| [send.vb](examples/v3/send.vb) | `GET /Send` | یک متن به یک یا چند شماره، با GET |
| [send-bulk.vb](examples/v3/send-bulk.vb) | `POST /SendBulk` | یک متن به چند گیرنده، با شناسه پی‌گیری |
| [send-multiple.vb](examples/v3/send-multiple.vb) | `POST /SendMultiple` | متن متفاوت برای هر گیرنده |
| [send-token-single.vb](examples/v3/send-token-single.vb) | `POST /SendTokenSingle` | ارسال قالب به یک شماره |
| [send-token-single-get.vb](examples/v3/send-token-single-get.vb) | `GET /SendTokenSingle` | همان، با GET |
| [send-token-single-concat-param.vb](examples/v3/send-token-single-concat-param.vb) | `POST /SendTokenSingleConcatParam` | ارسال قالب با پارامترها در یک رشته |
| [send-token-single-concat-param-get.vb](examples/v3/send-token-single-concat-param-get.vb) | `GET /SendTokenSingleConcatParam` | همان، با GET |
| [send-token-multi.vb](examples/v3/send-token-multi.vb) | `POST /SendTokenMulti` | یک قالب، چند گیرنده |
| [token-list.vb](examples/v3/token-list.vb) | `POST /TokenList` | فهرست قالب‌ها و وضعیت تأییدشان |
| [status-by-id.vb](examples/v3/status-by-id.vb) | `POST /StatusById` | وضعیت با شناسه سامانه |
| [status-by-user-trace-id.vb](examples/v3/status-by-user-trace-id.vb) | `POST /StatusByUserTraceId` | وضعیت با شناسه خودتان |
| [get-inbox.vb](examples/v3/get-inbox.vb) | `POST /GetInbox` | پیامک‌های رسیده به خطوط شما |

</div>

در نسخه ۳، `Send` از GET و رشته شماره‌های جداشده با کاما استفاده می‌کند.
برای محیط عملیاتی `SendBulk` با بدنه POST و `UserTraceId` هر گیرنده مناسب‌تر
است. سقف گیرندگان هر درخواست در ارسال انبوه، چندمتنی و قالب چندگیرنده‌ای ۹۹ است.
متد `SendTokenSingleConcatParam` به‌جای `p1` تا `p10`، مقدارها را در رشته `p`
با جداکننده `;` و به ترتیب شماره جای‌گاه می‌گیرد.

فیلدهای پاسخ نسخه ۳، `Success`، `ErrorCode`، `Error` و `Result` هستند؛ HTTP
`200` به‌تنهایی موفقیت نیست و خطاهای HTTP ممکن است پاکت معمول را نداشته باشند.
کد خطای `20` در نسخه ۳ یعنی درخواست بیش از حد مجاز. پس از قطع ارتباط، پیش از
ارسال دوباره `StatusByUserTraceId` را بپرسید؛ وضعیت `8` یعنی شناسه پیدا نشده است.
وضعیت‌های `0`، `1`، `2`، `3` و `10` را بعداً دوباره استعلام کنید.
متدهای `SendTokenSingle` و `SendTokenSingleConcatParam` ورودی شناسه پی‌گیری ندارند.
وضعیت قالب: `1` در انتظار بررسی، `2` تأییدشده و `3` ردشده است.

متد `GetInbox` نسخه ۳ پیام‌های برگشتی را برای همیشه حذف می‌کند؛ آن‌ها را در کار
پس‌زمینه بلافاصله ذخیره کنید. فیلد فرستنده `Form` است. برای آزمون بی‌هزینه در
کپی نمونه، `/api/V3/` را با `/api/V3SandBox/` عوض کنید. قالب‌ها، اعتبار و خطوط
آزمایشی ساختگی‌اند و کلید نمونه پذیرفته می‌شود؛ اطلاعات واقعی حساب را از
سرور عملیاتی بگیرید.

---

## استفاده از نمونه‌ها در پروژه خودتان

### ۱. نمونه را کپی کنید

هر فایل مستقل از مخزن است. تابع async را در سرویس خود کپی کنید و `Await`ها را
نگه دارید. در WinForms آن را از `Async Sub Button_Click` و در WPF یا ASP.NET
از handler مناسب با `Await` فراخوانی کنید.

نقطه ورود VB نمی‌تواند async باشد؛ بنابراین پوشش کنسول فقط یک بار در `Main`
از `GetAwaiter().GetResult()` استفاده می‌کند. این فراخوانی همگام را به handler
رابط کاربری یا درخواست وب منتقل نکنید.

### ۲. فقط شکل درخواست را بردارید

اگر پروژه شما HTTP client دارد، بدنه JSON و بررسی پاسخ نسخه ۴ را بردارید.
شناسه‌های رشته‌ای، شماره‌های عددی و بزرگی و کوچکی حروف را نگه دارید. برای
کلاس‌های نوع‌دار، نام فیلدهای JSON نسخه ۴ را صریح نگاشت کنید:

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

قلاب دور `[Error]` لازم است، چون `Error` در VB کلیدواژه است.

### محیط اجرا و فایل پروژه

کامپایل VB فایل پروژه می‌خواهد. فایل [run.vbproj](run.vbproj) هر بار فقط همان
نمونه انتخاب‌شده با `-p:Example=...` را کامپایل می‌کند. هر نمونه خود یک ماژول
کامل است و در پروژه کنسول دیگری هم قابل استفاده است.

نمونه‌ها روی دات‌نت ۱۰ ساخته می‌شوند. در دات‌نت فریم‌ورک ۴.۸ باید
`System.Text.Json` را از NuGet نصب کنید، چون جزو خود فریم‌ورک نیست.

---

## چند نکته که وقت‌تان را می‌خرد

دو خط `Option Strict On` و `Option Infer On` را در بالای فایل نگه دارید.
پروژه‌هایی که استنتاج نوع را خاموش کرده‌اند، بدون این دو خط برای
`Dim x = ...` در حالت strict خطای کامپایل می‌دهند.

پیش از خواندن مقدار Boolean، وجود فیلد `success` را بررسی کنید. در VB مقایسه
nullable مانند `If response?("success")?.GetValue(Of Boolean)() <> True` ممکن است
پاسخ فاقد این فیلد را عبور بدهد. بررسی دو مرحله‌ای نمونه‌ها را حفظ کنید.

شماره‌ها را مانند `9121112222` یا `989121112222`، بدون صفر ابتدایی یا `+`
بفرستید. پسوند `L` شماره‌های عددی را نگه دارید تا سرریز `Integer` رخ ندهد.
کلاس `FormUrlEncodedContent` پارامترهای GET را یک بار encode می‌کند؛ پیش از آن
`UrlEncode` نکنید.

## امنیت کلید

جای کلید متغیر محیطی روی سرور است. آن را در مخزن، جاوااسکریپت مرورگر یا اسمبلی
برنامه دسکتاپ/موبایل نگذارید؛ رشته‌های کامپایل‌شده خواندنی‌اند. برنامه دسکتاپ
باید سروری را که کلید روی آن نگهداری می‌شود فراخوانی کند. POST را برای خارج
ماندن اطلاعات از نشانی و لاگ ترجیح بدهید. اگر کلید لو رفت، در پنل لغوش کنید
و یکی تازه بسازید.

---

## ساختار

<div dir="rtl">

| مسیر | چه چیزی دارد |
|---|---|
| [examples/v4/](examples/v4/) | ۲۶ نمونه مستقل نسخه پیشنهادی |
| [examples/v3/](examples/v3/) | ۱۳ نمونه مستقل برای سازگاری |
| [run.vbproj](run.vbproj) | اجراکننده یک نمونه انتخاب‌شده |
| [.env.example](.env.example) | الگوی متغیرهای محیطی |

</div>

پوشه‌های نسخه‌دار، نمونه‌های نسخه ۴ و نسخه ۳ را جدا نگه می‌دارند.

---

## مستندات و پشتیبانی

راهنمای کامل وب‌سرویس در [docs.payam-resan.com](https://docs.payam-resan.com)
است. توصیف ماشین‌خوان OpenAPI هم در
[sms-webservice-spec](https://github.com/Mojeshahr/sms-webservice-spec).

سؤال یا خطایی هست؟ [issue باز کنید](https://github.com/Mojeshahr/vbnet-sms-webservice/issues)
یا با [پشتیبانی](https://payam-resan.com) تماس بگیرید.

## مجوز

منتشرشده با مجوز MIT. متن کامل در [`LICENSE`](LICENSE).

<br>
<div align="center">
  <sub>
    <img src=".github/assets/logo.svg" width="16" height="16" alt="" align="top">
    &nbsp;<b>پنل پیامکی پیام رسان - موج شهر</b>&nbsp;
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
