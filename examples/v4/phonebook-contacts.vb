' phonebook/contacts - افزودن یا ویرایش مخاطبان گروه.
'
' شماره mobile ملاک تطبیق است. شماره موجود ویرایش و شماره تازه اضافه می‌شود.
' برای تغییر شماره، ابتدا شماره تازه را با موفقیت اضافه و سپس قبلی را حذف کنید.
'
' جز کتابخانه استاندارد دات‌نت به چیزی وابسته نیست. کپی کنید و در پروژه خودتان اجرا کنید.
'
'   PAYAM_RESAN_API_KEY=... dotnet run -p:Example=examples/v4/phonebook-contacts.vb

' docs:start
Option Strict On
Option Infer On

Imports System.Net.Http
Imports System.Text
Imports System.Text.Json.Nodes
Imports System.Threading.Tasks

Module Program

    Function Main() As Integer
        Return PhonebookContacts().GetAwaiter().GetResult()
    End Function

    Async Function PhonebookContacts() As Task(Of Integer)
        Dim payload As New JsonObject From {
            {"apiKey", Environment.GetEnvironmentVariable("PAYAM_RESAN_API_KEY")},
            {"groupId", Environment.GetEnvironmentVariable("PAYAM_RESAN_GROUP_ID")},
            {"contacts", New JsonArray(
                New JsonObject From {
                    {"mobile", 9121112222L},
                    {"firstName", "علی"},
                    {"lastName", "احمدی"}})}
        }

        Using http As New HttpClient With {.Timeout = TimeSpan.FromSeconds(30)}
            http.DefaultRequestHeaders.Add("source-app", "fsc-vbnet")
            Dim body As New StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
            Dim answer = Await http.PostAsync("https://www.payam-resan.com/uapi/v4/phonebook/contacts", body)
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

            Console.WriteLine($"شناسه گروه: {response("result")("groupId")}")
            For Each row In response("result")("errors").AsArray()
                Console.Error.WriteLine($"ردیف {row("index")}: {row("title")}")
                For Each problem In row("problems").AsArray()
                    Console.Error.WriteLine($"  {problem}")
                Next
            Next
            If response("result")("errors").AsArray().Count > 0 Then
                Return 1
            End If
        End Using

        Return 0
    End Function

End Module
' docs:end
