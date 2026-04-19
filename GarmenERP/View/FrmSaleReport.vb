Imports System.Drawing.Printing
Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraSplashScreen
Imports Stimulsoft.Report

Public Class FrmSaleReport

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmStudentMaster
    'Date:22/01/2024
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim _FilterAll As String
#End Region

#Region "Methods"
    Public Sub comboFill(ByVal cmb As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(qry, dscmb)
        cmb.Properties.DataSource = dscmb.Tables(0).DefaultView
        cmb.Properties.DisplayMember = "ReportName"
        cmb.Properties.ValueMember = "ReportName"
        cmb.Properties.PopulateColumns()
        cmb.Properties.PopupWidth = 100
    End Sub

    Private Sub PreviewPrivious(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {S_BranchName & vbCrLf & " Report : " & cmbRptType.Text})

        Dim link As New PrintableComponentLink() With {
            .PrintingSystemBase = New PrintingSystem(),
            .Component = component,
            .Landscape = False,
            .PaperKind = PaperKind.A4,
            .Margins = New Margins(0.5, 0.5, 60, 0.5),
        .PageHeaderFooter = New PageHeaderFooter(pgHArea, Nothing)
        }

        link.ShowRibbonPreview(lookAndFeel)
    End Sub

    Public Sub gridfill(ByVal qry As String)
        gvData.Columns.Clear()
        gvData.GroupSummary.Clear()
        ds.Clear()
        ds.Reset()
        obj.LoadData(qry, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub prepareSaleDetail()
        sql_query = "SELECT * FROM View_SaleDetail Where " & _FilterAll & " And SdFlag = '' "
        gridfill(sql_query)

        'gvData.Columns("TransName").Group()
        'gvData.ExpandAllGroups()

        'grouping_Total("Amount")
        'grouping_Count("Narrition")

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub prepareSaleRegister()
        sql_query = "SELECT * FROM View_SaleMaster Where " & _FilterAll & " "
        gridfill(sql_query)

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub preparePartyWiseDetail()
        sql_query = "SELECT * FROM View_SaleDetail Where " & _FilterAll & " And SdFlag = '' "
        gridfill(sql_query)

        gvData.Columns("LedgerName").Group()
        gvData.ExpandAllGroups()

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)
        grouping_Count("ItemName", gvData)

        'gvData.Columns("SCode").AppearanceCell.TextOptions.HAlignment = HorizontalAlignment.Center

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub prepareBillDateWiseDetail()
        sql_query = "Select * FROM View_SaleMaster Where " & _FilterAll & " "
        gridfill(sql_query)

        gvData.Columns("BillDate").Group()
        gvData.ExpandAllGroups()

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)
        grouping_Count("ItemName", gvData)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub prepareBillNoWiseDetail()
        sql_query = "SELECT * FROM View_SaleDetail Where " & _FilterAll & " And SdFlag = '' "
        gridfill(sql_query)

        gvData.Columns("BillNo").Group()
        gvData.ExpandAllGroups()

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)

        grouping_Count("ItemName", gvData)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub PrepareDeleteSalesDetail()
        sql_query = "Select * FROM View_SaleDetail Where " & _FilterAll & " And Flag = 'Delete' And SdFlag = 'Delete' "
        gridfill(sql_query)

        gvData.Columns("BillNo").Group()
        gvData.ExpandAllGroups()

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)

        grouping_Count("ItemName", gvData)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub prepareCustomerWiseSalesValue()
        sql_query = "SELECT LedgerCode, LedgerName,ItemId, BarCode, ItemName, HSNCode,color, Sum(Qty) As Qty, Sum(Disc_Amt) As DiscAmt  ,Sum(FinalTotal) As SalesValue FROM View_SaleDetail " _
            & " Where " & _FilterAll & " And SdFlag = '' And SaleType Not In ('Credit Note') Group By LedgerCode, LedgerName,ItemId, BarCode, ItemName, HSNCode,color"
        gridfill(sql_query)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub prepareCanselBill()
        sql_query = "Select * FROM View_SaleMaster Where BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And Flag = 'Cansel' And SaleType Not In ('Credit Note') And BranchId = " & S_BranchId
        gridfill(sql_query)

        grouping_Total("DueAmt", gvData)
        grouping_Total("BillAmt", gvData)
        grouping_Total("PaidAmt", gvData)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

    Public Sub PrepareSaleRecipt()
        sql_query = "SELECT * FROM View_SaleRecipt Where EntryDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And  SaleType Not In ('Credit Note') And PFlag <> 'Delete' And Flag <> 'Delete' And BranchId = " & S_BranchId
        gridfill(sql_query)

        RestoreLayout(gvData, "Sale_" & cmbRptType.Text)
    End Sub

#End Region

    Private Sub FrmSaleReport_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd
        comboFill(cmbRptType, "Select ReportName From CustomReports Where Report_Type = 'Sale Report' order By DispNo")
        cmbRptType.ItemIndex = 0
        btnRefresh.Focus()
    End Sub

    Private Sub btnRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRefresh.Click
        If dtpF_From.Checked = False Or dtpF_To.Checked = False Then
            XtraMessageBox.Show("Please Checked Date ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            dtpF_From.Focus()
            Exit Sub
        End If

        If cmbRptType.EditValue = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
            cmbRptType.ShowPopup()
            Exit Sub
        End If
        _FilterAll = "BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' " _
                   & "And Flag = '' And SaleType Not In ('Credit Note') And BranchId = " & S_BranchId

        Select Case cmbRptType.Text
            Case "Sales Register"
                prepareSaleRegister()
                Exit Select
            Case "Sale Detail"
                prepareSaleDetail()
                Exit Select
            Case "Customer Wise Sales Detail"
                preparePartyWiseDetail()
                Exit Select
            Case "Billdate Wise Detail"
                prepareBillDateWiseDetail()
                Exit Select
            Case "BillNo Wise Detail"
                prepareBillNoWiseDetail()
                Exit Select
            Case "Delete Sales Detail"
                PrepareDeleteSalesDetail()
                Exit Select
            Case "Customer Wise SalesValue"
                prepareCustomerWiseSalesValue()
                Exit Select
            Case "Cansel Sales Bill"
                prepareCanselBill()
                Exit Select
            Case "Payment Recipt"
                PrepareSaleRecipt()
                Exit Select
        End Select
    End Sub

    '========== Context Menu Strip
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "Sale_" & cmbRptType.Text, Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Public Sub prepareSaleRegister(rptName As String)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & rptName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next

        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId
        stiRptV.Item("Filter") = _FilterAll
        stiRptV.Item("FromDate") = dtpF_From.Value
        stiRptV.Item("ToDate") = dtpF_To.Value

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()

        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", False)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDIUser
        frmRpt.Show()
    End Sub

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        If cmbRptType.EditValue = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
        End If

        Select Case cmbRptType.Text
            Case "Sales Register"
                Dim dr As Integer = XtraInputBox.Show("1. Sales Register With-GST" & vbCrLf & "2. Sales Register Without-GST" & vbCrLf & "3. Montly-Sales Register Without-GST" & vbCrLf & "2. Montly-Sales Register Without-GST", "Select Report Type", 1)
                Select Case dr
                    Case 1
                        prepareSaleRegister("SalesRegister_GST.mrt")
                        Exit Select
                    Case 2
                        prepareSaleRegister("SalesRegister.mrt")
                        Exit Select
                    Case 3
                        prepareSaleRegister("MontlySalesRegister.mrt")
                        Exit Select
                    Case 4
                        prepareSaleRegister("MontlySalesRegister_GST.mrt")
                        Exit Select
                End Select
            Case Else
                PreviewPrivious(gcData, gcData.LookAndFeel)
                Exit Select
        End Select
    End Sub

    Private Sub SumToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SumToolStripMenuItem.Click
        SummarySum(gvData)
    End Sub

    Private Sub CountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CountToolStripMenuItem.Click
        SummaryCount(gvData)
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveToolStripMenuItem.Click
        SummaryRemove(gvData)
    End Sub

    Private Sub SumToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SumToolStripMenuItem1.Click
        grouping_Total(gvData.FocusedColumn.FieldName, gvData)
    End Sub

    Private Sub TotalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TotalToolStripMenuItem.Click
        grouping_Count(gvData.FocusedColumn.FieldName, gvData)
    End Sub

    Private Sub CountToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CountToolStripMenuItem1.Click
        grouping_Remove(gvData.FocusedColumn.FieldName, gvData)
    End Sub

    Private Sub GroupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GroupToolStripMenuItem.Click
        gvData.Columns(gvData.FocusedColumn.FieldName).Group()
        gvData.ExpandAllGroups()
    End Sub

    Private Sub UngroupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UngroupToolStripMenuItem.Click
        gvData.Columns(gvData.FocusedColumn.FieldName).UnGroup()
    End Sub

    Private Sub btnSendEmail_Click(sender As Object, e As EventArgs) Handles btnSendEmail.Click
        If cmbRptType.EditValue = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
            cmbRptType.ShowPopup()
            Exit Sub
        End If

        Dim ToEMail As String = InputBox("Write Send Person Email Address", "Email Address", Trim(S_EmailAddress))
        Dim ds As DialogResult
        ds = MsgBox("Sure To Send Report(Email)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            Dim EmailHeader As String = "Stock Report BranchName: " & S_BranchName
            Dim EmailBody As String = "
                <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <p><strong>Report Name: " & cmbRptType.Text & "</strong></p>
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
        If cmbRptType.EditValue = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
            cmbRptType.ShowPopup()
            Exit Sub
        End If
        Dim ToMobileNo As String = InputBox("Write Send Person MobileNo", "Mobile No", Trim(S_PhNo))

        Dim ds As DialogResult
        ds = MsgBox("Sure to Send Report(WhatsApp)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
            SplashScreenManager.Default.SetWaitFormDescription("Send WhatsApp Report")

            Dim messageBody As String = "Report Name: " & cmbRptType.Text & " BranchName: *" & S_BranchName & vbCrLf & "* [FromDate: " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate: " & Format(dtpF_To.Value, "dd-MM-yyyy") & "]"
            Dim SaveFilePath As String = Path.Combine(Application.StartupPath & "\BulkReport", "Sales-Report[FromDate. " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate. " & Format(dtpF_To.Value, "dd-MM-yyyy") & Format(DateTime.Now, "-ss") & "] .xls")
            gvData.ExportToXls(SaveFilePath)

            SendWhatsAppMsg(Trim(ToMobileNo), messageBody, SaveFilePath)
            SplashScreenManager.CloseForm()
        End If
    End Sub

    Private Sub txtF_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtF_LedgerName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtF_LedgerName.Text & "%'")
        End If
    End Sub

    Private Sub txtF_BillNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_BillNo.TextChanged
        If gvData.Columns("BillNo") IsNot Nothing Then
            gvData.Columns("BillNo").FilterInfo = New ColumnFilterInfo("[BillNo] LIKE '%" & txtF_BillNo.Text & "%'")
        End If
    End Sub

    Private Sub txtF_ItemName_TextChanged(sender As Object, e As EventArgs) Handles txtF_ItemName.TextChanged
        If gvData.Columns("ItemName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtF_ItemName.Text & "%'")
        End If
    End Sub
End Class