Imports System.Speech.Synthesis
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraSplashScreen
Imports Guna.UI2.WinForms

Public Class FrmExpence
#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmExpence
    'Date:28/01/2025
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

    Public Sub autoCompleteTextbox(ByVal txtName As TextBox)
        Dim collection As New AutoCompleteStringCollection()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            collection.Add(ds.Tables(0).Rows(i)(3))
        Next

        txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtName.AutoCompleteCustomSource = collection
    End Sub

    Public Sub gridfill(ByVal TopRows As String)
        ds.Clear()
        sql_query = "Select LedgerId, Code, LedgerCode, LedgerName, Email, IsActive From View_LedgerMaster Where LedgerTId = 5 And BranchId = " & S_BranchId
        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "ExpenceName")
    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
        txtLedgerCode.Text = gvData.GetFocusedRowCellValue("LedgerCode")
        txtExpenceName.Text = gvData.GetFocusedRowCellValue("LedgerName")
        txtdescription.Text = gvData.GetFocusedRowCellValue("Email")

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
        txtOpBal.Text = ""
        lblLedgerId.Text = 0
        txtLedgerCode.Text = ""
        txtExpenceName.Text = ""
        txtdescription.Text = ""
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
        txtExpenceName.Focus()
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

        txtExpenceName.Focus()
        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill("")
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
            existLedgerCode = obj.ExecuteScaler("select LedgerCode from LedgerMaster where LedgerCode='" & Trim(txtLedgerCode.Text) & "' And LedgerTId = 5 And BranchId = " & S_BranchId)
            If Trim(txtLedgerCode.Text) = existLedgerCode Then
                Return True
            Else
                Return False
            End If
        Else
            existLedgerCode = obj.ExecuteScaler("select LedgerCode from LedgerMaster where LedgerId <>" & Val(lblLedgerId.Text) & " and LedgerCode='" & Trim(txtLedgerCode.Text) & "' And LedgerTId = 5  And BranchId = " & S_BranchId)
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
        obj.AddCmdParameter("@InsLedgerName", DType.nvarchar, Trim(txtExpenceName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerTId", DType.int, 5, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress1", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress2", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPinCode", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhoneNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, Trim(txtdescription.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCustType", DType.nvarchar, "Expence", ParaDirection.input, True)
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
        obj.AddCmdParameter("@InsAcEmailId", DType.varchar, Trim(""), ParaDirection.input, True)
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
        obj.AddCmdParameter("@InsIsActive", DType.Bit, chkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountryCode", DType.varchar, "+91", ParaDirection.input, True)
        obj.ExecuteCommand()

        sql_query = "Select IsNull(Max(LedgerId),0) From LedgerMaster Where LedgerTId = 5 And LedgerCode = '" & Trim(txtLedgerCode.Text) & "'"
        lblLedgerId.Text = obj.ExecuteScaler(sql_query)

        If Val(txtOpBal.Text) <> 0 Then
            setOpeningBalance(lblLedgerId.Text)
        End If

    End Sub

    Public Sub setOpeningBalance(ByVal ledgerId As Integer)

        If Val(lblOPBalLedgerId.Text) > 0 Then
            sql_query = "Update OPBalance SET DrCr = '" & cmbDrCr.Text & "', OPBalance = " & Val(txtOpBal.Text) & "  Where LedgerId = " & ledgerId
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
        obj.AddCmdParameter("@UpLedgerName", DType.nvarchar, Trim(txtExpenceName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerTId", DType.int, 5, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress1", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress2", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCity", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPinCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpState", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCountry", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpFaxNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpEMail", DType.varchar, Trim(txtdescription.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCustType", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo2", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBeneficiaryName", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcType", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpIFSCCode", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMICRCode", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankName", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAddress", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactPerson", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactNo", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcEmailId", DType.varchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpGSTNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPANNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxation", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.Bit, chkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
        obj.ExecuteCommand()

        setOpeningBalance(Val(lblLedgerId.Text))

    End Sub

    Public Sub del()
        sql_query = "delete From LedgerMaster Where LedgerId = " & lblLedgerId.Text
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub getCode()
        sql_query = "Select IsNull(Max(Cast(LedgerCode As Int)),0) + 1 From LedgerMaster Where  LedgerTId = 5 And ISNUMERIC(LedgerCode) = 1 AND BranchId = " & S_BranchId
        txtLedgerCode.Text = obj.ExecuteScaler(sql_query)

        'FInd Max Code
        sql_query = "Select isNull(max(Cast(Code  as Int)),0) + 1 From LedgerMaster Where BranchId = " & S_BranchId
        lblCode.Text = obj.ExecuteScaler(sql_query)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'If checkRightsToDelete("Expence") = False Then
        '    XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        'If checkRightsToEdit("Expence") = False Then
        '    XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtLedgerCode.Text = "" Then
            MsgBox("Please Enter Ledger Code", MsgBoxStyle.Critical)
            txtLedgerCode.Focus()
            Exit Sub
        End If

        If txtExpenceName.Text = "" Then
            MsgBox("Please Enter Expence Name", MsgBoxStyle.Critical)
            txtExpenceName.Focus()
            Exit Sub
        End If

        If txtOpBal.Text <> "" Then
            If txtOpBal.Text > 0 And cmbDrCr.Text = "" Then
                cmbDrCr.Text = "Dr"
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

        saveClickTime()

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        'If checkRightsToDelete("Expence") = False Then
        '    XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        'Check Payment And Invoice Entry
        sql_query = "Select * From PaymentMaster Where (DrLedgerId=" & lblLedgerId.Text & " OR CrLedgerId=" & lblLedgerId.Text & ") And PFlag = ''"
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

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill("")
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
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

    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        'If checkRightsToEdit("Customers") = False Then
        '    XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows
        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub txtLedgerCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOpBal.KeyPress, txtLedgerCode.KeyPress, txtExpenceName.KeyPress, txtdescription.KeyPress, cmbDrCr.KeyPress, chkActive.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtF_ExpenceName_TextChanged(sender As Object, e As EventArgs) Handles txtF_ExpenceName.TextChanged
        If gvData.Columns("LedgerName") IsNot Nothing Then
            gvData.Columns("LedgerName").FilterInfo = New ColumnFilterInfo("[LedgerName] LIKE '%" & txtF_ExpenceName.Text & "%'")
        End If
    End Sub

    Private Sub FrmExpence_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        loadtime()
        autoCompleteTextbox(txtExpenceName)
        btnAdd.Focus()
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "ExpenceName", Me)
    End Sub

    Private Sub txtExpenceName_Leave(sender As Object, e As EventArgs) Handles txtExpenceName.Leave, txtdescription.Leave
        sender.Backcolor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtExpenceName_GotFocus(sender As Object, e As EventArgs) Handles txtExpenceName.GotFocus, txtdescription.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtOpBal_Leave(sender As Object, e As EventArgs) Handles txtOpBal.Leave
        sender.FillColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtOpBal_GotFocus(sender As Object, e As EventArgs) Handles txtOpBal.GotFocus
        sender.FillColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub



#End Region


End Class