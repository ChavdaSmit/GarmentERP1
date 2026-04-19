Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors


Public Class FrmWorkerRateMaster


#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsProcess As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim existCode As String
    Dim oldCode As String
    Dim IsFromCall As String
    Dim itemName As String
#End Region

#Region "Methods"
    Public Sub gridfill(ByVal TopRows As String)

        'Dim dv_LedgerMaster As DataView = New DataView(ds_Worker.Tables(0))
        'dv_LedgerMaster.RowFilter = "LedgerTId = 2"
        'Dim dt As DataTable = dv_LedgerMaster.ToTable()

        gcWorker.DataSource = ds_Worker.Tables(0).DefaultView
        gvWorker.OptionsView.ColumnAutoWidth = False
        gvWorker.BestFitColumns()

        gvWorker.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvWorker.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvWorker, "WorkerRate")
    End Sub
    Public Sub LoadWorkerRatePivot()
        obj.Prepare("SP_GetWorkerRatePivot", SpType.StoredProcedure)
        obj.AddCmdParameter("@LedgerId", DType.int, Val(gvWorker.GetFocusedRowCellValue("LedgerId")), ParaDirection.input, True)
        gcRate.DataSource = obj.ExecuteCommand_dt()

        gvRate.OptionsView.ColumnAutoWidth = False
        gvRate.BestFitColumns()

        RestoreLayout(gvRate, "WorkerRateDetail")

        For Each col As DevExpress.XtraGrid.Columns.GridColumn In gvRate.Columns
            Select Case UCase(col.FieldName)
                Case "ITEMID", "ITEMNAME", "ITEMSIZE"
                    col.OptionsColumn.AllowEdit = False
                    col.OptionsColumn.AllowFocus = False
                    col.OptionsColumn.ReadOnly = True
                Case UCase(gvWorker.GetFocusedRowCellValue("CustType"))
                    gvRate.Columns(col.FieldName).Visible = True
                    col.OptionsColumn.AllowEdit = True
                    col.OptionsColumn.AllowFocus = True
                    col.OptionsColumn.ReadOnly = False
                Case Else
                    gvRate.Columns(col.FieldName).Visible = False
                    col.OptionsColumn.AllowEdit = True
                    col.OptionsColumn.AllowFocus = True
                    col.OptionsColumn.ReadOnly = False
            End Select
        Next
        gvRate.Focus()
    End Sub

#End Region

#Region "Event"

    Private Sub FrmWorkerRate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gridfill("")
    End Sub

    Private Sub gvWorker_Click(sender As Object, e As EventArgs) Handles gvWorker.Click
        If Val(gvWorker.GetFocusedRowCellValue("LedgerId")) > 0 Then
            LoadWorkerRatePivot()
        End If
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        ExportToExcel(gvRate)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        RenameColumn(gvRate)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvRate, "WorkerRateDetail", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvWorker)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvWorker, "WorkerRate", Me)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Insert()
        LoadWorkRate()
    End Sub

    Public Function GetProcessId(ByVal tmpprocessName As String) As Integer
        sql_query = "Select ProcessId From ProcessMaster Where ProcessName = '" & tmpprocessName & "'"
        Return Val(obj.ExecuteScaler(sql_query))
    End Function
    Public Sub Insert()
        For i As Integer = 0 To gvRate.RowCount - 1
            For Each col As DevExpress.XtraGrid.Columns.GridColumn In gvRate.Columns

                If col.FieldName <> "ItemId" AndAlso col.FieldName <> "ItemName" Then
                    Dim processId As Integer = GetProcessId(col.FieldName)

                    ' Call Insert/Update SP
                    obj.Prepare("SP_InsertUpdateWorkerRate", SpType.StoredProcedure)
                    obj.AddCmdParameter("@LedgerId", DType.int, Val(gvWorker.GetFocusedRowCellValue("LedgerId")), ParaDirection.input, True)
                    obj.AddCmdParameter("@ItemId", DType.int, Val(gvRate.GetRowCellValue(i, "ItemId")), ParaDirection.input, True)
                    obj.AddCmdParameter("@ProcessId", DType.int, processId, ParaDirection.input, True)
                    obj.AddCmdParameter("@Rate", DType.float, Val(gvRate.GetRowCellValue(i, col)), ParaDirection.input, True)
                    obj.AddCmdParameter("@UserId", DType.int, loggedUserId, ParaDirection.input, True)
                    obj.ExecuteCommand()
                End If
            Next
        Next

        MsgBox("Worker Rate Saved Successfully", MsgBoxStyle.Information)
    End Sub

    Private Sub FillSameRateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FillSameRateToolStripMenuItem.Click
        For i As Integer = gvRate.FocusedRowHandle To gvRate.RowCount - 1
            gvRate.SetRowCellValue(i, gvRate.FocusedColumn.FieldName, gvRate.GetFocusedRowCellValue(gvRate.FocusedColumn.FieldName))
        Next
    End Sub


#End Region

End Class