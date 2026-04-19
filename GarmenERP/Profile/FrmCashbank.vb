Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns

Public Class FrmCashbank

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmCashBank
    'Date:29/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1

#End Region

#Region "Methods"

    Public Sub combofill()
        Dim dscmb As New Data.DataSet
        sql_query = "select  GroupId, GroupName From GroupMaster where GroupType='Ac/Type' And BranchId = " & S_BranchId & " order by DispSrNo"
        obj.LoadData(sql_query, dscmb)
        cmbActype.Properties.DataSource = dscmb.Tables(0)
        cmbActype.Properties.DisplayMember = "GroupName"
        cmbActype.Properties.ValueMember = "GroupName"
        cmbActype.Properties.PopulateColumns()
        cmbActype.Properties.Columns("GroupId").Visible = False
        cmbActype.Properties.Columns("GroupName").Caption = "Ac/Type"
    End Sub

    Public Sub combobranch(cmbbranch As DevExpress.XtraEditors.LookUpEdit, ByVal headertext As String)
        Dim ds As New Data.DataSet
        sql_query = "select BranchName,BranchId from BranchMaster "
        obj.LoadData(sql_query, ds)
        cmbbranch.Properties.DataSource = ds.Tables(0)
        cmbbranch.Properties.DisplayMember = "BranchName"
        cmbbranch.Properties.ValueMember = "BranchId"
        cmbbranch.Properties.Columns("BranchId").Visible = False
        ' cmbbranch.Properties.Columns("BranchName").Visible = headertext
    End Sub

    Public Sub gridfill()
        ds.Clear()
        sql_query = "Select * From VIew_LedgerMaster Where LedgerTId in (7,8) And BankAcType <> 'UPI' And BranchId= " & S_BranchId
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "CashBankMaster")
    End Sub

    Public Sub Filldata()

        lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
        txtBankName.Text = gvData.GetFocusedRowCellValue("LedgerName")
        txtBankCode.Text = gvData.GetFocusedRowCellValue("LedgerCode")
        cmbActype.EditValue = gvData.GetFocusedRowCellValue("BankAcType")
        txtBankAcNo.Text = gvData.GetFocusedRowCellValue("BankAcNo")
        txtIFSCCode.Text = gvData.GetFocusedRowCellValue("IFSCCode")
        txtBankAddress.Text = gvData.GetFocusedRowCellValue("Address1")
        txtAcContactPerson.Text = gvData.GetFocusedRowCellValue("AcContactPerson")
        txtAcContactNo.Text = gvData.GetFocusedRowCellValue("AcContactNo")
        txtAcEmailId.Text = gvData.GetFocusedRowCellValue("AcEmailId")
        CmbUnder.Text = gvData.GetFocusedRowCellValue("CustType")
        'Get Opening Balance
        Dim dsOP As New Data.DataSet
        sql_query = "Select * From OPBalance Where LedgerId = " & Val(lblLedgerId.Text) & " And YrId = " & M_YrId & " And Remark = 'OPBalance'"
        obj.LoadData(sql_query, dsOP)
        If dsOP.Tables(0).Rows.Count = 1 Then
            lblOPBalLedgerId.Text = dsOP.Tables(0).Rows(0)("OPBalanceId")
            txtOpBal.Text = dsOP.Tables(0).Rows(0)("OPBalance")
            CmbDrCr.Text = dsOP.Tables(0).Rows(0)("DrCr")
        Else
            CmbDrCr.Text = ""
            txtOpBal.Text = ""
        End If
    End Sub

    Public Sub AllClear()
        txtBankName.Text = ""
        txtBankCode.Text = ""
        cmbActype.EditValue = ""
        CmbDrCr.Text = ""
        CmbUnder.Text = ""
        txtBankAcNo.Text = ""
        txtIFSCCode.Text = ""
        txtOpBal.Text = ""
        txtBankAddress.Text = ""
        txtAcContactPerson.Text = ""
        txtAcContactNo.Text = ""
        txtAcEmailId.Text = ""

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

        combofill()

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

        getCode() 'get Max Id
        txtBankCode.Focus()
        edit_ins = 1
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
        txtBankCode.Focus()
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
        AllClear()
        edit_ins = -1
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
        btnAdd.Focus()
        edit_ins = -1
        gridfill()
        AllClear()
    End Sub

    Public Sub cancelClickTime()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnAdd.Focus()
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

#End Region

#Region "Funcation"

    Public Sub setOpeningBalance(ByVal ledgerId As Integer)

        If Val(lblOPBalLedgerId.Text) > 0 Then
            sql_query = "Update OPBalance SET DrCr = '" & CmbDrCr.Text & "', OPBalance = " & Val(txtOpBal.Text) & "  Where LedgerId = " & ledgerId
            obj.ExeQueryExecute(sql_query)
            Exit Sub
        End If

        Select Case CmbDrCr.Text
            Case "Cr"
                sql_query = "Insert Into OPBalance (LedgerId, YrId, DrCr, OpBalance, Remark) Values(" _
                    & ledgerId & ", " & Val(M_YrId) & " ,'Cr'," & Math.Abs(Val(txtOpBal.Text)) & ",'OPBalance')"
                obj.ExeQueryExecute(sql_query)
                Exit Select
            Case "Dr"
                sql_query = "Insert Into OPBalance (LedgerId, YrId, DrCr, OpBalance, Remark) Values(" _
                    & ledgerId & ", " & Val(M_YrId) & " ,'Dr'," & Math.Abs(Val(txtOpBal.Text)) & ",'OPBalance')"
                obj.ExeQueryExecute(sql_query)
                Exit Select
        End Select
    End Sub


    Public Sub Insert()

        obj.Prepare("SP_InsertLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCode", DType.int, Val(txtBankCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerCode", DType.varchar, Trim(txtBankCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        If CmbUnder.Text = "Cash" Then
            obj.AddCmdParameter("@InsLedgerTId", DType.int, 8, ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsLedgerTId", DType.int, 7, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsAddress1", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress2", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPinCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCustType", DType.nvarchar, Trim(CmbUnder.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBeneficiaryName", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcType", DType.nvarchar, Trim(cmbActype.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMICRCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAddress", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactPerson", DType.nvarchar, Trim(txtAcContactPerson.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactNo", DType.varchar, Trim(txtAcContactNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcEmailId", DType.varchar, Trim(txtAcEmailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSTNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPANNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxation", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurrUsr", DType.nvarchar, loggedUser, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountryCode", DType.varchar, "+91", ParaDirection.input, True)
        obj.ExecuteCommand()

        sql_query = "Select IsNull(Max(LedgerId),0) From LedgerMaster Where LedgerName = '" & Trim(txtBankName.Text) & "'"
        lblLedgerId.Text = obj.ExecuteScaler(sql_query)

        If Val(txtOpBal.Text) <> 0 Then
            setOpeningBalance(lblLedgerId.Text)
        End If

        insertVoucher(lblLedgerId.Text)
    End Sub

    Public Sub edit()
        obj.Prepare("SP_UpdateLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpCode", DType.int, Val(txtBankCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerCode", DType.varchar, Trim(txtBankCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        If CmbUnder.Text = "Cash" Then
            obj.AddCmdParameter("@UpLedgerTId", DType.int, 8, ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@UpLedgerTId", DType.int, 7, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@UpAddress1", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress2", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCity", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPinCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpState", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCountry", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpFaxNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpEMail", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCustType", DType.nvarchar, Trim(CmbUnder.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBeneficiaryName", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcType", DType.nvarchar, Trim(cmbActype.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMICRCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAddress", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactPerson", DType.nvarchar, Trim(txtAcContactPerson.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactNo", DType.varchar, Trim(txtAcContactNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcEmailId", DType.varchar, Trim(txtAcEmailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpGSTNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPANNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxation", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.int, chkIsActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

        setOpeningBalance(Val(lblLedgerId.Text))

        Update_VoucherMaster(Val(lblLedgerId.Text))
    End Sub
    Public Sub insertVoucher(ByVal LedgerId As Integer)
        Select Case CmbUnder.Text
            Case "Cash"
                sql_query = "Insert Into Vouchers (V_Name, V_Prefix, V_Header, V_Type, V_LedgerId) " _
                    & "Values('" & Trim(txtBankName.Text) & " PMT.','PAYMENT','','Cr'," & LedgerId & " )  "
                obj.ExeQueryExecute(sql_query)

                sql_query = "Insert Into Vouchers (V_Name, V_Prefix, V_Header, V_Type, V_LedgerId) " _
                    & "Values('" & Trim(txtBankName.Text) & " RCPT.','RECIPT','','Dr'," & LedgerId & " )  "
                obj.ExeQueryExecute(sql_query)
                Exit Select
            Case "Bank", "UPI"
                sql_query = "Insert Into Vouchers (V_Name, V_Prefix, V_Header, V_Type, V_LedgerId) " _
                    & "Values('" & Trim(txtBankName.Text) & " PMT.','PAYMENT','','Cr'," & LedgerId & " )  "
                obj.ExeQueryExecute(sql_query)

                sql_query = "Insert Into Vouchers (V_Name, V_Prefix, V_Header, V_Type, V_LedgerId) " _
                    & "Values('" & Trim(txtBankName.Text) & " RCPT.','RECIPT','','Dr'," & LedgerId & " )  "
                obj.ExeQueryExecute(sql_query)
                Exit Select
        End Select

    End Sub

    Public Sub Update_VoucherMaster(LedgerId As Integer)
        sql_query = "Update Vouchers set V_Name = '" & Trim(txtBankName.Text) & " PMT.' where V_LedgerId = " & LedgerId
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update Vouchers set V_Name = '" & Trim(txtBankName.Text) & " RCPT.' where V_LedgerId = " & LedgerId
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub del()
        sql_query = "delete  From LedgerMaster Where LedgerId=" & lblLedgerId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "delete  From Vouchers Where V_LedgerId=" & lblLedgerId.Text
        obj.ExecuteScaler(sql_query)

    End Sub

    Public Sub getCode()
        sql_query = "Select 'IB' + Convert(Varchar(255),isNull(max(Code),0) + 1) From LedgerMaster Where BranchId = " & S_BranchId
        txtBankCode.Text = obj.ExecuteScaler(sql_query)
    End Sub

#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtBankCode.Text) = "" Then
            XtraMessageBox.Show("Please Specify Bank Code", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBankCode.Focus()
            Exit Sub
        End If

        If Trim(txtBankName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Bank Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBankName.Focus()
            Exit Sub
        End If

        If CmbUnder.Text = "" Then
            XtraMessageBox.Show("Please Specify Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBankName.Focus()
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
        SaveLayout(gvData, "CashBankMaster", Me)
    End Sub

    Private Sub FrmCashbank_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
        btnAdd.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToDelete("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If gvData.GetFocusedRowCellValue("PromoSMS") = "ORINGNAL" Then
            XtraMessageBox.Show("Permenant Ledger Can't be delete", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        sql_query = "Select * From PaymentMaster Where (DrLedgerId=" & lblLedgerId.Text & " OR CrLedgerId=" & lblLedgerId.Text & ") And IsNull(PFlag,'') = ''"
        If obj.ExecuteScaler(sql_query) > 0 Then
            MsgBox("Payment Entry Found Can't Delete", MessageBoxIcon.Information, S_MCaption)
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
        If checkRightsToEdit("Cash/Bank") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        editClickTime()
        Filldata()

    End Sub


    Private Sub cmbActype_Enter(sender As Object, e As EventArgs)
        cmbActype.ShowPopup()
    End Sub

    Private Sub txtOpBal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOpBal.KeyPress, txtIFSCCode.KeyPress, txtBankName.KeyPress, txtBankCode.KeyPress, txtBankAddress.KeyPress, txtBankAcNo.KeyPress, txtAcEmailId.KeyPress, txtAcContactPerson.KeyPress, cmbActype.KeyPress, CmbUnder.KeyPress, CmbDrCr.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtAcContactNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAcContactNo.KeyPress, txtOpBal.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If
        'If Not sender.Text.Contains(".") Then
        '    point = False
        'End If
        'If e.KeyChar = Chr(46) And point = False Then
        '    point = True
        '    Exit Sub
        'End If
        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If

    End Sub

    Private Sub cmbActype_Enter_1(sender As Object, e As EventArgs) Handles cmbActype.Enter
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            lkp.BackColor = Color.LightCyan
            lkp.ShowPopup()
        End If
    End Sub

    Private Sub CmbUnder_Enter(sender As Object, e As EventArgs) Handles CmbUnder.Enter
        CmbUnder.DroppedDown = True
    End Sub

    Private Sub CmbDrCr_Enter(sender As Object, e As EventArgs) Handles CmbDrCr.Enter
        CmbDrCr.DroppedDown = True
    End Sub

    Private Sub txtF_BankName_TextChanged(sender As Object, e As EventArgs) Handles txtF_BankName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtF_BankName.Text & "%'")
        End If
    End Sub

    Private Sub txtBankCode_Leave(sender As Object, e As EventArgs) Handles txtOpBal.Leave, txtIFSCCode.Leave, txtBankName.Leave, txtBankCode.Leave, txtBankAddress.Leave, txtBankAcNo.Leave, txtAcEmailId.Leave, txtAcContactPerson.Leave, txtAcContactNo.Leave
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.White
            textBox.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtBankCode_GotFocus(sender As Object, e As EventArgs) Handles txtOpBal.GotFocus, txtIFSCCode.GotFocus, txtBankName.GotFocus, txtBankCode.GotFocus, txtBankAddress.GotFocus, txtBankAcNo.GotFocus, txtAcEmailId.GotFocus, txtAcContactPerson.GotFocus, txtAcContactNo.GotFocus
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.PaleGreen
            textBox.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmbActype_Leave(sender As Object, e As EventArgs) Handles cmbActype.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        If lkp IsNot Nothing Then
            lkp.BackColor = Color.White
            lkp.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmbActype_GotFocus(sender As Object, e As EventArgs) Handles cmbActype.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        If lkp IsNot Nothing Then
            lkp.BackColor = Color.PaleGreen
            lkp.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmbUnder_Leave(sender As Object, e As EventArgs) Handles CmbUnder.Leave, CmbDrCr.Leave
        Dim cmb As ComboBox = TryCast(sender, ComboBox)
        If cmb IsNot Nothing Then
            cmb.BackColor = Color.White
            cmb.ForeColor = Color.Black
        End If
    End Sub

    Private Sub cmbUnder_GotFocus(sender As Object, e As EventArgs) Handles CmbUnder.GotFocus, CmbDrCr.GotFocus
        Dim cmb As ComboBox = TryCast(sender, ComboBox)
        If cmb IsNot Nothing Then
            cmb.BackColor = Color.PaleGreen
            cmb.ForeColor = Color.Black
        End If
    End Sub
#End Region

End Class