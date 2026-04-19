Imports GarmentERP.Admisson.ms
Imports DevExpress.Xpf.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraSplashScreen

Public Class FrmHelpLedgerMaster

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmUserActivity
    'Date:22/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim point As Boolean = False

#End Region

#Region "Method"
    Public Sub comboFill(ByVal cmb As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal Headertext As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(qry, dscmb)
        cmb.Properties.DataSource = dscmb.Tables(0).DefaultView
        cmb.Properties.DisplayMember = "GroupName"
        cmb.Properties.ValueMember = "GroupName"
        cmb.Properties.PopulateColumns()
        cmb.Properties.Columns("GroupId").Visible = False
        cmb.Properties.Columns("GroupName").Caption = Headertext
    End Sub

    Public Sub autoCompleteTextbox(ByVal ds As DataSet, ByVal txtName As Guna.UI2.WinForms.Guna2TextBox)
        Dim collection As New AutoCompleteStringCollection()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            collection.Add(ds.Tables(0).Rows(i)(3))
        Next

        txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtName.AutoCompleteCustomSource = collection
    End Sub

    Public Sub gridfill()
        gcData.DataSource = Nothing
        Select Case S_HelpLedger
            Case "FrmSales_Barcode", "FrmCashBankTrans_Customer"
                gcData.DataSource = ds_Customer.Tables(0).DefaultView
                Me.Text = "Customer Information"
                Exit Select
            Case "FrmPurchaseMaster", "FrmCashBankTrans_Vendor"
                gcData.DataSource = ds_Vendor.Tables(0).DefaultView
                Me.Text = "Vendor Information"
                Exit Select
            Case "FrmAccountReport", "FrmDocument"
                ds.Clear()
                sql_query = "Select * From View_LedgerMaster Where  BranchId = " & S_BranchId
                obj.LoadData(sql_query, ds)
                gcData.DataSource = ds.Tables(0).DefaultView
                Me.Text = "Ledger Information"
                Exit Select
        End Select
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        RestoreLayout(gvData, S_HelpLedger)
    End Sub

    Public Sub AllClear()
        txtLedgercode.Clear()
        txtMobileno.Clear()
        txtLedgerName.Clear()
        cmbcity.EditValue = ""
        cmbstate.EditValue = ""
        txtGSTNo.Text = ""
        txtPinCode.Text = ""
        txtFax.Text = ""
        txtAdd1.Text = ""
        txtAdd2.Text = ""
        dtpBirthDate.Checked = False
        txtGSTNo.BorderColor = Color.White
    End Sub

    Public Function checkLedgerCode() As Boolean
        Dim existLedgerCode As String
        existLedgerCode = obj.ExecuteScaler("select LedgerCode from LedgerMaster where LedgerCode='" & Trim(txtLedgercode.Text) & "' And BranchId = " & S_BranchId)
        If Trim(txtLedgercode.Text) = existLedgerCode Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function checkMoNumber() As Boolean
        Dim existMobileno As String
        existMobileno = obj.ExecuteScaler("select MobileNo from LedgerMaster where MobileNo = " & Trim(txtMobileno.Text) & " And BranchId = " & S_BranchId)
        If Trim(txtMobileno.Text) = existMobileno Then
            Return True
        Else
            Return False
        End If
    End Function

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
            txtPinCode.Text = Trim(Address(Address.Length - 1))
            'txtPANNo.Text = Trim(GstDetails("GSTNo").Substring(2, 10))
            txtGSTNo.BorderColor = Color.Green
        End If
    End Sub

    Public Sub LedgerCreation(ByVal _LedgerTypeId As Integer)

        If txtLedgercode.Text = "" Then
            sql_query = "Select isNull(max(Cast(LedgerCode As Int)),0) + 1 From LedgerMaster Where PromoSMS <> 'ORINGNAL' And LedgerTId = " & Val(_LedgerTypeId) & " And ISNUMERIC(LedgerCode) = 1 AND BranchId = " & S_BranchId
            txtLedgercode.Text = obj.ExecuteScaler(sql_query)
        End If

        'Find Max Code
        sql_query = "Select isNull(max(Cast(Code As Int)),0) + 1 From LedgerMaster Where PromoSMS <> 'ORINGNAL' And BranchId = " & S_BranchId
        Dim tmpCode As Integer = obj.ExecuteScaler(sql_query)

        obj.Prepare("SP_InsertLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCode", DType.int, Val(tmpCode), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerCode", DType.varchar, Trim(txtLedgercode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerName", DType.nvarchar, Trim(txtLedgerName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerTId", DType.int, Val(_LedgerTypeId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress1", DType.nvarchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress2", DType.nvarchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.nvarchar, Trim(cmbcity.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPinCode", DType.varchar, Trim(txtPinCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.nvarchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.nvarchar, Trim(S_Country), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, Trim(txtMobileno.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, "", ParaDirection.input, True)
        If dtpBirthDate.Checked = True Then
            obj.AddCmdParameter("@InsBirthDate", DType.DateTime, Format(dtpBirthDate.Value, S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCustType", DType.nvarchar, Val(2), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo2", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBeneficiaryName", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcType", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIFSCCode", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMICRCode", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankName", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAddress", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactPerson", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcEmailId", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSTNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPANNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxation", DType.varchar, cmbTaxation.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurrUsr", DType.nvarchar, loggedUser, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountryCode", DType.varchar, "+91", ParaDirection.input, True)
        obj.ExecuteCommand()

        setvalue_Insert(txtLedgercode.Text)
    End Sub
#End Region

#Region "Funcation"
    Public Sub setvalue()
        Select Case S_HelpLedger
            Case "FrmSales_Barcode"
                FrmSales_Barcode.lblLedgerId.Text = "" & gvData.GetFocusedRowCellValue("LedgerId")
                FrmSales_Barcode.txtLedgerName.Text = "" & gvData.GetFocusedRowCellValue("LedgerName")
                FrmSales_Barcode.txtAdd.Text = "Code:- " & gvData.GetFocusedRowCellValue("LedgerCode") & ", " _
                    & "  State:- " & gvData.GetFocusedRowCellValue("State") & " " _
                    & vbCrLf & "MobileNo:- " & gvData.GetFocusedRowCellValue("MobileNo")

                FrmSales_Barcode.lblTaxtion.Text = gvData.GetFocusedRowCellValue("Taxation")
                FrmSales_Barcode.lblMobileNo.Text = gvData.GetFocusedRowCellValue("MobileNo")
                Me.Close()
                Exit Select
            Case "FrmDocument"
                FrmDocument.txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
                FrmDocument.lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
                FrmDocument.txtcode.Text = gvData.GetFocusedRowCellValue("Code")
                Me.Close()
                Exit Select
            Case "FrmAccountReport"
                FrmAccountReport.lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
                FrmAccountReport.txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
                FrmAccountReport.lblLederName.Text = gvData.GetFocusedRowCellValue("LedgerName")
                FrmAccountReport.lblLedgerTId.Text = gvData.GetFocusedRowCellValue("LedgerTId")
                FrmAccountReport.btnRefresh.Focus()
                FrmAccountReport.btnRefresh.PerformClick()
                Me.Close()
                Exit Select
            Case "FrmPurchaseMaster"
                FrmPurchaseMaster.cmbLedgerName.EditValue = gvData.GetFocusedRowCellValue("LedgerId")
                FrmPurchaseMaster.txtAdd.Text = "" & Trim(gvData.GetFocusedRowCellValue("Add1")) & " " _
                         & Trim(gvData.GetFocusedRowCellValue("Add2")) & " " _
                         & Trim(gvData.GetFocusedRowCellValue("City")) & "," & Trim(gvData.GetFocusedRowCellValue("State"))
                FrmPurchaseMaster.lblTaxtion.Text = cmbTaxation.Text
                FrmPurchaseMaster.lblMobileNo.Text = ""
                FrmPurchaseMaster.lblMobileNo.Text = "Mob :-" & gvData.GetFocusedRowCellValue("MobileNo")
                FrmPurchaseMaster.lblGSTNo.Text = "GST No :-" & gvData.GetFocusedRowCellValue("GSTNo")
                Me.Close()
                Exit Select
            Case "FrmCashBankTrans_Customer", "FrmCashBankTrans_Vendor"
                FrmCashBankTrans.lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
                FrmCashBankTrans.txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
                Exit Select
        End Select

    End Sub

    Public Sub setvalue_Insert(ByVal LedgerCode As String)
        Select Case S_HelpLedger
            Case "FrmSales_Barcode"
                LoadCustomer()
                Dim dr As DataRow() = ds_Customer.Tables(0).Select("LedgerCode = '" & Trim(LedgerCode) & "'")
                Dim LedgerId As Integer = dr(0)("LedgerId")
                FrmSales_Barcode.lblLedgerId.Text = LedgerId
                FrmSales_Barcode.txtLedgerName.Text = Trim(txtLedgerName.Text)
                FrmSales_Barcode.txtAdd.Text = "Code:- " & Trim(LedgerCode) & ", " _
                    & "  State:- " & Trim(cmbstate.Text) & " " _
                    & vbCrLf & "MobileNo:- " & Trim(txtMobileno.Text)

                FrmSales_Barcode.txtAdd.Text = "" & Trim(txtAdd1.Text) & " " _
                         & Trim(txtAdd2.Text) & " " _
                         & Trim(cmbcity.Text) & "," & Trim(cmbstate.Text)
                FrmSales_Barcode.lblTaxtion.Text = cmbTaxation.Text
                FrmSales_Barcode.lblMobileNo.Text = Trim(txtMobileno.Text)
                Me.Close()
                Exit Select
            Case "FrmPurchaseMaster"
                Loadvendor()
                Dim dr As DataRow() = ds_Vendor.Tables(0).Select("LedgerCode = " & LedgerCode)
                Dim LedgerId As Integer = dr(0)("LedgerId")
                FrmPurchaseMaster.cmbLedgerName.Properties.DataSource = ds_Vendor.Tables(0).DefaultView
                FrmPurchaseMaster.cmbLedgerName.EditValue = LedgerId
                FrmPurchaseMaster.dtpBillDate.Focus()
                Me.Close()
                Exit Select
            Case "FrmSales_BarcodeSalesMen"
                FrmSales_Barcode.cmbSP.Text = Trim(txtLedgerName.Text)
                Me.Close()
                Exit Select
        End Select
    End Sub
#End Region

#Region "Events"
    Private Sub FrmHelpLedgerMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbcity.Text = S_City
        cmbstate.EditValue = S_State

        Select Case UCase(S_HelpLedgerMasterFocus)
            Case "CODE"
                txtLedgercode.Focus()
                Exit Select
            Case "LEDGERNAME"
                txtLedgerName.Focus()
                Exit Select
            Case "MOBILENO"
                txtMobileno.Focus()
                Exit Select
            Case Else
                txtLedgerName.Focus()
                Exit Select
        End Select

    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Select Case S_HelpLedger
            Case "FrmSales_Barcode"
                LoadCustomer()
                Exit Select
            Case "FrmPurchaseMaster"
                Loadvendor()
                Exit Select
            Case "FrmSales_BarcodeSalesMen"

                Exit Select
        End Select
        gridfill()
    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If gvData.RowCount > 0 Then
            setvalue()
        End If
    End Sub

    Private Sub gVDetail_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        setvalue()
    End Sub

    Private Sub gvData_KeyDown(sender As Object, e As KeyEventArgs) Handles gvData.KeyDown
        If e.KeyCode = Keys.Enter Then
            If gvData.SelectedRowsCount = 1 Then
                setvalue()
            End If
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, S_HelpLedger, Me)
    End Sub

    Private Sub txtLedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtMobileno.TextChanged, txtLedgerName.TextChanged, txtLedgercode.TextChanged
        If gvData.Columns.Count > 0 Then
            gvData.Columns("LedgerCode").FilterInfo = New ColumnFilterInfo("[LedgerCode] Like '%" & txtLedgercode.Text & "%'")
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] Like '%" & txtLedgerName.Text & "%'")
            gvData.Columns("MobileNo").FilterInfo = New ColumnFilterInfo("[MobileNo] Like '%" & txtMobileno.Text & "%'")
        End If
    End Sub

    Private Sub FrmHelpLedgerMaster_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        AllClear()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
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

        If txtMobileno.Text.Length > 0 Then
            If txtMobileno.Text.Length <> 10 Then
                XtraMessageBox.Show("Please Enter 10 Digit MobileNo", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtMobileno.Focus()
                Exit Sub
            End If
        End If

        If txtLedgercode.Text <> "" Then
            If checkLedgerCode() = True Then
                MsgBox("Ledger Code Already Exists, Please Specify Another One", MsgBoxStyle.Critical)
                txtLedgercode.Focus()
                Exit Sub
            End If
        End If

        If S_DupMoAllow = "No" Then
            If checkMoNumber() = True Then
                MsgBox("Duplicate Mobilee Number Not Allow", MsgBoxStyle.Critical)
                txtMobileno.Focus()
                Exit Sub
            End If
        End If

        Dim ds As DialogResult
        ds = MsgBox("Sure To Create New Ledger", MessageBoxButtons.YesNo)
        If ds = DialogResult.Yes Then
            Select Case S_HelpLedger
                Case "FrmSales_Barcode"
                    LedgerCreation(2)
                    Exit Select
                Case "FrmPurchaseMaster"
                    LedgerCreation(1)
                    Exit Select
                Case "FrmSales_BarcodeSalesMen"
                    LedgerCreation(13)
                    Exit Select
            End Select
        End If

    End Sub

    Private Sub btnVerifyGST_Click(sender As Object, e As EventArgs) Handles btnVerifyGST.Click
        If UCase(S_FetchGstDetail) <> UCase("Capchat") Then
            If Trim(txtGSTNo.Text.Length) <> 15 Then
                XtraMessageBox.Show("Please Enter 15 digits Of GSTINNO", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtGSTNo.BorderColor = Color.Red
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
                btnAdd.Focus()
                SplashScreenManager.CloseForm()
            End If
        Else
            FrmHelpGSTVerify.ShowDialog()
        End If
    End Sub

    Private Sub txtMobileNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMobileno.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = ""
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

    Private Sub txtGSTNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMobileno.KeyPress, txtLedgerName.KeyPress, txtLedgercode.KeyPress, txtGSTNo.KeyPress, txtFax.KeyPress, txtAdd2.KeyPress, txtAdd1.KeyPress, dtpBirthDate.KeyPress, cmbstate.KeyPress, cmbcity.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub


    Private Sub FrmHelpLedgerMaster_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'Select Case S_HelpLedger
        '    Case "FrmSales_Barcode", "FrmCashBankTrans_Customer"
        '        autoCompleteTextbox(ds_Customer, txtLedgerName)
        '        Exit Select
        '    Case "FrmPurchaseMaster", "FrmCashBankTrans_Vendor"
        '        autoCompleteTextbox(ds_Vendor, txtLedgerName)
        '        Exit Select
        'End Select

        gridfill()
        comboFill(cmbstate, "select GroupId, GroupName From GroupMaster where GroupType='State' And BranchId = " & S_BranchId & " order by DispSrNo", "State")
        comboFill(cmbcity, "select GroupId, GroupName From GroupMaster where GroupType='City' And BranchId = " & S_BranchId & " order by DispSrNo", "City")

        Select Case S_HelpLedgerMasterFocus
            Case "Code"
                txtLedgercode.Focus()
                Exit Select
            Case "LedgerName"
                txtLedgerName.Focus()
                Exit Select
            Case "MobileNo"
                txtMobileno.Focus()
                Exit Select
            Case Else
                txtLedgerName.Focus()
                Exit Select
        End Select
    End Sub

    Private Sub btnRefresh_GotFocus(sender As Object, e As EventArgs) Handles btnVerifyGST.GotFocus, btnRefresh.GotFocus, btnOk.GotFocus, btnAdd.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

    Private Sub btnRefresh_Leave(sender As Object, e As EventArgs) Handles btnVerifyGST.Leave, btnRefresh.Leave, btnOk.Leave, btnAdd.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub txtLedgercode_Leave(sender As Object, e As EventArgs) Handles txtLedgercode.Leave, txtAdd2.Leave, txtAdd1.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtLedgerName_Leave(sender As Object, e As EventArgs) Handles txtLedgerName.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.White
        txt.ForeColor = Color.Black
        If UCase(S_HelpLedgerMasterFocus) = UCase("MobileNo") Then
            btnAdd.Focus()
        End If
    End Sub

    Private Sub txtMobileNo_Leave(sender As Object, e As EventArgs) Handles txtMobileno.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.White
        txt.ForeColor = Color.Black
        If UCase(S_HelpLedgerMasterFocus) = UCase("MobileNo") Then
            txtLedgerName.Focus()
        End If
    End Sub

    Private Sub txtLedgercode_GotFocus(sender As Object, e As EventArgs) Handles txtMobileno.GotFocus, txtLedgerName.GotFocus, txtLedgercode.GotFocus, txtAdd2.GotFocus, txtAdd1.GotFocus
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbcity_Leave(sender As Object, e As EventArgs) Handles cmbstate.Leave, cmbcity.Leave
        sender.backcolor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbcity_GotFocus(sender As Object, e As EventArgs) Handles cmbstate.GotFocus, cmbcity.GotFocus
        sender.backcolor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbstate_EditValueChanged(sender As Object, e As EventArgs) Handles cmbstate.EditValueChanged
        If cmbstate.EditValue = S_State Then
            cmbTaxation.Text = "SGST+CGST"
        Else
            cmbTaxation.Text = "IGST"
        End If
    End Sub

    Private Sub cmbstate_TextChanged(sender As Object, e As EventArgs) Handles cmbstate.TextChanged
        If cmbstate.EditValue = S_State Then
            cmbTaxation.Text = "SGST+CGST"
        Else
            cmbTaxation.Text = "IGST"
        End If
    End Sub

    Private Sub txtLedgerName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMobileno.KeyDown, txtLedgerName.KeyDown
        Select Case e.KeyCode
            Case Keys.Down
                gvData.Focus()
                gvData.FocusedRowHandle = 0
                Exit Select
        End Select
    End Sub

#End Region
End Class