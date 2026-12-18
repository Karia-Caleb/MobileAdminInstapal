Public Class clsErrorlog
    Public Sub Log_Message(Optional ByVal MSG As String = "", Optional ByVal filename As String = "AlertAgent_Errors", Optional ByVal Module_ As String = "", Optional ByVal Err_Exception As Exception = Nothing)
        Dim My_file As String = ""
        Dim cls As Integer = 0

        Try
            My_file = "General_Errors"

            If filename <> "" Then My_file = filename

            If Not (Err_Exception Is Nothing) Then ' This ensures the Source, Message and StackTrace are logged

                MSG = Err_Exception.Message & vbNewLine & " Source - " & Err_Exception.Source & vbNewLine & " StackTrace - " & Err_Exception.StackTrace
            Else
                MSG = MSG & vbNewLine
            End If

            MSG = "Module - " & Module_ & vbNewLine & MSG

            Dim path As String = AppDomain.CurrentDomain.BaseDirectory  'GetSetting("alertagents", "settings", "AppPath", "C:\") 'My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Software\VB and VBA Program Settings\eConnect\settings\", "AppPath", "C:\")

            If Microsoft.VisualBasic.Right(path.Trim, 1) = "\" Then
                path = Mid(path, 1, path.Trim.Length - 1)
            End If

            If System.IO.Directory.Exists(path & "\Logs\" & Date.Today.ToString("dd MMMM yyyy")) = False Then
                System.IO.Directory.CreateDirectory(path & "\Logs\" & Date.Today.ToString("dd MMMM yyyy"))
            End If

            My.Computer.FileSystem.WriteAllText(path & "\Logs\" & Date.Today.ToString("dd MMMM yyyy") & "\" & My_file, MSG & vbCrLf & "Date - " & DateTime.Now & vbCrLf, True)


        Catch ex As Exception
            Dim log As New EventLog("EmailAgent", My.Computer.Name, ex.Source)
            log.WriteEntry("Unable to Write to file " & My_file & "  .Error ", EventLogEntryType.Warning, 123)

        End Try
    End Sub
End Class
