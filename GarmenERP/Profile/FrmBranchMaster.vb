Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen

Public Class FrmBranchMaster

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmBranchMaster
    'Date:22/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim _branchId As Integer

#End Region

#Region "Methods"

    Public Sub combofill()
        Dim dscmb As New Data.DataSet
        sql_query = "select CId,CName From CompanyMaster"
        obj.LoadData(sql_query, dscmb)
        cmbCompany.Properties.DataSource = dscmb.Tables(0)
        cmbCompany.Properties.DisplayMember = "CName"
        cmbCompany.Properties.ValueMember = "CId"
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

    Public Sub combofill_All(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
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
    Public Sub formatGrid()
        gvData.Columns("BCode").Caption = "Branch Code"
        gvData.Columns("BranchName").Caption = "Branch Name"
        gvData.Columns("Add1").Caption = "Address"
    End Sub

    Public Sub filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblBranchId.Text = gvData.GetFocusedRowCellValue("BranchId")
        txtBCode.Text = gvData.GetFocusedRowCellValue("BCode")
        txtBranchName.Text = gvData.GetFocusedRowCellValue("BranchName")
        txtAdd1.Text = gvData.GetFocusedRowCellValue("Add1")
        txtAdd2.Text = gvData.GetFocusedRowCellValue("Add2")
        cmbCompany.EditValue = gvData.GetFocusedRowCellValue("CName")
        cmbCompany.EditValue = gvData.GetFocusedRowCellValue("CId")
        cmbcity.Text = gvData.GetFocusedRowCellValue("City")
        cmbstate.Text = gvData.GetFocusedRowCellValue("State")
        txtPincode.Text = gvData.GetFocusedRowCellValue("Pincode")
        cmbcountry.Text = gvData.GetFocusedRowCellValue("Country")
        txtGSTNo.Text = gvData.GetFocusedRowCellValue("GSTTinNo")
        txtPANNo.Text = gvData.GetFocusedRowCellValue("PANNo")
        txtPhone.Text = gvData.GetFocusedRowCellValue("PhNo")
        txtFax.Text = gvData.GetFocusedRowCellValue("FaxNo")
        txtEMailId.Text = gvData.GetFocusedRowCellValue("EMail")
        txtAuthSign.Text = gvData.GetFocusedRowCellValue("AuthSign")
        txtAuthDesig.Text = gvData.GetFocusedRowCellValue("AuthDesig")
        txtECCNo.Text = gvData.GetFocusedRowCellValue("ECCNo")
        txtTC1.Text = gvData.GetFocusedRowCellValue("TC1")
        txtTC2.Text = gvData.GetFocusedRowCellValue("TC2")
        txtTC3.Text = gvData.GetFocusedRowCellValue("TC3")
        txtTC4.Text = gvData.GetFocusedRowCellValue("TC4")
        txtTC5.Text = gvData.GetFocusedRowCellValue("TC5")
        txtBankName.Text = gvData.GetFocusedRowCellValue("BankName")
        txtBankAcNo.Text = gvData.GetFocusedRowCellValue("BankAcNo")
        txtBranchCode.Text = gvData.GetFocusedRowCellValue("BranchCode")
        txtIFSCCode.Text = gvData.GetFocusedRowCellValue("IFSCCode")

        Dim dsuser As New Data.DataSet
        sql_query = "Select * From UserMaster Where UserType = 'Branch' And BranchId = " & Val(lblBranchId.Text)
        obj.LoadData(sql_query, dsuser)
        If dsuser.Tables(0).Rows.Count = 1 Then
            lbluserId.Text = dsuser.Tables(0).Rows(0)("UserId")
            txtUsername.Text = dsuser.Tables(0).Rows(0)("UserName")
            txtPwd.Text = dsuser.Tables(0).Rows(0)("UserPwd")
            txtCPwd.Text = dsuser.Tables(0).Rows(0)("UserPwd")
        End If

        sql_query = "select  ImageLogo From BranchMaster where BranchId=" & lblBranchId.Text
        Dim Branchimg As Object = obj.ExecuteScaler(sql_query)

        If IsDBNull(Branchimg) = False Then
            Dim img() As Byte
            img = CType(Branchimg, Byte())
            Dim strame As New MemoryStream(img)
            Dim bip As New Bitmap(strame)
            strame.Close()
            pbImg1.Image = bip
        Else
            txtImgPath1.Text = ""
            pbImg1.Image = Nothing
        End If

    End Sub


    Public Sub gridfill()
        ds.Clear()

        If loggedUserId = 1 Then
            sql_query = "Select * From  View_BranchMaster Order By BranchName"
        Else
            sql_query = "Select * From  View_BranchMaster where BranchId =" & S_BranchId & "Order By BranchName"
        End If
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("BranchName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("BranchName").SummaryItem.DisplayFormat = "Total: {0}"

        formatGrid()
        RestoreLayout(gvData, "BranchProfile")

    End Sub

#End Region

#Region "Methods"

    Public Sub insert()
        obj.Prepare("SP_insertBranchMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsBCode", DType.varchar, Trim(txtBCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchName", DType.varchar, Trim(txtBranchName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAdd1", DType.varchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAdd2", DType.varchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.varchar, Trim(cmbcity.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.varchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPincode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.varchar, Trim(cmbcountry.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhNo", DType.varchar, Trim(txtPhone.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPANNo", DType.varchar, Trim(txtPANNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsECCNo", DType.varchar, Trim(txtECCNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSTTinNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankName", DType.varchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchCode", DType.varchar, Trim(txtBranchCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTC1", DType.nvarchar, Trim(txtTC1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTC2", DType.nvarchar, Trim(txtTC2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTC3", DType.nvarchar, Trim(txtTC3.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTC4", DType.nvarchar, Trim(txtTC4.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTC5", DType.nvarchar, Trim(txtTC5.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAuthSign", DType.varchar, Trim(txtAuthSign.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAuthDesig", DType.varchar, Trim(txtAuthDesig.Text), ParaDirection.input, True)
        If IsNothing(pbImg1.Image) = True Then
            obj.AddCmdParameter("@InsImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@imageLogo", DType.img, DBNull.Value, ParaDirection.input, True)
        Else
            getImage(Trim(txtImgPath1.Text))
            obj.AddCmdParameter("@InsImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@imageLogo", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsCId", DType.int, cmbCompany.EditValue, ParaDirection.input, True)
        obj.ExecuteCommand()

        sql_query = "select max(BranchId) From BranchMaster"
        _branchId = obj.ExecuteScaler(sql_query)

        InsertBranchSettings(Val(_branchId)) 'inset Branch Setting
        InsertUser(Val(_branchId)) 'insert usermaster
    End Sub

    Public Sub edit()
        ' Fetch the current image from the database based on BranchId
        sql_query = "select ImageLogo From BranchMaster where BranchId=" & lblBranchId.Text
        Dim Branchimg As Object = obj.ExecuteScaler(sql_query)
        ' Prepare the stored procedure
        obj.Prepare("SP_UpdateBranchMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@upBranchId", DType.int, Val(lblBranchId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBCode", DType.varchar, Trim(txtBCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBranchName", DType.varchar, Trim(txtBranchName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAdd1", DType.varchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAdd2", DType.varchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upCity", DType.varchar, Trim(cmbcity.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upState", DType.varchar, Trim(cmbstate.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upPincode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upCountry", DType.varchar, Trim(cmbcountry.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upPhNo", DType.varchar, Trim(txtPhone.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upEMail", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upPANNo", DType.varchar, Trim(txtPANNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upECCNo", DType.varchar, Trim(txtECCNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upGSTTinNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBankName", DType.varchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBranchCode", DType.varchar, Trim(txtBranchCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upIFSCCode", DType.varchar, Trim(txtIFSCCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC1", DType.nvarchar, Trim(txtTC1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC2", DType.nvarchar, Trim(txtTC2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC3", DType.nvarchar, Trim(txtTC3.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC4", DType.nvarchar, Trim(txtTC4.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC5", DType.nvarchar, Trim(txtTC5.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAuthSign", DType.varchar, Trim(txtAuthSign.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAuthDesig", DType.varchar, Trim(txtAuthDesig.Text), ParaDirection.input, True)
        If IsNothing(pbImg1.Image) = True Then
            obj.AddCmdParameter("@upImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@upimageLogo", DType.img, DBNull.Value, ParaDirection.input, True)
        ElseIf Trim(txtImgPath1.Text) = "" Then
            obj.AddCmdParameter("@upImagePath", DType.varchar, gvData.GetFocusedRowCellValue("ImagePath"), ParaDirection.input, True)
            obj.AddCmdParameter("@upimageLogo", DType.img, Branchimg, ParaDirection.input, True)
        Else
            ' If an image file path is provided, read the image
            getImage(Trim(txtImgPath1.Text))
            obj.AddCmdParameter("@upImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@upimageLogo", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@upCId", DType.int, cmbCompany.EditValue, ParaDirection.input, True)
        obj.ExecuteCommand()

        edituser()
        globalparameters()
    End Sub

    Public Sub InsertBranchSettings(BranchId As Integer)
        ' insert Settings
        sql_query = "insert into Settings (SettingName, SettingValue, IsActive , BranchId, CId) " _
                   & " Select  SettingName, SettingValue, 'True', " & BranchId & " , " & cmbCompany.EditValue & " From Settings Where BranchId = 1"
        obj.ExecuteScaler(sql_query)

        'Inset GroupMaster
        sql_query = "insert into GroupMaster (GroupType, GroupName, Remark1, Remark2, DispSrNo, BranchId, CId, IsActive, URights) " _
                    & " Select GroupType, GroupName, Remark1, Remark2, DispSrNo, " & BranchId & "," & cmbCompany.EditValue & " , IsActive, URights From GroupMaster Where BranchId = 1"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub InsertUserSettings(BranchId As Integer) 'insert Form Rights
        Dim MUserId As Integer
        sql_query = "Select Max(UserId) From UserMaster"
        MUserId = obj.ExecuteScaler(sql_query)

        If MUserId > 0 Then
            sql_query = "insert into UserRightsMaster (UserId, PageViewId, AllowAccess, NewRecord, ModifyRecord, DeleteRecord, BranchId) " _
                         & " Select " & MUserId & ", PageViewId, 'True', 'True' ,'True','True'," & BranchId & "  From UserRightsMaster where BranchId = 1"
            obj.ExecuteScaler(sql_query)

            'Inset FildSetting
            sql_query = "insert into FieldSettings ( FormName, TextBoxName, FiledName, FiledText, DefaultText, TabStop, Visible, Enable, Readonly, Remark, UserId, BranchId) " _
                        & " Select FormName, TextBoxName, FiledName, FiledText, DefaultText, TabStop, Visible, Enable, Readonly, Remark, " & MUserId & "," & BranchId & " From FieldSettings Where UserId = 1"
            obj.ExecuteScaler(sql_query)

            sql_query = "Insert Into UserWiseAllocated (RightsName, UserId, BranchId) " _
                      & " Values('UserWise Branch'," & MUserId & "," & BranchId & ") "
            obj.ExeQueryExecute(sql_query)
        Else
            MsgBox("Some Probleam To Make Userrights", MsgBoxStyle.Information)
        End If
    End Sub

    Public Sub InsertUser(BranchId As Integer)
        obj.Prepare("SP_insertBranchuser", SpType.StoredProcedure)
        obj.AddCmdParameter("@insUserName", DType.varchar, Trim(txtUsername.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@insUserPwd", DType.varchar, Trim(txtPwd.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@insBranchId", DType.int, BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, cmbCompany.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@InsActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsOTP", DType.Bit, "False", ParaDirection.input, True)
        obj.AddCmdParameter("@InsUserType", DType.varchar, "Branch", ParaDirection.input, True)
        obj.ExecuteCommand()

        InsertUserSettings(Val(_branchId))
    End Sub

    Public Sub edituser()
        obj.Prepare("SP_updateBranchuser", SpType.StoredProcedure)
        obj.AddCmdParameter("@upUserId", DType.int, lbluserId.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@upUserName", DType.varchar, Trim(txtUsername.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upUserPwd", DType.varchar, Trim(txtPwd.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBranchId", DType.int, lblBranchId.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@upCId", DType.int, cmbCompany.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@upActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@upIsOTP", DType.Bit, "False", ParaDirection.input, True)
        obj.AddCmdParameter("@upUserType", DType.varchar, "Branch", ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Delete From BranchMaster where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From UserMaster where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From Settings where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From UserRightsMaster where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From GroupMaster where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From FieldSettings where BranchId =" & lblBranchId.Text
        obj.ExecuteScaler(sql_query)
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

#End Region

#Region "Funcation"
    Public Sub allClear()
        txtBCode.Text = ""
        txtBranchName.Text = ""
        txtAdd1.Text = ""
        txtAdd2.Text = ""
        cmbcity.EditValue = ""
        cmbstate.EditValue = ""
        txtPincode.Text = ""
        cmbcountry.EditValue = ""
        txtGSTNo.Text = ""
        txtPANNo.Text = ""
        txtPhone.Text = ""
        txtFax.Text = ""
        txtEMailId.Text = ""
        txtAuthSign.Text = ""
        txtAuthDesig.Text = ""
        txtECCNo.Text = ""
        txtUsername.Text = ""
        txtPwd.Text = ""
        txtCPwd.Text = ""
        txtTC1.Text = ""
        txtTC2.Text = ""
        txtTC3.Text = ""
        txtTC4.Text = ""
        txtTC5.Text = ""
        txtBankName.Text = ""
        txtBankAcNo.Text = ""
        txtBranchCode.Text = ""
        txtIFSCCode.Text = ""
        txtImgPath1.Text = ""
        pbImg1.Image = Nothing
        cmbCompany.EditValue = 0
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

        txtBranchName.Focus()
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
        filldata()
        txtBCode.Focus()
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
        allClear()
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
        allClear()
    End Sub

    Public Sub cancelClickTime()
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnAdd.Focus()
        btnEdit.Enabled = True
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCansel.Enabled = False
        btnClose.Enabled = True
        allClear()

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

#Region "Events"
    Private Sub FrmBranchMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
        combofill()
        combofill_State(cmbstate, "select Remark1, GroupName From GroupMaster where GroupType='State' And BranchId = " & S_BranchId & " order by DispSrNo", "State")
        combofill_All(cmbcity, "select GroupId, GroupName From GroupMaster where GroupType='City' And BranchId = " & S_BranchId & " order by DispSrNo", "City")
        combofill_All(cmbcountry, "select GroupId, GroupName From GroupMaster where GroupType='Country' And BranchId = " & S_BranchId & " order by DispSrNo", "Country")

        Select Case S_CallingBranchMaster
            Case "UpdateBranch"
                gvData.FocusedRowHandle = 0
                editClickTime()
                Exit Select
        End Select
    End Sub

    Private Sub gcData_Click(sender As Object, e As EventArgs) Handles gcData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        filldata()

        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub

    Private Sub gcData_DoubleClick(sender As Object, e As EventArgs) Handles gcData.DoubleClick
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub cmbCity_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Branch Profile") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Add Branch", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        addClickTime()

        sql_query = "select IsNull(Max(BCode),0) + 1 from BranchMaster"
        txtBCode.Text = Trim(obj.ExecuteScaler(sql_query))
    End Sub


    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Branch Profile") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Edit Branch ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtBCode.Text) = "" Then
            MsgBox("Please Specify Company Code", MsgBoxStyle.Information)
            txtBCode.Focus()
            Exit Sub
        End If

        If Trim(txtBranchName.Text) = "" Then
            MsgBox("Please Specify Company Name", MsgBoxStyle.Information)
            txtBranchName.Focus()
            Exit Sub
        End If

        If Trim(txtPwd.Text) <> txtCPwd.Text Then
            MsgBox("Password Mismatch", MsgBoxStyle.Information)
            txtPwd.Focus()
            Exit Sub
        End If

        If Trim(txtUsername.Text) = "" Then
            MsgBox("Please Specify User Name", MsgBoxStyle.Information)
            txtUsername.Focus()
            Exit Sub
        End If

        If cmbCompany.EditValue = -1 Then
            MsgBox("Please Specify Company Name", MsgBoxStyle.Information)
            cmbCompany.Focus()
            Exit Sub
        End If

        If txtECCNo.SelectedIndex = -1 Then
            MsgBox("Please Select Sales GST?", MsgBoxStyle.Information)
            txtECCNo.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            edit()
        End If
        saveClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Branch Profile") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Delete Branch ", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'del()
        deleteClickTime()
    End Sub

    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCansel.Click
        cancelClickTime()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    'Private Sub txtImgPath1_DoubleClick(sender As System.Object, e As System.EventArgs) Handles txtImgPath1.DoubleClick
    '    txtImgPath1.Text = M_getImagePath(Me)
    '    pbImg1.ImageLocation = txtImgPath1.Text
    'End Sub

    Private Sub txtImgPath1_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles txtImgPath1.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                txtImgPath1.Text = M_getImagePath(Me)
                pbImg1.ImageLocation = txtImgPath1.Text
                Exit Select
            Case Keys.Delete
                Dim dmsg As DialogResult
                dmsg = MsgBox("sure to Remove Image", MsgBoxStyle.Information)
                If dmsg = Windows.Forms.DialogResult.Yes Then
                    txtImgPath1.Text = ""
                    pbImg1.Image = Nothing
                End If
                Exit Select
        End Select
    End Sub

    Private Sub btnremove_Click(sender As Object, e As EventArgs) Handles btnremove.Click
        Dim dmsg As DialogResult
        dmsg = MsgBox("sure to Remove Image", MsgBoxStyle.YesNo)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            txtImgPath1.Text = ""
            pbImg1.Image = Nothing
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "BranchProfile", Me)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub cmbcompany_Enter(sender As Object, e As EventArgs)
        cmbCompany.ShowPopup()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub btnCansel_Click_1(sender As Object, e As EventArgs) Handles btnCansel.Click
        cancelClickTime()
    End Sub

    Private Sub txtPincode_KeyPress(sender As Object, e As KeyPressEventArgs)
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

    Private Sub FrmBranchMaster_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If Control.ModifierKeys = Keys.Control Then
            Select Case e.KeyCode
                Case Keys.A
                    If XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName) = "Added" Then
                        btnAdd.Visible = True
                    End If
                    Exit Select
                Case Keys.A
                    If XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName) = "Deleted" Then
                        btnDelete.Visible = True
                    End If
                    Exit Select
            End Select
        End If
    End Sub

    Private Sub txtCPwd_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtCPwd.Validating
        If Trim(txtPwd.Text) = "" Then
            MsgBox("First Enter Password", MsgBoxStyle.Information)
            txtCPwd.Text = ""
            txtPwd.Focus()
            Exit Sub
        End If

        If Trim(txtCPwd.Text) = "" Then
            txtPwd.Text = ""
            Exit Sub
        End If

        If Trim(txtPwd.Text) <> txtCPwd.Text Then
            MsgBox("Password Mismatch", MsgBoxStyle.Information)
            txtCPwd.Text = ""
            txtCPwd.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub gcData_KeyDown(sender As Object, e As KeyEventArgs) Handles gcData.KeyDown
        If Keys.Delete Then
            Dim tmptype As String = XtraInputBox.Show("Enter Branch Name", "Branch Settings", "")
            Select Case tmptype
                Case "ADDNEWBRANCH"
                    btnAdd.Visible = True
                    btnDelete.Visible = True
                    Exit Select
            End Select
        End If
    End Sub

    Private Sub txtBCode_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave, txtTC5.Leave, txtTC4.Leave, txtTC3.Leave, txtTC2.Leave, txtTC1.Leave, txtPwd.Leave, txtPincode.Leave, txtPhone.Leave, txtIFSCCode.Leave, txtGSTNo.Leave, txtFax.Leave, txtEMailId.Leave, txtCPwd.Leave, txtBranchName.Leave, txtBranchCode.Leave, txtBCode.Leave, txtBankName.Leave, txtBankAcNo.Leave, txtAuthSign.Leave, txtAdd2.Leave, txtAdd1.Leave, Guna2TextBox1.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtBCode_GotFocus(sender As Object, e As EventArgs) Handles txtUsername.GotFocus, txtTC5.GotFocus, txtTC4.GotFocus, txtTC3.GotFocus, txtTC2.GotFocus, txtTC1.GotFocus, txtPwd.GotFocus, txtPincode.GotFocus, txtPhone.GotFocus, txtIFSCCode.GotFocus, txtGSTNo.GotFocus, txtFax.GotFocus, txtEMailId.GotFocus, txtCPwd.GotFocus, txtBranchName.GotFocus, txtBranchCode.GotFocus, txtBCode.GotFocus, txtBankName.GotFocus, txtBankAcNo.GotFocus, txtAuthSign.GotFocus, txtAdd2.GotFocus, txtAdd1.GotFocus, Guna2TextBox1.GotFocus
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbcountry_Leave(sender As Object, e As EventArgs) Handles cmbstate.Leave, cmbcountry.Leave, cmbCompany.Leave, cmbcity.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.White
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub cmbcountry_GotFocus(sender As Object, e As EventArgs) Handles cmbstate.GotFocus, cmbcountry.GotFocus, cmbCompany.GotFocus, cmbcity.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.PaleGreen
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub txtECCNo_Leave(sender As Object, e As EventArgs) Handles txtECCNo.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtECCNo_GotFocus(sender As Object, e As EventArgs) Handles txtECCNo.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub btnRefresh_GotFocus(sender As Object, e As EventArgs) Handles btnVerifyGST.GotFocus, btnVerifyPAN.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

    Private Sub btnRefresh_Leave(sender As Object, e As EventArgs) Handles btnVerifyGST.Leave, btnVerifyPAN.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub btnVerifyGST_Click(sender As Object, e As EventArgs) Handles btnVerifyGST.Click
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
            txtBranchName.Text = Trim(GstDetails("BusinessName"))
            txtGSTNo.Text = Trim(txtGSTNo.Text)
            Dim Address As String() = GstDetails("Address").Split(","c)
            txtAdd1.Text = Trim(Address(0) & "," & Address(1))
            txtAdd2.Text = Trim(Address(2) & "," & Address(3))
            cmbcity.Text = Trim(Address(Address.Length - 3))
            If GstDetails.ContainsKey("State") = True Then
                cmbstate.Text = Trim(GstDetails("State"))
            Else
                cmbstate.Text = Trim(Address(Address.Length - 2))
            End If
            txtPincode.Text = Trim(Address(Address.Length - 1))
            cmbcountry.Text = "INDIA"
            txtPANNo.Text = Trim(GstDetails("GSTNo").Substring(2, 10))
            txtGSTNo.BorderColor = Color.Green
        Else
            txtFax.Text = "Non-Found"
        End If
    End Sub

    Private Sub txtBCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress, txtTC5.KeyPress, txtTC4.KeyPress, txtTC3.KeyPress, txtTC2.KeyPress, txtTC1.KeyPress, txtPwd.KeyPress, txtPincode.KeyPress, txtPANNo.KeyPress, txtIFSCCode.KeyPress, txtGSTNo.KeyPress, txtFax.KeyPress, txtEMailId.KeyPress, txtECCNo.KeyPress, txtCPwd.KeyPress, txtBranchName.KeyPress, txtBranchCode.KeyPress, txtBCode.KeyPress, txtBankName.KeyPress, txtBankAcNo.KeyPress, txtAuthSign.KeyPress, txtAdd2.KeyPress, txtAdd1.KeyPress, Guna2TextBox1.KeyPress, cmbstate.KeyPress, cmbcountry.KeyPress, cmbCompany.KeyPress, cmbcity.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub cmbCompany_Enter_1(sender As Object, e As EventArgs) Handles cmbstate.Enter, cmbcountry.Enter, cmbCompany.Enter, cmbcity.Enter
        sender.showpopup()
    End Sub

    Private Sub txtPhone_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPhone.KeyPress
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

    Private Sub lblBrowse_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblBrowse.LinkClicked
        txtImgPath1.Text = M_getImagePath(Me)
        pbImg1.ImageLocation = txtImgPath1.Text
    End Sub
#End Region

End Class