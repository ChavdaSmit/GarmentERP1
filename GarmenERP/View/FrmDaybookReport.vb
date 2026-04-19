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
Imports Stimulsoft.Report

Public Class FrmDaybookReport

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmDaybook
    'Date:06/07/2025
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
#End Region

#Region "Methods"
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
        ds.Clear()
        ds.Reset()
        obj.LoadData(qry, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub prepareDaybookReport()
        sql_query = "Select EntryDate, TransMode, VNo, " _
         & "CASE When V_Type = 'Dr' Then CrLedgerName Else DrLedgerName End As Particlular," _
         & "CASE When V_Type = 'Dr' Then Amt Else 0 End As DrAmt," _
         & "CASE When V_Type = 'Cr' Then Amt Else 0 End As CrAmt, Remark1 " _
         & "From View_paymentmaster Where Amt > 0 And EntryDate Between '" & Format(dtpF_From.EditValue, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.EditValue, S_DTMforQuery) & "' And PFlag <> 'Delete' And BranchId = " & S_BranchId & " Order By EntryDate"
        gridfill(sql_query)

        RestoreLayout(gvData, "Daybook_Report")
    End Sub

#End Region

    Private Sub FrmDaybookReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.EditValue = M_YrStart
        dtpF_To.EditValue = M_YrEnd
        cmbRptType.SelectedIndex = 0
        btnRefresh.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If cmbRptType.SelectedValue = -1 Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
            Exit Sub
        End If

        Select Case cmbRptType.Text
            Case "Daybook Report"
                prepareDaybookReport()
                Exit Select
        End Select
    End Sub

    '========== Context Menu Strip
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "Daybook_Report", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs)
        ExportToExcel(gvData)
    End Sub

    Public Sub PrepareDaybook(rptName As String)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & rptName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next

        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId
        stiRptV.Item("Filter") = " Amt > 0 EntryDate Between '" & Format(dtpF_From.EditValue, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.EditValue, S_DTMforQuery) & "' And PFlag <> 'Delete' And BranchId = " & S_BranchId

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()

        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", False)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDIUser

    End Sub

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        If cmbRptType.SelectedValue = -1 Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
            Exit Sub
        End If

        Select Case cmbRptType.Text
            Case "Daybook Report"
                PrepareDaybook("Daybook.mrt")
                Exit Select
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

    Private Sub gvData_RowStyle(sender As Object, e As Views.Grid.RowStyleEventArgs) Handles gvData.RowStyle
        Dim View As GridView = TryCast(sender, GridView)
        Select Case View.GetRowCellValue(e.RowHandle, "DrAmt")
            Case 0
                e.Appearance.BackColor = Color.FromArgb(240, 192, 192)
                Exit Select
            Case > 0
                e.Appearance.BackColor = Color.FromArgb(192, 255, 192)
                Exit Select
        End Select
    End Sub
End Class