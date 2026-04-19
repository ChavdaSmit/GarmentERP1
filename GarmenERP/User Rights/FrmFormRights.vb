Imports GarmentERP.Admisson.ms

Public Class FrmFormRights


#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmFormRights
    'Date:22/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim dsuser As New Data.DataSet
    Dim dsform As New Data.DataSet
    Dim dt As New DataTable
    Dim edit_ins As Integer = -1

    Public Sub gridFill()
        dsform.Clear()
        dt = New DataTable
        dt.Columns.Add("PageViewId")
        dt.Columns.Add("PageViewName")
        dt.Columns.Add("PageView")
        dt.Columns.Add("PageText")
        dt.Columns.Add("IsActive")
        dt.Columns.Add("AllowAccess")
        dt.Columns.Add("NewRecord")
        dt.Columns.Add("ModifyRecord")
        dt.Columns.Add("DeleteRecord")
        gcData.DataSource = dt

        sql_query = "Select PageViewId, PageViewName , PageText, IsActive, AllowAccess, NewRecord, ModifyRecord, DeleteRecord From View_UserPagePermission" _
            & " Where IsActive = 'True' And UserId = " & gvUser.GetFocusedRowCellValue("UserId") & ""

        obj.LoadData(sql_query, dsform)
        gcData.DataSource = dsform.Tables(0).DefaultView
    End Sub
    Public Sub gridfilluser()
        dsuser.Clear()

        dt = New DataTable
        dt.Columns.Add("UserId")
        dt.Columns.Add("UserName")

        gcUser.DataSource = dt
        gvUser.Columns("UserId").Visible = False

        sql_query = "Select UserId,UserName From UserMaster"
        obj.LoadData(sql_query, dsuser)

        For i As Integer = 0 To dsuser.Tables(0).Rows.Count - 1
            Dim dr As DataRow = dt.NewRow
            dr(0) = dsuser.Tables(0).Rows(i)("UserId")
            dr(1) = dsuser.Tables(0).Rows(i)("UserName")
            dt.Rows.Add(dr)

            gcUser.DataSource = dt
        Next
    End Sub

    Public Sub edit(ByVal i As Integer)
        sql_query = "Update UserRightsMaster Set AllowAccess = '" & gvData.GetRowCellValue(i, "AllowAccess") & "'" _
            & " , NewRecord = '" & gvData.GetRowCellValue(i, "NewRecord") & "'" _
            & " , ModifyRecord = '" & gvData.GetRowCellValue(i, "ModifyRecord") & "'" _
            & " , DeleteRecord = '" & gvData.GetRowCellValue(i, "DeleteRecord") & "'" _
            & " Where UserId = " & gvUser.GetFocusedRowCellValue("UserId") & " And PageViewId = " & gvData.GetRowCellValue(i, "PageViewId")
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PageViewMaster Set PageText = N'" & gvData.GetRowCellValue(i, "PageText") & "'" _
          & " Where PageViewId = " & gvData.GetRowCellValue(i, "PageViewId")
        obj.ExeQueryExecute(sql_query)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        For i As Integer = 0 To gvData.RowCount - 1
            If gvData.IsRowSelected(i) = True Then
                If Val(gvData.GetRowCellValue(i, "PageViewId")) > 0 Then
                    edit(i)
                Else
                    ' insert(i)
                End If
            End If
        Next
        MsgBox("Rights Modified Successfully", MsgBoxStyle.Information)
        LoadUserrights()
        gridFill()
    End Sub

    Private Sub FrmFormRights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gridfilluser()
        gridFill()
    End Sub

    Private Sub grdUserList_Click(sender As Object, e As EventArgs) Handles gvUser.Click
        Dim SR() As Integer = gvUser.GetSelectedRows
        If SR.Length = 1 Then
            gridFill()
        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub grdData_Click(sender As Object, e As EventArgs) Handles gcUser.Click
        gridFill()
    End Sub

#End Region




End Class
