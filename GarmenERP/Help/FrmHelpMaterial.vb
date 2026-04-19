Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen

Public Class FrmHelpMaterial
#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmUPI
    'Date:11/01/2025
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = 0
#End Region


#Region "Method"

    Public Sub SetValue()
        Dim dt As DataTable = TryCast(FrmPatternMaster.gcBOM.DataSource, DataTable)
        For i As Integer = 0 To gvData.RowCount - 1
            If Trim(gvData.GetRowCellValue(i, "YN")) = True Then
                Dim itemId As Integer = Val(gvData.GetRowCellValue(i, "ItemId"))
                ' ✅ Correct duplicate check
                If dt.Select("IssueId = " & itemId).Length > 0 Then
                    Continue For
                End If

                FrmPatternMaster.gvBOM.AddNewRow()
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "BomId", 0)
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "IssueId", Val(gvData.GetRowCellValue(i, "ItemId")))
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "MatCode", Trim(gvData.GetRowCellValue(i, "Code")))
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "ItemName", Trim(gvData.GetRowCellValue(i, "ItemName")))
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "Qty", 0)
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "Rate", 0)
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "Total", Val(0))
                FrmPatternMaster.gvBOM.SetRowCellValue(FrmPatternMaster.gvBOM.FocusedRowHandle, "Remark", "")
                'FrmPatternMaster.CellValueChanging()
            End If
        Next
        FrmPatternMaster.gvBOM.RefreshData()
        Me.Close()
    End Sub

#End Region

#Region "Event"

    Private Sub FrmHelpItemReturn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ds.Clear()
        sql_query = "Select CAST(0 As Bit) As YN,* From View_ItemMaster Where ItemType In ('Material', 'Than') And BranchId = " & S_BranchId
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "Pattern_MaterialIssue")

        For Each columns As DevExpress.XtraGrid.Columns.GridColumn In gvData.Columns
            Select Case columns.Name
                Case "colYN"
                    gvData.Columns(columns.FieldName).OptionsColumn.AllowFocus = True
                    gvData.Columns(columns.FieldName).OptionsColumn.ReadOnly = False
                    gvData.Columns(columns.FieldName).OptionsColumn.AllowEdit = True
                    Exit Select
                Case Else
                    gvData.Columns(columns.FieldName).OptionsColumn.AllowFocus = False
                    gvData.Columns(columns.FieldName).OptionsColumn.ReadOnly = True
                    gvData.Columns(columns.FieldName).OptionsColumn.AllowEdit = False
                    Exit Select
            End Select
        Next
        gvData.FocusedRowHandle = 0
        gvData.FocusedColumn.FieldName = "YN"
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        SetValue()
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "Pattern_MaterialIssue", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub txtCode_TextChanged(sender As Object, e As EventArgs) Handles txtCode.TextChanged
        If gvData.Columns("Code") IsNot Nothing Then
            gvData.Columns("Code").FilterInfo = New DevExpress.XtraGrid.Columns.ColumnFilterInfo("Code = '" & txtCode.Text & "'")
        End If
    End Sub

    Private Sub txtMatName_TextChanged(sender As Object, e As EventArgs) Handles txtMatName.TextChanged
        If gvData.Columns("ItemName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New DevExpress.XtraGrid.Columns.ColumnFilterInfo("ItemName = '" & txtCode.Text & "'")
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.F1
                btnOk.PerformClick()
                Return True
            Case Keys.Escape
                btnClose.PerformClick()
                Return True
        End Select

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

#End Region

End Class