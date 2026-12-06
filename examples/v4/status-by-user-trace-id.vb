' StatusByUserTraceId - گزارش تحویل با شناسه خودتان.
'
' شناسه‌ها رشته‌اند. دسته‌ای و با فاصله چند دقیقه بپرسید.
' شرط را روی statusCode بگذارید، نه شرح فارسی status.
' پس از قطع ارتباط، پیش از ارسال دوباره ثبت شدن پیام را با شناسه پی‌گیری بررسی کنید.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/status-by-user-trace-id.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return StatusByUserTraceId().GetAwaiter().GetResult()
    End Function

    Async Function StatusByUserTraceId() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"userTraceIds", New JsonArray(JsonValue.Create("1001"), JsonValue.Create("1002"))}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/StatusByUserTraceId", body)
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

            Dim pending As New HashSet(Of Integer) From {0, 1, 2, 3, 10}

            For Each message In response("result").AsArray()
                Dim code = message("statusCode").GetValue(Of Integer)()
                If code = 8 Then
                    Console.WriteLine($"{message("userTraceId")}: ثبت نشده")
                    Continue For
                End If

                Dim again = If(pending.Contains(code), " (بعداً دوباره بپرسید)", "")
                Console.WriteLine($"{message("userTraceId")}: {message("status")}{again}")
                If message("rejectionReason") IsNot Nothing Then
                    Console.WriteLine($"دلیل رد: {message("rejectionReason")}")
                End If
            Next
        End Using

        Return 0
    End Function

End Module
' docs:end
