' campaign/get - پیشرفت و هزینه کمپین.
'
' هزینه reducedCredit برابر مبلغ کسرشده منهای مبلغ برگشتی است.
' پس از recipientsSeeded برابر True می‌توانید گیرندگان را دریافت کنید.
' وضعیت گیرنده کمپین با جدول وضعیت تحویل StatusById یکسان نیست.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/campaign-get.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return CampaignGet().GetAwaiter().GetResult()
    End Function

    Async Function CampaignGet() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"campaignId", Environment.GetEnvironmentVariable("PAYAM_RESAN_CAMPAIGN_ID")}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/get", body)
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

            Console.WriteLine($"کمپین: {response("result")("campaignId")}، {response("result")("title")}")
            Console.WriteLine($"وضعیت: {response("result")("status")} — {response("result")("statusTitle")}")
            Console.WriteLine($"پیشرفت: {response("result")("processed")} از {response("result")("total")} ({response("result")("percent")}٪)")
            Console.WriteLine($"هزینه خالص: {response("result")("reducedCredit")} ریال")
            Console.WriteLine($"گیرندگان آماده‌اند: {response("result")("recipientsSeeded")}")
            For Each item In response("result")("statusCounts").AsArray()
                Console.WriteLine($"{item("status")}: {item("title")} — {item("count")}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
