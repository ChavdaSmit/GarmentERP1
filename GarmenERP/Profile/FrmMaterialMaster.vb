Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports Stimulsoft.Report

Public Class FrmMaterialMaster

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmItemMaster
    'Date:25/08/2024
#End Region


#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim exitBarCode As String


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

    Public Sub autoCompleteTextbox(ByVal sqlQry As String, ByVal txtName As TextBox)
        Dim collection As New AutoCompleteStringCollection()
        Dim tmpds As New Data.DataSet
        sql_query = sqlQry
        obj.LoadData(sql_query, tmpds)
        For i As Integer = 0 To tmpds.Tables(0).Rows.Count - 1
            collection.Add(tmpds.Tables(0).Rows(i)(0))
        Next

        txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtName.AutoCompleteCustomSource = collection
    End Sub

    Public Sub gridfill(ByVal TopRows As String)
        ds.Clear()

        Dim _TopRows As String
        If TopRows = "" Then
            _TopRows = ""
        Else
            _TopRows = "Top(" & TopRows & ")"
        End If

        If S_ShowBranchWiseItem = "Yes" Then
            sql_query = "Select " & _TopRows & " Cast(0 As Bit) As YN, * From View_ItemMaster Where ItemType In ('Material', 'Fabric') And Flag <> 'Delete' And BranchId = " & S_BranchId & " Order By ItemId Desc"
        Else
            sql_query = "Select " & _TopRows & " Cast(0 As Bit) As YN, * From View_ItemMaster Where ItemType In ('Material', 'Fabric') And Flag <> 'Delete' Order By ItemId Desc"
        End If
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "MaterialMaster")
        For i As Integer = 0 To gvData.Columns.Count - 1
            gvData.Columns(i).OptionsColumn.AllowEdit = False
        Next

        gvData.Columns("YN").OptionsColumn.AllowEdit = True
    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblItemId.Text = gvData.GetFocusedRowCellValue("ItemId")
        txtCode.Text = gvData.GetFocusedRowCellValue("Code")
        txtbarcode.Text = gvData.GetFocusedRowCellValue("BarCode")
        txtItemName.Text = gvData.GetFocusedRowCellValue("ItemName")
        txtdescription.Text = gvData.GetFocusedRowCellValue("Description")
        cmbItemType.Text = gvData.GetFocusedRowCellValue("ItemType")
        cmbItemSize.EditValue = gvData.GetFocusedRowCellValue("ItemSize")
        cmbcategory.EditValue = gvData.GetFocusedRowCellValue("Category")
        cmbcolor.EditValue = gvData.GetFocusedRowCellValue("Color")
        cmbUnit.EditValue = gvData.GetFocusedRowCellValue("Unit")
        txtHSNCode.Text = gvData.GetFocusedRowCellValue("HSNCode")
        txtOPStock.Text = gvData.GetFocusedRowCellValue("OPStock")
        txtTaxPer.Text = gvData.GetFocusedRowCellValue("TaxPer")
        cmbTaxType.Text = gvData.GetFocusedRowCellValue("TaxType")
        txtPurchasePrice.Text = gvData.GetFocusedRowCellValue("PurchasePrice")
        txtMRP.Text = gvData.GetFocusedRowCellValue("MRP")
        txtsalesprice.Text = gvData.GetFocusedRowCellValue("SalesPrice")
        txtAlterPrice.Text = gvData.GetFocusedRowCellValue("SalesPrice1")
        cmbMfgName.EditValue = gvData.GetFocusedRowCellValue("MfgBy")
        txtremark.Text = gvData.GetFocusedRowCellValue("Remark")
        chksales.Checked = gvData.GetFocusedRowCellValue("IsSale")
        chkpurchase.Checked = gvData.GetFocusedRowCellValue("IsPurchase")
        chkActive.Checked = gvData.GetFocusedRowCellValue("IsActive")

        sql_query = "select  Image From Products where ItemId = " & Val(lblItemId.Text)
        Dim Branchimg As Object = obj.ExecuteScaler(sql_query)

        If IsDBNull(Branchimg) = False Then
            Dim img() As Byte
            img = CType(Branchimg, Byte())
            Dim strame As New MemoryStream(img)
            Dim bip As New Bitmap(strame)
            strame.Close()
            pbImg1.Image = bip
            txtImgPath1.Text = gvData.GetFocusedRowCellValue("ImagePath")
        Else
            txtImgPath1.Text = ""
            pbImg1.Image = Nothing
        End If

    End Sub

    Public Sub AllClear()
        lblItemId.Text = ""
        txtCode.Clear()
        txtbarcode.Clear()
        txtItemName.Clear()
        txtdescription.Clear()
        cmbItemSize.EditValue = ""
        cmbcategory.EditValue = ""
        cmbcolor.EditValue = ""
        cmbUnit.EditValue = ""
        txtHSNCode.Clear()
        txtOPStock.Clear()
        txtPurchasePrice.Clear()
        txtMRP.Clear()
        txtsalesprice.Clear()
        txtAlterPrice.Clear()
        cmbMfgName.EditValue = ""
        txtremark.Clear()
        txtTaxPer.Text = ""
        cmbTaxType.SelectedIndex = 0
        chksales.Checked = True
        chkpurchase.Checked = True
        chkActive.Checked = True
        txtImgPath1.Text = ""
        pbImg1.Image = Nothing
    End Sub

    Public Sub loadtime()
        gridfill(S_TopRows)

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

        getCode() 'get Max Id
        txtItemName.Focus()
        edit_ins = 1

        Try
            cmbItemSize.EditValue = "-"
            cmbcategory.EditValue = "-"
            cmbcolor.EditValue = "-"
            cmbUnit.EditValue = "-"
            cmbMfgName.EditValue = "-"
        Catch ex As Exception

        End Try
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

        txtItemName.Focus()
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

#End Region

#Region "Funcation"

    Public Sub Insert()

        obj.Prepare("SP_InsertItemMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCode", DType.varchar, Trim(txtCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBarCode", DType.varchar, Trim(txtCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemName", DType.varchar, Trim(txtItemName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDescription", DType.varchar, Trim(txtdescription.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemType", DType.varchar, "Material", ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemSize", DType.nvarchar, Trim(cmbItemSize.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCategory", DType.varchar, Trim(cmbcategory.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsColor", DType.varchar, Trim(cmbcolor.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsUnit", DType.varchar, Trim(cmbUnit.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsHSNCode", DType.varchar, Trim(txtHSNCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCatelogId", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSKUId", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@InsOPStock", DType.varchar, Val(txtOPStock.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxPer", DType.int, Val(txtTaxPer.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxType", DType.varchar, Trim(cmbTaxType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchasePrice", DType.float, Val(txtPurchasePrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMRP", DType.float, Val(txtMRP.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesPrice", DType.float, Val(txtsalesprice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesPrice1", DType.float, Val(txtAlterPrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMfgBy", DType.varchar, Trim(cmbMfgName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(txtremark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsSale", DType.Bit, chksales.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsPurchase", DType.Bit, chkpurchase.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, chkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsFlag", DType.varchar, "", ParaDirection.input, True)

        If IsNothing(pbImg1.Image) = True Then
            obj.AddCmdParameter("@InsImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@Insimage", DType.img, DBNull.Value, ParaDirection.input, True)
        Else
            'getImage(Trim(txtImgPath1.Text))
            imgByteArray = M_ImageToByte(pbImg1)
            obj.AddCmdParameter("@InsImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@Insimage", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, Trim(My.Computer.Name), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_TIme", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsS_SessionId", DType.int, Val(S_SesssionId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurUser", DType.int, Val(loggedUser), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, Val(S_BranchId), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub edit()

        obj.Prepare("SP_UpdateItemMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@upItemId", DType.varchar, Val(lblItemId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCode", DType.varchar, Trim(txtCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBarCode", DType.varchar, Trim(txtCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemName", DType.varchar, Trim(txtItemName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDescription", DType.varchar, Trim(txtdescription.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemType", DType.varchar, Trim(cmbItemType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemSize", DType.nvarchar, Trim(cmbItemSize.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCategory", DType.varchar, Trim(cmbcategory.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpColor", DType.varchar, Trim(cmbcolor.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpUnit", DType.varchar, Trim(cmbUnit.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpHSNCode", DType.varchar, Trim(txtHSNCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCatelogId", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSKUId", DType.nvarchar, Trim(""), ParaDirection.input, True)
        obj.AddCmdParameter("@UpOPStock", DType.varchar, Val(txtOPStock.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxPer", DType.int, Val(txtTaxPer.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxType", DType.varchar, Trim(cmbTaxType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPurchasePrice", DType.float, Val(txtPurchasePrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMRP", DType.float, Val(txtMRP.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSalesPrice", DType.float, Val(txtsalesprice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSalesPrice1", DType.float, Val(txtAlterPrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMfgBy", DType.varchar, Trim(cmbMfgName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark", DType.varchar, Trim(txtremark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsSale", DType.Bit, chksales.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsPurchase", DType.Bit, chkpurchase.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.Bit, chkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpFlag", DType.varchar, "", ParaDirection.input, True)

        If IsNothing(pbImg1.Image) = True Then
            obj.AddCmdParameter("@UpImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@Upimage", DType.img, DBNull.Value, ParaDirection.input, True)
        Else
            getImage(Trim(txtImgPath1.Text))
            obj.AddCmdParameter("@UpImagePath", DType.varchar, Trim(txtImgPath1.Text), ParaDirection.input, True)
            obj.AddCmdParameter("@Upimage", DType.img, imgByteArray, ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@UpBranchId", DType.int, Val(S_BranchId), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Update Products Set Flag = 'Delete' Where ItemId=" & Val(lblItemId.Text)
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub getCode()
        sql_query = "Select  'MAT' + RIGHT('0000' + CAST(ISNULL(Count(*), 0) + 1 AS VARCHAR(10)), 4) From Products Where ItemType In ('Material') And Flag <> 'Delete' 
                    And BranchId = " & S_BranchId
        txtCode.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub PrepareBarCode(ByVal _SaleId As Integer, ByVal print As Boolean, ByVal rptName As String, ByVal RightClick As Boolean)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & rptName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next
        '======= Load BarCode ========
        Dim _ds As New DataSet1()
        Dim row As Integer = 0
        If RightClick = True Then
            For i As Integer = 1 To Val(txtCopy.Text)
                _ds.Tables("BarCode").Rows.Add()
                _ds.Tables("BarCode").Rows(row)("ItemId") = Val(lblItemId.Text)
                _ds.Tables("BarCode").Rows(row)("Code") = Trim(txtCode.Text)
                _ds.Tables("BarCode").Rows(row)("BarCode") = Trim(txtbarcode.Text)
                _ds.Tables("BarCode").Rows(row)("ItemName") = Trim(txtItemName.Text)
                _ds.Tables("BarCode").Rows(row)("Description") = Trim(txtdescription.Text)
                _ds.Tables("BarCode").Rows(row)("ItemType") = Trim(cmbItemSize.Text)
                _ds.Tables("BarCode").Rows(row)("Category") = Trim(cmbcategory.Text)
                _ds.Tables("BarCode").Rows(row)("Unit") = Trim(cmbUnit.Text)
                _ds.Tables("BarCode").Rows(row)("HSNCode") = Trim(txtHSNCode.Text)
                _ds.Tables("BarCode").Rows(row)("OPStock") = Val(txtOPStock.Text)
                _ds.Tables("BarCode").Rows(row)("PurchasePrice") = Val(txtPurchasePrice.Text)
                _ds.Tables("BarCode").Rows(row)("MRP") = Val(txtMRP.Text)
                _ds.Tables("BarCode").Rows(row)("SalesPrice") = Trim(txtsalesprice.Text)
                _ds.Tables("BarCode").Rows(row)("MfgBy") = Trim(cmbMfgName.Text)
                _ds.Tables("BarCode").Rows(row)("Remark") = Trim(txtremark.Text)
                _ds.Tables("BarCode").Rows(row)("Color") = Trim(cmbcolor.Text)
                _ds.Tables("BarCode").Rows(row)("CName") = Trim(S_BranchName)
                row += 1
            Next
        Else
            For i As Integer = 0 To gvData.RowCount - 1
                If gvData.GetRowCellValue(i, "YN") = True Then
                    For j As Integer = 1 To Val(txtCopy.Text)
                        _ds.Tables("BarCode").Rows.Add()
                        _ds.Tables("BarCode").Rows(row)("ItemId") = Val(gvData.GetFocusedRowCellValue("ItemId"))
                        _ds.Tables("BarCode").Rows(row)("Code") = Trim(gvData.GetFocusedRowCellValue("Code"))
                        _ds.Tables("BarCode").Rows(row)("BarCode") = Trim(gvData.GetFocusedRowCellValue("BarCode"))
                        _ds.Tables("BarCode").Rows(row)("ItemName") = Trim(gvData.GetFocusedRowCellValue("ItemName"))
                        _ds.Tables("BarCode").Rows(row)("Description") = Trim(gvData.GetFocusedRowCellValue("Description"))
                        _ds.Tables("BarCode").Rows(row)("ItemType") = Trim(gvData.GetFocusedRowCellValue("ItemType"))
                        _ds.Tables("BarCode").Rows(row)("Category") = Trim(gvData.GetFocusedRowCellValue("Category"))
                        _ds.Tables("BarCode").Rows(row)("Unit") = Trim(gvData.GetFocusedRowCellValue("Unit"))
                        _ds.Tables("BarCode").Rows(row)("HSNCode") = Trim(gvData.GetFocusedRowCellValue("HSNCode"))
                        _ds.Tables("BarCode").Rows(row)("OPStock") = Val(gvData.GetFocusedRowCellValue("OPStock"))
                        _ds.Tables("BarCode").Rows(row)("PurchasePrice") = Val(gvData.GetFocusedRowCellValue("PurchasePrice"))
                        _ds.Tables("BarCode").Rows(row)("MRP") = Val(gvData.GetFocusedRowCellValue("MRP"))
                        _ds.Tables("BarCode").Rows(row)("SalesPrice") = Trim(gvData.GetFocusedRowCellValue("SalesPrice"))
                        _ds.Tables("BarCode").Rows(row)("MfgBy") = Trim(gvData.GetFocusedRowCellValue("MfgBy"))
                        _ds.Tables("BarCode").Rows(row)("Remark") = Trim(gvData.GetFocusedRowCellValue("Remark"))
                        _ds.Tables("BarCode").Rows(row)("Color") = Trim(gvData.GetFocusedRowCellValue("Color"))
                        _ds.Tables("BarCode").Rows(row)("CName") = Trim(S_BranchName)
                        row += 1
                    Next
                End If
            Next
        End If
        '==============================

        stiRptV.RegData("Barcode", _ds.Tables(0))
        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()
        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", print)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDIUser
        If print = True Then
            stiRptV.Print(True)
        Else
            frmRpt.Show()
        End If
    End Sub

#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Trim(txtItemName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Item Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtItemName.Focus()
            Exit Sub
        End If

        'If Trim(cmbItemSize.EditValue) = "" Then
        '    XtraMessageBox.Show("Please Specify Item Size", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbItemSize.Focus()
        '    Exit Sub
        'End If

        If Trim(cmbItemType.Text) = "" Then
            XtraMessageBox.Show("Please Specify Item Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbItemType.Focus()
            Exit Sub
        End If

        'If Trim(cmbcategory.EditValue) = "" Then
        '    XtraMessageBox.Show("Please Specify Item category", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbcategory.Focus()
        '    Exit Sub
        'End If

        'If Trim(cmbcolor.Text) = "" Then
        '    XtraMessageBox.Show("Please Specify Item Color", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbcolor.Focus()
        '    Exit Sub
        'End If

        If Trim(cmbUnit.Text) = "" Then
            XtraMessageBox.Show("Please Specify Unit Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbUnit.Focus()
            Exit Sub
        End If

        'If Trim(cmbMfgName.EditValue) = "" Then
        '    XtraMessageBox.Show("Please Specify Menufacture Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbMfgName.Focus()
        '    Exit Sub
        'End If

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
        SaveLayout(gvData, "MaterialMaster", Me)
    End Sub

    Private Sub FrmCashbank_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        autoCompleteTextbox("Select Distinct itemname From Products", txtItemName)
        loadtime()

        combofill(cmbItemSize, "select GroupId, GroupName From GroupMaster where GroupType='Item Size' order by DispSrNo", "Size")
        combofill(cmbcategory, "select GroupId, GroupName From GroupMaster where GroupType='Item Category' order by DispSrNo", "Item Category")
        combofill(cmbcolor, "select GroupId, GroupName From GroupMaster where GroupType='Item Color' order by DispSrNo", "Item Color")
        combofill(cmbUnit, "select GroupId, GroupName From GroupMaster where GroupType='Unit' order by DispSrNo", "Unit")
        combofill(cmbMfgName, "select GroupId, GroupName From GroupMaster where GroupType='Mfg Name' order by DispSrNo", "Mfg Name")
        cmbTaxType.SelectedIndex = 1
        btnAdd.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill("")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToDelete("Items") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Items") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        'If checkRightsToDelete("Items") = False Then
        '    XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        sql_query = "Select IsNull(Code,'') As PattCode  From View_BOM Where IssueId = " & lblItemId.Text
        Dim tmpCode As String = obj.ExecuteScaler(sql_query)
        If tmpCode <> "" Then
            MsgBox("Material cannot be deleted because it is used in PatternMaster" & vbCrLf & " PatternCode : " & tmpCode, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(EntryNo,'') As EntryNo From CuttingMaster Where ItemId = " & lblItemId.Text
        Dim tmpEntryNo As String = obj.ExecuteScaler(sql_query)
        If tmpEntryNo <> "" Then
            MsgBox("Material cannot be deleted because it is used in Cutting" & vbCrLf & " Entry No: " & tmpEntryNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(BillNo,'') As BillNo From view_PurchaseDetail Where IsNull(PdFlag,'') <> 'Delete' And ItemId = " & lblItemId.Text
        Dim tmpBillNo As String = obj.ExecuteScaler(sql_query)
        If tmpBillNo <> "" Then
            MsgBox("Material cannot be deleted because it is used in Purchase" & vbCrLf & " Bill No: " & tmpBillNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(BillNo,'') As BillNo From View_Salesdetail Where IsNull(SdFlag,'') <> 'Delete' And ItemId = " & lblItemId.Text
        Dim tmpSalesBillNo As String = obj.ExecuteScaler(sql_query)
        If tmpSalesBillNo <> "" Then
            MsgBox("Material cannot be deleted because it is used in Sales" & vbCrLf & " Bill No: " & tmpBillNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select IsNull(EntryNo,'') As BillNo From View_Milldetail Where ItemId = " & lblItemId.Text
        Dim tmpMillNo As String = obj.ExecuteScaler(sql_query)
        If tmpMillNo <> "" Then
            MsgBox("Material cannot be deleted because it is used in Mill" & vbCrLf & " Bill No: " & tmpMillNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
            Exit Sub
        End If

        sql_query = "Select * From StockAdjust Where ItemId = " & lblItemId.Text
        If Val(obj.ExecuteScaler(sql_query)) <> 0 Then
            MsgBox("Material cannot be deleted because Stock Entry Found", MsgBoxStyle.Exclamation, "Delete Not Allowed")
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
        If checkRightsToEdit("Items") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        editClickTime()
    End Sub

    Private Sub txtHSNCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cmbItemType.KeyPress, txtremark.KeyPress, txtItemName.KeyPress, txtImgPath1.KeyPress, txtHSNCode.KeyPress, cmbTaxType.KeyPress, txtdescription.KeyPress, txtCode.KeyPress, txtbarcode.KeyPress, cmbUnit.KeyPress, cmbItemSize.KeyPress, cmbMfgName.KeyPress, cmbcolor.KeyPress, cmbcategory.KeyPress, chksales.KeyPress, chkpurchase.KeyPress, chkActive.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbUnit_Enter(sender As Object, e As EventArgs) Handles cmbUnit.Enter, cmbItemSize.Enter, cmbMfgName.Enter, cmbcolor.Enter, cmbcategory.Enter
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            '     lkp.BackColor = Color.LightCyan
            lkp.ShowPopup()
        End If

    End Sub

    Private Sub txtPurchasePrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsalesprice.KeyPress, txtTaxPer.KeyPress, txtOPStock.KeyPress, txtPurchasePrice.KeyPress, txtMRP.KeyPress, txtAlterPrice.KeyPress, txtCopy.KeyPress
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

    Private Sub txtImgPath1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtImgPath1.KeyDown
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

    Private Sub txtImgPath1_TextChanged(sender As Object, e As EventArgs) Handles txtImgPath1.DoubleClick, lblBrowse.Click
        txtImgPath1.Text = M_getImagePath(Me)
        pbImg1.ImageLocation = txtImgPath1.Text
    End Sub

    Private Sub cmbTaxType_Enter(sender As Object, e As EventArgs) Handles cmbTaxType.Enter
        cmbTaxType.DroppedDown = True
    End Sub

    Private Sub btnremove_Click(sender As Object, e As EventArgs) Handles btnremove.Click
        Dim dmsg As DialogResult
        dmsg = MsgBox("sure to Remove Image", MsgBoxStyle.YesNo)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            txtImgPath1.Clear()
            pbImg1.Image = Nothing
        End If
    End Sub

    Private Sub txtbarcode_Leave(sender As Object, e As EventArgs) Handles txtTaxPer.Leave, txtsalesprice.Leave, txtremark.Leave, txtPurchasePrice.Leave, txtOPStock.Leave, txtMRP.Leave, txtItemName.Leave, txtHSNCode.Leave, txtdescription.Leave, txtbarcode.Leave, txtAlterPrice.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_Leave(sender As Object, e As EventArgs) Handles cmbUnit.Leave, cmbItemSize.Leave, cmbMfgName.Leave, cmbcolor.Leave, cmbcategory.Leave
        Dim txt As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbTaxType_Leave(sender As Object, e As EventArgs) Handles cmbTaxType.Leave
        cmbTaxType.BackColor = Color.White
        cmbTaxType.ForeColor = Color.Black
    End Sub

    Private Sub txtbarcode_GotFocus(sender As Object, e As EventArgs) Handles txtTaxPer.GotFocus, txtsalesprice.GotFocus, txtremark.GotFocus, txtPurchasePrice.GotFocus, txtOPStock.GotFocus, txtMRP.GotFocus, txtItemName.GotFocus, txtHSNCode.GotFocus, txtdescription.GotFocus, txtbarcode.GotFocus, txtAlterPrice.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_GotFocus(sender As Object, e As EventArgs) Handles cmbUnit.GotFocus, cmbItemSize.GotFocus, cmbMfgName.GotFocus, cmbcolor.GotFocus, cmbcategory.GotFocus
        Dim txt As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbTaxType_GotFocus(sender As Object, e As EventArgs) Handles cmbTaxType.GotFocus
        cmbTaxType.BackColor = Color.PaleGreen
        cmbTaxType.ForeColor = Color.Black
    End Sub

    Private Sub txtF_ItemName_TextChanged(sender As Object, e As EventArgs) Handles txtF_ItemName.TextChanged
        If gvData.Columns("ItemName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtF_ItemName.Text & "%'")
        End If
    End Sub

    Private Sub txtF_BarCode_TextChanged(sender As Object, e As EventArgs) Handles txtF_BarCode.TextChanged
        If gvData.Columns("BarCode") IsNot Nothing Then
            gvData.Columns("BarCode").FilterInfo = New ColumnFilterInfo("[BarCode] LIKE '%" & txtF_BarCode.Text & "%'")
        End If
    End Sub

    Private Sub SumToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SumToolStripMenuItem.Click
        SummarySum(gvData)
    End Sub

    Private Sub CountToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CountToolStripMenuItem.Click
        SummaryCount(gvData)
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveToolStripMenuItem.Click
        SummaryRemove(gvData)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("ItemId") = Val(lblItemId.Text) Then
                PrepareBarCode(Val(lblItemId.Text), False, S_BarCodeReportFileName, False)
            Else
                MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub ViewBarCodeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewBarCodeToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("ItemId") = Val(lblItemId.Text) Then
                PrepareBarCode(Val(lblItemId.Text), False, S_BarCodeReportFileName, True)
            Else
                MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub PrintBarCodeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintBarCodeToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("ItemId") = Val(lblItemId.Text) Then
                PrepareBarCode(Val(lblItemId.Text), True, S_BarCodeReportFileName, False)
            Else
                MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub txtTaxPer_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtTaxPer.Validating
        If Val(txtTaxPer.Text) > 0 Then
            If cmbTaxType.SelectedIndex = 1 Then
                cmbTaxType.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub txtItemName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemName.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtsalesprice_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtsalesprice.Validating
        If txtAlterPrice.Text = "" Then
            txtAlterPrice.Text = Val(txtsalesprice.Text)
        End If
        If txtMRP.Text = "" Then
            txtMRP.Text = Val(txtPurchasePrice.Text)
        End If
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectAllToolStripMenuItem.Click
        For i As Integer = 0 To gvData.RowCount - 1
            gvData.SetRowCellValue(i, "YN", True)
        Next
    End Sub

    Private Sub UnSelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnSelectAllToolStripMenuItem.Click
        For i As Integer = 0 To gvData.RowCount - 1
            gvData.SetRowCellValue(i, "YN", False)
        Next
    End Sub

    Private Sub cmbtype_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbUnit.KeyDown, cmbItemSize.KeyDown, cmbMfgName.KeyDown, cmbcolor.KeyDown, cmbcategory.KeyDown
        If e.KeyCode = Keys.F3 Then
            Select Case sender.Name
                Case "cmbItemSize"
                    S_insert_GroupMaster("Item Size", Trim(sender.text))
                    combofill(cmbItemSize, "select GroupId, GroupName From GroupMaster where GroupType='Item Size' order by DispSrNo", "Type")
                    Exit Select
                Case "cmbcategory"
                    S_insert_GroupMaster("Item Category", Trim(sender.text))
                    combofill(cmbcategory, "select GroupId, GroupName From GroupMaster where GroupType='Item Category' order by DispSrNo", "Item Category")
                    Exit Select
                Case "cmbcolor"
                    S_insert_GroupMaster("Item Color", Trim(sender.text))
                    combofill(cmbcolor, "select GroupId, GroupName From GroupMaster where GroupType='Item Color' order by DispSrNo", "Item Color")
                    Exit Select
                Case "cmbUnit"
                    S_insert_GroupMaster("Unit", Trim(sender.text))
                    combofill(cmbUnit, "select GroupId, GroupName From GroupMaster where GroupType='Unit' order by DispSrNo", "Unit")
                    Exit Select
                Case "cmbMfgName"
                    S_insert_GroupMaster("Mfg Name", Trim(sender.text))
                    combofill(cmbMfgName, "select GroupId, GroupName From GroupMaster where GroupType='Mfg Name' order by DispSrNo", "Mfg Name")
                    Exit Select
            End Select
        End If
    End Sub

    Private Sub cmbItemType_Enter(sender As Object, e As EventArgs) Handles cmbItemType.Enter
        cmbItemType.DroppedDown = True
    End Sub

#End Region

End Class