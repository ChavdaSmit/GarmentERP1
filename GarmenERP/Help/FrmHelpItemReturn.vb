Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen

Public Class FrmHelpItemReturn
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
        Select Case S_CallingItemRet
            Case "DebitNote"
                For i As Integer = 0 To gvData.RowCount - 1
                    If Val(gvData.GetRowCellValue(i, "IssueQty")) > 0 Then
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "SrNo", Val(FrmDebitNote.gvPurchaseDetail.RowCount - 1 + 1))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "ItemCode", Trim(gvData.GetRowCellValue(i, "ItemCode")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "BarCode", Trim(gvData.GetRowCellValue(i, "BarCode")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "ItemId", Val(gvData.GetRowCellValue(i, "ItemId")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "ItemName", Trim(gvData.GetRowCellValue(i, "ItemName")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "Qty", Val(gvData.GetRowCellValue(i, "IssueQty")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "ItemRate", Val(gvData.GetRowCellValue(i, "ItemRate")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "Disc_Per", Val(0))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "Disc_Amt", Val(0))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "TaxPer", Val(gvData.GetRowCellValue(i, "TaxPer")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "TaxType", Trim(gvData.GetRowCellValue(i, "TaxType")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "UOM", Trim(gvData.GetRowCellValue(i, "UOM")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "RefLedgerId", Trim(gvData.GetRowCellValue(i, "PurchaseDetailId")))
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "Remark1", Trim("[Bill No:" & Val(gvData.GetRowCellValue(i, "BillNo")) & " : Billdt.:" & gvData.GetRowCellValue(i, "BillDate") & "]"))
                        FrmDebitNote.CellValueChanging()
                        FrmDebitNote.gvPurchaseDetail.AddNewRow()
                        FrmDebitNote.gvPurchaseDetail.SetRowCellValue(FrmDebitNote.gvPurchaseDetail.RowCount - 1, "SrNo", Val(FrmDebitNote.gvPurchaseDetail.RowCount - 1 + 1))
                        FrmDebitNote.gvPurchaseDetail.FocusedRowHandle = FrmDebitNote.gvPurchaseDetail.FocusedRowHandle + 1
                    End If
                Next
                Me.Close()
                Exit Select
        End Select

    End Sub

#End Region

#Region "Event"

    Private Sub FrmHelpItemReturn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Select Case S_CallingItemRet
            Case "DebitNote"
                ds.Clear()
                sql_query = "Select *,Qty - IsNull(AQty,0) As PendingQty,0 As IssueQty From View_PurchaseDetail Where Qty > IsNull(AQty,0) And Flag = '' And LedgerId = " & FrmDebitNote.cmbLedgerName.EditValue & " And BillDate Between '" & Format(M_YrStart, S_DTMforQuery) _
                 & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And BranchId = " & S_BranchId & " Order By PurchaseId Desc"
                obj.LoadData(sql_query, ds)

                gcData.DataSource = ds.Tables(0)
                gvData.OptionsView.ColumnAutoWidth = False
                gvData.BestFitColumns()

                gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
                gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Total: {0}"

                RestoreLayout(gvData, "ItemDetail_DebitNote")

                For Each columns As DevExpress.XtraGrid.Columns.GridColumn In gvData.Columns
                    Select Case columns.Name
                        Case "colIssueQty"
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
                gvData.FocusedColumn.FieldName = "IssueQty"
                Exit Select
        End Select
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        SetValue()
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        Select Case S_CallingItemRet
            Case "DebitNote"
                SaveLayout(gvData, "ItemDetail_DebitNote", Me)
                Exit Select
        End Select

    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub gvData_KeyDown(sender As Object, e As KeyEventArgs) Handles gvData.KeyDown
        If gvData.GetFocusedRowCellValue("PendingQty") < sender.Editingvalue Then
            gvData.SetFocusedRowCellValue("IssueQty", 0)
        End If
    End Sub

    Private Sub txtBillNo_TextChanged(sender As Object, e As EventArgs) Handles txtBillNo.TextChanged
        If gvData.Columns("BillNo") IsNot Nothing Then
            gvData.Columns("BillNo").FilterInfo = New DevExpress.XtraGrid.Columns.ColumnFilterInfo("BillNo = " & txtBillNo.Text)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub


#End Region

End Class