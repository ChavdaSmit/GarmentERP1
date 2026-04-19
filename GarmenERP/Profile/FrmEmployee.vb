Imports System.Speech.Synthesis
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraSplashScreen
Imports Guna.UI2.WinForms

Public Class FrmEmployee

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmCashBank
    'Date:29/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim existLedgerCode As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1


#End Region

#Region "Methods"

    Public Sub combofill(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "GroupName"
        cmbAll.Properties.ValueMember = "GroupName"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("GroupId").Visible = False
        cmbAll.Properties.Columns("GroupName").Caption = HeaderText
    End Sub

    Public Sub combofill_AcType(ByVal cmbAll As System.Windows.Forms.ComboBox, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.DataSource = dscmb.Tables(0)
        cmbAll.DisplayMember = "GroupName"
        cmbAll.ValueMember = "GroupName"
    End Sub

    Public Sub combofill_State(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "GroupName"
        cmbAll.Properties.ValueMember = "GroupName"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("Remark1").Visible = False
        cmbAll.Properties.Columns("GroupName").Caption = HeaderText
    End Sub
    Public Sub combofill_LedgerType(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "TypeName"
        cmbAll.Properties.ValueMember = "LedgerTId"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("LedgerTId").Visible = False
        cmbAll.Properties.Columns("TypeName").Caption = HraderText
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

    Public Sub autoCompleteTextbox(ByVal ds As DataSet, ByVal txtName As System.Windows.Forms.TextBox)
        Dim collection As New AutoCompleteStringCollection()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            collection.Add(ds.Tables(0).Rows(i)(3))
        Next

        txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtName.AutoCompleteCustomSource = collection
    End Sub

    Public Sub gridfill(ByVal TopRows As String)

        'Dim dv_LedgerMaster As DataView = New DataView(ds_Worker.Tables(0))
        'dv_LedgerMaster.RowFilter = "LedgerTId = 2"
        'Dim dt As DataTable = dv_LedgerMaster.ToTable()

        gcData.DataSource = ds_Worker.Tables(0).DefaultView
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "WorkerMaster")
    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
        lblCode.Text = gvData.GetFocusedRowCellValue("Code")
        txtLedgerCode.Text = gvData.GetFocusedRowCellValue("LedgerCode")
        txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
        cmbLedgerType.EditValue = gvData.GetFocusedRowCellValue("LedgerTId")
        txtAdd1.Text = gvData.GetFocusedRowCellValue("Address1")
        txtAdd2.Text = gvData.GetFocusedRowCellValue("Address2")
        cmbcity.Text = gvData.GetFocusedRowCellValue("City")
        txtPincode.Text = gvData.GetFocusedRowCellValue("PinCode")
        cmbstate.EditValue = gvData.GetFocusedRowCellValue("State")
        txtGSTNo.Text = gvData.GetFocusedRowCellValue("GSTNo")
        cmbcountry.EditValue = gvData.GetFocusedRowCellValue("Country")
        txtPANNo.Text = gvData.GetFocusedRowCellValue("PANNo")
        cmbTaxation.Text = gvData.GetFocusedRowCellValue("Taxation")
        txtEMailId.Text = gvData.GetFocusedRowCellValue("EMail")
        txtPhone.Text = gvData.GetFocusedRowCellValue("PhoneNo")
        txtMobile.Text = gvData.GetFocusedRowCellValue("MobileNo")
        txtFax.Text = gvData.GetFocusedRowCellValue("FaxNo")
        If IsDBNull(gvData.GetFocusedRowCellValue("BirthDate")) = True Then
            txtDOJ.Text = "__/__/____"
        Else
            txtDOJ.Text = gvData.GetFocusedRowCellValue("BirthDate")
        End If

        If IsDBNull(gvData.GetFocusedRowCellValue("AnniDate")) = True Then
            txtDOL.Text = "__/__/____"
        Else
            txtDOL.Text = gvData.GetFocusedRowCellValue("AnniDate")
        End If

        cmbProcess.EditValue = gvData.GetFocusedRowCellValue("ProcessId")
        txtMobileNo2.Text = gvData.GetFocusedRowCellValue("MobileNo2")
        txtBeneficiaryName.Text = gvData.GetFocusedRowCellValue("BeneficiaryName")
        cmbAcType.Text = gvData.GetFocusedRowCellValue("BankAcType")
        txtBankAcNo.Text = gvData.GetFocusedRowCellValue("BankAcNo")
        txtIFSCCode.Text = gvData.GetFocusedRowCellValue("IFSCCode")
        txtMICRCode.Text = gvData.GetFocusedRowCellValue("MICRCode")
        txtBankName.Text = gvData.GetFocusedRowCellValue("BankName")
        txtBankAddress.Text = gvData.GetFocusedRowCellValue("BankAddress")
        txtAcContactPerson.Text = gvData.GetFocusedRowCellValue("AcContactPerson")
        txtAcContactNo.Text = gvData.GetFocusedRowCellValue("AcContactNo")
        txtEMailId.Text = gvData.GetFocusedRowCellValue("AcEmailId")
        cmbTranSMS.Text = gvData.GetFocusedRowCellValue("TranSMS")
        cmbPromoSMS.Text = gvData.GetFocusedRowCellValue("PromoSMS")

        Dim dsOP As New Data.DataSet
        sql_query = "Select * From OPBalance Where LedgerId = " & Val(lblLedgerId.Text) & " And Yrid = " & M_YrId & " And Remark = 'OPBalance'"
        obj.LoadData(sql_query, dsOP)
        If dsOP.Tables(0).Rows.Count = 1 Then
            lblOPBalLedgerId.Text = dsOP.Tables(0).Rows(0)("OPBalanceId")
            txtOpBal.Text = dsOP.Tables(0).Rows(0)("OPBalance")
            cmbDrCr.Text = dsOP.Tables(0).Rows(0)("DrCr")
        End If
    End Sub

    Public Sub AllClear()
        lblOPBalLedgerId.Text = 0
        lblLedgerId.Text = 0
        txtLedgerCode.Text = ""
        txtLedgerName.Text = ""
        cmbLedgerType.EditValue = 0
        txtAdd1.Text = ""
        txtAdd2.Text = ""
        cmbcity.EditValue = ""
        txtPincode.Text = ""
        cmbstate.EditValue = ""
        txtGSTNo.Text = ""
        txtPANNo.Text = ""
        cmbTaxation.SelectedIndex = 0
        cmbcountry.EditValue = ""
        txtPhone.Text = ""
        txtMobile.Text = ""
        txtFax.Text = ""
        txtEMailId.Text = ""

        txtMobileNo2.Text = ""
        txtBeneficiaryName.Text = ""
        txtBankAcNo.Text = ""
        txtIFSCCode.Text = ""
        txtMICRCode.Text = ""
        txtBankName.Text = ""
        txtBankAddress.Text = ""
        txtAcContactPerson.Text = ""
        txtAcContactNo.Text = ""
        txtEMailId.Text = ""
        cmbTranSMS.EditValue = ""
        cmbPromoSMS.EditValue = ""
        cmbProcess.EditValue = 0
        cmbAcType.Text = ""
        txtOpBal.Text = ""
        txtDOJ.Text = "__/__/_____"
        txtDOL.Text = "__/__/_____"
        txtGSTNo.BorderColor = Color.DarkGray
        txtPANNo.BorderColor = Color.DarkGray
    End Sub

    Public Sub loadtime()
        gridfill("")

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

        getCode() 'get Max LedgerCode

        cmbcountry.Text = Trim(S_Country)
        cmbstate.Text = Trim(S_State)
        cmbcity.Text = Trim(S_City)


        edit_ins = 1
        txtLedgerName.Focus()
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

        txtLedgerName.Focus()
        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        LoadWorker()
        gridfill(S_TopRows)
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

        LoadWorker()
        gridfill("")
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

    Public Function checkLedgerCode() As Boolean
        If edit_ins = 1 Then
            existLedgerCode = obj.ExecuteScaler("select LedgerCode from LedgerMaster where LedgerCode='" & Trim(txtLedgerCode.Text) & "' And LedgerTId In (13,14,15,16) And BranchId = " & S_BranchId)
            If Trim(txtLedgerCode.Text) = existLedgerCode Then
                Return True
            Else
                Return False
            End If
        Else
            existLedgerCode = obj.ExecuteScaler("select LedgerCode from LedgerMaster where LedgerId <>" & Val(lblLedgerId.Text) & " and LedgerCode='" & Trim(txtLedgerCode.Text) & "' And LedgerTId In (13,14,15,16) And BranchId = " & S_BranchId)
            If Trim(txtLedgerCode.Text) = existLedgerCode Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

#End Region

#Region "Funcation"

    Public Sub insert()
        obj.Prepare("SP_InsertLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCode", DType.int, Val(lblCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerCode", DType.varchar, Trim(txtLedgerCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerName", DType.nvarchar, Trim(txtLedgerName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerTId", DType.int, cmbLedgerType.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress1", DType.nvarchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress2", DType.nvarchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.nvarchar, Trim(cmbcity.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPinCode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.nvarchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.nvarchar, Trim(cmbcountry.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhoneNo", DType.varchar, Trim(txtPhone.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, Trim(txtMobile.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        If txtDOJ.Text <> "  /  /" Then
            obj.AddCmdParameter("@InsBirthDate", DType.DateTime, Format(CDate(txtDOJ.Text), S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        End If
        If txtDOL.Text <> "  /  /" Then
            obj.AddCmdParameter("@InsAnniDate", DType.DateTime, Format(txtDOL.Text, S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsCustType", DType.nvarchar, cmbProcess.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo2", DType.varchar, Trim(txtMobileNo2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBeneficiaryName", DType.nvarchar, Trim(txtBeneficiaryName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcType", DType.nvarchar, Trim(cmbAcType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMICRCode", DType.varchar, Trim(txtMICRCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAddress", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactPerson", DType.nvarchar, Trim(txtAcContactPerson.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactNo", DType.varchar, Trim(txtAcContactNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcEmailId", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTranSMS", DType.varchar, cmbTranSMS.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPromoSMS", DType.varchar, cmbPromoSMS.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSTNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPANNo", DType.varchar, Trim(txtPANNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxation", DType.varchar, cmbTaxation.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, Val(cmbProcess.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurrUsr", DType.nvarchar, loggedUser, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountryCode", DType.varchar, "+91", ParaDirection.input, True)
        obj.ExecuteCommand()

        sql_query = "Select IsNull(Max(LedgerId),0) From LedgerMaster Where LedgerCode = '" & Trim(txtLedgerCode.Text) & "'"
        lblLedgerId.Text = obj.ExecuteScaler(sql_query)

        If Val(txtOpBal.Text) <> 0 Then
            setOpeningBalance(lblLedgerId.Text)
        End If

    End Sub

    Public Sub setOpeningBalance(ByVal ledgerId As Integer)

        If Val(lblOPBalLedgerId.Text) > 0 Then
            sql_query = "Update OPBalance SET DrCr = '" & cmbDrCr.Text & "', OPBalance = " & Val(txtOpBal.Text) & "  Where LedgerId = " & ledgerId _
                        & "And YrId = " & M_YrId
            obj.ExeQueryExecute(sql_query)
            Exit Sub
        End If

        Select Case cmbDrCr.Text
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

    Public Sub Edit()

        obj.Prepare("SP_UpdateLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpCode", DType.int, Val(lblCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerCode", DType.varchar, Trim(txtLedgerCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerName", DType.nvarchar, Trim(txtLedgerName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerTId", DType.int, cmbLedgerType.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress1", DType.nvarchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress2", DType.nvarchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCity", DType.nvarchar, Trim(cmbcity.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPinCode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpState", DType.nvarchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCountry", DType.nvarchar, Trim(cmbcountry.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPhoneNo", DType.varchar, Trim(txtPhone.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo", DType.varchar, Trim(txtMobile.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEMail", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        If txtDOJ.Text <> "  /  /" Then
            obj.AddCmdParameter("@UpBirthDate", DType.DateTime, Format(CDate(txtDOJ.Text), S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@UpBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        End If
        If txtDOL.Text <> "  /  /" Then
            obj.AddCmdParameter("@UpAnniDate", DType.DateTime, Format(CDate(txtDOL.Text), S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@UpAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        End If

        obj.AddCmdParameter("@UpCustType", DType.nvarchar, cmbProcess.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo2", DType.varchar, Trim(txtMobileNo2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBeneficiaryName", DType.nvarchar, Trim(txtBeneficiaryName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcType", DType.nvarchar, Trim(cmbAcType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMICRCode", DType.varchar, Trim(txtMICRCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAddress", DType.nvarchar, Trim(txtBankAddress.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactPerson", DType.nvarchar, Trim(txtAcContactPerson.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactNo", DType.varchar, Trim(txtAcContactNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcEmailId", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTranSMS", DType.varchar, cmbTranSMS.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@UpPromoSMS", DType.varchar, cmbPromoSMS.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@UpGSTNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPANNo", DType.varchar, Trim(txtPANNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxation", DType.varchar, cmbTaxation.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessId", DType.int, Val(cmbProcess.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.Bit, chkIsActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
        obj.ExecuteCommand()

        setOpeningBalance(Val(lblLedgerId.Text))

    End Sub

    Public Sub del()
        sql_query = "delete From OPBalance Where OPBalanceId = " & Val(lblOPBalLedgerId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "delete From LedgerMaster Where LedgerId=" & lblLedgerId.Text
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub getCode()
        sql_query = "Select isNull(max(Cast(LedgerCode As Int)),0) + 1 From LedgerMaster Where LedgerTId In (13,14,15,16) And ISNUMERIC(LedgerCode) = 1 AND BranchId = " & S_BranchId
        txtLedgerCode.Text = obj.ExecuteScaler(sql_query)

        'FInd Max Code
        sql_query = "Select isNull(max(Cast(Code  as Int)),0) + 1 From LedgerMaster Where PromoSMS <> 'ORINGNAL' And  BranchId = " & S_BranchId
        lblCode.Text = obj.ExecuteScaler(sql_query)

        '(_BankCode & StrDup(3 - Trim(lblbankCode.Text).Length, "0") & Trim(lblbankCode.Text)
    End Sub

#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtLedgerCode.Text) = "" Then
            XtraMessageBox.Show("Please Specify Ledger Code", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerCode.Focus()
            Exit Sub
        End If

        If Trim(txtLedgerName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Ledger Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If

        If Trim(cmbstate.Text) = "" Then
            XtraMessageBox.Show("Please Select State", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbstate.Focus()
            Exit Sub
        End If

        If Trim(cmbcountry.Text) = "" Then
            XtraMessageBox.Show("Please Select Country", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbcountry.Focus()
            Exit Sub
        End If

        If Val(cmbLedgerType.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select LedgerType", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedgerType.Focus()
            Exit Sub
        End If

        If Trim(txtMobile.Text.Length) <> 10 And Trim(txtPhone.Text.Length) <> 10 Then
            Dim dr As DialogResult
            dr = MsgBox("Sure To Save Without MobileNo", MsgBoxStyle.YesNo)
            If dr = DialogResult.No Then
                txtMobile.Focus()
                Exit Sub
            End If
        End If

        If txtOpBal.Text <> "" Then
            If txtOpBal.Text > 0 And cmbDrCr.Text = "" Then
                XtraMessageBox.Show("Please Select Dr/Cr", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                cmbcountry.Focus()
                Exit Sub
            End If
        End If

        If txtDOJ.Text <> "  /  /" Then
            If IsDate(txtDOJ.Text) = False Then
                XtraMessageBox.Show("Please Enter Proper DOJ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtDOJ.Focus()
                Exit Sub
            End If
        End If

        If txtDOL.Text <> "  /  /" Then
            If IsDate(txtDOL.Text) = False Then
                XtraMessageBox.Show("Please Enter Proper DOL", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtDOL.Focus()
                Exit Sub
            End If
        End If

        If checkLedgerCode() = True Then
            MsgBox("Ledger Code Already Exists, Please Specify Another One", MsgBoxStyle.Critical)
            txtLedgerCode.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            Edit()
        End If

        Dim synthesizer As New SpeechSynthesizer()
        synthesizer.SpeakAsync("Employee Detail Saved SuccessFully!")

        saveClickTime()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "WorkerMaster", Me)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadWorker()
        gridfill("")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToDelete("Customers") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Customers") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Customers") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'Check Payment And Invoice Entry
        sql_query = "Select IsNull(EntryNo,'') As EntryNo From CuttingMaster Where LedgerId = " & lblLedgerId.Text
        Dim tmpEntryNo As String = obj.ExecuteScaler(sql_query)
        If tmpEntryNo <> "" Then
            MsgBox("Ledger cannot be deleted because it is used in Cutting " & vbCrLf & " Entry No: " & tmpEntryNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(EntryNo,'') As EntryNo From MillMaster Where LedgerId = " & lblLedgerId.Text
        Dim tmpMillNo As String = obj.ExecuteScaler(sql_query)
        If tmpMillNo <> "" Then
            MsgBox("Ledger cannot be deleted because it is used in Mill " & vbCrLf & " Entry No: " & tmpMillNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(IssueNo,'') As IssueNo From WorkIssue Where LedgerId = " & lblLedgerId.Text
        Dim tmpIssueNo As String = obj.ExecuteScaler(sql_query)
        If tmpIssueNo <> "" Then
            MsgBox("Ledger cannot be deleted because it is used in Work Issue " & vbCrLf & " Issue No: " & tmpIssueNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select * From PaymentMaster Where IsNull(PFlag,'') <> 'Delete' And (DrLedgerId = " & lblLedgerId.Text & " OR CrLedgerId = " & lblLedgerId.Text & ")"
        If obj.ExecuteScaler(sql_query) Then
            MsgBox("Ledger cannot be deleted because Payment Entry Found", MsgBoxStyle.Exclamation, "Delete Not Allowed")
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
        If checkRightsToEdit("Customers") = False Then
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


    Private Sub cmbActype_Enter(sender As Object, e As EventArgs) Handles cmbAcType.Enter, cmbAcEmailId.Enter
        sender.Show()
    End Sub

    Private Sub txtAcContactNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPhone.KeyPress, txtMobile.KeyPress, txtMobileNo2.KeyPress, txtLedgerCode.KeyPress, txtBeneficiaryName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If

        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub


    Private Sub FrmCustomerMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        autoCompleteTextbox(ds_Worker, txtLedgerName)
        autoCompleteTextbox(ds_Worker, txtAcContactPerson)

        loadtime()

        combofill_State(cmbstate, "select Remark1, GroupName From GroupMaster where GroupType='State' And BranchId = " & S_BranchId & " order by DispSrNo", "State")
        combofill(cmbcity, "select GroupId, GroupName From GroupMaster where GroupType='City' And BranchId = " & S_BranchId & " order by DispSrNo", "City")
        combofill(cmbcountry, "select GroupId, GroupName From GroupMaster where GroupType='Country' And BranchId = " & S_BranchId & " order by DispSrNo", "Country")
        combofill_AcType(cmbAcType, "select GroupId, GroupName From GroupMaster where GroupType='Ac/Type' And BranchId = " & S_BranchId & " order by DispSrNo", "Account Type")
        combofill_AcType(cmbAcEmailId, "select GroupId, GroupName From GroupMaster where GroupType='Skill' And BranchId = " & S_BranchId & " order by DispSrNo", "Account Type")
        combofill(cmbPromoSMS, "select GroupId, GroupName From GroupMaster where GroupType='Payment Type' And BranchId = " & S_BranchId & " order by DispSrNo", "Account Type")
        combofill(cmbTranSMS, "select GroupId, GroupName From GroupMaster where GroupType='Department' And BranchId = " & S_BranchId & " order by DispSrNo", "Account Type")
        combofill_Process(cmbProcess, "select ProcessId, ProcessNo, ProcessName From ProcessMaster where BranchId = " & S_BranchId & " order by ProcessNo", "Process Name")
        combofill_LedgerType(cmbLedgerType, "select LedgerTId, TypeName From LedgerTypes Where LedgerTId In (13,14,15,16)", "Ledger Type")
        combofill_LedgerType(cmbLedgerType, "select LedgerTId, TypeName From LedgerTypes Where LedgerTId In (13,14,15,16)", "Ledger Type")

        If S_CallingCustomerMaster = "SalesMaster" Then
            addClickTime()
        End If
        btnAdd.Focus()
    End Sub

    Private Sub txtLedgerName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLedgerName.KeyPress, txtPincode.KeyPress, txtPhone.KeyPress, txtPANNo.KeyPress, txtOpBal.KeyPress, txtMobile.KeyPress, txtMICRCode.KeyPress, txtLedgerName.KeyPress, txtLedgerCode.KeyPress, txtIFSCCode.KeyPress, txtGSTNo.KeyPress, txtFax.KeyPress, txtEMailId.KeyPress, txtBankName.KeyPress, txtBankAddress.KeyPress, txtBankAcNo.KeyPress, txtAdd2.KeyPress, txtAdd1.KeyPress, txtEMailId.KeyPress, txtAcContactPerson.KeyPress, txtAcContactNo.KeyPress, gcData.KeyPress, cmbTranSMS.KeyPress, cmbTaxation.KeyPress, cmbstate.KeyPress, cmbPromoSMS.KeyPress, cmbLedgerType.KeyPress, cmbDrCr.KeyPress, cmbProcess.KeyPress, cmbcountry.KeyPress, cmbcity.KeyPress, cmbAcType.KeyPress, txtDOL.KeyPress, txtDOJ.KeyPress, txtAcContactNo.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbcity_Enter(sender As Object, e As EventArgs) Handles cmbstate.Enter, cmbProcess.Enter, cmbLedgerType.Enter, cmbcountry.Enter, cmbcity.Enter, cmbAcEmailId.Enter, cmbPromoSMS.Enter, cmbTranSMS.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub cmbcity_GotFocus(sender As Object, e As EventArgs) Handles cmbstate.GotFocus, cmbProcess.GotFocus, cmbLedgerType.GotFocus, cmbcountry.GotFocus, cmbcity.GotFocus, cmbAcEmailId.GotFocus, cmbPromoSMS.GotFocus, cmbTranSMS.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.BackColor = Color.PaleGreen
    End Sub

    Private Sub cmbcity_Leave(sender As Object, e As EventArgs) Handles cmbstate.Leave, cmbProcess.Leave, cmbLedgerType.Leave, cmbcountry.Leave, cmbcity.Leave, cmbPromoSMS.Leave, cmbTranSMS.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.BackColor = Color.White
    End Sub

    Private Sub cmbstate_EditValueChanged(sender As Object, e As EventArgs) Handles cmbstate.EditValueChanged
        If UCase(cmbstate.EditValue) = UCase(S_State) Then
            cmbTaxation.Text = "SGST+CGST"
        Else
            cmbTaxation.Text = "IGST"
        End If
    End Sub

    Private Sub txtF_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtF_LedgerName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtF_LedgerName.Text & "%'")
        End If
    End Sub

    Private Sub txtF_MobileNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_MobileNo.TextChanged
        If gvData.Columns("MobileNo") IsNot Nothing Then
            gvData.Columns("MobileNo").FilterInfo = New ColumnFilterInfo("[MobileNo] LIKE '%" & txtF_MobileNo.Text & "%'")
        End If
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerifyGST.Click
        If UCase(S_FetchGstDetail) <> UCase("Capchat") Then
            If Trim(txtGSTNo.Text.Length) <> 15 Then
                XtraMessageBox.Show("Please Enter 15 digits Of GSTINNO", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtGSTNo.BorderColor = Color.Red
                txtGSTNo.Text = ""
                txtGSTNo.Focus()
                Exit Sub
            Else
                SplashScreenManager.CloseForm(False)
                SplashScreenManager.ShowForm(GetType(WaitForm1))
                SplashScreenManager.Default.SetWaitFormDescription("Fetch GST Detail")
                GstDetails = FetchGSTDetails(Trim(txtGSTNo.Text))
                If IsNothing(GstDetails) = False Then
                    FillGstDetail()
                End If
                SplashScreenManager.CloseForm()
            End If
        Else
            FrmHelpGSTVerify.ShowDialog()
        End If

    End Sub

    Public Sub FillGstDetail()
        If GstDetails("Fetch") = "Found" Then
            If GstDetails("GstStatus") = "Active" Then
                txtFax.Text = "Active"
            Else
                txtFax.Text = "Non-Active"
            End If
            txtLedgerName.Text = Trim(GstDetails("BusinessName"))
            txtGSTNo.Text = Trim(txtGSTNo.Text)
            Dim Address As String() = GstDetails("Address").Split(","c)
            txtAdd1.Text = Trim(Address(0) & "," & Address(1))
            txtAdd2.Text = Trim(Address(2) & "," & Address(3))
            cmbcity.Text = Trim(Address(Address.Length - 3))
            If cmbcity.Text = "" Then
                cmbcity.Text = Trim(Address(Address.Length - 2))
            End If
            If GstDetails.ContainsKey("State") = True Then
                cmbstate.Text = Trim(GstDetails("State"))
            Else
                cmbstate.Text = Trim(Address(Address.Length - 2))
            End If
            txtPincode.Text = Trim(Address(Address.Length - 1))
            cmbcountry.Text = "INDIA"
            txtPANNo.Text = Trim(GstDetails("GSTNo").Substring(2, 10))
            txtGSTNo.BorderColor = Color.Green
        End If
    End Sub
    Private Sub txtLedgerCode_Leave(sender As Object, e As EventArgs) Handles txtPincode.Leave, txtPhone.Leave, txtPANNo.Leave, txtOpBal.Leave, txtMobileNo2.Leave, txtMobile.Leave, txtMICRCode.Leave, txtLedgerName.Leave, txtLedgerCode.Leave, txtIFSCCode.Leave, txtGSTNo.Leave, txtEMailId.Leave, txtBeneficiaryName.Leave, txtBankName.Leave, txtBankAddress.Leave, txtBankAcNo.Leave, txtAdd2.Leave, txtAdd1.Leave, txtEMailId.Leave, txtAcContactPerson.Leave, txtAcContactNo.Leave, txtMobileNo2.Leave, cmbAcEmailId.Leave
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.White
            textBox.ForeColor = Color.Black
        Else
            sender.BackColor = Color.White
        End If
    End Sub

    Private Sub txtLedgerCode_GotFocus(sender As Object, e As EventArgs) Handles txtPincode.GotFocus, txtPhone.GotFocus, txtPANNo.GotFocus, txtOpBal.GotFocus, txtMobileNo2.GotFocus, txtMobile.GotFocus, txtMICRCode.GotFocus, txtLedgerName.GotFocus, txtLedgerCode.GotFocus, txtIFSCCode.GotFocus, txtGSTNo.GotFocus, txtEMailId.GotFocus, txtBeneficiaryName.GotFocus, txtBankName.GotFocus, txtBankAddress.GotFocus, txtBankAcNo.GotFocus, txtAdd2.GotFocus, txtAdd1.GotFocus, txtEMailId.GotFocus, txtAcContactPerson.GotFocus, txtAcContactNo.GotFocus, txtMobileNo2.GotFocus, cmbAcEmailId.GotFocus
        Dim textBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If textBox IsNot Nothing Then
            textBox.FillColor = Color.PaleGreen
            textBox.ForeColor = Color.Black
        Else
            sender.backcolor = Color.PaleGreen
        End If
    End Sub


    Private Sub txtGSTNo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtGSTNo.Validating
        If Trim(txtGSTNo.Text.Length) = 15 Then
            btnVerifyGST.Focus()
        End If
    End Sub

    Private Sub cmbLedgerType_Leave(sender As Object, e As EventArgs) Handles cmbstate.Leave, cmbLedgerType.Leave, cmbcountry.Leave, cmbcity.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.White
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub cmbLedgerType_GotFocus(sender As Object, e As EventArgs) Handles cmbstate.GotFocus, cmbLedgerType.GotFocus, cmbcountry.GotFocus, cmbcity.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.PaleGreen
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub btnVerifyPAN_Click(sender As Object, e As EventArgs) Handles btnVerifyPAN.Click
        If Trim(txtPANNo.Text.Length) <> 10 Then
            XtraMessageBox.Show("Please Enter 10 digits Of PANNO", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtPANNo.BorderColor = Color.Red
            txtPANNo.Focus()
            Exit Sub
        ElseIf Trim(cmbstate.GetColumnValue("Remark1")) = "" Then
            XtraMessageBox.Show("Please Select State", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbstate.Focus()
            cmbstate.Focus()
            Exit Sub
        Else
            'Dim stateCode As String = cmbstate.GetColumnValue("Remark1")
            'Dim Panno As String = Trim(stateCode & txtPANNo.Text & "1Z")
            'Dim checkLastDigit As String = GetGstLastDigit(Panno)
            'txtGSTNo.Text = Trim(Panno & checkLastDigit)
            'btnVerifyGST.PerformClick()
        End If
    End Sub

    Private Sub btnVerifyGST_GotFocus(sender As Object, e As EventArgs) Handles btnVerifyGST.GotFocus, btnVerifyPAN.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

    Private Sub btnVerifyGST_Leave(sender As Object, e As EventArgs) Handles btnVerifyGST.Leave, btnVerifyPAN.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub txtLedgerName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtLedgerName.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbCustType_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbTranSMS.KeyDown, cmbPromoSMS.KeyDown, cmbProcess.KeyDown
        If e.KeyCode = Keys.F3 Then
            Select Case sender.Name
                Case "cmbPromoSMS"
                    S_insert_GroupMaster("Payment Type", Trim(sender.text))
                    combofill(cmbPromoSMS, "select GroupId, GroupName From GroupMaster where GroupType='Payment Type' order by DispSrNo", "Item Category")
                    Exit Select
                Case "cmbTranSMS"
                    S_insert_GroupMaster("Department", Trim(sender.text))
                    combofill(cmbTranSMS, "select GroupId, GroupName From GroupMaster where GroupType='Department' order by DispSrNo", "Item Color")
                    Exit Select
                    'Case "cmbCustType"
                    '    S_insert_GroupMaster("Process Type", Trim(sender.text))
                    '    combofill(cmbCustType, "select GroupId, GroupName From GroupMaster where GroupType='Process Type' order by DispSrNo", "Unit")
                    '    Exit Select
            End Select
        End If
    End Sub


#End Region

End Class