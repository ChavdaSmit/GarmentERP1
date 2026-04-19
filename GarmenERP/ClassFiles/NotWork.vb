Imports System.IO
Imports System.Data.SqlClient
Imports System.Drawing.Imaging
Imports Microsoft.Win32


Namespace Admisson.ms

    Public Enum SpType
        StoredProcedure = 0
        SQL = 1
    End Enum

    Public Enum DType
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
        varbinary = 12
    End Enum

    Public Enum ParaDirection
        input
        inputoutput
        output
        Returnvalue
    End Enum

    Public Class DbManager

        Public con As SqlConnection
        Public cmd As SqlCommand
        Public cmdImg As SqlCommand
        Public dr As SqlDataReader
        Dim connectionstring As String

        Public con_Excel As New OleDb.OleDbConnection
        Public cn_Excel As New OleDb.OleDbConnection
        Dim cmd_Excel As New OleDb.OleDbCommand
        Dim dr_Excel As OleDb.OleDbDataReader
        Public connectionstring_Excel As String


        Public Sub openconnection()
            connectionstring = Application.StartupPath & "/Conpath.ini"
            If Dir(connectionstring) = "" Then
                MsgBox("Connection File Missing", MsgBoxStyle.Critical)
            End If

            Dim conpathfileno As Integer
            conpathfileno = FreeFile()
            FileOpen(conpathfileno, connectionstring, OpenMode.Input)
            Input(conpathfileno, connectionstring)
            FileClose(conpathfileno)
            conpathfileno = 0


            If connectionstring.Contains(";pwd=") Then
                connectionstring = connectionstring
            Else
                connectionstring = connectionstring & ";pwd=" & pwd
            End If

            con = New SqlConnection(connectionstring)
            con.Open()

            If con.State = ConnectionState.Open Then
                con.Close()
            End If

            ' M_Stumul_ConnectionString = connectionstring

            'con = New SqlConnection(connectionstring)

            con.Open()
        End Sub

        Public Sub OpenConnection_Excel(ByVal _filename As String)
            connectionstring_Excel = _filename
            cn_Excel = New OleDb.OleDbConnection(connectionstring_Excel)
            cn_Excel.Open()
        End Sub

        Public Function QueryExecute(ByVal sqlstr As String) As Boolean
            Try
                openconnection()
                con = New SqlConnection(connectionstring)
                con.Open()
                If con.State = ConnectionState.Closed Then openconnection()
                cmd = New SqlCommand(sqlstr, con)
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

        Protected Sub Execute(ByVal cm As SqlCommand)
            Try
                If con.State = ConnectionState.Closed Then openconnection()
                cm.Connection = con
                cm.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical)
            End Try
        End Sub

        Public Function QueryExecuteImage(ByVal sqlstr As String, ByVal filePath As String) As Boolean
            Try
                'con.Close()
                If con.State = ConnectionState.Closed Then openconnection()
                cmdImg = New SqlCommand
                cmdImg.Connection = con
                cmdImg.CommandText = sqlstr
                cmdImg.CommandType = CommandType.Text

                Dim imgByteArray() As Byte
                Dim stream As New MemoryStream
                Dim bmp As New Bitmap(filePath)

                bmp.Save(stream, ImageFormat.Jpeg)
                imgByteArray = stream.ToArray()
                stream.Close()

                cmdImg.Parameters.AddWithValue("@Image", imgByteArray)
                cmdImg.ExecuteNonQuery()
                'con.Close()
                Return True
            Catch ex As Exception
                'Throw ex
                'MsgBox("Data of This Record Exist In Another Table", MsgBoxStyle.Critical)
                MsgBox(sqlstr)
                MsgBox(ex.Message, MsgBoxStyle.Critical)
                Return False
            End Try
        End Function

        Public Function ScalarExecute(ByVal sqlstr As String) As Object
            Try
                openconnection()
                If con.State = ConnectionState.Closed Then openconnection()
                cmd = New SqlCommand
                cmd.Connection = con
                cmd.CommandText = sqlstr
                cmd.CommandType = CommandType.Text
                Return cmd.ExecuteScalar
            Catch ex As Exception
                MsgBox(sqlstr & vbCrLf & ex.Message & vbCrLf & Err.Description, MsgBoxStyle.Critical)
            End Try
        End Function

        Public Function LoadData(ByVal sqlstring As String, ByVal Dt As DataSet) As DataSet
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

        Public Function ExecuteReader(ByVal sqlCmd As SqlCommand, ByVal Dt As DataSet) As DataSet
            If con.State = ConnectionState.Closed Then openconnection()
            Dim da As New SqlDataAdapter
            da = New SqlDataAdapter(sqlCmd)
            Try
                da.Fill(Dt)
                Return Dt
            Catch ex As Exception
                MsgBox(Err.Description, MsgBoxStyle.Critical)
                Return Nothing
            End Try
        End Function


        Public Function LoadData_Excel(ByVal sqlstring As String, ByVal Dt As DataSet, ByVal _fileName As String) As DataSet
            If con_Excel.State = ConnectionState.Closed Then OpenConnection_Excel(_fileName)
            Dim da As New OleDb.OleDbDataAdapter
            da = New OleDb.OleDbDataAdapter(sqlstring, _fileName)
            Try
                da.Fill(Dt)
                'con_Excel.Close()
                'con_Excel.Dispose()
                cn_Excel.Close()
                cn_Excel.Dispose()
                Return Dt
            Catch ex As Exception
                MsgBox(sqlstring, MsgBoxStyle.Critical)
                MsgBox(Err.Description, MsgBoxStyle.Critical)
                Return Nothing
            End Try
        End Function

        Public Sub Prepare(ByVal CmdName As String, ByVal CmdType As SpType)
            cmd = New SqlCommand(CmdName, con)
            If CmdType = SpType.StoredProcedure Then
                cmd.CommandType = CommandType.StoredProcedure
            Else
                cmd.CommandType = CommandType.Text
            End If
        End Sub

        Public Function Read() As Boolean
            Return dr.Read()
        End Function

        Public Sub AddCmdParameter(ByVal pName As String, ByVal dtype As DType, ByVal val As Object, ByVal Direction As ParaDirection, ByVal isNull As Boolean)
            Dim len As Integer
            Dim datatype As SqlDbType
            len = 0
            datatype = SqlDbType.VarChar
            Select Case dtype

                Case DType.Bool : datatype = SqlDbType.Bit

                Case DType.character : datatype = SqlDbType.Char

                Case DType.DateTime : datatype = SqlDbType.DateTime

                Case DType.float : datatype = SqlDbType.Float

                Case DType.int : datatype = SqlDbType.Int

                Case DType.Money : datatype = SqlDbType.Money

                Case DType.varchar : datatype = SqlDbType.VarChar

                Case DType.nvarchar : datatype = SqlDbType.NVarChar

                Case DType.img : datatype = SqlDbType.Image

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

        Public Sub ExecuteCommand()
            Try
                openconnection()


                If con.State = ConnectionState.Closed Then
                    openconnection()
                End If
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox(ex.Message)
                Throw ex
            End Try
        End Sub

        Public Function ExecuteReturnCommand(ByVal pr As String) As Integer
            Dim a As Double = 0
            Try
                'openconnection()
                cmd.ExecuteNonQuery()
                a = Val(cmd.Parameters(pr).Value.ToString())
                Return a
            Catch ex As Exception
                MsgBox(ex.Message)
                Throw ex

            End Try
        End Function

    End Class

End Namespace