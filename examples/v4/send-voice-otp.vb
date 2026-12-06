' SendVoiceOtp - خواندن کد با تماس صوتی.
'
' شماره ثابت هم پذیرفته می‌شود. repeat برابر True هزینه تماس را بیشتر می‌کند.
' فیلد parts در پاسخ تعداد پالس قابل پرداخت است.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/send-voice-otp.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return SendVoiceOtp().GetAwaiter().GetResult()
    End Function

    Async Function SendVoiceOtp() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"destination", 9121112222L},
            {"code", "123456"},
            {"userTraceId", "1001"},
            {"repeat", False}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/SendVoiceOtp", body)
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
