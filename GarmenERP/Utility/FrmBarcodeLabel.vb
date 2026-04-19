Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports Stimulsoft.Report

Public Class FrmBarcodeLabel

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

#Region "Method"
    Public Sub combofill_Pattern(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "ItemName"
        cmbAll.Properties.ValueMember = "Code"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("ItemName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub


    Public Sub gridFill()
        ds.Clear()

        sql_query = "Select *, 0 As PrintQty From View_ItemMaster Where Code = '" & Trim(cmbPatternCode.EditValue) & "' And BranchId = " & S_BranchId
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "FrmBarcodeLabel")
        For i As Integer = 0 To gvData.Columns.Count - 1
            gvData.Columns(i).OptionsColumn.AllowEdit = False
            gvData.Columns(i).OptionsColumn.AllowFocus = False
        Next

        gvData.Columns("PrintQty").OptionsColumn.AllowEdit = True
        gvData.Columns("PrintQty").OptionsColumn.AllowFocus = True
    End Sub

    Public Sub PrepareBarCode(ByVal Print As Boolean)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & S_BarCodeReportFileName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next
        '======= Load BarCode ========
        Dim _ds As New DataSet1()
        Dim row As Integer = 0

        For i As Integer = 0 To gvData.RowCount - 1
            If Val(gvData.GetRowCellValue(i, "PrintQty")) > 0 Then
                For j As Integer = 1 To Val(gvData.GetRowCellValue(i, "PrintQty"))
                    _ds.Tables("BarCode").Rows.Add()
                    _ds.Tables("BarCode").Rows(row)("ItemId") = Val(gvData.GetRowCellValue(i, "ItemId"))
                    _ds.Tables("BarCode").Rows(row)("Code") = Trim(gvData.GetRowCellValue(i, "Code"))
                    _ds.Tables("BarCode").Rows(row)("BarCode") = Trim(gvData.GetRowCellValue(i, "BarCode"))
                    _ds.Tables("BarCode").Rows(row)("ItemName") = Trim(gvData.GetRowCellValue(i, "ItemName"))
                    _ds.Tables("BarCode").Rows(row)("Description") = Trim(gvData.GetRowCellValue(i, "Description"))
                    _ds.Tables("BarCode").Rows(row)("ItemType") = Trim(gvData.GetRowCellValue(i, "ItemType"))
                    _ds.Tables("BarCode").Rows(row)("Category") = Trim(gvData.GetRowCellValue(i, "Category"))
                    _ds.Tables("BarCode").Rows(row)("Unit") = Trim(gvData.GetRowCellValue(i, "Unit"))
                    _ds.Tables("BarCode").Rows(row)("HSNCode") = Trim(gvData.GetRowCellValue(i, "HSNCode"))
                    _ds.Tables("BarCode").Rows(row)("OPStock") = Val(gvData.GetRowCellValue(i, "OPStock"))
                    _ds.Tables("BarCode").Rows(row)("PurchasePrice") = Val(gvData.GetRowCellValue(i, "PurchasePrice"))
                    _ds.Tables("BarCode").Rows(row)("MRP") = Val(gvData.GetRowCellValue(i, "MRP"))
                    _ds.Tables("BarCode").Rows(row)("SalesPrice") = Trim(gvData.GetRowCellValue(i, "SalesPrice"))
                    _ds.Tables("BarCode").Rows(row)("MfgBy") = Trim(gvData.GetRowCellValue(i, "MfgBy"))
                    _ds.Tables("BarCode").Rows(row)("Remark") = Trim(gvData.GetRowCellValue(i, "Remark"))
                    _ds.Tables("BarCode").Rows(row)("Color") = Trim(gvData.GetRowCellValue(i, "Color"))
                    _ds.Tables("BarCode").Rows(row)("SKUId") = Trim(gvData.GetRowCellValue(i, "SKUId"))
                    _ds.Tables("BarCode").Rows(row)("Size") = Trim(gvData.GetRowCellValue(i, "ItemSize"))
                    _ds.Tables("BarCode").Rows(row)("CatelogId") = Trim(gvData.GetRowCellValue(i, "CatelogId"))
                    _ds.Tables("BarCode").Rows(row)("CName") = Trim(S_BranchName)
                    row += 1
                Next
            End If
        Next
        '==============================

        stiRptV.RegData("Barcode", _ds.Tables(0))
        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()
        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", Print)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDI_Garment
        If Print = True Then
            stiRptV.Print(True)
        Else
            frmRpt.Show()
        End If
    End Sub

#End Region

#Region "Event"
    Private Sub FrmBarcodeLabel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sql_query = "SELECT Code, ItemName, Color, HSNCode, CatelogId FROM Products " &
                    "WHERE ItemType IN ('Pattern') AND Flag <> 'Delete' And BranchId = " & S_BranchId & " " &
                    "GROUP BY Code, ItemName, Color, HSNCode, CatelogId"
        combofill_Pattern(cmbPatternCode, sql_query, "PatternCode")
        cmbPatternCode.Focus()
        cmbPatternCode.ShowPopup()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridFill()
        gvData.FocusedRowHandle = 1
        gvData.FocusedColumn = gvData.Columns("PrintQty")
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmBarcodeLabel", Me)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrepareBarCode(False)
    End Sub

    Private Sub cmbPatternCode_EditValueChanged(sender As Object, e As EventArgs) Handles cmbPatternCode.EditValueChanged
        If Trim(cmbPatternCode.EditValue) <> "" Then
            btnRefresh.Focus()
        End If
    End Sub

#End Region
End Class