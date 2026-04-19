Imports Stimulsoft.Report
Imports System.Data.SqlClient
Imports System.IO
Imports DevExpress.XtraEditors
Imports AdmissonMS.Login
Imports Stimulsoft.Report.Export

'Har Har Mahadev
Public Class AMSConnClass

#Region "Declaration"
    Public sql_query As String
    'Public ConStr As String = File.ReadAllText(Application.StartupPath & "/Conpath.ini")
    Dim lines() As String = File.ReadAllLines(Application.StartupPath & "/Conpath.ini")
    Public con As SqlConnection
    Public dt As DataTable
    Public da As SqlDataAdapter
    Public cmd As SqlCommand

#End Region

#Region "Enumeration"
    Public Enum ParaDirection
        Input
        InputOutPut
        OutPut
        ReturnValue
    End Enum

    Public Enum SpType
        StoredProcedure = 0
        SQL = 1
    End Enum

    Public Enum Dtype
        varchar = 1
        character = 2
        int = 3
        float = 4
        Bit = 5
        Doubl = 6
        DateTime = 7
        Bool = 8
        Money = 9
        img = 10
        nvarchar = 11
        '        BigInt = 12
        varbinary = 12
    End Enum

#End Region

#Region "Methods"

    Public Function openconnection()
        ConStr = lines(0)
        If ConStr.Contains("Encrypt") = True Then
            ConStr = ConStr.Replace("Encrypt", "Pwd=SunriseDb@2025") '"Pwd=Land@.786"
        End If

        con = New SqlConnection(conStr)
        con.Open()
        If con.State = ConnectionState.Open Then
            con.Close()
            con.Open()
        End If
        S_Stumul_ConnectionString = conStr
        con = New SqlConnection(conStr)
        con.Open()
    End Function

    Public Sub AddCmdParameter(ByVal pName As String, ByVal dtype As Dtype, ByVal val As Object, ByVal Direction As ParaDirection, ByVal isNull As Boolean)
        Dim len As Integer
        Dim datatype As SqlDbType
        len = 0
        datatype = SqlDbType.VarChar
        Select Case dtype

            Case Dtype.Bool : datatype = SqlDbType.Bit

            Case Dtype.character : datatype = SqlDbType.Char

            Case Dtype.DateTime : datatype = SqlDbType.DateTime

            Case Dtype.float : datatype = SqlDbType.Float

            Case Dtype.int : datatype = SqlDbType.Int

            Case Dtype.Money : datatype = SqlDbType.Money

            Case Dtype.varchar : datatype = SqlDbType.VarChar

            Case Dtype.varbinary : datatype = SqlDbType.VarBinary

            Case Dtype.nvarchar : datatype = SqlDbType.NVarChar

            Case Dtype.img : datatype = SqlDbType.Image

        End Select
        'If val = isNull Then val = ""
        Dim dire As ParameterDirection
        dire = ParameterDirection.Input
        Select Case Direction

            Case ParaDirection.Input : dire = ParameterDirection.Input

            Case ParaDirection.InputOutPut : dire = ParameterDirection.InputOutput

            Case ParaDirection.OutPut : dire = ParameterDirection.Output

            Case ParaDirection.ReturnValue : dire = ParameterDirection.ReturnValue

        End Select
        Dim SP As SqlParameter
        SP = New SqlParameter(pName, datatype, len, dire, isNull, 0, 0, "", DataRowVersion.Current, val)
        cmd.Parameters.Add(SP)
    End Sub

    Public Function LoadData(ByVal sqlstring As String, ByVal Dt As DataSet) As DataSet
        openconnection()
        If con.State = ConnectionState.Closed Then openconnection()
        Dim da As New SqlDataAdapter
        da = New SqlDataAdapter(sqlstring, con)
        Try
            da.Fill(Dt)
            Return Dt
        Catch ex As Exception
            MsgBox(sqlstring, MsgBoxStyle.Critical)
            MsgBox(Err.Description, MsgBoxStyle.Critical)
            Return Nothing
        End Try
    End Function

    Public Sub Prepare(ByVal CmdName As String, ByVal CmdType As SpType)
        con = New SqlConnection(ConStr)
        cmd = New SqlCommand(CmdName, con)
        If CmdType = SpType.StoredProcedure Then
            cmd.CommandType = CommandType.StoredProcedure
        Else
            cmd.CommandType = CommandType.Text
        End If
    End Sub

    Public Sub ExecuteCommand()
        Try
            con = New SqlConnection(ConStr)
            con.Close()
            If con.State = ConnectionState.Closed Then
                openconnection()
            End If
            cmd.Connection = con
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MsgBox(ex.Message)
            Throw ex
        End Try

    End Sub

    Public Function ExecuteCommand_dt() As DataTable
        Dim dt As New DataTable()

        Try
            Using con As New SqlConnection(ConStr)
                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                cmd.Connection = con

                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
            Return dt
        Catch ex As Exception
            MsgBox(ex.Message)
            Throw
        End Try
    End Function
    Public Function Get_ExecuteCommand() As Object
        Try
            con = New SqlConnection(ConStr)
            If con.State = ConnectionState.Closed Then
                openconnection()
            End If
            cmd.Connection = con
            Return cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message)
            Throw ex
        End Try
    End Function

    Public Function ExecuteCommand_GET() As Integer
        Try
            con = New SqlConnection(ConStr)
            con.Close()
            If con.State = ConnectionState.Closed Then
                openconnection()
            End If
            cmd.Connection = con
            Return cmd.ExecuteScalar()
        Catch ex As Exception
            MsgBox(ex.Message)
            Throw ex
        End Try
    End Function


    'Public Sub ExecuteNonQuery(cmd As SqlCommand)
    Public Sub ExecuteNonQuery(ByVal cmd As SqlCommand)
        Try
            con = New SqlConnection(conStr)
            con.Open()
            If con.State = ConnectionState.Open Then
                con.Close()
                openconnection()
            Else
                con.Open()
            End If

            cmd.Connection = con
            cmd.CommandType = CommandType.StoredProcedure
            cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function GetDataTableInline(ByVal query As String)

        Try
            con = New SqlConnection(conStr)
            cmd = New SqlCommand(query, con)
            con.Open()
            'cmd.ExecuteNonQuery()
            dt = New DataTable()
            da = New SqlDataAdapter(cmd)
            da.Fill(dt)

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            Return dt
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function ExeQueryExecute(ByVal query As String)
        Try
            con = New SqlConnection(ConStr)
            cmd = New SqlCommand(query, con)
            con.Open()
            If con.State = ConnectionState.Open Then
                con.Close()
                con.Open()
            End If

            Dim retValue As Integer
            retValue = cmd.ExecuteNonQuery()
            con.Close()
            Return retValue

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Public Function ExecuteScaler(ByVal query As String)
        Try
            ' Dim retValue As Integer
            con = New SqlConnection(ConStr)
            con.Open()
            cmd = New SqlCommand(query, con)
            If con.State = ConnectionState.Open Then
                con.Close()
                con.Open()
                Return cmd.ExecuteScalar()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

        ' Return retValue
    End Function

    Public Function QueryExecute_Script(ByVal sqlstr As String) As Boolean
        Try
            If con.State = ConnectionState.Closed Then openconnection()
            cmd = New SqlCommand
            cmd.Connection = con
            cmd.CommandText = sqlstr
            cmd.CommandType = CommandType.Text
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception

            MsgBox(sqlstr)
            MsgBox(ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

#End Region

End Class
