Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmUserMaster

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmUserDetail
    'Date:22/01/2024
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim dsBranch As New Data.DataSet

#End Region

#Region "Method"

    Public Sub comboFill(ByVal cmb As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal Headertext As String)
        sql_query = qry
        obj.LoadData(qry, dsBranch)
        cmb.Properties.DataSource = dsBranch.Tables(0).DefaultView
        cmb.Properties.DisplayMember = "BranchName"
        cmb.Properties.ValueMember = "BranchId"
        cmb.Properties.PopulateColumns()
        cmb.Properties.Columns("BranchId").Visible = False
        cmb.Properties.Columns("BranchName").Caption = Headertext
    End Sub

    Public Sub comboFillRights(ByVal cmb As DevExpress.XtraEditors.CheckedComboBoxEdit, ByVal qry As String, ByVal Headertext As String)
        cmb.Properties.DataSource = dsBranch.Tables(0).DefaultView
        cmb.Properties.DisplayMember = "BranchName"
        cmb.Properties.ValueMember = "BranchId"
    End Sub

    Public Sub comboFill2(ByVal cmb As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal Headertext As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(qry, dscmb)
        cmb.Properties.DataSource = dscmb.Tables(0).DefaultView
        cmb.Properties.DisplayMember = "CName"
        cmb.Properties.ValueMember = "CId"
        cmb.Properties.PopulateColumns()
        cmb.Properties.Columns("CId").Visible = False
        cmb.Properties.Columns("CName").Caption = Headertext

    End Sub
    Public Sub gridfill()
        ds.Clear()
        sql_query = "Select * From View_UserMaster"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("UserName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("UserName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "UserDetail")
        gvData.Columns("UserPwd").Visible = False
    End Sub

    Public Sub insert()
        'Inser User
        sql_query = "Insert Into UserMaster (UserName, UserPwd, BranchId, CId, Active, IsOTP, UserType) " _
          & " Values (N'" & Trim(txtUserName.Text) & "', N'" & txtUserpwd.Text & "', " & Val(cmbBranch.EditValue) & "," & Val(S_CId) & ",'" _
          & ChkActive.Checked & "', '" & ChkIsOTP.Checked & "' , '" & Trim(txtUserType.Text) & "')"
        obj.ExeQueryExecute(sql_query)

        Dim tmpUserId As Integer
        sql_query = "select IsNull(Max(UserId),0) from UserMaster Where UserName = N'" & Trim(txtUserName.Text) & "'"
        tmpUserId = obj.ExecuteScaler(sql_query)

        'Insert Rights
        sql_query = "Insert Into UserRightsMaster (UserId, PageViewId, AllowAccess, NewRecord, ModifyRecord, DeleteRecord) " _
            & " Select " & tmpUserId & ", PageViewId, AllowAccess, NewRecord, ModifyRecord, DeleteRecord From UserRightsMaster Where UserId = " & 1
        obj.ExeQueryExecute(sql_query)

        'Insert FiledSetting
        sql_query = "Insert Into FieldSettings (FormName, TextBoxName, FiledName, FiledText, DefaultText, TabStop, Visible, Enable, Readonly, Remark, UserId, BranchId) " _
            & " Select FormName, TextBoxName, FiledName, FiledText, DefaultText, TabStop, Visible, Enable, Readonly, Remark, " & tmpUserId & ", BranchId From FieldSettings Where UserId = " & 1
        obj.ExeQueryExecute(sql_query)

        'User Rights
        Dim UserRights As String = chkCmbBranchRights.EditValue
        UserRights = "'" & UserRights & "'"

        sql_query = "Insert Into UserWiseAllocated (RightsName, UserId, BranchId) " _
            & "Values('UserWise Branch'," & tmpUserId & "," & UserRights & ") "
        obj.ExeQueryExecute(sql_query)

        MsgBox("New User Created SucessFully", MsgBoxStyle.Information)
    End Sub

    Public Sub edit()
        obj.Prepare("SP_updateBranchuser", SpType.StoredProcedure)
        obj.AddCmdParameter("@upUserId", DType.int, lblUserId.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@upUserName", DType.varchar, Trim(txtUserName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upUserPwd", DType.varchar, Trim(txtUserpwd.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBranchId", DType.int, cmbBranch.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@upCId", DType.int, cmbCompany.EditValue, ParaDirection.input, True)
        obj.AddCmdParameter("@upActive", DType.Bit, ChkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@upIsOTP", DType.Bit, ChkIsOTP.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@upUserType", DType.varchar, "BRANCH", ParaDirection.input, True)
        obj.ExecuteCommand()

        'User Rights
        Dim UserRights As String = chkCmbBranchRights.EditValue
        UserRights = "'" & UserRights & "'"

        sql_query = "Update UserWiseAllocated SET BranchId = " & UserRights & " Where RightsName = 'UserWise Branch' And UserId = " & lblUserId.Text
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub loadtime()
        gridfill()
        gbMaindetail.Enabled = False
        gcData.Enabled = True

        ' btnAdd.Enabled = True
        btnEdit.Enabled = False
        'btnDelete.Enabled = True
        btnSave.Enabled = True
        btnCancel.Enabled = True
        btnClose.Enabled = True
    End Sub


    Public Sub addClickTime()
        gbMaindetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCancel.Enabled = True
        btnClose.Enabled = True
        txtUserName.Focus()
        edit_ins = 1
        ChkActive.Checked = True
        txtUserType.Text = "role"
    End Sub

    Public Sub AllClear()
        txtUserName.Clear()
        cmbBranch.EditValue = 0
        cmbCompany.EditValue = 0
        txtUserType.Text = ""
        chkCmbBranchRights.SetEditValue(0)
        txtUserpwd.Clear()
        ChkActive.Checked = False
        ChkIsOTP.Checked = False
    End Sub

    Public Sub Filldata()
        lblUserId.Text = gvData.GetFocusedRowCellValue("UserId")
        txtUserName.Text = gvData.GetFocusedRowCellValue("UserName")
        txtUserpwd.Text = gvData.GetFocusedRowCellValue("UserPwd")
        cmbBranch.EditValue = gvData.GetFocusedRowCellValue("BranchId")
        cmbCompany.EditValue = gvData.GetFocusedRowCellValue("CId")
        ChkActive.Checked = gvData.GetFocusedRowCellValue("Active")
        ChkIsOTP.Checked = gvData.GetFocusedRowCellValue("IsOTP")
        txtUserType.Text = gvData.GetFocusedRowCellValue("UserType")

        sql_query = "Select BranchId From UserWiseAllocated Where RightsName = 'UserWise Branch' And UserId = " & Val(lblUserId.Text)
        chkCmbBranchRights.SetEditValue(obj.ExecuteScaler(sql_query))
    End Sub

    Public Sub editClickTime()
        gbMaindetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCancel.Enabled = True
        btnClose.Enabled = True
        Filldata()
        txtUserName.Focus()
        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill()
        gbMaindetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()
        AllClear()
        edit_ins = -1
    End Sub

    Public Sub saveClickTime()
        gbMaindetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        edit_ins = -1

        gridfill()
        AllClear()
    End Sub

    Public Sub cancelClickTime()
        gbMaindetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnAdd.Focus()
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = False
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

    Public Sub del()
        sql_query = "delete From UserMaster Where UserId=" & lblUserId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "delete From UserRightsMaster Where UserId = " & lblUserId.Text
        obj.ExecuteScaler(sql_query)

        sql_query = "delete From UserWiseAllocated Where UserId = " & lblUserId.Text
        obj.ExecuteScaler(sql_query)
    End Sub

#End Region

#Region "Events"

    Private Sub FrmUserDetail_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        comboFill(cmbBranch, "Select BranchName,BranchId from view_BranchMaster", "Branch")
        comboFillRights(chkCmbBranchRights, "", "Rights")
        comboFill2(cmbCompany, "Select CId,CName from view_CompanyMaster", "Company")
        loadtime()
        btnAdd.Focus()
    End Sub


    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Users") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtUserName.Text) = "" Then
            MsgBox("Please Specify User Name", MsgBoxStyle.Information)
            txtUserName.Focus()
            Exit Sub
        End If

        If Trim(txtUserpwd.Text) = "" Then
            MsgBox("Please Specify User Password", MsgBoxStyle.Information)
            txtUserpwd.Focus()
            Exit Sub
        End If

        If cmbBranch.EditValue = 0 Then
            MsgBox("Please Select Branch Name", MsgBoxStyle.Information)
            cmbBranch.Focus()
            Exit Sub
        End If

        If cmbCompany.EditValue = 0 Then
            MsgBox("Please Select Company Name", MsgBoxStyle.Information)
            cmbCompany.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            edit()
        End If

        saveClickTime()
    End Sub


    Private Sub gcData_Click(sender As Object, e As EventArgs) Handles gcData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()
        btnCancel.Enabled = True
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
        Filldata()
    End Sub
    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        cancelClickTime()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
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
        SaveLayout(gvData, "UserDetail", Me)
    End Sub

    Private Sub txtUserName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUserpwd.KeyPress, txtUserName.KeyPress, cmbCompany.KeyPress, cmbBranch.KeyPress, ChkActive.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Users") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Users") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If UCase(txtUserType.Text) = "BRANCH" Then
            MsgBox("Branch User Can't Be Delete", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ?", S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
        End If
    End Sub

    Private Sub cmbBranch_Validating(sender As Object, e As EventArgs) Handles cmbBranch.Validating
        sql_query = "Select CId From BranchMaster Where BranchId = " & Val(cmbBranch.EditValue)
        cmbCompany.EditValue = obj.ExecuteScaler(sql_query)
        chkCmbBranchRights.SetEditValue(Val(cmbBranch.EditValue))
    End Sub

    Private Sub cmbBranch_Enter(sender As Object, e As EventArgs) Handles cmbCompany.Enter, cmbBranch.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub txtUserName_Leave(sender As Object, e As EventArgs) Handles txtUserpwd.Leave, txtUserName.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtUserName_GotFocus(sender As Object, e As EventArgs) Handles txtUserpwd.GotFocus, txtUserName.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbBranch_Leave(sender As Object, e As EventArgs) Handles cmbBranch.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.White
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub cmbBranch_GotFocus(sender As Object, e As EventArgs) Handles cmbBranch.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.PaleGreen
        lkp.ForeColor = Color.Black
    End Sub
#End Region

End Class