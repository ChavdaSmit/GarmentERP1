Imports System.Drawing.Printing
Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraSplashScreen

Public Class FrmStockStatement

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmStockStetement
    'Date:10/02/2025
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim dsstk As New DataTable()
    Dim edit_ins As Integer = -1
#End Region

#Region "Method"

    Public Sub GetStockTable()
        dsstk = New DataTable
        dsstk.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dsstk.Columns.Add("ItemCode", GetType(String)).DefaultValue = 0
        dsstk.Columns.Add("ItemName", GetType(String)).DefaultValue = 0
        dsstk.Columns.Add("BarCode", GetType(String)).DefaultValue = 0
        dsstk.Columns.Add("HSNCode", GetType(String)).DefaultValue = 0
        dsstk.Columns.Add("Unit", GetType(String)).DefaultValue = 0
        dsstk.Columns.Add("PurchasePrice", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("SalesPrice", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("OPStk", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("OPStk1", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("Purchase", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("Sales", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("PurchaseReturn", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("SalesReturn", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("StkAdd", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("StkLess", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("CloStk", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("PurchaseValue", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("SaleValue", GetType(Decimal)).DefaultValue = 0
        dsstk.Columns.Add("StockValue", GetType(Decimal)).DefaultValue = 0
        dsstk.Rows.Add()
    End Sub

    Public Sub GetAllStock()
        GetStockTable()

        'Get Items
        Dim dsItem As New Data.DataSet
        sql_query = "Select * From Products Where Flag <> 'Delete' And BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsItem)

        '================= For Opening Stk(OPStk1) Calulate =========================================
        'Get Purchase
        Dim dsOPPurchase As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS PurchaseQty, ItemId FROM View_PurchaseDetail where BillDate Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And PdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsOPPurchase)

        'Get Sales
        Dim dsOPSales As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS SalesQty, ItemId FROM View_SaleDetail where BillDate Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And SaleType Not In ('Credit Note') And SdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsOPSales)

        'Get PurchaseReturn
        Dim dsOPPurchaseRet As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS PurchaseQty, ItemId FROM View_PurchaseDetail where BillDate Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And PurchaseType In ('Debit Note') And PdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsOPPurchaseRet)

        'Get SalesReturn
        Dim dsOPSalesRet As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS SalesQty, ItemId FROM View_SaleDetail where BillDate Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And SaleType In ('Credit Note') And SdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsOPSalesRet)

        'Get StockAdd
        Dim dsSOPStkAdd As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS StkLess, ItemId FROM StockAdjust where Date Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And AdjustType = 'Add' Group By ItemId"
        obj.LoadData(sql_query, dsSOPStkAdd)

        'Get StockLess
        Dim dsOPStkLess As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS StkLess, ItemId FROM StockAdjust where Date Between '" & Format(dtpStkConsider.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_From.Value.AddDays(-1), S_DTMforQuery) & "' And AdjustType = 'Less' Group By ItemId"
        obj.LoadData(sql_query, dsOPStkLess)
        '============================================================================================

        '============================= For Running And Closing Stock Calulate ========================
        'Get Purchase
        Dim dsPurchase As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS PurchaseQty, ItemId FROM View_PurchaseDetail where BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And PdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsPurchase)

        'Get Sales
        Dim dsSales As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS SalesQty, ItemId FROM View_SaleDetail where BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And SaleType Not In ('Credit Note') And SdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsSales)

        'Get Purchase
        Dim dsPurchaseRet As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS PurchaseQty, ItemId FROM View_PurchaseDetail where BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And PurchaseType In ('Debit Note') And PdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsPurchaseRet)

        'Get Sales
        Dim dsSalesRet As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS SalesQty, ItemId FROM View_SaleDetail where BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And SaleType In ('Credit Note') And SdFlag = '' And BranchId = " & S_BranchId _
            & " Group By ItemId"
        obj.LoadData(sql_query, dsSalesRet)

        'Get StockAdd
        Dim dsStkAdd As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS StkLess, ItemId FROM StockAdjust where Date Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And AdjustType = 'Add' Group By ItemId"
        obj.LoadData(sql_query, dsStkAdd)

        'Get StockLess
        Dim dsStkLess As New Data.DataSet
        sql_query = "SELECT IsNUll(Sum(Qty),0) AS StkLess, ItemId FROM StockAdjust where Date Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And AdjustType = 'Less' Group By ItemId"
        obj.LoadData(sql_query, dsStkLess)

        '============================================================================================

        For i As Integer = 0 To dsItem.Tables(0).Rows.Count - 1
            Dim OPStk As Decimal = Val(dsItem.Tables(0).Rows(i)("OPStock"))

            '=============================  For Opening Stk Calulate ========================
            Dim OP_PurchaseQty, OP_SalesQty, OP_PurchaseRetQty, OP_SalesRetQty, OP_StkAddQty, OP_StkLessQty, OPStk1 As New Decimal
            Dim drOPPurchase, drOPSales, drOPPurchaseRet, drOPSalesRet, drOPStkAdd, drOPStkLess As DataRow

            drOPPurchase = dsOPPurchase.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drOPSales = dsOPSales.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drOPPurchaseRet = dsOPPurchaseRet.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drOPSalesRet = dsOPSalesRet.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drOPStkAdd = dsSOPStkAdd.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drOPStkLess = dsOPStkLess.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()

            If drOPPurchase IsNot Nothing Then
                OP_PurchaseQty = Val(drOPPurchase("PurchaseQty"))
            End If

            If drOPSales IsNot Nothing Then
                OP_SalesQty = Val(drOPSales("SalesQty"))
            End If

            If drOPPurchaseRet IsNot Nothing Then
                OP_PurchaseRetQty = Val(drOPPurchaseRet("PurchaseQty"))
            End If

            If drOPSalesRet IsNot Nothing Then
                OP_SalesRetQty = Val(drOPSalesRet("SalesQty"))
            End If

            If drOPStkAdd IsNot Nothing Then
                OP_StkAddQty = Val(drOPStkAdd("StkLess"))
            End If

            If drOPStkLess IsNot Nothing Then
                OP_StkLessQty = Val(drOPStkLess("StkAdd"))
            End If

            OPStk1 = (OPStk + OP_PurchaseQty + OP_SalesRetQty + OP_StkAddQty) - (OP_SalesQty + OP_PurchaseRetQty + OP_StkLessQty)
            '================================================================================================
            '============================= For Running And Closing Stock Calulate ========================
            Dim PurchaseQty, SalesQty, PurchaseRetQty, SalesRetQty, StkAddQty, StkLessQty, CloStk As New Decimal
            Dim drPurchase, drSales, drPurchaseRet, drSalesRet, drStkAdd, drStkLess As DataRow

            drPurchase = dsPurchase.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drSales = dsSales.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drPurchaseRet = dsPurchaseRet.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drSalesRet = dsSalesRet.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drStkAdd = dsStkAdd.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()
            drStkLess = dsStkLess.Tables(0).Select("ItemId = " & Val(dsItem.Tables(0).Rows(i)("ItemId"))).FirstOrDefault()

            If drPurchase IsNot Nothing Then
                PurchaseQty = Val(drPurchase("PurchaseQty"))
            End If

            If drSales IsNot Nothing Then
                SalesQty = Val(drSales("SalesQty"))
            End If

            If drPurchaseRet IsNot Nothing Then
                PurchaseRetQty = Val(drPurchaseRet("PurchaseQty"))
            End If

            If drSalesRet IsNot Nothing Then
                SalesRetQty = Val(drSalesRet("SalesQty"))
            End If

            If drStkAdd IsNot Nothing Then
                StkAddQty = Val(drStkAdd("StkLess"))
            End If

            If drStkLess IsNot Nothing Then
                StkLessQty = Val(drStkLess("StkAdd"))
            End If
            CloStk = (OPStk1 + PurchaseQty + SalesRetQty + StkAddQty) - (SalesQty + PurchaseRetQty + StkLessQty)
            '================================================================================================

            dsstk.Rows(dsstk.Rows.Count - 1)("ItemId") = dsItem.Tables(0).Rows(i)("ItemId")
            dsstk.Rows(dsstk.Rows.Count - 1)("ItemCode") = dsItem.Tables(0).Rows(i)("Code")
            dsstk.Rows(dsstk.Rows.Count - 1)("ItemName") = dsItem.Tables(0).Rows(i)("ItemName")
            dsstk.Rows(dsstk.Rows.Count - 1)("BarCode") = dsItem.Tables(0).Rows(i)("BarCode")
            dsstk.Rows(dsstk.Rows.Count - 1)("HSNCode") = dsItem.Tables(0).Rows(i)("HSNCode")
            dsstk.Rows(dsstk.Rows.Count - 1)("Unit") = dsItem.Tables(0).Rows(i)("Unit")
            dsstk.Rows(dsstk.Rows.Count - 1)("PurchasePrice") = dsItem.Tables(0).Rows(i)("PurchasePrice")
            dsstk.Rows(dsstk.Rows.Count - 1)("SalesPrice") = dsItem.Tables(0).Rows(i)("SalesPrice")
            dsstk.Rows(dsstk.Rows.Count - 1)("OPStk") = OPStk
            dsstk.Rows(dsstk.Rows.Count - 1)("OPStk1") = OPStk1
            dsstk.Rows(dsstk.Rows.Count - 1)("Purchase") = PurchaseQty
            dsstk.Rows(dsstk.Rows.Count - 1)("Sales") = SalesQty
            dsstk.Rows(dsstk.Rows.Count - 1)("PurchaseReturn") = PurchaseRetQty
            dsstk.Rows(dsstk.Rows.Count - 1)("SalesReturn") = SalesRetQty
            dsstk.Rows(dsstk.Rows.Count - 1)("StkAdd") = StkAddQty
            dsstk.Rows(dsstk.Rows.Count - 1)("StkLess") = StkLessQty
            dsstk.Rows(dsstk.Rows.Count - 1)("CloStk") = CloStk
            dsstk.Rows(dsstk.Rows.Count - 1)("PurchaseValue") = Val(dsItem.Tables(0).Rows(i)("PurchasePrice") * PurchaseQty)
            dsstk.Rows(dsstk.Rows.Count - 1)("SaleValue") = Val(dsItem.Tables(0).Rows(i)("SalesPrice") * SalesQty)
            dsstk.Rows(dsstk.Rows.Count - 1)("StockValue") = Val(CloStk * dsItem.Tables(0).Rows(i)("PurchasePrice"))
            dsstk.Rows.Add()
        Next
        dsstk.Rows(dsstk.Rows.Count - 1).Delete()
        gcData.DataSource = dsstk.DefaultView
        gvData.BestFitColumns()

        RestoreLayout(gvData, "StockStatement")
    End Sub

    Private Sub PreviewPrivious(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {" Branch Name:- " & S_BranchName & vbCrLf & " Date : Stock Statement From [" & Format(dtpF_From.Value, S_DTMforQuery) & "] To [" & Format(dtpF_To.Value, S_DTMforQuery) & "]"})

        Dim link As New PrintableComponentLink() With {
            .PrintingSystemBase = New PrintingSystem(),
            .Component = component,
            .Landscape = True,
            .PaperKind = PaperKind.A4,
            .Margins = New Margins(0.5, 0.5, 60, 0.5),
            .PageHeaderFooter = New PageHeaderFooter(pgHArea, Nothing)
        }

        link.ShowRibbonPreview(lookAndFeel)
    End Sub

#End Region

#Region "Event"

    Private Sub FrmStockStatement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd
        dtpStkConsider.Value = "01/01/2025"
        GetAllStock()
    End Sub

    Private Sub txtBarCode_TextChanged(sender As Object, e As EventArgs) Handles txtBarCode.TextChanged
        If gvData.Columns("BarCode") IsNot Nothing Then
            gvData.Columns("BarCode").FilterInfo = New ColumnFilterInfo("[BarCode] LIKE '%" & txtBarCode.Text & "%'")
        End If
    End Sub

    Private Sub txtItemCode_TextChanged(sender As Object, e As EventArgs) Handles txtItemCode.TextChanged
        If gvData.Columns("ItemCode") IsNot Nothing Then
            gvData.Columns("ItemCode").FilterInfo = New ColumnFilterInfo("[ItemCode] LIKE '%" & txtItemCode.Text & "%'")
        End If
    End Sub

    Private Sub txtHSNCode_TextChanged(sender As Object, e As EventArgs) Handles txtHSNCode.TextChanged
        If gvData.Columns("HSNCode") IsNot Nothing Then
            gvData.Columns("HSNCode").FilterInfo = New ColumnFilterInfo("[HSNCode] LIKE '%" & txtHSNCode.Text & "%'")
        End If
    End Sub

    Private Sub txtItemName_TextChanged(sender As Object, e As EventArgs) Handles txtItemName.TextChanged
        If gvData.Columns("ItemName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtItemName.Text & "%'")
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "StockStatement", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub SUMToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SUMToolStripMenuItem.Click
        SummarySum(gvData)
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveToolStripMenuItem.Click
        SummaryRemove(gvData)
    End Sub

    Private Sub CountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CountToolStripMenuItem.Click
        SummaryCount(gvData)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        GetAllStock()
    End Sub

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        PreviewPrivious(gcData, gcData.LookAndFeel)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub txtBarCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtItemName.KeyPress, txtItemCode.KeyPress, txtHSNCode.KeyPress, txtBarCode.KeyPress, dtpStkConsider.KeyPress, dtpF_To.KeyPress, dtpF_From.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub btnSendEmail_Click(sender As Object, e As EventArgs) Handles btnSendEmail.Click
        Dim ds As DialogResult
        ds = MsgBox("Sure to Send Report(Email)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            Dim ToEMail As String = InputBox("Write Send Person  Email Address", "Email Address", Trim(S_EmailAddress))
            Dim EmailHeader As String = "Stock Report BranchName: " & S_BranchName
            Dim EmailBody As String = "
                <html>
                    <body style='f  ont-family: Arial, sans-serif;'>
                        <p><strong>Stock Report</strong></p>
                        <p>FromDate: " & Format(dtpF_From.Value, "dd/MM/yyyy") & " ToDate: " & Format(dtpF_To.Value, "dd/MM/yyyy") & "</p>
                    </body>
                </html>"
            Dim SaveFilePath As String = Path.Combine(Application.StartupPath & "\BulkReport", "Stock-Report[FromDate. " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate. " & Format(dtpF_To.Value, "dd-MM-yyyy") & Format(DateTime.Now, "-ss") & "] .xls")
            gvData.ExportToXls(SaveFilePath)

            If C_EmailUser = "" Then
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, ToEMail, EmailHeader, EmailBody, SaveFilePath)
            Else
                sendEmail(C_EmailUser, C_EmailPwd, C_EmailHost, C_EmailPort, C_EmailSsl, ToEMail, EmailHeader, EmailBody, SaveFilePath)
            End If
        End If
    End Sub

    Private Sub btnSendWhatsApp_Click(sender As Object, e As EventArgs) Handles btnSendWhatsApp.Click
        Dim ds As DialogResult
        ds = MsgBox("Sure to Send Report(WhatsApp)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            Dim ToMobileNo As String = InputBox("Write Send Person MobileNo", "Mobile No", Trim(S_PhNo))
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
            SplashScreenManager.Default.SetWaitFormDescription("Send WhatsApp Report")

            Dim messageBody As String = "Stock Report BranchName: *" & S_BranchName & vbCrLf & "* [FromDate: " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate: " & Format(dtpF_To.Value, "dd-MM-yyyy") & "]"
            Dim SaveFilePath As String = Path.Combine(Application.StartupPath & "\BulkReport", "Stock-Report[FromDate. " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate. " & Format(dtpF_To.Value, "dd-MM-yyyy") & Format(DateTime.Now, "-ss") & "] .xls")
            gvData.ExportToXls(SaveFilePath)

            SendWhatsAppMsg(Trim(ToMobileNo), messageBody, SaveFilePath)

            SplashScreenManager.CloseForm()
        End If
    End Sub

#End Region

End Class