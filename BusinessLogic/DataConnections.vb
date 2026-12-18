Imports System.Data.SqlClient
Imports System.Configuration
Public Class DataConnections
    Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
    Dim Conn2 As New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices")) ' Cater For Different Connections 
    Dim Conn3 As New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices")) ' Cater For Different Connections 
    Public Function RunQueryReturnDataReader(ByVal str As String) As SqlDataReader

        If Conn.State = ConnectionState.Open Then
            SqlConnection.ClearPool(Conn)
            Conn.Close()
            Conn.Dispose()
            Conn = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = Conn
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader(CommandBehavior.CloseConnection)
        Return strSqlReader
    End Function

    Public Function RunNonQuery(ByVal strUpdateSaveString As String) As Boolean
        Try

            'Dim Connxx As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
            'Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionStringCoreBanking"))

            If Conn.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn)
                Conn.Close()
                Conn.Dispose()
                Conn = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
            End If
            Conn.Open()
            Dim sqlDBcommand As New SqlCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As SqlException
            MsgBox(ErrorUpdate.Message)
            Return False
        End Try

    End Function
    Public Function RunStringReturnStringValue(ByVal strStringToRun As String) As String
        Dim strReturnString As String = ""
        Try

            Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
            If Conn.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn)
                Conn.Close()
                Conn.Dispose()
                Conn = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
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
    Public Function RunStoredProcedureReturnDataReader(ByVal str As String) As SqlDataReader

        Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn.State = ConnectionState.Open Then
            SqlConnection.ClearPool(Conn)
            Conn.Close()
            Conn.Dispose()
            Conn = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.StoredProcedure
        sqlDBcommand.Connection = Conn
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function
    Public Function RunQueryReturnDataReaderConn1(ByVal str As String) As SqlDataReader

        Dim Conn As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn2.State = ConnectionState.Open Then
            SqlConnection.ClearPool(Conn2)
            Conn2.Close()
            Conn2.Dispose()
            Conn2 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn2.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = Conn2
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader(CommandBehavior.CloseConnection)
        Return strSqlReader
    End Function

    Public Function RunNonQueryConn1(ByVal strUpdateSaveString As String) As Boolean
        Try

            Dim Conn2 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
            If Conn2.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn2)
                Conn2.Close()
                Conn2.Dispose()
                Conn2 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
            End If
            Conn2.Open()
            Dim sqlDBcommand As New SqlCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn2
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As SqlException
            MsgBox(ErrorUpdate.Message)
            Return False
        End Try
    End Function
    Public Function RunStringReturnStringValueConn1(ByVal strStringToRun As String) As String
        Dim strReturnString As String = ""
        Try
            Dim Conn2 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))

            If Conn2.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn2)
                Conn2.Close()
                Conn2.Dispose()
                Conn2 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
            End If
            Conn2.Open()
            Dim sqlDBcommand As New SqlCommand
            Dim strReader1 As SqlDataReader

            sqlDBcommand.CommandText = (strStringToRun)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn2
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
    Public Function RunStoredProcedureReturnDataReaderConn1(ByVal str As String) As SqlDataReader

        Dim Conn2 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn2.State = ConnectionState.Open Then
            SqlConnection.ClearPool(Conn2)
            Conn2.Close()
            Conn2.Dispose()
            Conn2 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn2.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.StoredProcedure
        sqlDBcommand.Connection = Conn2
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function
    Public Function RunQueryReturnDataReaderConn2(ByVal str As String) As SqlDataReader

        Dim Conn2 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn2.State = ConnectionState.Open Then
            SqlConnection.ClearPool(Conn2)
            Conn2.Close()
            Conn2.Dispose()
            Conn2 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn2.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = Conn2
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader(CommandBehavior.CloseConnection)
        Return strSqlReader
    End Function

    Public Function RunNonQueryConn2(ByVal strUpdateSaveString As String) As Boolean
        Try
            Dim Conn3 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))

            If Conn3.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn3)
                Conn3.Close()
                Conn3.Dispose()
                Conn3 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
            End If
            Conn3.Open()
            Dim sqlDBcommand As New SqlCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn3
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As SqlException
            MsgBox(ErrorUpdate.Message)
            Return False
        End Try
    End Function
    Public Function RunStringReturnStringValueConn2(ByVal strStringToRun As String) As String
        Dim strReturnString As String = ""
        Try
            Dim Conn3 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))

            If Conn3.State = ConnectionState.Open Then
                SqlConnection.ClearPool(Conn3)
                Conn3.Close()
                Conn3.Dispose()
                Conn3 = New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
            End If
            Conn3.Open()
            Dim sqlDBcommand As New SqlCommand
            Dim strReader1 As SqlDataReader

            sqlDBcommand.CommandText = (strStringToRun)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = Conn3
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
    Public Function RunStoredProcedureReturnDataReaderConn2(ByVal str As String) As SqlDataReader

        Dim Conn3 As New SqlConnection(ConfigurationSettings.AppSettings("ConnectionString"))
        If Conn3.State = ConnectionState.Open Then
            Conn3.Close()
            Conn3 = New SqlConnection(ConfigurationSettings.AppSettings("ApplicationServices"))
        End If
        Conn3.Open()
        Dim sqlDBcommand As New SqlCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.StoredProcedure
        sqlDBcommand.Connection = Conn3
        Dim strSqlReader As SqlDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function
End Class
