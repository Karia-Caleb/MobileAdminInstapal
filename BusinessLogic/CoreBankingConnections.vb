Imports System.Data.Odbc
Imports System.Data.OleDb
Imports System.Configuration
Public Class CoreBankingConnections
    Dim ConnCore1 As New OdbcConnection(ConfigurationSettings.AppSettings("ConnectionStringCoreBanking"))
    Dim ConnCore As New OdbcConnection(ConfigurationSettings.AppSettings("ConnectionStringCoreBanking"))

    Public Function RunNonQuery1(ByVal strUpdateSaveString As String) As Boolean
        Try
            If ConnCore1.State = ConnectionState.Open Then
                ConnCore1.Close()
            End If
            ConnCore1.Open()
            Dim sqlDBcommand As New OdbcCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = ConnCore1
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As OdbcException
            MsgBox(ErrorUpdate.Message)
            Return False
        End Try
    End Function
    Public Function RunQueryReturnDataReader1(ByVal str As String) As OdbcDataReader
        If ConnCore1.State = ConnectionState.Open Then
            ConnCore1.Close()
        End If
        ConnCore1.Open()
        Dim sqlDBcommand As New OdbcCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = ConnCore1
        Dim strSqlReader As OdbcDataReader = sqlDBcommand.ExecuteReader(CommandBehavior.CloseConnection)
        Return strSqlReader
    End Function

    Public Function RunQueryReturnDataReader(ByVal str As String) As OdbcDataReader
        If ConnCore.State = ConnectionState.Open Then
            ConnCore.Close()
        End If
        ConnCore.Open()
        Dim sqlDBcommand As New OdbcCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.Text
        sqlDBcommand.Connection = ConnCore
        Dim strSqlReader As OdbcDataReader = sqlDBcommand.ExecuteReader(CommandBehavior.CloseConnection)
        Return strSqlReader
    End Function

    Public Function RunNonQuery(ByVal strUpdateSaveString As String) As Boolean
        Try
            If ConnCore.State = ConnectionState.Open Then
                ConnCore.Close()
            End If
            ConnCore.Open()
            Dim sqlDBcommand As New OdbcCommand
            sqlDBcommand.CommandText = (strUpdateSaveString)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = ConnCore
            sqlDBcommand.ExecuteNonQuery()
            Return True
        Catch ErrorUpdate As OdbcException
            MsgBox(ErrorUpdate.Message)
            Return False
        End Try
    End Function
    Public Function RunStringReturnStringValue(ByVal strStringToRun As String) As String
        Dim strReturnString As String = ""
        Try
            If ConnCore.State = ConnectionState.Open Then
                ConnCore.Close()
            End If
            ConnCore.Open()
            Dim sqlDBcommand As New OdbcCommand
            Dim strReader1 As OdbcDataReader

            sqlDBcommand.CommandText = (strStringToRun)
            sqlDBcommand.CommandType = CommandType.Text
            sqlDBcommand.Connection = ConnCore
            strReader1 = sqlDBcommand.ExecuteReader()
            If strReader1.HasRows = True Then
                strReader1.Read()
                strReturnString = IIf(IsDBNull(strReader1(0)), "", strReader1(0))
            Else
                strReturnString = ""
            End If
        Catch ErrorUpdate As OdbcException
            strReturnString = ""
        End Try
        Return strReturnString
    End Function
    Public Function RunStoredProcedureReturnDataReader(ByVal str As String) As OdbcDataReader
        If ConnCore.State = ConnectionState.Open Then
            ConnCore.Close()
        End If
        ConnCore.Open()
        Dim sqlDBcommand As New OdbcCommand
        sqlDBcommand.CommandText = (str)
        sqlDBcommand.CommandType = CommandType.StoredProcedure
        sqlDBcommand.Connection = ConnCore
        Dim strSqlReader As OdbcDataReader = sqlDBcommand.ExecuteReader
        Return strSqlReader
    End Function
End Class
