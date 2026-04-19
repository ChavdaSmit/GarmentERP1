Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors

Public Class FrmGroupMaster_DX

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsMisc As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim existCode As String
    Dim oldCode As String
    Dim IsFromCall As String
    Dim itemName As String
#End Region

#Region "Method"
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(ByVal _IsFromCall As String, ByVal _itemName As String)
        ' This call is required by the designer.
        InitializeComponent()
        IsFromCall = _IsFromCall
        itemName = _itemName
        ' Add any initialization after the InitializeComponent() call.
    End Sub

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


    Public Sub gridFill()
        dsMisc.Clear()

        sql_query = "Select * From GroupMaster Where GroupType <> 'Group Master' And BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsMisc)
        gcMisc.DataSource = dsMisc.Tables(0).DefaultView

        gvMisc.Columns("GroupId").Visible = False
        gvMisc.Columns("GroupName").Caption = "Name"
        gvMisc.Columns("GroupType").Visible = False
        gvMisc.Columns("Remark1").Caption = "Remark1"
        gvMisc.Columns("Remark2").Caption = "Remark2"
        gvMisc.Columns("DispSrNo").Caption = "Display Sr.No."
        gvMisc.Columns("IsActive").Visible = False
        gvMisc.Columns("BranchId").Visible = False
        gvMisc.Columns("CId").Visible = False

        gvMisc.OptionsView.ColumnAutoWidth = False
        gvMisc.BestFitColumns()

        gvMisc.Columns("GroupName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvMisc.Columns("GroupName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvMisc, "GroupName_Layout")
    End Sub

    Public Sub gridFill_Search(ByVal query As String)
        dsMisc.Clear()

        sql_query = query
        obj.LoadData(sql_query, dsMisc)
        gcMisc.DataSource = dsMisc.Tables(0).DefaultView

        gvMisc.Columns("GroupId").Visible = False
        gvMisc.Columns("GroupName").Caption = "Name"
        gvMisc.Columns("GroupType").Visible = False
        gvMisc.Columns("Remark1").Caption = "Remark1"
        gvMisc.Columns("Remark2").Caption = "Remark2"
        gvMisc.Columns("DispSrNo").Caption = "Display Sr.No."
        gvMisc.Columns("IsActive").Visible = False
        gvMisc.Columns("BranchId").Visible = False
        gvMisc.Columns("CId").Visible = False

        gvMisc.OptionsView.ColumnAutoWidth = False
        gvMisc.BestFitColumns()

        gvMisc.Columns("GroupName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvMisc.Columns("GroupName").SummaryItem.DisplayFormat = "{0}"

        RestoreLayout(gvMisc, "GroupName_Layout")
    End Sub

    Public Sub fillData()
        lblGroupId.Text = gvMisc.GetFocusedRowCellValue("GroupId")
        cmbGroupType.EditValue = gvMisc.GetFocusedRowCellValue("GroupType")
        lblType.Text = gvMisc.GetFocusedRowCellValue("GroupType")
        lblGroupName.Text = gvMisc.GetFocusedRowCellValue("GroupType")
        txtGroupName.Text = gvMisc.GetFocusedRowCellValue("GroupName")
        txtRemark1.Text = gvMisc.GetFocusedRowCellValue("Remark1")
        txtRemark1.Text = gvMisc.GetFocusedRowCellValue("Remark2")
        txtDispSrNo.Text = gvMisc.GetFocusedRowCellValue("DispSrNo")
        chkIsActive.Checked = gvMisc.GetFocusedRowCellValue("IsActive")
    End Sub

    Public Sub insert()
        obj.Prepare("SP_InsertGroupMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsGroupType", DType.nvarchar, Trim(cmbGroupType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsGroupName", DType.nvarchar, Trim(txtGroupName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.nvarchar, Trim(txtRemark1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.nvarchar, Trim(txtRemark1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDispSrNo", DType.int, Val(txtDispSrNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, chkIsActive.Checked, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub edit()
        obj.Prepare("SP_UpdateGroupMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpGroupType", DType.nvarchar, Trim(cmbGroupType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpGroupName", DType.nvarchar, Trim(txtGroupName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark1", DType.nvarchar, Trim(txtRemark1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark2", DType.nvarchar, Trim(txtRemark1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDispSrNo", DType.int, Val(txtDispSrNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.Bit, chkIsActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpGroupId", DType.int, Val(lblGroupId.Text), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Delete From GroupMaster Where GroupId = " & Val(lblGroupId.Text)
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub GetMaxDispNo()
        sql_query = "Select IsNull(Max(Cast(DispSrNo As Int)),0) + 1 From GroupMaster Where GroupType = '" & Trim(cmbGroupType.EditValue) & "'"
        txtDispSrNo.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Sub loadTime()
        gridFill()

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        gcMisc.Enabled = True
        gcMisc.Enabled = True
        btnAdd.Focus()

        gbInfo.Enabled = False
    End Sub

    Public Sub addClickTime()
        gbInfo.Enabled = True
        gcMisc.Enabled = False
        gcMisc.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        lblGroupName.Text = "Group Name"

        cmbGroupType.ShowPopup()
        cmbGroupType.Focus()
        edit_ins = 1
    End Sub

    Public Sub clearTextboxs()
        lblType.Text = "Type"
        cmbGroupType.EditValue = ""
        txtGroupName.Clear()
        txtRemark1.Clear()
        txtRemark1.Clear()
        txtDispSrNo.Clear()
    End Sub

    Public Sub editClickTime()
        gbInfo.Enabled = True
        gcMisc.Enabled = False
        gcMisc.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True

        edit_ins = 0
        lblGroupName.Text = gvMisc.GetFocusedRowCellValue("GroupType")
        lblType.Text = cmbGroupType.GetColumnValue("GroupType")
    End Sub

    Public Sub saveClickTime()
        gridFill()

        gbInfo.Enabled = False
        gcMisc.Enabled = True
        gcMisc.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        clearTextboxs()

        edit_ins = -1
    End Sub

    Public Sub deleteClickTime()
        gridFill()
        gbInfo.Enabled = False
        gcMisc.Enabled = True
        gcMisc.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        clearTextboxs()

        edit_ins = -1
    End Sub

    Public Sub cancelClickTime()
        gridFill()
        gbInfo.Enabled = False
        gcMisc.Enabled = True
        gcMisc.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        clearTextboxs()

        edit_ins = -1
    End Sub

    Public Sub exitClickTime()
        If edit_ins = -1 Then
            Me.Close()
        Else
            Dim dr As DialogResult
            dr = MsgBox("Sure To Exit Without Saving Data ?", MsgBoxStyle.YesNo)
            If dr = Windows.Forms.DialogResult.Yes Then
                Me.Close()
            End If
        End If
    End Sub

    Public Function checkGroupName(ByVal MiscName As String) As Boolean
        If edit_ins = 1 Then
            sql_query = "select count(*) from GroupMaster where GroupName='" & Trim(MiscName) & "' And GroupType = '" & Trim(cmbGroupType.EditValue) & "' And BranchId = " & S_BranchId
            If obj.ExecuteScaler(sql_query) > 0 Then
                Return True
            Else
                Return False
            End If
        Else
            sql_query = "select Count(*) from GroupMaster where GroupName = '" & Trim(MiscName) & "' And GroupType = '" & Trim(cmbGroupType.EditValue) _
                & "' And GroupId <> " & lblGroupId.Text & " And BranchId = " & S_BranchId
            If obj.ExecuteScaler(sql_query) > 0 Then
                Return True
            Else
                Return False
            End If
        End If
    End Function
#End Region

#Region "Events"

    Private Sub FrmGroupMaster_DX_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        loadTime()
        combofill(cmbGroupType, "select GroupId, GroupName From GroupMaster where GroupType='Group Master' order by DispSrNo", "Group Name")
        combofill(cmbF_GroupType, "select GroupId, GroupName From GroupMaster where GroupType='Group Master' order by DispSrNo", "Group Name")
        btnAdd.Focus()
    End Sub

    Private Sub btnAdd_Click(sender As System.Object, e As System.EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Groups") = False Then
            XtraMessageBox.Show("Unable To Add  Record", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As System.Object, e As System.EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Groups") = False Then
            XtraMessageBox.Show("Unable To Edit  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As System.Object, e As System.EventArgs) Handles btnSave.Click
        If Trim(txtGroupName.Text) = "" Then
            MsgBox("Please Specify Misc. Name", MsgBoxStyle.Information)
            txtGroupName.Focus()
            Exit Sub
        End If

        If checkGroupName(Trim(txtGroupName.Text)) = True Then
            MsgBox("Already Exit, Please Specify Another One", MsgBoxStyle.Critical)
            txtGroupName.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            edit()
        End If

        saveClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As System.Object, e As System.EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Groups") = False Then
            XtraMessageBox.Show("Unable To Delete  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
        End If
    End Sub

    Private Sub btnCancel_Click(sender As System.Object, e As System.EventArgs) Handles btnCancel.Click
        cancelClickTime()
    End Sub

    Private Sub btnExit_Click(sender As System.Object, e As System.EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    Private Sub gvMisc_Click(sender As System.Object, e As System.EventArgs) Handles gvMisc.Click
        Dim selectedRows() As Integer = gvMisc.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        fillData()

        btnCancel.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub

    Private Sub gvMisc_DoubleClick(sender As System.Object, e As System.EventArgs) Handles gvMisc.DoubleClick
        If checkRightsToEdit("Groups") = False Then
            XtraMessageBox.Show("Unable To Edit  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvMisc.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        fillData()

        editClickTime()
    End Sub

    Private Sub gvMisc_KeyUp(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles gvMisc.KeyUp
        Dim selectedRows() As Integer = gvMisc.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        fillData()

        btnCancel.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub


    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        cmbF_GroupType.EditValue = ""
        gridFill()
    End Sub

    Private Sub cmbGroupType_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbGroupType.Validating
        If cmbGroupType.EditValue <> "" Then
            lblGroupName.Text = cmbGroupType.GetColumnValue("GroupName")
            lblType.Text = cmbGroupType.GetColumnValue("GroupName")
            lblGroupName.ForeColor = Color.Blue
            If edit_ins = 1 Then
                GetMaxDispNo()
            End If
        End If
    End Sub

    Private Sub txtF_GroupName_TextChanged(sender As Object, e As EventArgs) Handles txtF_GroupName.TextChanged
        If gvMisc.Columns("GroupName") IsNot Nothing Then
            gvMisc.Columns("GroupName").FilterInfo = New ColumnFilterInfo("[GroupName] LIKE '%" & txtF_GroupName.Text & "%'")
        End If
    End Sub

    Private Sub cmbF_GroupType_EditValueChanged(sender As Object, e As EventArgs) Handles cmbF_GroupType.EditValueChanged
        sql_query = "Select * From GroupMaster Where GroupType = '" & Trim(cmbF_GroupType.Text) & "' And BranchId = " & S_BranchId
        gridFill_Search(sql_query)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvMisc)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvMisc, "GroupName_Layout", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvMisc)
    End Sub

    Private Sub txtDispSrNo_Leave(sender As Object, e As EventArgs) Handles txtRemark2.Leave, txtRemark1.Leave, txtGroupName.Leave, txtDispSrNo.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtDispSrNo_GotFocus(sender As Object, e As EventArgs) Handles txtRemark2.GotFocus, txtRemark1.GotFocus, txtGroupName.GotFocus, txtDispSrNo.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_Leave(sender As Object, e As EventArgs) Handles cmbGroupType.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_GotFocus(sender As Object, e As EventArgs) Handles cmbGroupType.GotFocus
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark2.KeyPress, txtRemark1.KeyPress, txtGroupName.KeyPress, txtF_GroupName.KeyPress, txtDispSrNo.KeyPress, cmbGroupType.KeyPress, cmbF_GroupType.KeyPress, chkIsActive.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

#End Region

End Class