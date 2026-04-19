Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports Stimulsoft.Report


Public Class FrmWorkIssueReturn

#Region "Declaration"
    Dim ds, dsIssueLedgerName As New Data.DataSet
    Dim dsWorkIssue As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim IssueSrNo As String
    Dim dtItemSize As New DataTable

#End Region

#Region "Method"
    Public Sub combofill_Ledger(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        sql_query = qry
        obj.LoadData(sql_query, dsIssueLedgerName)
        cmbAll.Properties.DataSource = dsIssueLedgerName.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("LedgerId").Visible = False
        cmbAll.Properties.View.Columns("ProcessId").Visible = False
        cmbAll.Properties.View.Columns("LedgerName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub


    Public Sub combofill_Process(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "ProcessName"
        cmbAll.Properties.ValueMember = "ProcessId"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("ProcessId").Visible = False
        cmbAll.Properties.Columns("ProcessName").Caption = HeaderText
    End Sub

    Public Sub gridFill(ByVal toprows As String, ByVal tmpFilter As String)
        dsWorkIssue.Clear()

        sql_query = "Select " & toprows & " * From View_WokIssue Where CAST(Issuedate As Date) between '" & Format(dtpIssueDate.Value, S_DTMforQuery) & "' And '" & Format(dtpIssueTo.Value, S_DTMforQuery) & "' And BranchId = " & S_BranchId _
            & "" & tmpFilter & " Order By IssueId Desc"
        obj.LoadData(sql_query, dsWorkIssue)
        gcWorkIssue.DataSource = dsWorkIssue.Tables(0).DefaultView

        gvWorkIssue.OptionsView.ColumnAutoWidth = False
        gvWorkIssue.BestFitColumns()

        gvWorkIssue.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvWorkIssue.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvWorkIssue, "FrmWorkIssue")
    End Sub

    Public Sub FetchBarcode()
        Dim dsbarcode As New DataSet
        sql_query = "Select CuttingDetailId, ItemId, ItemSize, Qty From View_CuttingDetail Where BarCode = '" & Trim(txtIssueBarcode.Text) & "' And BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsbarcode)
        If dsbarcode.Tables(0).Rows.Count = 1 Then
            lblCuttingDetailId.Text = dsbarcode.Tables(0).Rows(0)("CuttingDetailId")
            lblItemId.Text = dsbarcode.Tables(0).Rows(0)("ItemId")
            txtSize.Text = dsbarcode.Tables(0).Rows(0)("ItemSize")
            txtPCS.Text = dsbarcode.Tables(0).Rows(0)("Qty")
            txtIssuePCS.Text = dsbarcode.Tables(0).Rows(0)("Qty")
            cmbIssueProcessName.Focus()
            cmbIssueProcessName.ShowPopup()
        Else
            IssueClear()
            MsgBox("BarCode Not Found", MsgBoxStyle.Exclamation)
            txtIssueBarcode.Focus()
        End If

    End Sub

    Public Sub IssueClear()
        lblCuttingDetailId.Text = 0
        lblItemId.Text = 0
        txtIssueBarcode.Clear()
        txtSize.Clear()
        txtPCS.Clear()
        txtIssuePCS.Clear()
        txtPCS.Clear()
        txtIssueWage.Clear()
        txtIssueExtraWage.Clear()
        txtIssueTotalWage.Clear()
        cmbIssueLedgerName.EditValue = 0
        cmbIssueProcessName.EditValue = 0
    End Sub

    Public Sub Refreshclick()
        gridFill("", " And BarCode Like '%" & Trim(txtIssueF_Barcode.Text) & "%'")
    End Sub

    Public Function Insert() As String
        obj.Prepare("SP_InsertWorkIssue", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsIssueDate", DType.DateTime, Format(dtpIssueDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBarcode", DType.varchar, Trim(txtIssueBarcode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCuttingDetailId", DType.int, Val(lblCuttingDetailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, Val(cmbIssueProcessName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(cmbIssueLedgerName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsQty", DType.int, Val(txtIssuePCS.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRate", DType.float, Format(Val(txtIssueWage.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsExtraWage", DType.float, Format(Val(txtIssueExtraWage.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTotalWage", DType.float, Format(Val(txtIssueTotalWage.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedBy", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedDate", DType.DateTime, Format(Now, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedSysName", DType.varchar, Environment.MachineName, ParaDirection.input, True)
        obj.AddCmdParameter("@FYStartDate", DType.DateTime, M_YrStart, ParaDirection.input, True)
        obj.AddCmdParameter("@FYEndDate", DType.DateTime, M_YrEnd, ParaDirection.input, True)
        IssueSrNo = obj.Get_ExecuteCommand()
        Return IssueSrNo
    End Function

#End Region


#Region "Event"

    Private Sub FrmWorkIssueReturn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpIssueDate.Value = Now
        dtpIssueTo.Value = Now

        combofill_Process(cmbIssueProcessName, "select ProcessId, ProcessNo, ProcessName From ProcessMaster where BranchId = " & S_BranchId & " order by ProcessNo", "Process Name")
        sql_query = "select LedgerId, LedgerName, MobileNo, ProcessId from LedgerMaster Where LedgerTId = 13 And BranchId = " & S_BranchId
        combofill_Ledger(cmbIssueLedgerName, sql_query, "Worker Name")
        cmbIssueLedgerName.Properties.DataSource = Nothing
        gridFill("Top(25)", "")

        txtIssueBarcode.Focus()
    End Sub

    Private Sub txtIssuePCS_GotFocus(sender As Object, e As EventArgs) Handles cmbIssueLedgerName.GotFocus, cmbIssueProcessName.GotFocus, txtIssueExtraWage.GotFocus
        sender.BackColor = Color.White
    End Sub

    Private Sub txtIssuePCS_Leave(sender As Object, e As EventArgs) Handles txtIssuePCS.Leave, cmbIssueLedgerName.Leave, cmbIssueProcessName.Leave, txtIssueExtraWage.Leave
        sender.BackColor = Color.PaleGreen
    End Sub

    Private Sub txtIssueBarcode_Leave(sender As Object, e As EventArgs) Handles txtIssueBarcode.Leave, txtIssueF_Barcode.Leave
        sender.FillColor = Color.White
    End Sub

    Private Sub txtIssueBarcode_GotFocus(sender As Object, e As EventArgs) Handles txtIssueBarcode.GotFocus, txtIssueF_Barcode.GotFocus
        sender.FillColor = Color.PaleGreen
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvWorkIssue)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvWorkIssue, "FrmWorkIssue", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvWorkIssue)
    End Sub

    Private Sub btnIssueRefresh_Click(sender As Object, e As EventArgs) Handles btnIssueRefresh.Click
        Refreshclick()
    End Sub

    Private Sub txtIssueBarcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIssueBarcode.KeyPress
        If e.KeyChar = Chr(13) Then
            FetchBarcode()
        End If
    End Sub

    Private Sub txtSize_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSize.KeyPress, dtpIssueTo.KeyPress, dtpIssueFrom.KeyPress, dtpIssueDate.KeyPress, cmbIssueProcessName.KeyPress, cmbIssueLedgerName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtItemTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPCS.KeyPress, txtIssuePCS.KeyPress, txtIssuePCS.KeyPress, txtIssueWage.KeyPress, txtIssueTotalWage.KeyPress, txtIssueExtraWage.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = "0"
            End If
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If

        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub cmbIssueLedgerName_Enter(sender As Object, e As EventArgs) Handles cmbIssueProcessName.Enter, cmbIssueLedgerName.Enter
        sender.ShowPopup()
    End Sub

    Private Sub cmbIssueLedgerName_EditValueChanged(sender As Object, e As EventArgs) Handles cmbIssueLedgerName.EditValueChanged
        If sender.editvalue IsNot Nothing And Val(sender.editvalue) > 0 Then
            If Val(cmbIssueLedgerName.EditValue) > 0 And Val(cmbIssueProcessName.EditValue) > 0 And Val(lblItemId.Text) > 0 Then
                txtIssueWage.Text = GetWorkRate(cmbIssueLedgerName.EditValue, cmbIssueProcessName.EditValue, lblItemId.Text)
                If Val(txtIssueWage.Text) = 0 Then
                    MsgBox("Worker Rate Not Maintain", MsgBoxStyle.Information)
                    cmbIssueLedgerName.Focus()
                End If
            End If
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbIssueProcessName_EditValueChanged(sender As Object, e As EventArgs) Handles cmbIssueProcessName.EditValueChanged
        If sender.editvalue IsNot Nothing And Val(sender.editvalue) > 0 Then
            Dim rows() As DataRow = dsIssueLedgerName.Tables(0).Select("ProcessId = " & Val(cmbIssueProcessName.EditValue))
            If rows.Length > 0 Then
                cmbIssueLedgerName.Properties.DataSource = rows.CopyToDataTable()
            Else
                cmbIssueLedgerName.Properties.DataSource = Nothing
            End If
            SendKeys.Send("{Tab}")
        Else
            cmbIssueLedgerName.Properties.DataSource = Nothing
        End If
    End Sub

    Private Sub btnWorkIssue_Click(sender As Object, e As EventArgs) Handles btnWorkIssue.Click
        If Trim(txtIssueBarcode.Text) = "" Then
            XtraMessageBox.Show("Please Specify BarCode", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtIssueBarcode.Focus()
            Exit Sub
        End If

        If Val(txtPCS.Text) = 0 Then
            XtraMessageBox.Show("Please Specify PCS", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtPCS.Focus()
            Exit Sub
        End If

        If Val(txtIssuePCS.Text) = 0 Then
            XtraMessageBox.Show("Please Specify IssuePCS", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtIssuePCS.Focus()
            Exit Sub
        End If

        If Val(cmbIssueLedgerName.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select WorkerName", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbIssueLedgerName.Focus()
            Exit Sub
        End If

        If Val(cmbIssueProcessName.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Process Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbIssueProcessName.Focus()
            Exit Sub
        End If

        If Val(txtIssueTotalWage.Text) = 0 Then
            Dim dr As DialogResult
            dr = MsgBox("Worker Wage 0 Sure to Save ?", MsgBoxStyle.YesNo)
            If dr = Windows.Forms.DialogResult.No Then
                Exit Sub
            End If
        End If

        If Trim(Insert()) = "0" Then
            MsgBox("Already issued", MsgBoxStyle.Information)
        Else
            IssueClear()
            gridFill("Top(25)", "")
            MsgBox("Assign SucessFully" & vbCrLf & "SrNo: " & IssueSrNo, MsgBoxStyle.Information)
        End If
        txtIssueBarcode.Focus()
    End Sub

    Private Sub txtIssueF_Barcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtIssueF_Barcode.KeyPress
        If e.KeyChar = Chr(13) Then
            Refreshclick()
        End If
    End Sub

    Private Sub dtpIssueFrom_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtpIssueTo.Validating, dtpIssueFrom.Validating
        Refreshclick()
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?" & vbCrLf & "IssueNo: " & gvWorkIssue.GetFocusedRowCellValue("IssueNo"), MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            sql_query = "Delete From WorkIssue Where IssueId = " & gvWorkIssue.GetFocusedRowCellValue("IssueId")
            obj.ExecuteScaler(sql_query)
            gridFill("Top(25)", "")
        End If
    End Sub

    Private Sub txtIssueWage_TextChanged(sender As Object, e As EventArgs) Handles txtIssueWage.TextChanged, txtIssueTotalWage.TextChanged, txtIssueExtraWage.TextChanged
        txtIssueTotalWage.Text = (Val(txtIssuePCS.Text) * Val(txtIssueWage.Text)) + Val(txtIssueExtraWage.Text)
    End Sub


#End Region

End Class