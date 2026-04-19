Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors

Public Class FrmProcessMaster

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsProcess As New Data.DataSet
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

    Public Sub gridFill()
        dsProcess.Clear()

        sql_query = "Select * From ProcessMaster Where BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsProcess)
        gcProcess.DataSource = dsProcess.Tables(0).DefaultView

        gvProcess.OptionsView.ColumnAutoWidth = False
        gvProcess.BestFitColumns()

        gvProcess.Columns("ProcessName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvProcess.Columns("ProcessName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvProcess, "ProcessName_Layout")
    End Sub


    Public Sub fillData()
        lblProcessId.Text = gvProcess.GetFocusedRowCellValue("ProcessId")
        txtProcessNo.Text = gvProcess.GetFocusedRowCellValue("ProcessNo")
        txtProcessName.Text = gvProcess.GetFocusedRowCellValue("ProcessName")
        txtRemark.Text = gvProcess.GetFocusedRowCellValue("Remark")
        chkIsActive.Checked = gvProcess.GetFocusedRowCellValue("IsActive")
    End Sub

    Public Sub insert()
        obj.Prepare("SP_InsertProcessMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsProcessNo", DType.int, Val(txtProcessNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessName", DType.nvarchar, Trim(txtProcessName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRate", DType.float, Val(txtRate.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDetail", DType.nvarchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, chkIsActive.Checked, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub edit()
        obj.Prepare("SP_UpdateProcessMaster", SpType.StoredProcedure)

        obj.AddCmdParameter("@UpProcessId", DType.int, Val(lblProcessId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessNo", DType.int, Val(txtProcessNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessName", DType.nvarchar, Trim(txtProcessName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRate", DType.float, Val(txtRate.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDetail", DType.nvarchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark", DType.nvarchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.Bit, chkIsActive.Checked, ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Delete From ProcessMaster Where ProcessId = " & Val(lblProcessId.Text)
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub GetMaxDispNo()
        sql_query = "Select IsNull(Max(Cast(ProcessNo As Int)),0) + 1 From ProcessMaster Where BranchId = " & S_BranchId
        txtProcessNo.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Sub loadTime()
        gridFill()

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        gcProcess.Enabled = True
        gcProcess.Enabled = True
        btnAdd.Focus()

        gbInfo.Enabled = False
    End Sub

    Public Sub addClickTime()
        gbInfo.Enabled = True
        gcProcess.Enabled = False
        gcProcess.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True

        txtProcessName.Focus()
        GetMaxDispNo()
        edit_ins = 1
    End Sub

    Public Sub clearTextboxs()
        txtProcessName.Clear()
        txtRemark.Clear()
        txtRemark.Clear()
        txtProcessNo.Clear()
    End Sub

    Public Sub editClickTime()
        gbInfo.Enabled = True
        gcProcess.Enabled = False
        gcProcess.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True

        edit_ins = 0
        txtProcessName.Focus()
    End Sub

    Public Sub saveClickTime()
        gridFill()

        gbInfo.Enabled = False
        gcProcess.Enabled = True
        gcProcess.Enabled = True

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
        gcProcess.Enabled = True
        gcProcess.Enabled = True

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
        gcProcess.Enabled = True
        gcProcess.Enabled = True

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

    Public Function checkProcessName(ByVal tmpProcessName As String) As Boolean
        If edit_ins = 1 Then
            sql_query = "select count(*) from ProcessMaster where ProcessName='" & Trim(tmpProcessName) & "' And BranchId = " & S_BranchId
            If obj.ExecuteScaler(sql_query) > 0 Then
                Return True
            Else
                Return False
            End If
        Else
            sql_query = "select Count(*) from ProcessMaster where ProcessName = '" & Trim(tmpProcessName) & "'" _
                         & " And ProcessId <> " & lblProcessId.Text & " And BranchId = " & S_BranchId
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
        If Trim(txtProcessName.Text) = "" Then
            MsgBox("Please Specify Process Name", MsgBoxStyle.Information)
            txtProcessName.Focus()
            Exit Sub
        End If

        If checkProcessName(Trim(txtProcessName.Text)) = True Then
            MsgBox("ProcessName Already Exit, Please Specify Another One", MsgBoxStyle.Critical)
            txtProcessName.Focus()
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
        'If checkRightsToDelete("Groups") = False Then
        '    XtraMessageBox.Show("Unable To Delete  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        sql_query = "Select IsNull(LedgerName,'') As LedgerName From LedgerMaster Where ProcessId = " & lblProcessId.Text
        Dim tmpWorkerName As String = obj.ExecuteScaler(sql_query)
        If tmpWorkerName <> "" Then
            MsgBox("Process cannot be deleted because Worker In WorkType Selected " & vbCrLf & " WorkerName: " & tmpWorkerName, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(ItemName,'') As ItemName From Products Where ProcessId = " & lblProcessId.Text
        Dim tmpItemName As String = obj.ExecuteScaler(sql_query)
        If tmpItemName <> "" Then
            MsgBox("Process cannot be deleted because Pattern In Last Process Selected " & vbCrLf & " ItemName: " & tmpItemName, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(IssueNo,'') As IssueNo From WorkIssue Where ProcessId = " & lblProcessId.Text
        Dim tmpIssueNo As String = obj.ExecuteScaler(sql_query)
        If tmpIssueNo <> "" Then
            MsgBox("Process cannot be deleted because it is used in Work Issue " & vbCrLf & " Issue No: " & tmpIssueNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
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

    Private Sub gvMisc_Click(sender As System.Object, e As System.EventArgs) Handles gvProcess.Click
        Dim selectedRows() As Integer = gvProcess.GetSelectedRows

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

    Private Sub gvMisc_DoubleClick(sender As System.Object, e As System.EventArgs) Handles gvProcess.DoubleClick
        'If checkRightsToEdit("Groups") = False Then
        '    XtraMessageBox.Show("Unable To Edit  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        Dim selectedRows() As Integer = gvProcess.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        fillData()

        editClickTime()
    End Sub

    Private Sub gvMisc_KeyUp(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles gvProcess.KeyUp
        Dim selectedRows() As Integer = gvProcess.GetSelectedRows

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
        gridFill()
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvProcess)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvProcess, "ProcessName_Layout", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvProcess)
    End Sub

    Private Sub txtDispSrNo_Leave(sender As Object, e As EventArgs) Handles txtRate.Leave, txtRemark.Leave, txtProcessName.Leave, txtProcessNo.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtDispSrNo_GotFocus(sender As Object, e As EventArgs) Handles txtRate.GotFocus, txtRemark.GotFocus, txtProcessName.GotFocus, txtProcessNo.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_Leave(sender As Object, e As EventArgs)
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_GotFocus(sender As Object, e As EventArgs)
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbGroupType_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRate.KeyPress, txtRemark.KeyPress, txtProcessName.KeyPress, txtProcessNo.KeyPress, chkIsActive.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub


#End Region

End Class