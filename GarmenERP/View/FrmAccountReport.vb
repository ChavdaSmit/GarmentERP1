Imports System.Drawing.Printing
Imports DevExpress.LookAndFeel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting
Imports GarmentERP.Admisson.ms
Imports DevExpress.Utils

Public Class FrmAccountReport

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmAccountReport
    'Date:06/10/2024
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim dtAccount As New DataTable
    Dim ds As New Data.DataSet
#End Region

#Region "Method"

    Public Sub GetDataTable_AccountDetail()
        dtAccount = New DataTable()
        dtAccount.Columns.Add("VId", GetType(Integer)).DefaultValue = 0
        dtAccount.Columns.Add("SrNo", GetType(Integer)).DefaultValue = 0
        dtAccount.Columns.Add("VNo", GetType(Integer)).DefaultValue = 0
        dtAccount.Columns.Add("EntryDate", GetType(DateTime)).DefaultValue = DBNull.Value
        dtAccount.Columns.Add("TransType", GetType(String)).DefaultValue = ""
        dtAccount.Columns.Add("TransMode", GetType(String)).DefaultValue = ""
        dtAccount.Columns.Add("DrLedgerId", GetType(Integer)).DefaultValue = 0
        dtAccount.Columns.Add("DrAmt", GetType(Double)).DefaultValue = 0
        dtAccount.Columns.Add("CrLedgerId", GetType(Integer)).DefaultValue = 0
        dtAccount.Columns.Add("CrAmt", GetType(Double)).DefaultValue = 0
        dtAccount.Columns.Add("Remark1", GetType(String)).DefaultValue = 0 ' 

        dtAccount.Rows.Add()
        gcData.DataSource = dtAccount
        gvData.OptionsView.ColumnAutoWidth = False

        gvData.Columns("SrNo").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvData.Columns("EntryDate").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvData.Columns("DrAmt").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
        gvData.Columns("CrAmt").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

    End Sub

    Public Sub gridfill()
        GetDataTable_AccountDetail()
        'Opening Balance + Previous Balance to Opening
        Dim dsopBal As New Data.DataSet
        sql_query = "Select ISNULL(OpBalance,0) As OpBalance, DrCr From OPBalance Where ledgerId = " & lblLedgerId.Text & " And YrId = " & M_YrId
        obj.LoadData(sql_query, dsopBal)

        If dsopBal.Tables(0).Rows.Count > 0 Then
            For i As Integer = 0 To dsopBal.Tables(0).Rows.Count - 1
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VId") = 0
                dtAccount.Rows(dtAccount.Rows.Count - 1)("SrNo") = 0
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VNo") = 0
                dtAccount.Rows(dtAccount.Rows.Count - 1)("EntryDate") = dtpF_From.Value
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransType") = "Opening Balance"
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransMode") = ""
                If Trim(dsopBal.Tables(0).Rows(i)("DrCr")) = "Dr" Then
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrLedgerId") = lblLedgerId.Text
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrAmt") = Math.Abs(dsopBal.Tables(0).Rows(i)("OPBalance"))
                Else
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrLedgerId") = lblLedgerId.Text
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrAmt") = Val(dsopBal.Tables(0).Rows(i)("OPBalance"))
                End If
                txtOpBalance.Text = Val(dsopBal.Tables(0).Rows(i)("OPBalance"))
                dtAccount.Rows(dtAccount.Rows.Count - 1)("Remark1") = "Opening Balance"
                dtAccount.Rows.Add()
            Next
        Else
            dtAccount.Rows(dtAccount.Rows.Count - 1)("VId") = 0
            dtAccount.Rows(dtAccount.Rows.Count - 1)("SrNo") = 0
            dtAccount.Rows(dtAccount.Rows.Count - 1)("VNo") = 0
            dtAccount.Rows(dtAccount.Rows.Count - 1)("EntryDate") = M_YrStart
            dtAccount.Rows(dtAccount.Rows.Count - 1)("TransType") = "Opening Balance"
            dtAccount.Rows(dtAccount.Rows.Count - 1)("TransMode") = ""
            dtAccount.Rows(dtAccount.Rows.Count - 1)("DrLedgerId") = Val(lblLedgerId.Text)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("DrAmt") = Val(0)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("CrLedgerId") = Val(lblLedgerId.Text)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("CrAmt") = Val(0)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("Remark1") = "Opening Balance"
            txtOpBalance.Text = 0
            dtAccount.Rows.Add()
        End If

        If Val(lblLedgerTId.Text) = 11 Or Val(lblLedgerTId.Text) = 12 Then
            'For Gst
            ds.Clear()
            sql_query = "Select * From PaymentMaster Where DrAmt > 0 And (DrledgerId = " & Val(lblLedgerId.Text) & " Or CrledgerId = " & Val(lblLedgerId.Text) _
                & ") And PFlag <> 'Delete' And EntryDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) & "' And BranchId = " & S_BranchId
            obj.LoadData(sql_query, ds)

            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VId") = ds.Tables(0).Rows(i)("VId")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("SrNo") = Val(gvData.RowCount - 1)  'ds.Tables(0).Rows(i)("SrNo")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VNo") = ds.Tables(0).Rows(i)("VNo")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("EntryDate") = ds.Tables(0).Rows(i)("EntryDate")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransType") = ds.Tables(0).Rows(i)("TransType")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransMode") = ds.Tables(0).Rows(i)("TransMode")
                If ds.Tables(0).Rows(i)("CrLedgerId") = Val(lblLedgerId.Text) Then
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrLedgerId") = ds.Tables(0).Rows(i)("DrLedgerId")
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrAmt") = ds.Tables(0).Rows(i)("DrAmt")
                Else
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrLedgerId") = ds.Tables(0).Rows(i)("CrLedgerId")
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrAmt") = ds.Tables(0).Rows(i)("CrAmt")
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1)("Remark1") = ds.Tables(0).Rows(i)("Remark1")
                dtAccount.Rows.Add()
            Next

        Else
            'Payment Entry
            ds.Clear()
            sql_query = "Select * From PaymentMaster Where Amt > 0 And (DrledgerId = " & Val(lblLedgerId.Text) & " OR CrledgerId = " & Val(lblLedgerId.Text) _
                & ") And PFlag <> 'Delete' And EntryDate Between '" & Format(dtpF_From.Value, S_DTMforQuery) & "' And '" & Format(dtpF_To.Value, S_DTMforQuery) _
                & "' And BranchId = " & S_BranchId & " Order By VId"
            obj.LoadData(sql_query, ds)

            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VId") = ds.Tables(0).Rows(i)("VId")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("SrNo") = Val(gvData.RowCount - 1)  'ds.Tables(0).Rows(i)("SrNo")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("VNo") = ds.Tables(0).Rows(i)("VNo")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("EntryDate") = ds.Tables(0).Rows(i)("EntryDate")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransType") = ds.Tables(0).Rows(i)("TransType")
                dtAccount.Rows(dtAccount.Rows.Count - 1)("TransMode") = ds.Tables(0).Rows(i)("TransMode")
                If ds.Tables(0).Rows(i)("CrLedgerId") <> Val(lblLedgerId.Text) Then
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrLedgerId") = ds.Tables(0).Rows(i)("DrLedgerId")
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("DrAmt") = ds.Tables(0).Rows(i)("Amt")
                Else
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrLedgerId") = ds.Tables(0).Rows(i)("CrLedgerId")
                    dtAccount.Rows(dtAccount.Rows.Count - 1)("CrAmt") = ds.Tables(0).Rows(i)("Amt")
                End If
                dtAccount.Rows(dtAccount.Rows.Count - 1)("Remark1") = ds.Tables(0).Rows(i)("Remark1")
                dtAccount.Rows.Add()
            Next
        End If

        gvData.Columns("DrAmt").Summary.Clear()
        gvData.Columns("CrAmt").Summary.Clear()
        gvData.Columns("DrAmt").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("DrAmt").SummaryItem.DisplayFormat = "{0}"
        gvData.Columns("CrAmt").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Sum
        gvData.Columns("CrAmt").SummaryItem.DisplayFormat = "{0}"
        'gvData.Columns("Date").SortOrder = DevExpress.Data.ColumnSortOrder.Ascending

        ' ======================== Closing Balance ============================================================
        txtDebit.Text = Val(gvData.Columns("DrAmt").SummaryText)
        txtCredit.Text = Val(gvData.Columns("CrAmt").SummaryText)
        txtClosingBal.Text = Val(Val(txtDebit.Text) - Val(txtCredit.Text))

        dtAccount.Rows(dtAccount.Rows.Count - 1)("VId") = 0
        dtAccount.Rows(dtAccount.Rows.Count - 1)("SrNo") = 0
        dtAccount.Rows(dtAccount.Rows.Count - 1)("VNo") = 0
        dtAccount.Rows(dtAccount.Rows.Count - 1)("EntryDate") = M_YrEnd
        dtAccount.Rows(dtAccount.Rows.Count - 1)("TransType") = "Closing Balance"
        dtAccount.Rows(dtAccount.Rows.Count - 1)("TransMode") = ""
        If Val(txtClosingBal.Text) < 0 Then
            dtAccount.Rows(dtAccount.Rows.Count - 1)("DrLedgerId") = Val(lblLedgerId.Text)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("DrAmt") = Val(txtClosingBal.text)
        Else
            dtAccount.Rows(dtAccount.Rows.Count - 1)("CrLedgerId") = Val(lblLedgerId.Text)
            dtAccount.Rows(dtAccount.Rows.Count - 1)("CrAmt") = Val(txtClosingBal.text)
        End If
        dtAccount.Rows(dtAccount.Rows.Count - 1)("Remark1") = "Closing Balance"
        '==========================================================================================================
        gcData.DataSource = dtAccount.DefaultView
        gvData.OptionsView.ColumnAutoWidth = False
        gvdata.BestFitColumns()

        RestoreLayout(gvData, "Ledger_Account")
    End Sub

#End Region

#Region "Event"

    Private Sub PreviewPrivious(ByVal component As IPrintable, ByVal lookAndFeel As UserLookAndFeel)
        Dim pgHArea As PageHeaderArea = New PageHeaderArea()
        pgHArea.Content.AddRange(New String() {S_BranchName & vbCrLf & " Report : Ledger Account Report ( " & Trim(txtLedgerName.Text) & ")"})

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

    Private Sub AccountReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpF_From.Value = M_YrStart
        dtpF_To.Value = M_YrEnd
        txtLedgerName.Focus()

        Select Case S_CallingLedgerAc
            Case "Cashbook"
                sql_query = "Select LedgerId From LedgerMaster Where LedgerName = 'CASH'"
                txtLedgerName.Text = "Cash Book"
                lblLedgerId.Text = obj.ExecuteScaler(sql_query)
                lblLedgerTId.Text = 8
                btnRefresh.PerformClick()
                Exit Select
        End Select
        S_CallingLedgerAc = ""
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "Ledger_Account", Me)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        PreviewPrivious(gcData, gcData.LookAndFeel)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub gvData_RowCellStyle(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gvData.RowCellStyle
        Select Case e.Column.FieldName
            Case "DrAmt"
                e.Appearance.ForeColor = Color.Green
                Exit Select
            Case "CrAmt"
                e.Appearance.ForeColor = Color.Red
                Exit Select
        End Select
        txtLedgerName.Text = lblLederName.Text
    End Sub

    Private Sub txtLedgerName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLedgerName.KeyPress
        txtLedgerName.Text = ""
        S_HelpLedger = "FrmAccountReport"
        FrmHelpLedgerMaster.ShowDialog()
    End Sub

    Private Sub FrmAccountReport_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Val(lblLedgerId.Text) = 0 Then
            txtLedgerName_KeyPress(Nothing, Nothing)
        End If
    End Sub

#End Region

End Class