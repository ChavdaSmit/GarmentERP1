Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmComapnyMaster

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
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


    Public Sub formatGrid()
        gvData.Columns("CCode").Caption = "Company Code"
        gvData.Columns("CName").Caption = "Company Name"
        gvData.Columns("Add1").Caption = "Address"
    End Sub

    Public Sub filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblCompanyId.Text = gvData.GetFocusedRowCellValue("CId")
        txtCompanyCode.Text = gvData.GetFocusedRowCellValue("CCode")
        txtCompanyName.Text = gvData.GetFocusedRowCellValue("CName")
        txtAdd1.Text = gvData.GetFocusedRowCellValue("Add1")
        txtAdd2.Text = gvData.GetFocusedRowCellValue("Add2")
        cmbcity.EditValue = gvData.GetFocusedRowCellValue("City")
        cmbstate.EditValue = gvData.GetFocusedRowCellValue("State")
        txtPincode.Text = gvData.GetFocusedRowCellValue("Pincode")
        cmbCountry.EditValue = gvData.GetFocusedRowCellValue("Country")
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

        sql_query = "Select ImageLogo From CompanyMaster where CId=" & lblCompanyId.Text
        Dim companyimg As Object = obj.ExecuteScaler(sql_query)

        If IsDBNull(companyimg) = False And IsNothing(companyimg) = False Then
            Dim img() As Byte
            img = CType(companyimg, Byte())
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
            sql_query = "Select * From  View_CompanyMaster  Order By CName"
        Else
            sql_query = "Select * From  View_CompanyMaster where CId = " & S_CId & " Order By CName"
        End If

        obj.LoadData(sql_query, ds)
        gcData.DataSource = ds.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("CName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("CName").SummaryItem.DisplayFormat = "Total:{0}"

        formatGrid()
        RestoreLayout(gvData, S_BranchId & "CompanyProfile")

    End Sub

    Public Sub insert()
        obj.Prepare("insertComapnyMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCCode", DType.varchar, Trim(txtCompanyCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCName", DType.varchar, Trim(txtCompanyName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAdd1", DType.varchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAdd2", DType.varchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.varchar, Trim(cmbcity.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.varchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPincode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.varchar, Trim(cmbCountry.EditValue), ParaDirection.input, True)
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
            'Dim imgByteArray() As Byte
            'Dim stream As New MemoryStream
            'Dim bmp As New Bitmap(Trim(txtImgPath1.Text))

            'bmp.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg)
            'imgByteArray = stream.ToArray()
            'stream.Close()

            getImage(Trim(txtImgPath1.Text))
            obj.AddCmdParameter("@InsImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@imageLogo", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.ExecuteCommand()
    End Sub
    Public Sub edit()
        obj.Prepare("UpdateCompanyMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@upCId", DType.int, Trim(S_CId), ParaDirection.input, True)
        obj.AddCmdParameter("@upCCode", DType.varchar, Trim(txtCompanyCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upCName", DType.varchar, Trim(txtCompanyName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAdd1", DType.varchar, Trim(txtAdd1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAdd2", DType.varchar, Trim(txtAdd2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upCity", DType.varchar, Trim(cmbcity.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upState", DType.varchar, Trim(cmbstate.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@upPincode", DType.varchar, Trim(txtPincode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upCountry", DType.varchar, Trim(cmbCountry.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@upPhNo", DType.varchar, Trim(txtPhone.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upFaxNo", DType.varchar, Trim(txtFax.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upEMail", DType.varchar, Trim(txtEMailId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upPANNo", DType.varchar, Trim(txtPANNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upECCNo", DType.varchar, Trim(txtECCNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upGSTTinNo", DType.varchar, Trim(txtGSTNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBankName", DType.varchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBankAcNo", DType.varchar, Trim(txtBankAcNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upBranchCode", DType.varchar, Trim(txtBranchCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upIFSCCode", DType.varchar, Trim(txtTC1.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC1", DType.nvarchar, Trim(txtTC2.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC2", DType.nvarchar, Trim(txtTC3.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC3", DType.nvarchar, Trim(txtTC3.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC4", DType.nvarchar, Trim(txtTC4.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upTC5", DType.nvarchar, Trim(txtTC5.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAuthSign", DType.varchar, Trim(txtAuthSign.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@upAuthDesig", DType.varchar, Trim(txtAuthDesig.Text), ParaDirection.input, True)
        If IsNothing(pbImg1.Image) = True Then
            obj.AddCmdParameter("@upImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@upimageLogo", DType.img, DBNull.Value, ParaDirection.input, True)
        Else
            Try
                getImage(Trim(txtImgPath1.Text))
            Catch ex As Exception

            End Try
            obj.AddCmdParameter("@upImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@upimageLogo", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.ExecuteCommand()

    End Sub

    Public Sub delete()
        sql_query = "delete from CompanyMaster where CId =" & Val(lblCompanyId.Text)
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
        txtCompanyCode.Clear()
        txtCompanyName.Clear()
        txtAdd1.Clear()
        txtAdd2.Clear()
        cmbcity.EditValue = ""
        cmbstate.EditValue = ""
        txtPincode.Clear()
        cmbCountry.EditValue = ""
        txtGSTNo.Clear()
        txtPANNo.Clear()
        txtPhone.Clear()
        txtFax.Clear()
        txtEMailId.Clear()
        txtAuthSign.Clear()
        txtAuthDesig.Clear()
        txtECCNo.Clear()
        txtTC1.Clear()
        txtTC2.Clear()
        txtTC3.Clear()
        txtTC4.Clear()
        txtTC5.Clear()
        txtBankName.Clear()
        txtBankAcNo.Clear()
        txtBranchCode.Clear()
        txtIFSCCode.Clear()
        txtImgPath1.Clear()
        pbImg1.Image = Nothing
    End Sub

    Public Sub addClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = True
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True

        txtCompanyName.Focus()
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
        txtCompanyCode.Focus()
        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = False
        btnSave.Enabled = False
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
        btnEdit.Enabled = False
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
    Private Sub FrmComapnyMaster_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
        combofill(cmbstate, "select GroupId, GroupName From GroupMaster where GroupType='State' order by DispSrNo", "State")
        combofill(cmbcity, "select GroupId, GroupName From GroupMaster where GroupType='City' order by DispSrNo", "City")
        combofill(cmbCountry, "select GroupId, GroupName From GroupMaster where GroupType='Country' order by DispSrNo", "Country")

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
        If checkRightsToEdit("Company") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Edit Company ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        editClickTime()

    End Sub

    Private Sub cmbcity_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAuthDesig.KeyPress, txtPincode.KeyPress, txtPhone.KeyPress, txtPANNo.KeyPress, txtImgPath1.KeyPress, txtGSTNo.KeyPress, txtFax.KeyPress, txtEMailId.KeyPress, txtAdd2.KeyPress, txtAdd1.KeyPress, cmbstate.KeyPress, cmbCountry.KeyPress, cmbcity.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Company") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Add Company ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
        sql_query = "select 1+max(CCode) from CompanyMaster"
        txtCompanyCode.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Company") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Edit Company ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Trim(txtCompanyCode.Text) = "" Then
            MsgBox("Please Specify Company Code", MsgBoxStyle.Information)
            txtCompanyCode.Focus()
            Exit Sub
        End If
        If Trim(txtCompanyName.Text) = "" Then
            MsgBox("Please Specify Company Name", MsgBoxStyle.Information)
            txtCompanyName.Focus()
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
        If checkRightsToDelete("Company") = False And loggedUserId <> 1 Then
            XtraMessageBox.Show("Unable To Delete Company ", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        delete()
        deleteClickTime()

    End Sub

    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCansel.Click
        cancelClickTime()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    Private Sub txtImgPath1_DoubleClick(sender As System.Object, e As System.EventArgs) Handles txtImgPath1.DoubleClick
        txtImgPath1.Text = M_getImagePath(Me)
        pbImg1.ImageLocation = txtImgPath1.Text
    End Sub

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
                    txtImgPath1.Clear()
                    pbImg1.Image = Nothing
                End If
                Exit Select
        End Select
    End Sub

    Private Sub btnremove_Click(sender As Object, e As EventArgs) Handles btnremove.Click
        Dim dmsg As DialogResult
        dmsg = MsgBox("sure to Remove Image", MsgBoxStyle.YesNo)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            txtImgPath1.Clear()
            pbImg1.Image = Nothing
        End If
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, S_BranchId & "CompanyProfile", Me)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Column header Text", "FieldName", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub FrmComapnyMaster_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyUp, MyBase.KeyDown

        Select Case e.KeyCode
            Case Keys.PageUp
                If XtraInputBox.Show("Change Column Header Text", "Field Name", "") = "Added" Then
                    btnAdd.Visible = True
                End If
                Exit Select
            Case Keys.PageDown
                If XtraInputBox.Show("Change Column Header Text", "Field Name", "") = "Deleted" Then
                    btnDelete.Visible = True
                End If
                Exit Select
        End Select

    End Sub

    Private Sub cmbcity_Enter(sender As Object, e As EventArgs) Handles cmbstate.Enter, cmbCountry.Enter, cmbcity.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub gcData_KeyDown(sender As Object, e As KeyEventArgs) Handles gcData.KeyDown
        If Keys.C Then
            txtFSearch.Visible = True
        End If
    End Sub

    Private Sub txtFSearch_TextChanged(sender As Object, e As EventArgs) Handles txtFSearch.TextChanged
        If txtFSearch.Text.Contains("NEWBRANCH") Then
            btnAdd.Visible = True
            btnDelete.Visible = True
        End If
    End Sub


#End Region

End Class