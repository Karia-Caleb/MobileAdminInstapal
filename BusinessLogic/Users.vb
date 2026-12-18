Imports System.Data.SqlClient

Public Class Users
    Dim Blogic As New BusinessLogic.DataConnections
    'Dim Userdataemail As New BusinessLogic.Users
    Public Function AuthenticateUser(ByVal strActive As String, ByVal username As String, ByVal password As String, ByRef intusrId_r As Integer, ByRef strUserName_r As String, ByRef strFullName_r As String, ByRef strBranchCode_r As String, ByRef strBranchName_r As String, ByRef strUserGroup_r As String, ByRef strBranchCode2_r As String) As Boolean
        Dim objDR As SqlClient.SqlDataReader
        Dim strSql As String
        Dim BlnPassword As Boolean


        strSql = "SELECT * FROM [Users] WHERE UserName = '" & username & "'"
        objDR = Blogic.RunQueryReturnDataReader(strSql)

        If objDR.Read Then
            password = EncyptString(password)
            Dim pass2 As String = objDR("password").ToString()
            If String.Compare(password, objDR("password").ToString(), False) = 0 Then 'Or 1 = 1 Then
                BlnPassword = True
                intusrId_r = objDR("usrId").ToString()
                strUserName_r = objDR("UserName").ToString()
                strFullName_r = objDR("FullName").ToString()
                strBranchCode_r = objDR("branch_Code").ToString()
                strBranchName_r = objDR("branch_Name").ToString()
                strUserGroup_r = objDR("usrGrpId").ToString()
                strBranchCode2_r = objDR("branch_Code").ToString()
                strActive = objDR("Active").ToString()
            Else
                BlnPassword = False
            End If

            If BlnPassword = True Then
                objDR.Close()
                objDR = Nothing

                Return True
            Else
                objDR.Close()
                objDR = Nothing

                Return False
            End If

        Else
            objDR.Close()
            objDR = Nothing
            Return False
        End If

        objDR.Close()
        objDR = Nothing
        Return False
    End Function

    Public Function EncyptString(ByVal strPasswordString As String) As String
        ' Encyption Algorithm...
        Dim s As Integer
        Dim sCount As Int64 = 0
        strPasswordString = strPasswordString & "!Finsol%TEch%Limited!??ALGO"
        For s = 1 To Len(strPasswordString)
            sCount = sCount + Asc(Mid$(strPasswordString, s, 1))
        Next
        sCount = sCount * 111
        Return sCount
    End Function

    Public Function SessionRights(ByVal txtUsertype As String, ByRef userRoles As Dictionary(Of String, String)) As Boolean
        Dim strSql As String = "select *from tbUsers  where  UserName='" & txtUsertype.Trim() & "'"
        Dim objDR As SqlDataReader = Blogic.RunQueryReturnDataReader(strSql)

        Using objDR

            If objDR IsNot Nothing AndAlso objDR.HasRows Then
                objDR.Read()
                userRoles("clientregister") = objDR("clientregister").ToString()
                userRoles("parameters") = objDR("parameters").ToString()
                userRoles("usermanagement") = objDR("usermanagement").ToString()
                userRoles("accounts") = objDR("accounts").ToString()
                userRoles("userlevel") = objDR("userlevel").ToString()
                userRoles("salaryadvance") = objDR("salaryadvance").ToString()
            End If

            Return True
        End Using
    End Function

End Class
