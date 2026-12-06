' SendTokenSingleConcatParam - ارسال قالب با پارامترهای نشانی.
'
' برای محیط عملیاتی POST را ترجیح بدهید تا کلید و مقادیر قالب در نشانی ثبت نشوند.
' FormUrlEncodedContent مقدارها را دقیقاً یک بار encode می‌کند.
' کلید قالب تأییدشده را از GetToken بگیرید. این متد ورودی userTraceId ندارد.
' برای پی‌گیری با شناسه خودتان، SendTokenMulti را حتی برای یک گیرنده به کار ببرید.
' مقدارها در رشته p با جداکننده ; و به ترتیب شماره جای‌گاه قرار می‌گیرند.
' قالب نمونه یک جای‌گاه دارد؛ برای دو جای‌گاه مثلاً 123456;علی.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/send-token-single-concat-param-get.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return SendTokenSingleConcatParamGet().GetAwaiter().GetResult()
    End Function

    Async Function SendTokenSingleConcatParamGet() As Task(Of Integer)
        Dim query As New Dictionary(Of String, String) From {
            {"ApiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"TemplateKey", If(Environment.GetEnvironmentVariable("PAYAM_RESAN_TEMPLATE_KEY"), "verifycode")},
            {"Destination", "9121112222"},
            {"P", "123456"}
        }

        Dim url = "https://www.payam-resan.com/uapi/v4/SendTokenSingleConcatParam?" &
            Await New FormUrlEncodedContent(query).ReadAsStringAsync()

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim response = JsonNode.Parse(Await http.GetStringAsync(url))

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
