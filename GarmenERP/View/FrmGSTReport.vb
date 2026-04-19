Imports System.Drawing.Printing
Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraSplashScreen

Public Class FrmGSTReport

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmStudentMaster
    'Date:22/01/2024
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim dsrpt As New Data.DataSet
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim gvview As GridView
#End Region

#Region "Methods"
    Private Sub PreviewPrivious(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {S_BranchName & vbCrLf & " Report : GSTR1"})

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

    Public Sub gridfill(ByVal qry As String, ByVal gc As GridControl, ByVal gv As GridView)
        gv.Columns.Clear()
        ds = New DataSet
        obj.LoadData(qry, ds)
        gc.DataSource = ds.Tables(0).DefaultView

        gv.OptionsView.ColumnAutoWidth = False
        gv.BestFitColumns()

        RestoreLayout(gv, "FrmGSTR" & gv.Name)
    End Sub


#End Region

#Region "Funcation"
    Private Sub FrmGSTReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = "01/" & dtpF_From.Value.Month - 1 & "/" & M_YrSuffix
        dtpF_To.Value = dtpF_From.Value.AddMonths(1).AddDays(-1)

        obj.LoadData("Select * From CustomReports Where Report_Type = 'GSTR1' Order By DispNo", dsrpt)

    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Dim filter As String = "And BillDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And BranchId = " & S_BranchId & " "
        Dim dr As DataRow
        '======== B2B =========
        dr = dsrpt.Tables(0).Select("ReportName = 'B2B'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where GSTNo <> '' And SaleType Not In ('Credit Note') And Flag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcB2B, gvB2B)
        End If

        '======== B2C [Small] =========
        dr = dsrpt.Tables(0).Select("ReportName = 'B2CS'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where GSTNo = '' And BillAmt <= 250000 And SaleType Not In ('Credit Note') And Flag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcB2CS, gvB2CS)
        End If

        '======== B2C [Large] =========
        dr = dsrpt.Tables(0).Select("ReportName = 'B2CL'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where GSTNo = '' And BillAmt > 250000 And SaleType Not In ('Credit Note') And Flag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcB2CL, gvB2CL)
        End If

        '======== CDN =========
        dr = dsrpt.Tables(0).Select("ReportName = 'CDN'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where GSTNo <> '' And SaleType = 'Credit Note' And Flag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcCDN, gvCDN)
        End If

        '======== HSN =========
        dr = dsrpt.Tables(0).Select("ReportName = 'HSNCode'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where SaleType Not In ('Credit Note') And SdFlag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcHSN, gvHSN)
        End If

        '======== Docs =========
        dr = dsrpt.Tables(0).Select("ReportName = 'DOCS'").FirstOrDefault()
        If IsNothing(dr) = False Then
            sql_query = dr("Views_query") & " Where SaleType Not In ('Credit Note') And SdFlag = '' " & filter & " " & dr("Remark")
            gridfill(sql_query, gcDOCS, gvDOCS)
        End If

    End Sub

    '========== Context Menu Strip ==========

    Private Sub gvB2B_MouseDown(sender As Object, e As MouseEventArgs) Handles gvB2B.MouseDown, gvB2CL.MouseDown, gvB2CS.MouseDown, gvCDN.MouseDown, gvDOCS.MouseDown, gvHSN.MouseDown
        gvview = TryCast(sender, GridView)
    End Sub
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvview, "FrmGSTR" & gvview.Name, Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvview.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", gvview.FocusedColumn.FieldName)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs)
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvview.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub SumToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SumToolStripMenuItem.Click
        SummarySum(gvview)
    End Sub

    Private Sub CountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CountToolStripMenuItem.Click
        SummaryCount(gvview)
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveToolStripMenuItem.Click
        SummaryRemove(gvview)
    End Sub

    Private Sub btnSendEmail_Click(sender As Object, e As EventArgs) Handles btnSendEmail.Click
        Dim ToEMail As String = InputBox("Write Send Person Email Address", "Email Address", Trim(S_EmailAddress))
        Dim ds As DialogResult
        ds = MsgBox("Sure to Send Report(Email)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            Dim EmailHeader As String = "Stock Report BranchName: " & S_BranchName
            Dim EmailBody As String = "
                    <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <p><strong>Report Name: GSTReport</strong></p>
                            <p>FromDate: " & Format(dtpF_From.Value, "dd/MM/yyyy") & " ToDate: " & Format(dtpF_To.Value, "dd/MM/yyyy") & "</p>
                        </body>
                    </html>"
            Dim SaveFilePath As String = Path.Combine(Application.StartupPath & "\BulkReport", "Purchase-Report[FromDate. " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate. " & Format(dtpF_To.Value, "dd-MM-yyyy") & Format(DateTime.Now, "-ss") & "] .xls")
            gvB2B.ExportToXls(SaveFilePath)

            If C_EmailUser = "" Then
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, ToEMail, EmailHeader, EmailBody, SaveFilePath)
            Else
                sendEmail(C_EmailUser, C_EmailPwd, C_EmailHost, C_EmailPort, C_EmailSsl, ToEMail, EmailHeader, EmailBody, SaveFilePath)
            End If
        End If
    End Sub

    Private Sub btnSendWhatsApp_Click(sender As Object, e As EventArgs) Handles btnSendWhatsApp.Click
        Dim ToMobileNo As String = InputBox("Write Send Person MobileNo", "Mobile No", Trim(S_PhNo))

        Dim ds As DialogResult
        ds = MsgBox("Sure to Send Report(WhatsApp)", MsgBoxStyle.YesNo)
        If ds = DialogResult.Yes Then
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
            SplashScreenManager.Default.SetWaitFormDescription("Send WhatsApp Report")

            Dim messageBody As String = "Report Name: GSTReport  BranchName: *" & S_BranchName & vbCrLf & "* [FromDate: " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate: " & Format(dtpF_To.Value, "dd-MM-yyyy") & "]"
            Dim SaveFilePath As String = Path.Combine(Application.StartupPath & "\BulkReport", "Purchase-Report[FromDate. " & Format(dtpF_From.Value, "dd-MM-yyyy") & "-ToDate. " & Format(dtpF_To.Value, "dd-MM-yyyy") & Format(DateTime.Now, "-ss") & "] .xls")
            gvB2B.ExportToXls(SaveFilePath)

            SendWhatsAppMsg(Trim(ToMobileNo), messageBody, SaveFilePath)
            SplashScreenManager.CloseForm()
        End If
    End Sub

#End Region

End Class