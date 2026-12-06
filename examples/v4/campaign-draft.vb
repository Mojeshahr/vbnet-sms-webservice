' campaign/draft - ساخت پیش‌نویس و برآورد هزینه، بدون ارسال.
'
' برای ارسال، پیش‌نویس را با campaign/draft/finalize نهایی کنید.
' زمان sendTime به وقت تهران و بدون Z یا offset است؛ Nothing یعنی فوری.
' شناسه گروه‌ها را می‌توانید به phoneBookGroupIds به‌صورت رشته اضافه کنید.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/campaign-draft.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return CampaignDraft().GetAwaiter().GetResult()
    End Function

    Async Function CampaignDraft() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"title", "کمپین نمونه"},
            {"note", "نمونه اتصال VB.NET"},
            {"sender", Long.Parse(Environment.GetEnvironmentVariable("PAYAM_RESAN_SENDER"))},
            {"text", "سفارش شما ثبت شد."},
            {"sendTime", Nothing},
            {"recipients", New JsonArray(JsonValue.Create(9121112222L))},
            {"phoneBookGroupIds", New JsonArray()}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/draft", body)
            If Not answer.IsSuccessStatusCode Then
                Console.Error.WriteLine($"خطای HTTP: {CInt(answer.StatusCode)}")
                Return 1
            End If
            Dim response = JsonNode.Parse(Await answer.Content.ReadAsStringAsync())

            Dim success = response?("success")
            If success Is Nothing OrElse Not success.GetValue(Of Boolean)() Then
                Console.Error.WriteLine($"ناموفق. کد {response?("errorCode")}: {response?("error")}")
                If response?("moreInfo") IsNot Nothing Then
                    Console.Error.WriteLine($"جزئیات: {response("moreInfo")}")
                End If
                Return 1
            End If

            If Not TypeOf response("result") Is JsonObject Then
                Console.Error.WriteLine("ساختار پاسخ وب‌سرویس معتبر نیست.")
                Return 1
            End If

            Console.WriteLine($"کمپین: {response("result")("campaignId")}")
            Console.WriteLine($"گیرندگان: {response("result")("totalRecipients")}، حذف‌شده: {response("result")("excludedCount")}")
            Console.WriteLine($"اعتبار لازم: {response("result")("requiredCredit")}، اعتبار فعلی: {response("result")("currentCredit")} ریال")
            Console.WriteLine($"اعتبار کافی: {response("result")("canAfford")}")
            Console.WriteLine($"آماده ثبت: {response("result")("readyToSubmit")}")
            For Each issue In response("result")("issues").AsArray()
                Console.WriteLine($"نیاز به بررسی: {issue}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
