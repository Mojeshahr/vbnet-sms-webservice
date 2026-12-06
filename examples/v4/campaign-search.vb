' campaign/search - جست‌وجوی صفحه‌ای کمپین‌های ساخته‌شده با API.
'
' فیلتر state: مقدار Nothing یعنی همه؛ ۱ در جریان، ۲ نیازمند بررسی، ۳ پایان‌یافته.
' تاریخ‌ها وقت تهران با قالب YYYY-MM-DDTHH:mm:ss و بدون Z یا offset هستند.
' برای صفحه بعد page را زیاد کنید؛ از totalPages جلوتر نروید. اندازه صفحه را سرور تعیین می‌کند.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/campaign-search.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return CampaignSearch().GetAwaiter().GetResult()
    End Function

    Async Function CampaignSearch() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"titleContains", Nothing},
            {"noteContains", Nothing},
            {"state", Nothing},
            {"createdFrom", Nothing},
            {"createdTo", Nothing},
            {"page", 1}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/campaign/search", body)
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
                Console.WriteLine($"{item("campaignId")}: {item("title")} — {item("statusTitle")}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
