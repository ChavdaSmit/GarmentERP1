Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports Stimulsoft.Report

Public Class FrmCashBankTrans

#Region "Comments"
    'Name:Cash/Bank Transaction
    'Created By:Smit
    'Form:FrmCashBankTrans
    'Date:22/02/2025
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim exitBarCode As String


#End Region

#Region "Methods"

    Public Sub combofill(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("LedgerId").Visible = False
        cmbAll.Properties.Columns("LedgerName").Caption = HeaderText
    End Sub

    Public Sub gridfill()
        ds.Clear()

        sql_query = "Select  * From View_PaymentMaster Where PFlag <> 'Delete' And EntryDate Between " & Format(dtpFromDate.Value, S_DTMforQuery) & " And " & Format(dtpFromDate.Value, S_DTMforQuery) _
                  & " And BranchId= " & S_BranchId
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("TransType").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("TransType").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "FrmCashBankTrans")
    End Sub

    Public Sub GetInvoiceData()
        Dim dsDetail As New Data.DataSet

        If cmbTransType.Text = "PAYMENT" Then
            sql_query = "Select CAST(0 as Bit) As YN,Cast(0 As int) As Amount,  From View_PurchaseMaster Where Flag <> 'Delete' And BranchId = " & S_BranchId
            obj.LoadData(sql_query, ds)
        Else
            sql_query = "Select CAST(0 as Bit) As YN,Cast(0 As int) As Amount,  From View_SaleMaster Where Flag <> 'Delete' And BranchId = " & S_BranchId
            obj.LoadData(sql_query, ds)
        End If

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "FrmCashBankTrans")

        gvDetail.Columns("YN").OptionsColumn.ReadOnly = False
        gvDetail.Columns("YN").OptionsColumn.AllowEdit = True
        gvDetail.Columns("Amount").OptionsColumn.ReadOnly = False
        gvDetail.Columns("Amount").OptionsColumn.AllowEdit = True
    End Sub

    Public Sub loadtime()
        gridfill()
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
        getSrNo()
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
        btnAdd.Focus()
        edit_ins = -1
    End Sub

    Public Sub saveClickTime()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()
        edit_ins = -1
        gridfill()
        AllClear()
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

    Public Sub Filldata()
        txtSrNo.Text = gvData.GetFocusedRowCellValue("SrNo")
        dtpEntryDate.Value = gvData.GetFocusedRowCellValue("EntryDate")
        cmbCashBank.EditValue = gvData.GetFocusedRowCellValue("CrLedgerId")
        cmbTransType.SelectedIndex = gvData.GetFocusedRowCellValue("")
        txtLedgerName.Text = gvData.GetFocusedRowCellValue("DrLedgerName")
        lblLedgerId.Text = gvData.GetFocusedRowCellValue("DrLedgerId")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark2")
        gcDetail.DataSource = Nothing
    End Sub

    Public Sub AllClear()
        txtSrNo.Clear()
        dtpEntryDate.Value = Today
        cmbCashBank.EditValue = 0
        cmbTransType.SelectedIndex = -1
        txtLedgerName.Clear()
        lblLedgerId.Text = 0
        txtRemark.Text = 0
        txtOutstanding.Text = 0
        gcDetail.DataSource = Nothing
    End Sub

    Public Sub getSrNo()
        sql_query = "Select Convert(Varchar(255),isNull(max(VNo),0) + 1) From PaymentMaster Where PFlag <> 'Delete' And BranchId = " & S_BranchId
        txtSrNo.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(VNo),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function

    Public Sub Insert()
        Dim _Remark1 As String = ""
        Dim V_id, V_No As Integer
        V_id = getV_Id(Trim(cmbCashBank.Text) & " PMT.")
        V_No = getV_No(V_id)

        sql_query = "Select Max(IsNull(SrNo,0)) + 1 From PaymentMaster Where BranchId = " & S_BranchId
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(V_No), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(V_id), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
        If cmbTransType.Text = "PAYMENT" Then
            obj.AddCmdParameter("@InsPurchaseId", DType.int, 0, ParaDirection.input, True)
            obj.AddCmdParameter("@InsTransType", DType.varchar, "PURCHASE", ParaDirection.input, True)
            obj.AddCmdParameter("@InsDrLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
            obj.AddCmdParameter("@InsCrLedgerId", DType.int, Val(cmbCashBank.EditValue), ParaDirection.input, True)
            obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
            obj.AddCmdParameter("@InsTransType", DType.varchar, "SALE", ParaDirection.input, True)
            obj.AddCmdParameter("@InsDrLedgerId", DType.int, Val(cmbCashBank.EditValue), ParaDirection.input, True)
            obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
            obj.AddCmdParameter("@InsCrLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        End If

        obj.AddCmdParameter("@InsAmt", DType.float, Val(txtAmount.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, Trim(_Remark1), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(cmbCashBank.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

        ''Update DueAmt In Purchase
        'If cmbTransType.Text = "PAYMENT" Then
        '    Dim MaxPaymentId As Integer = obj.ExecuteScaler("Select Max(isnull(VId,0)) From PaymentMaster Where TransMode = 'PURCHASE'")
        '    sql_query = "Update PurchaseMaster Set VId = " & Val(MaxPaymentId) & " Where PurchaseId = " & MaxPurchaseId
        '    obj.ExecuteScaler(sql_query)
        'Else
        '    sql_query = "Update PurchaseMaster Set PaidAmt = PaidAmt + " & Format(Val(Amt), "0.00") & " , DueAmt = DueAmt - " & Format(Val(Amt), "0.00") & "  Where PurchaseId = " & MaxPurchaseId
        '    obj.ExecuteScaler(sql_query)
        'End If
    End Sub

    Public Sub Edit()

    End Sub

    Public Sub del()
        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ?" & vbCrLf & Trim(gvData.GetFocusedRowCellValue("TransType")) & "=" & Val(gvData.GetFocusedRowCellValue("Amt")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            ''Change Recevied Due Amt
            'sql_query = "Update SaleMaster Set RecivedAmt = RecivedAmt - " & Format(Val(gvData.GetFocusedRowCellValue("Amt")), "0.00") & " , DueAmt = DueAmt + " & Format(Val(gvData.GetFocusedRowCellValue("Amt")), "0.00") & "  Where SaleId = " & Format(Val(gvPayment.GetFocusedRowCellValue("SalesId")), "0.00")
            'obj.ExecuteScaler(sql_query)
            'Delete Payment Entry
            sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where VId=" & Val(gvData.GetFocusedRowCellValue("VId"))
            obj.ExecuteScaler(sql_query)
        End If
    End Sub

#End Region

#Region "Events"

    Private Sub FrmHelpItemMaster_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        loadtime()
        combofill(cmbCashBank, "select LedgerId, LedgerName From LedgerMaster where LedgerTId In (7,8)", "Trans Name")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Sales") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ? " & vbCrLf & "Bill No: " & Trim(gvData.GetFocusedRowCellValue("BillNo")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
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

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Val(cmbCashBank.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Cash/Bank Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbCashBank.Focus()
            Exit Sub
        End If

        If Trim(cmbTransType.Text) = "" Then
            XtraMessageBox.Show("Please Select Trans Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbTransType.Focus()
            Exit Sub
        End If

        If Val(lblLedgerId.Text) = 0 Then
            XtraMessageBox.Show("Please Select LedgerName", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If

        If Val(txtAmount.Text) = 0 Then
            XtraMessageBox.Show("Please Enter Amount", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtAmount.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            Insert()
        Else
            Edit()
        End If

        MsgBox("Saved Succesfully " & vbCrLf & "SrNo:" & Trim(txtSrNo.Text), MsgBoxStyle.Information)
        saveClickTime()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub btnLoadData_Click(sender As Object, e As EventArgs) Handles btnLoadData.Click
        If Val(cmbCashBank.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Cash/Bank Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbCashBank.Focus()
            Exit Sub
        End If

        If Trim(cmbTransType.Text) = "" Then
            XtraMessageBox.Show("Please Select Trans Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbTransType.Focus()
            Exit Sub
        End If

        If Val(lblLedgerId.Text) = 0 Then
            XtraMessageBox.Show("Please Select LedgerName", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If
        GetInvoiceData()
    End Sub

    Private Sub gcData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()
    End Sub

    Private Sub txtLedgerName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtLedgerName.KeyDown
        If cmbTransType.Text = "PAYMENT" Then
            S_HelpLedger = "FrmCashBankTrans_Vendor"
            FrmHelpLedgerMaster.ShowDialog()
        Else
            S_HelpLedger = "FrmCashBankTrans_Customer"
            FrmHelpLedgerMaster.ShowDialog()
        End If
    End Sub

    Private Sub cmbTransType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTransType.SelectedIndexChanged
        lblLedgerId.Text = 0
        txtLedgerName.Text = ""
        gcDetail.DataSource = Nothing
    End Sub

    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSrNo.KeyPress, txtOutstanding.KeyPress, txtAmount.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = "0"
            End If
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If
        If Not sender.Text.Contains(".") Then
            point = False
        End If
        If e.KeyChar = Chr(46) And point = False Then
            point = True
            Exit Sub
        End If
        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub dtpStartDate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark.KeyPress, txtLedgerName.KeyPress, dtpEntryDate.KeyPress, cmbTransType.KeyPress, cmbCashBank.KeyPress, txtF_LedgerName.KeyPress, txtF_SrNo.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbCashbank_Enter(sender As Object, e As EventArgs) Handles cmbCashBank.Enter
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            lkp.ShowPopup()
        End If
    End Sub

    Private Sub txtF_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtF_LedgerName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtF_LedgerName.Text & "%'")
        End If
    End Sub

    Private Sub txtF_SrNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_SrNo.TextChanged
        If gvData.Columns("BarCode") IsNot Nothing Then
            gvData.Columns("BarCode").FilterInfo = New ColumnFilterInfo("[BarCode] LIKE '%" & txtF_SrNo.Text & "%'")
        End If
    End Sub

    Private Sub txtRemark_GotFocus(sender As Object, e As EventArgs) Handles txtRemark.GotFocus, txtAmount.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.Green
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtRemark_Leave(sender As Object, e As EventArgs) Handles txtRemark.Leave, txtAmount.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_Leave(sender As Object, e As EventArgs) Handles cmbCashBank.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_GotFocus(sender As Object, e As EventArgs) Handles cmbCashBank.GotFocus
        sender.BackColor = Color.Green
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbCashbank_GotFocus(sender As Object, e As EventArgs) Handles cmbCashBank.GotFocus
        Dim cmb As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        cmb.BackColor = Color.PaleGreen
        cmb.ForeColor = Color.Black
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmCashBankTrans", Me)
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        RenameColumn(gvDetail)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        ExportToExcel(gvDetail)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvDetail, "FrmCashBankTrans_BillDetail", Me)
    End Sub

    Private Sub cmbTransType_Enter(sender As Object, e As EventArgs) Handles cmbTransType.Enter
        cmbTransType.DroppedDown = True
    End Sub

    Private Sub dtpFromDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpToDate.ValueChanged, dtpFromDate.ValueChanged
        gridfill()
    End Sub

#End Region

End Class