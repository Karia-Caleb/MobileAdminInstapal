Imports System.Data.SqlClient
Imports System.Configuration


Public Class Functions
    Public Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
    Public Function RunStoredProcedureReturnDataReader(ByVal str As String) As SqlDataReader


        If Conn.State = ConnectionState.Open Then
            Conn.Close()
        End If
        Conn.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.StoredProcedure
        sqlDBcommand.Connection = Conn
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function
    Public Function RunQueryReturnDataReader(ByVal str As String) As SqlDataReader
        Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn.State = ConnectionState.Open Then
            Conn.Close()
        End If
        Conn.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = Conn
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function

    Public Function RunStringReturnStringValue(ByVal strStringToRun As String) As String
        Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        Dim strReturnString As String = ""
        Try
            If Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
            Conn.Open()
            Dim sqlDBcommand As New SqlCommand
            Dim strReader1 As SqlDataReader

            sqlDBcommand.CommandText = (strStringToRun)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn
            strReader1 = sqlDBcommand.ExecuteReader()
            If strReader1.HasRows = True Then
                strReader1.Read()
                strReturnString = IIf(IsDBNull(strReader1(0)), "", strReader1(0))
            Else
                strReturnString = ""
            End If
        Catch ErrorUpdate As SqlException
            strReturnString = ""
        End Try
        Return strReturnString
    End Function

    Public Function RunNonQuery(ByVal strUpdateSaveString As String) As Boolean
        Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        Try
            If Conn.State = ConnectionState.Open Then
                Conn.Close()
            End If
            Conn.Open()
            Dim sqlDBcommand As New SqlCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As SqlException
            'System.Windows.Forms.MessageBox.Show(ErrorUpdate.Message)
            'MessageBox.Show()
            Throw New Exception(ErrorUpdate.Message)
            Return False
        End Try
        If Conn.State = ConnectionState.Open Then
            Conn.Close()
        End If
    End Function
End Class
