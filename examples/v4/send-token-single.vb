' SendTokenSingle - ارسال قالب تأییدشده به یک شماره.
'
' کلید قالب تأییدشده را از GetToken بگیرید. این متد ورودی userTraceId ندارد.
' برای پی‌گیری با شناسه خودتان، SendTokenMulti را حتی برای یک گیرنده به کار ببرید.
' فقط به تعداد جای‌گاه‌های قالب، از p1 تا p10 بفرستید.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/send-token-single.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return SendTokenSingle().GetAwaiter().GetResult()
    End Function

    Async Function SendTokenSingle() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"templateKey", If(Environment.GetEnvironmentVariable("PAYAM_RESAN_TEMPLATE_KEY"), "verifycode")},
            {"destination", 9121112222L},
            {"p1", "123456"}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendTokenSingle", body)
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

            If Not TypeOf response("result") Is JsonArray Then
                Console.Error.WriteLine("ساختار پاسخ وب‌سرویس معتبر نیست.")
                Return 1
            End If

            For Each message In response("result").AsArray()
                Console.WriteLine($"{message("userTraceId")} => شناسه {message("id")}")
                Console.WriteLine($"پارت: {message("parts")}، هزینه: {message("credit")} ریال")
                Console.WriteLine($"خط: {message("sender")}، متن نهایی: {message("finalText")}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
