Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns

Public Class FrmJournal

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmCashBank
    'Date:04/06/2025
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1

#End Region

#Region "Methods"

    Public Sub combofill_Ledger(ByVal cmb As LookUpEdit, ByVal query As String, ByVal header As String)
        Dim dscmb As New Data.DataSet
        obj.LoadData(query, dscmb)
        cmb.Properties.DataSource = dscmb.Tables(0)
        cmb.Properties.DisplayMember = "LedgerName"
        cmb.Properties.ValueMember = "LedgerId"
        cmb.Properties.PopulateColumns()
        cmb.Properties.Columns("LedgerId").Visible = False
        cmb.Properties.Columns("LedgerName").Caption = header
    End Sub

    Public Sub gridfill()
        ds.Clear()
        Dim filter As String = ""

        If Val(cmbF_Ledgername.EditValue) > 0 Then
            filter = "And (DrLedgerId = " & Val(cmbF_Ledgername.EditValue) & " OR CrLedgerId = " & Val(cmbF_Ledgername.EditValue) & ") "
        End If
        sql_query = "Select * From View_PaymentMaster Where TransType = 'JOURNAL' And PFlag <> 'Delete' " & filter & " " _
                  & " And BranchId= " & S_BranchId
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("EntryDate").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("EntryDate").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "JournalMaster")
    End Sub

    Public Sub getSrNo()
        sql_query = "Select Isnull(max(SrNo),0) + 1 From PaymentMaster"
        txtSrno.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(Cast(VNo As Int)),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function

    Public Sub Filldata()
        lblVId.Text = gvData.GetFocusedRowCellValue("VId")
        dtpEntrydate.Value = gvData.GetFocusedRowCellValue("EntryDate")
        txtSrno.Text = gvData.GetFocusedRowCellValue("SrNo")
        cmbDrLedger.EditValue = gvData.GetFocusedRowCellValue("DrLedgerId")
        cmbCrLedger.EditValue = gvData.GetFocusedRowCellValue("CrLedgerId")
        txtAmount.Text = gvData.GetFocusedRowCellValue("Amt")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark1")
    End Sub

    Public Sub AllClear()
        lblVId.Text = 0
        dtpEntrydate.Value = Today
        txtSrno.Text = gvData.GetFocusedRowCellValue("SrNo")
        cmbDrLedger.EditValue = 0
        cmbCrLedger.EditValue = 0
        txtAmount.Text = ""
        txtRemark.Text = ""
        lblDrBalance.Text = "Balance"
        lblCrBalance.Text = "Balance"
    End Sub

    Public Sub loadtime()
        gridfill()

        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = True
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True

    End Sub

    Public Sub addClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True

        edit_ins = 1
        getSrNo()
        cmbDrLedger.Focus()
    End Sub

    Public Sub editClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True

        Filldata()
        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCansel.Enabled = True
        btnClose.Enabled = True

        AllClear()
        edit_ins = -1
        btnAdd.Focus()
    End Sub

    Public Sub saveClickTime()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnCansel.Enabled = True
        btnClose.Enabled = True
        edit_ins = -1

        gridfill()
        AllClear()

        btnAdd.Focus()
    End Sub

    Public Sub cancelClickTime()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCansel.Enabled = False
        btnClose.Enabled = True
        AllClear()
        btnAdd.Focus()

        edit_ins = -1
    End Sub

    Public Sub exitClickTime()
        If edit_ins = -1 Then
            Me.Close()
        Else
            Dim dmsg As DialogResult
            dmsg = MsgBox("Sure To Exit Without Saving Data ?", MsgBoxStyle.YesNo)
            If dmsg = Windows.Forms.DialogResult.Yes Then
                Me.Close()
            End If
        End If
    End Sub

#End Region

#Region "Funcation"

    Public Sub Insert()
        Dim V_Id, V_No As Integer
        V_Id = getV_Id("Journal")
        V_No = getV_No(V_Id)

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(txtSrno.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(V_No), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntrydate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(V_Id), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, "JOURNAL", ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, cmbDrLedger.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, cmbCrLedger.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, Val(txtAmount.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, "JOURNAL", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub edit()
        Dim V_Id, V_No As Integer
        V_Id = gvData.GetFocusedRowCellValue("V_Id")
        V_No = gvData.GetFocusedRowCellValue("VNo")

        obj.Prepare("SP_UpdatePaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpVId", DType.int, Val(lblVId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSrNo", DType.int, Val(txtSrno.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpVNo", DType.int, Val(V_No), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEntryDate", DType.DateTime, Format(dtpEntrydate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpV_Id", DType.int, Val(V_Id), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpPurchaseId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpTransType", DType.varchar, "JOURNAL", ParaDirection.input, True)
        obj.AddCmdParameter("@UpDrLedgerId", DType.int, cmbDrLedger.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@UpDrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCrLedgerId", DType.int, cmbCrLedger.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAmt", DType.float, Val(txtAmount.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark1", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark2", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTransMode", DType.varchar, "JOURNAL", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub


    Public Sub del()
        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where VId=" & lblVId.Text
        obj.ExecuteScaler(sql_query)
    End Sub

#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Val(cmbDrLedger.EditValue) = 0 Then
            MsgBox("Please Select Recipt Ledger", MessageBoxIcon.Information)
            cmbDrLedger.Focus()
            Exit Sub
        End If

        If Val(cmbCrLedger.EditValue) = 0 Then
            MsgBox("Please Select Payment By", MessageBoxIcon.Information)
            cmbCrLedger.Focus()
            Exit Sub
        End If

        If Val(txtAmount.Text) <= 0 Then
            MsgBox("Please Enter Amount", MessageBoxIcon.Information)
            txtAmount.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            Insert()
        Else
            edit()
        End If

        saveClickTime()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "JournalMaster", Me)
    End Sub

    Private Sub FrmCashbank_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
        combofill_Ledger(cmbDrLedger, "Select LedgerId, LedgerName From View_LedgerMaster Where  Sys_Time Is Not Null And BranchId = " & S_BranchId, "Debit Ledger")
        combofill_Ledger(cmbCrLedger, "Select LedgerId, LedgerName From View_LedgerMaster Where LedgerTId In (7,8) And BranchId = " & S_BranchId, "Credit Ledger")
        combofill_Ledger(cmbF_Ledgername, "Select LedgerId, LedgerName From VIew_LedgerMaster Where Sys_name Is Not Null And BranchId = " & S_BranchId, "")
        btnAdd.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToDelete("Journal") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Journal") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Journal") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ?", S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
        End If
    End Sub

    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCansel.Click
        cancelClickTime()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    Private Sub gcData_Click(sender As Object, e As EventArgs) Handles gcData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False

    End Sub

    Private Sub gcData_DoubleClick(sender As Object, e As EventArgs) Handles gcData.DoubleClick
        If checkRightsToEdit("Journal") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub cmbDrLedger_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSrno.KeyPress, txtRemark.KeyPress, txtAmount.KeyPress, cmbF_Ledgername.KeyPress, cmbDrLedger.KeyPress, cmbCrLedger.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbDrLedger_Enter(sender As Object, e As EventArgs) Handles cmbF_Ledgername.Enter, cmbDrLedger.Enter, cmbCrLedger.Enter
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            lkp.BackColor = Color.LightCyan
            lkp.ShowPopup()
        End If
    End Sub

    Private Sub cmbActype_GotFocus(sender As Object, e As EventArgs) Handles cmbF_Ledgername.GotFocus, cmbDrLedger.GotFocus, cmbCrLedger.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        If lkp IsNot Nothing Then
            lkp.BackColor = Color.PaleGreen
            lkp.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmbUnder_Leave(sender As Object, e As EventArgs) Handles cmbF_Ledgername.Leave, cmbDrLedger.Leave, cmbCrLedger.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        If lkp IsNot Nothing Then
            lkp.BackColor = Color.White
            lkp.ForeColor = Color.Black
        End If
        If lkp.Text = "" Then
            lkp.EditValue = 0
        End If
    End Sub

    Private Sub cmbDrLedger_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbDrLedger.Validating
        If cmbDrLedger.EditValue > 0 Then
            lblDrBalance.Text = ""
        End If
    End Sub

    Private Sub cmbCrLedger_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbCrLedger.Validating
        If cmbCrLedger.EditValue > 0 Then
            lblCrBalance.Text = ""
        End If
    End Sub

    Private Sub txtAmount_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtAmount.Validating
        txtAmount.Text = Format(Val(txtAmount.Text), "0.00")
    End Sub

    Private Sub cmbF_Ledgername_EditValueChanged(sender As Object, e As EventArgs) Handles cmbF_Ledgername.EditValueChanged
        gridfill()
    End Sub

    Private Sub txtF_SrNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_SrNo.TextChanged
        If gvData.Columns("SrNo") IsNot Nothing Then
            gvData.Columns("SrNo").FilterInfo = New ColumnFilterInfo("[SrNo] LIKE '%" & txtF_SrNo.Text & "%'")
        End If
    End Sub


#End Region

End Class