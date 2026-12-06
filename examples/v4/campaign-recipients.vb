' campaign/recipients - گیرندگان کمپین و وضعیت هر کدام.
'
' پس از recipientsSeeded برابر True در campaign/get این متد را اجرا کنید.
' وضعیت گیرنده کمپین با StatusById فرق دارد؛ Nothing یعنی هنوز ارسال نشده است.
' برای صفحه بعد page را زیاد کنید؛ از totalPages جلوتر نروید. اندازه صفحه را سرور تعیین می‌کند.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/campaign-recipients.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return CampaignRecipients().GetAwaiter().GetResult()
    End Function

    Async Function CampaignRecipients() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"campaignId", Environment.GetEnvironmentVariable("PAYAM_RESAN_CAMPAIGN_ID")},
            {"page", 1}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/recipients", body)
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

            Console.WriteLine($"صفحه {response("result")("page")} از {response("result")("totalPages")}، کل: {response("result")("totalCount")}")
            For Each item In response("result")("items").AsArray()
                Dim status = If(item("status")?.ToString(), "هنوز ارسال نشده")
                Console.WriteLine($"{item("mobile")}: {status} — {item("statusTitle")}، {item("reducedCredit")} ریال")
                Console.WriteLine($"زمان ارسال: {If(item("sentAt")?.ToString(), "ثبت نشده")}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
