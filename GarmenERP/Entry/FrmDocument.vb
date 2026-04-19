
Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmDocument

#Region "Comments"
    'Created By:smit
    'Form:FrmDocMgt
    'Date:08/02/2024
#End Region

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsTmp As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1
#End Region

#Region "Method"

    Public Sub gridFill()
        ds.Clear()
        sql_query = "Select * From View_DocumentMaster Where BranchId = " & S_BranchId & "order by DocId desc"
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.Columns("DocPath").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("DocPath").SummaryItem.DisplayFormat = "Records: {0}"

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub AllClear()
        txtcode.Text = String.Empty
        txtLedgerName.Text = String.Empty
        lblDocId.Text = String.Empty
        txtFileName.Text = ""
        txtFilePath.Text = String.Empty
        txtFileType.Text = String.Empty
        txtRemark.Text = String.Empty
        cmbDocType.EditValue = 0

    End Sub

    Public Sub fillData()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblDocId.Text = gvData.GetFocusedRowCellValue("DocId")
        lblLedgerId.Text = gvData.GetFocusedRowCellValue("MasterId")
        txtFileName.Text = gvData.GetFocusedRowCellValue("FileName")
        txtFilePath.Text = gvData.GetFocusedRowCellValue("DocPath")
        txtFileType.Text = gvData.GetFocusedRowCellValue("FileType")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark")
        cmbDocType.Text = gvData.GetFocusedRowCellValue("DocType")
        txtcode.Text = gvData.GetFocusedRowCellValue("LedgerCode")
        txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
    End Sub

    Public Sub insert()
        Dim byt() As Byte = System.IO.File.ReadAllBytes(txtFilePath.Text)
        Dim path As Object = obj.ExecuteScaler("Select GroupName from GroupMaster where GroupType='Upload Document(Path)' And BranchId = " & S_BranchId & " ")
        If path = "" Then
            If Not Directory.Exists(Application.StartupPath & "\Upload-Document") Then
                Directory.CreateDirectory(Application.StartupPath & "\Upload-Document")
            End If
            path = Application.StartupPath & "\Upload-Document"
        End If
        Dim UploadPath = path & "\" & Trim(txtLedgerName.Text).ToString() & "_" & Date.Now().ToString("dd-MM-yyyy [HH-mm-ss tt]")
        File.Copy(txtFilePath.Text, UploadPath)

        obj.Prepare("SP_InsertDocuments", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDocType", DType.varchar, cmbDocType.Text, ParaDirection.input, True) 'cmbDocType.Text
        obj.AddCmdParameter("@InsDocPath", DType.varchar, UploadPath, ParaDirection.input, True)
        obj.AddCmdParameter("@InsFileType", DType.varchar, txtFileType.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsFileName", DType.varchar, txtFileName.Text, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDoc", DType.varbinary, byt, ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.ExecuteCommand()

        XtraMessageBox.Show("Document Saved Successfully In " & UploadPath, S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub loadCaseDoc()
        Dim docPath = obj.ExecuteScaler("select DocPath from Documents where DocId = " & Val(lblDocId.Text))
        Process.Start(New ProcessStartInfo(docPath))
    End Sub

    Public Sub edit()
        'Dim byt() As Byte = System.IO.File.ReadAllBytes(txtFilePath.Text)

        'obj.Prepare("SP_UpdateDocuments", SpType.StoredProcedure)
        'obj.AddCmdParameter("@UpMasterId", Dtype.int, Val(lblMasterId.Text), ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpDocType", Dtype.varchar, cmbDocType.Text, ParaDirection.Input, True) 'cmbDocType.Text
        'obj.AddCmdParameter("@UpDocPath", Dtype.varchar, txtFilePath.Text, ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpFileType", Dtype.varchar, txtFileType.Text, ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpFileName", Dtype.varchar, txtFileName.Text, ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpDoc", Dtype.varbinary, byt, ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpRemark", Dtype.varchar, Trim(txtRemark.Text), ParaDirection.Input, True)
        'obj.AddCmdParameter("@UpDocId", Dtype.int, Val(lblDocId.Text), ParaDirection.Input, True)
        'obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Delete From Documents Where DocId = " & Val(lblDocId.Text)
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub loadTime()
        gridFill()

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        gcData.Enabled = True
        btnAdd.Focus()

        pnl1.Enabled = False
    End Sub

    Public Sub addClickTime()
        pnl1.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        txtcode.Focus()
        edit_ins = 1
        S_HelpLedger = "FrmDocument"
        FrmHelpLedgerMaster.ShowDialog()
        txtRemark.Focus()
    End Sub

    Public Sub editClickTime()
        pnl1.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True

        edit_ins = 0
        lblBrowse.Focus()
    End Sub

    Public Sub saveClickTime()
        gridFill()

        pnl1.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnAdd.Focus()
        AllClear()
        edit_ins = -1
    End Sub

    Public Sub deleteClickTime()
        gridFill()

        pnl1.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnAdd.Focus()

        AllClear()

        edit_ins = -1
    End Sub

    Public Sub cancelClickTime()
        pnl1.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnExit.Enabled = True
        btnAdd.Focus()
        AllClear()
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

    Public Function checkstudent() As Boolean
        sql_query = "Select * From Documents where LedgerId =" & lblLedgerId.Text
        Dim name As Object = obj.ExecuteScaler(sql_query)
        If name > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region

#Region "Events"

    Private Sub FrmDocMgt_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Select Case S_CallingDocumentMaster
            Case "PurchaseMaster"
                lblLedgerId.Text = Val(FrmPurchaseMaster.cmbLedgerName.EditValue)
                txtcode.Text = ""
                txtLedgerName.Text = Trim(FrmPurchaseMaster.cmbLedgerName.Text)
                txtRemark.Text = "Purchase BillNo: " & Trim(FrmPurchaseMaster.txtBillNo.Text)
                edit_ins = 1
                lblBrowse_LinkClicked(Nothing, Nothing)
                If Trim(txtFilePath.Text) <> "" Then
                    btnSave_Click(Nothing, Nothing)
                End If
                S_CallingDocumentMaster = ""
                Me.Close()
                Exit Select
        End Select

        loadTime()
        combofill(cmbDocType, "Select GroupId, GroupName From GroupMaster Where GroupType = 'Document Type'  Order By DispSrNo", "Document Type")
        cmbDocType.ItemIndex = 0
        RestoreLayout(gvData, "DocumentMaster")
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Upload Document") = False Then
            MsgBox("Unable To Add New Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Upload Document") = False Then
            MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If Val(lblLedgerId.Text) = 0 Then
            XtraMessageBox.Show("Please Select Ledger", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If

        If Trim(txtFilePath.Text) = "" Then
            XtraMessageBox.Show("Please Select File", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtFilePath.Focus()
            Exit Sub
        End If

        'If checkstudent() = True Then
        '    XtraMessageBox.Show("Student Document Already Uploaded", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    txtLedgerName.Focus()
        '    Exit Sub
        'End If

        If edit_ins = 1 Then
            insert()
        Else
            edit()
        End If
        saveClickTime()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Upload Document") = False Then
            MsgBox("Unable To Delete Record", MsgBoxStyle.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
            MsgBox("Delete Successfully", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        cancelClickTime()
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        exitClickTime()
    End Sub

    Private Sub cmbInquiryFor_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRemark.KeyPress, txtFileType.KeyPress, txtFilePath.KeyPress, txtFileName.KeyPress, cmbDocType.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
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

    Private Sub grdData_View_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvData.Click
        If gvData.SelectedRowsCount = 0 Then
            Exit Sub
        End If
        fillData()

        btnCancel.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub

    Private Sub grdData_View_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles gvData.KeyUp
        If gvData.SelectedRowsCount = 0 Then
            Exit Sub
        End If
        fillData()

        btnCancel.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False
    End Sub

    Private Sub grdData_View_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvData.DoubleClick
        'If checkRightsToEdit("Document Master") = False Then
        '    MsgBox("Unable To Edit Record", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        If gvData.SelectedRowsCount = 0 Then
            Exit Sub
        End If
        loadCaseDoc()
    End Sub

    Private Sub lblBrowse_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblBrowse.LinkClicked
        Dim OpenFileDialog As New OpenFileDialog
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Excel 2003 (*.xls)|*.xls|Excel 2007 (*.xlsx)|*.xlsx|Word 2003 (*.doc)|*.doc|Word 2007 (*.docx)|*.docx|PDF Files (*.pdf)|*.pdf|Text Files (*.txt)|*.txt"
        If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            txtFilePath.Text = OpenFileDialog.FileName
            txtFileType.Text = System.IO.Path.GetExtension(txtFilePath.Text)
            txtFileName.Text = System.IO.Path.GetFileName(txtFilePath.Text)
        End If
        cmbDocType.Focus()

    End Sub

    Private Sub txtFilePath_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim OpenFileDialog As New OpenFileDialog
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Excel 2003 (*.xls)|*.xls|Excel 2007 (*.xlsx)|*.xlsx|Word 2003 (*.doc)|*.doc|Word 2007 (*.docx)|*.docx|PDF Files (*.pdf)|*.pdf|Text Files (*.txt)|*.txt"
        If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            txtFilePath.Text = OpenFileDialog.FileName
            txtFileType.Text = System.IO.Path.GetExtension(txtFilePath.Text)
            txtFileName.Text = System.IO.Path.GetFileName(txtFilePath.Text)
        End If
    End Sub

    Private Sub cmbInquiryFor_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbDocType.Enter
        BeginInvoke(New MethodInvoker(Sub() CType(sender, LookUpEdit).ShowPopup()))
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "DocumentMaster", Me)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridFill()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Field Name", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub txtcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcode.KeyPress
        S_HelpLedger = "FrmDocument"
        FrmHelpLedgerMaster.ShowDialog()
    End Sub

    Private Sub lblLedgerId_TextChanged(sender As Object, e As EventArgs) Handles lblLedgerId.TextChanged
        If S_CallingDocumentMaster = "" And Val(lblLedgerId.Text) > 0 Then
            lblBrowse_LinkClicked(Nothing, Nothing)
        End If
    End Sub

    Private Sub cmbDocType_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbDocType.KeyDown
        If e.KeyCode = Keys.F3 Then
            Select Case sender.Name
                Case "Document Type"
                    S_insert_GroupMaster("Document Type", Trim(sender.text))
                    combofill(cmbDocType, "Select GroupId, GroupName From GroupMaster Where GroupType = 'Document Type'  Order By DispSrNo", "Document Type")
                    Exit Select
            End Select
            MsgBox("Added Successfully", MsgBoxStyle.Information)
        End If
    End Sub
    Private Sub txtRemark_GotFocus(sender As Object, e As EventArgs) Handles txtRemark.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtRemark_Leave(sender As Object, e As EventArgs) Handles txtRemark.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub
#End Region

End Class