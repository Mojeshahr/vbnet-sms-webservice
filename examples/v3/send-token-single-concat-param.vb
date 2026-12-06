' SendTokenSingleConcatParam - مقدارهای قالب با جداکننده ; در رشته p.
' مقدارها به ترتیب جای‌گاه قالب و با جداکننده ; در رشته p قرار می‌گیرند.
'
' مسیر معمول رمز یک‌بارمصرف. خط فرستنده ورودی ندارد؛ سامانه آن را از روی خود
' قالب برمی‌دارد. همین واریانت POST را به کار ببرید، نه GET: در GET هم کلید
' حساب و هم خود رمز داخل نشانی و لاگ وب‌سرور می‌نشینند.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه
' خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v3/send-token-single-concat-param.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return SendTokenSingleConcatParam().GetAwaiter().GetResult()
    End Function

    Async Function SendTokenSingleConcatParam() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"ApiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"TemplateKey", "postcode"},
            {"Destination", 9121112222L},
            {"p", "BARCODE-AAA;شیراز"}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/api/V3/SendTokenSingleConcatParam", body)
            Dim response = JsonNode.Parse(Await answer.Content.ReadAsStringAsync())

            Dim success = response?("Success")
            If success Is Nothing OrElse Not success.GetValue(Of Boolean)() Then
                Console.Error.WriteLine($"ناموفق. کد {response?("ErrorCode")}: {response?("Error")}")
                Return 1
            End If

            ' این متد UserTraceId در ورودی ندارد؛ فیلد پاسخ nullable است و مقدارش را سرویس تعیین می‌کند. اگر
            ' شناسه پی‌گیری لازم دارید، SendTokenMulti را حتی برای یک گیرنده هم
            ' می‌شود به کار برد.
            For Each message In response("Result").AsArray()
                Console.WriteLine($"شناسه {message("Id")} از خط {message("Sender")}")
                Console.WriteLine($"متن نهایی: {message("FinalText")}")
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
