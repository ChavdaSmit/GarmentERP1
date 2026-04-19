Imports System.Drawing.Printing
Imports GarmentERP.Admisson.ms
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraPrinting

Public Class FrmOutstanding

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
#End Region

#Region "Method"

    Public Sub gridfill(ByVal qry As String)
        gvData.Columns.Clear()
        ds.Clear()
        ds.Reset()
        obj.LoadData(qry, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub preparePurchaseOutstanding()
        sql_query = "SELECT * FROM View_PurchaseMaster where CAST(DueDate As Date) Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And Flag <> 'Delete' And Dueamt > 0 And BranchId = " & S_BranchId
        gridfill(sql_query)

        RestoreLayout(gvData, "Outstanding_" & cmbRptType.Text)
    End Sub

    Public Sub prepareSalesOutstanding()
        sql_query = "SELECT * FROM View_SaleMaster where CAST(DueDate As Date) Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And Flag <> 'Delete' And Dueamt > 0 And BranchId = " & S_BranchId
        gridfill(sql_query)

        RestoreLayout(gvData, "Outstanding_" & cmbRptType.Text)
    End Sub

    Public Sub prepareMILLOutstanding()
        sql_query = "SELECT * FROM View_MillMaster Where CAST(EntryDate AS DATE) Between '" & Format(dtpF_From.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And Dueamt > 0 And BranchId = " & S_BranchId
        gridfill(sql_query)

        RestoreLayout(gvData, "Outstanding_" & cmbRptType.Text)
    End Sub


    Private Sub PreviewPrivious(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {S_BranchName & vbCrLf & " Report : " & cmbRptType.Text & " - Outstanding"})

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

#End Region

#Region "Event"

    Private Sub FrmOutstanding_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd
        cmbRptType.SelectedIndex = 0
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If cmbRptType.Text = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
        End If

        Select Case cmbRptType.Text
            Case "PURCHASE"
                preparePurchaseOutstanding()
                Exit Select
            Case "SALE"
                prepareSalesOutstanding()
                Exit Select
            Case "MILL"
                prepareMILLOutstanding()
                Exit Select
        End Select
    End Sub

    '=========== Context Menustrip =======================
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "Outstanding_" & cmbRptType.Text, Me)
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

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        If cmbRptType.Text = "" Then
            XtraMessageBox.Show("Please Select Report Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbRptType.Focus()
        End If

        PreviewPrivious(gcData, gcData.LookAndFeel)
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

    Private Sub txtF_ItemName_TextChanged(sender As Object, e As EventArgs) Handles txtF_LedgerName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtF_LedgerName.Text & "%'")
        End If
    End Sub
#End Region

End Class