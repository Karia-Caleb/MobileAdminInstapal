Imports System.Net
Imports System.Text
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Security.Cryptography.X509Certificates
Imports System.Net.Security

Imports System.Configuration

Public Class HTTPSMS

    Dim Blogic As New BusinessLogic.DataConnections
    Private Enum SMPP_Response_Codes_RouteSMS
        SUCCESS = 1701
        INVALID_URL = 1702
        LOGIN_FAILED = 1703
        INVALID_TYPE_VALUE = 1704
        INVALID_MESSAGE = 1705
        INVALID_DESTINATION = 1706
        INVALID_SOURCE = 1707
        INVALID_dlr_VALUE = 1708
        USER_VALIDATION_FAILED = 1709
        INTERNAL_ERROR = 1710
        INSUFFICIENT_CREDIT = 1025
    End Enum
    Private Enum SMPP_Response_Codes_SELCOM
        SUCCESSFUL = 0
        ACCOUNT_NOT_REGISTERED_INCORRECT_PASSWORD = 1
        ACCOUNT_SUSPENDED = 2
        INSUFFICIENT_CREDIT = 3
        INVALID_PHONE_NUMBER = 4
        INVALID_MESSAGE_LENGTH = 5
    End Enum
    Dim dk As New Dictionary(Of String, String)
    Dim dk2 As New Dictionary(Of String, String)



    Public Sub SendResponses(ByVal message, ByVal number, ByVal MSGID)
        Dim returned As Boolean = False
        Dim rsRecord As DataRow
        Dim Response As String = ""
        Try
            Dim Msg As String = ""
            Try
                Dim PhoneNolength_withoutCountryCode As String = 9
                Dim countryprefix As String = "254"
                Dim no As String = number.ToString.Trim
                If no.Length > 10 Then
                Else
                    no = countryprefix & Right(no, PhoneNolength_withoutCountryCode)
                End If
                no = no.ToString.Replace("+", "")
                Dim params As Object() = {no, message, MSGID}
                SendSMS(params)
            Catch ex As Exception
                Response = Mid(ex.Message, 1, 25)
                If ex.Message.IndexOf("timed out") > 0 Then
                    Response = "Timeout or Network Related Issue"
                End If
                Blogic.RunNonQuery("UPDATE TblOutgoingSMS set sentTrials=sentTrials+1,SentFlag=0,Response='" & Response & "',OutDate='" & Now.ToString("dd-MMM-yyyy") & "',OutTime='" & Now.ToString("HH:mm:ss") & "' WHERE SmsID=" & MSGID)
            End Try
        Catch ex As Exception
            Blogic.RunNonQuery("UPDATE TblOutgoingSMS set sentTrials=sentTrials+2,SentFlag=0,Response='" & Response & "',OutDate='" & Now.ToString("dd-MMM-yyyy") & "',OutTime='" & Now.ToString("HH:mm:ss") & "' WHERE SmsID=" & MSGID)
        End Try
    End Sub

    Public Sub SaveJournals(ByVal LoanAmount, ByVal DebitAccount, ByVal CreditAccount, ByVal TransDate, ByVal Narration, ByVal LoanType, ByVal id)
        Blogic.RunNonQuery("INSERT INTO JournalEntries(Amount,DebitAccount,CreditAccount,TransDate,Narration,LoanType,loanid) VALUES('" & LoanAmount & "','" & DebitAccount & "','" & CreditAccount & "','" & TransDate & "','" & Narration & "','" & LoanType & "','" & id & "')")
    End Sub

    Public regex As Regex = New Regex(
                                    "0+([0-9]+)",
                                    RegexOptions.IgnoreCase _
                                    Or RegexOptions.CultureInvariant _
                                    Or RegexOptions.IgnorePatternWhitespace _
                                    Or RegexOptions.Compiled
                                    )


    Public Function SendSMS(ByVal obj As Object) As Boolean

        Dim retValue As Boolean = False
        Dim lcData As String = ""

        Dim StrSendTo As String = obj(0)
        Dim Msg As String = obj(1)
        Dim msgid As String = obj(2)

        Try
            Dim smshost = "api.africastalking.com/restless/send?"
            Dim username As String = "WILSON"
            Dim password As String = "qasauria@198402"
            Dim source As String = "Quickfix"
            Dim Apikey As String = "206cbe76906b7748856a1d3c6d6e410c9126abcef76a0fffb37e5190fb6aac51"
            Dim countryprefix As String = "+254"
            Dim phonenumberlength As Integer = 9
            Dim http As String = "https://"
            'https://api.africastalking.com/restless/send?username=myusername&Apikey=XXXX&to=+254711XXXYYY&message=We love code
            'remove
            StrSendTo = StrSendTo.Replace("-", "")
            StrSendTo = StrSendTo.Replace(" ", "")
            StrSendTo = countryprefix + Right(StrSendTo, phonenumberlength)
            Dim Message = "Test SMS"

            Dim lcUrl As String = http & smshost & "username=" & username & "&Apikey=" & Apikey & "&to=" & StrSendTo & "&message=" & Msg & ""
            Dim loHttp As HttpWebRequest = WebRequest.Create(lcUrl)
            System.Net.ServicePointManager.Expect100Continue = False
            ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf CertificateValidationCallBack)
            loHttp.Timeout = 20000
            loHttp.UserAgent = "SMS Web Client"
            '// *** Retrieve request info headers
            Dim loWebResponse As HttpWebResponse = loHttp.GetResponse()
            Dim enc As Encoding = Encoding.GetEncoding(1252) 'Default Windows Code Page
            Dim loResponseStream As StreamReader = New StreamReader(loWebResponse.GetResponseStream(), enc) ';
            lcData = loResponseStream.ReadToEnd() ';
            loWebResponse.Close()
            loResponseStream.Close()
            If String.IsNullOrEmpty(lcData) Then lcData = 0
            If String.IsNullOrEmpty(lcData) = False And CDbl(lcData) > 0 Then
                retValue = True
            Else
                retValue = False
            End If
            '-----------------------------------------------------------------------------------------------------------------------------------
            If retValue Then
                Blogic.RunNonQuery("UPDATE tblOUtgoingSMS set sentTrials=sentTrials+1,sentFlag=1,Response='Message Sent Successful',SentDate='" & Now.ToString("dd-MMM-yyyy") & "',OutTime='" & Now.ToString("HH:mm:ss") & "' WHERE SmsID=" & msgid)
            Else
                Blogic.RunNonQuery("UPDATE TblOutgoingSMS set sentTrials=sentTrials+1,SentFlag=0,Response='Message sending Failed!',OutDate='" & Now.ToString("dd-MMM-yyyy") & "',OutTime='" & Now.ToString("HH:mm:ss") & "' WHERE SmsID=" & msgid)
            End If
            '-------------------------------------------------------------------------------------------------------------------------------------
            Return retValue

        Catch ex As Exception
            Return False
        End Try


    End Function

    Function CertificateValidationCallBack(
 ByVal sender As Object,
 ByVal certificate As X509Certificate,
 ByVal chain As X509Chain,
 ByVal sslPolicyErrors As SslPolicyErrors
) As Boolean

        Return True
    End Function

    Public Sub New()
        For Each value As Integer In System.Enum.GetValues(GetType(SMPP_Response_Codes_SELCOM))
            dk.Add(value, System.[Enum].GetName(GetType(SMPP_Response_Codes_SELCOM), value))
        Next

        For Each value As Integer In System.Enum.GetValues(GetType(SMPP_Response_Codes_RouteSMS))
            dk2.Add(value, System.[Enum].GetName(GetType(SMPP_Response_Codes_RouteSMS), value))
        Next
    End Sub
End Class
