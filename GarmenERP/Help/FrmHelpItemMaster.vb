Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports Stimulsoft.Report

Public Class FrmHelpItemMaster

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmHelpItemMaster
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

    Public Sub autoCompleteTextbox(ByVal txtName As TextBox)
        Dim Collection As New AutoCompleteStringCollection()
        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            Collection.Add(ds.Tables(0).Rows(i)(3))
        Next

        txtName.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtName.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtName.AutoCompleteCustomSource = Collection
    End Sub

    Public Sub gridfill()
        ds.Clear()

        If S_ShowBranchWiseItem = "Yes" Then
            sql_query = "Select  * From View_ItemMaster Where Flag <> 'Delete' And ItemType In ('Fabric','Material') And BranchId = " & S_BranchId & " Order By ItemId Desc"
        Else
            sql_query = "Select  * From View_ItemMaster Where Flag <> 'Delete' And ItemType In ('Fabric','Material') And  CId= " & S_CId & " Order By ItemId Desc"
        End If
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("ItemName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("ItemName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "HelpItemMaster")
    End Sub

    Public Sub AllClear()
        lblItemId.Text = ""
        txtAddQty.Text = ""
        txtPCS.Text = ""
        txtCode.Clear()
        txtbarcode.Clear()
        txtItemName.Clear()
        txtdescription.Clear()
        txtHSNCode.Clear()
        txtOPStock.Clear()
        txtPurchasePrice.Clear()
        txtMRP.Clear()
        txtsalesprice.Clear()
        txtAlterPrice.Clear()
        txtRemark.Clear()
        txtTaxPer.Text = ""
        txtDisc_Per.Clear()
        txtDisc_Amt.Clear()
        txtDisc_Per.Clear()
        txtDisc_Amt.Clear()
        txttaxableamt.Clear()
        txtTotalAmt.Clear()
        txtGstAmt.Clear()
        cmbcategory.Text = ""
        cmbcolor.Text = ""
        cmbMfgName.Text = ""
        cmbSize.Text = ""
        cmbUnit.Text = ""
        lblStk.Text = "0"
        chksales.Checked = True
        chkpurchase.Checked = True
        chkActive.Checked = True
        btnSave.Visible = True
        btnAdd.Visible = False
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
        cmbSize.EditValue = gvData.GetFocusedRowCellValue("ItemType")
        cmbcategory.EditValue = gvData.GetFocusedRowCellValue("Category")
        cmbcolor.EditValue = gvData.GetFocusedRowCellValue("Color")
        cmbUnit.EditValue = gvData.GetFocusedRowCellValue("Unit")
        txtHSNCode.Text = gvData.GetFocusedRowCellValue("HSNCode")
        'txtOPStock.Text = gvData.GetFocusedRowCellValue("OPStock")
        txtTaxPer.Text = gvData.GetFocusedRowCellValue("TaxPer")
        cmbTaxType.Text = gvData.GetFocusedRowCellValue("TaxType")
        txtPurchasePrice.Text = gvData.GetFocusedRowCellValue("PurchasePrice")
        txtMRP.Text = gvData.GetFocusedRowCellValue("MRP")
        txtsalesprice.Text = gvData.GetFocusedRowCellValue("SalesPrice")
        txtAlterPrice.Text = gvData.GetFocusedRowCellValue("PurchasePrice")
        cmbMfgName.EditValue = gvData.GetFocusedRowCellValue("MfgBy")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark")
        chksales.Checked = gvData.GetFocusedRowCellValue("IsSale")
        chkpurchase.Checked = gvData.GetFocusedRowCellValue("IsPurchase")
        chkActive.Checked = gvData.GetFocusedRowCellValue("IsActive")
        'txtAddQty.Text = 1
        txtPCS.Text = 1
        'lblStk.Text = S_GetClosingStk(Today.Date, Val(lblItemId.Text))
        'If S_HelpItem = "FrmPurchaseMaster" Then
        '    lblItemId.Text = 0
        '    getCode()
        '    getBarCode()
        'End If
        btnAdd.Visible = True
        btnSave.Visible = False
        txtPCS.Focus()
    End Sub

    Public Sub loadtime()
        gridfill()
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
        obj.AddCmdParameter("@InsBarCode", DType.varchar, Trim(txtbarcode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemName", DType.varchar, Trim(txtItemName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDescription", DType.varchar, Trim(txtdescription.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemSize", DType.nvarchar, Trim(cmbSize.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemType", DType.varchar, Trim(cmbItemType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCategory", DType.varchar, Trim(cmbcategory.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsColor", DType.varchar, Trim(cmbcolor.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsUnit", DType.varchar, Trim(cmbUnit.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsHSNCode", DType.varchar, Trim(txtHSNCode.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCatelogId", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSKUId", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOPStock", DType.varchar, Val(txtOPStock.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxPer", DType.int, Val(txtTaxPer.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxType", DType.varchar, Trim(cmbTaxType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchasePrice", DType.float, Val(txtPurchasePrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMRP", DType.float, Val(txtMRP.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesPrice", DType.float, Val(txtsalesprice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesPrice1", DType.float, Val(txtAlterPrice.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMfgBy", DType.varchar, Trim(cmbMfgName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsSale", DType.Bit, chksales.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsPurchase", DType.Bit, chkpurchase.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, chkActive.Checked, ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsFlag", DType.varchar, "", ParaDirection.input, True)

        obj.AddCmdParameter("@InsImagePath", DType.varchar, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@Insimage", DType.img, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, Trim(My.Computer.Name), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_TIme", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsS_SessionId", DType.int, Val(S_SesssionId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurUser", DType.int, Val(loggedUser), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, Val(S_BranchId), ParaDirection.input, True)
        obj.ExecuteCommand()

        Insert_setvalue()
    End Sub

    Public Sub Insert_setvalue()
        Select Case S_HelpItem
            Case "FrmPurchaseMaster"
                FrmPurchaseMaster.fillItemData()
                sql_query = "Select IsNull(Max(ItemId),0) From Products Where ItemName = '" & Trim(txtItemName.Text) & "' And IsActive = 'True' And Flag <> 'Delete'"
                Dim itemId As Integer = obj.ExecuteScaler(sql_query)
                If FrmPurchaseMaster.gvPurchaseDetail.GetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.RowCount - 1, "ItemId") > 1 Then
                    FrmPurchaseMaster.gvPurchaseDetail.AddNewRow()
                End If
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(FrmPurchaseMaster.gvPurchaseDetail.RowCount - 1 + 1))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemCode", Trim(txtCode.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "BarCode", Trim(txtbarcode.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemId", Val(itemId))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemName", Trim(txtItemName.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "PCS", Val(txtPCS.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Qty", Val(txtAddQty.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemRate", Val(txtPurchasePrice.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Disc_Per", Val(txtDisc_Per.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Disc_Amt", Val(txtDisc_Amt.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "TaxPer", Val(txtTaxPer.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "TaxType", Trim(cmbTaxType.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "UOM", Trim(cmbUnit.Text))
                FrmPurchaseMaster.CellValueChanging()
                FrmPurchaseMaster.gvPurchaseDetail.AddNewRow()
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(FrmPurchaseMaster.gvPurchaseDetail.RowCount - 1 + 1))
                FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle = FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle + 1
                AllClear()
                Me.Close()
                Exit Select
            Case "FrmSaleMaster_Barcode"
                FrmSales_Barcode.fillItemData()
                sql_query = "Select IsNull(Max(ItemId),0) From Products Where ItemName = '" & Trim(txtItemName.Text) & "' And IsActive = 'True' And Flag <> 'Delete'"
                Dim itemId As Integer = obj.ExecuteScaler(sql_query)
                If FrmSales_Barcode.gvSaleDetail.GetRowCellValue(FrmSales_Barcode.gvSaleDetail.RowCount - 1, "ItemId") > 1 Then
                    FrmSales_Barcode.gvSaleDetail.AddNewRow()
                End If
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "SrNo", Val(FrmSales_Barcode.gvSaleDetail.RowCount - 1 + 1))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemCode", Trim(txtCode.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "BarCode", Trim(txtbarcode.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemId", Val(itemId))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemName", Trim(txtItemName.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Qty", Val(txtAddQty.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemRate", Val(txtsalesprice.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Disc_Per", Val(txtDisc_Per.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Disc_Amt", Val(txtDisc_Amt.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "TaxPer", Val(txtTaxPer.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "TaxType", Trim(cmbTaxType.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "UOM", Trim(cmbUnit.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Clostk", Val(lblStk.Text))
                FrmSales_Barcode.CellValueChanging()
                FrmSales_Barcode.gvSaleDetail.AddNewRow()
                FrmSales_Barcode.gvSaleDetail.FocusedRowHandle = FrmSales_Barcode.gvSaleDetail.FocusedRowHandle + 1
                AllClear()
                Me.Close()
                Exit Select
        End Select
    End Sub

    Public Sub setvalue()

        Select Case S_HelpItem
            Case "FrmPurchaseMaster"
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(FrmPurchaseMaster.gvPurchaseDetail.RowCount - 1 + 1))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemCode", Trim(gvData.GetFocusedRowCellValue("ItemCode")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "BarCode", Trim(gvData.GetFocusedRowCellValue("BarCode")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemId", Val(gvData.GetFocusedRowCellValue("ItemId")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemName", Trim(gvData.GetFocusedRowCellValue("ItemName")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "PCS", Val(txtPCS.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Qty", Val(1))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "ItemRate", Val(gvData.GetFocusedRowCellValue("PurchasePrice")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Disc_Per", Val(txtDisc_Per.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "Disc_Amt", Val(txtDisc_Amt.Text))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "TaxPer", Val(gvData.GetFocusedRowCellValue("TaxPer")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "TaxType", Trim(gvData.GetFocusedRowCellValue("TaxType")))
                FrmPurchaseMaster.gvPurchaseDetail.SetRowCellValue(FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle, "UOM", Trim(gvData.GetFocusedRowCellValue("Unit")))
                FrmPurchaseMaster.CellValueChanging()
                FrmPurchaseMaster.gvPurchaseDetail.AddNewRow()
                FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle = FrmPurchaseMaster.gvPurchaseDetail.FocusedRowHandle + 1
                AllClear()
                Me.Close()
                Exit Select
            Case "FrmSaleMaster_Barcode"
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "SrNo", Val(FrmSales_Barcode.gvSaleDetail.RowCount - 1 + 1))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemCode", Trim(gvData.GetFocusedRowCellValue("ItemCode")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "BarCode", Trim(gvData.GetFocusedRowCellValue("BarCode")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemId", Val(gvData.GetFocusedRowCellValue("ItemId")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemName", Trim(gvData.GetFocusedRowCellValue("ItemName")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Qty", Val(1))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "ItemRate", Val(gvData.GetFocusedRowCellValue("SalesPrice")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Disc_Per", Val(txtDisc_Per.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "Disc_Amt", Val(txtDisc_Amt.Text))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "TaxPer", Val(gvData.GetFocusedRowCellValue("TaxPer")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "TaxType", Trim(gvData.GetFocusedRowCellValue("TaxType")))
                FrmSales_Barcode.gvSaleDetail.SetRowCellValue(FrmSales_Barcode.gvSaleDetail.FocusedRowHandle, "UOM", Trim(gvData.GetFocusedRowCellValue("Unit")))
                FrmSales_Barcode.CellValueChanging()
                FrmSales_Barcode.gvSaleDetail.AddNewRow()
                FrmSales_Barcode.gvSaleDetail.FocusedRowHandle = FrmSales_Barcode.gvSaleDetail.FocusedRowHandle + 1
                AllClear()
                Me.Close()
                Me.Close()
                Exit Select
        End Select
    End Sub

    Public Sub getCode()
        sql_query = "Select '00' + Convert(Varchar(255),isNull(max(Cast(Code As int)),0) + 1) From Products Where Flag <> 'Delete' And Isnumeric(Code) = 1 And BranchId = " & S_BranchId
        txtCode.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub getBarCode()
        sql_query = "Select '" & Trim(S_BarCodeStartWith) & "' + Convert(Varchar(255),isNull(max(Cast(barcode As int)),0) + 1) From Products Where Flag <> 'Delete' And Isnumeric(barcode) = 1 And BranchId = " & S_BranchId
        txtbarcode.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Public Function checkBarCode() As Boolean
        If edit_ins = 1 Then
            exitBarCode = obj.ExecuteScaler("Select BarCode From Products where Flag <> 'Delete' And  BarCode='" & Trim(txtbarcode.Text) & "' And BranchId = " & S_BranchId)
            If Trim(txtbarcode.Text) = exitBarCode Then
                Return True
            Else
                Return False
            End If
        Else
            exitBarCode = obj.ExecuteScaler("Select BarCode From Products where Flag <> 'Delete' And ItemId <>" & Val(lblItemId.Text) & " and BarCode='" & Trim(txtbarcode.Text) & "' And BranchId = " & S_BranchId)
            If Trim(txtbarcode.Text) = exitBarCode Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

#End Region

#Region "Events"

    Private Sub FrmHelpItemMaster_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        AllClear()
        loadtime()
        'autoCompleteTextbox(txtItemName)

        combofill(cmbSize, "select GroupId, GroupName From GroupMaster where GroupType='Item Type' order by DispSrNo", "Type")
        combofill(cmbcategory, "select GroupId, GroupName From GroupMaster where GroupType='Item Category' order by DispSrNo", "Item Category")
        combofill(cmbcolor, "select GroupId, GroupName From GroupMaster where GroupType='Item Color' order by DispSrNo", "Item Color")
        combofill(cmbUnit, "select GroupId, GroupName From GroupMaster where GroupType='Unit' order by DispSrNo", "Unit")
        combofill(cmbMfgName, "select GroupId, GroupName From GroupMaster where GroupType='Mfg Name' order by DispSrNo", "Mfg Name")
        'getCode()
        'getBarCode()
        txtItemName.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If Trim(txtItemName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Item Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtItemName.Focus()
            Exit Sub
        End If

        If Trim(cmbSize.EditValue) = "" Then
            XtraMessageBox.Show("Please Specify Item Size", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbSize.Focus()
            Exit Sub
        End If

        If Trim(cmbItemType.Text) = "" Then
            XtraMessageBox.Show("Please Select Item Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbItemType.Focus()
            Exit Sub
        End If

        If Trim(cmbcategory.EditValue) = "" Then
            XtraMessageBox.Show("Please Specify Item category", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbcategory.Focus()
            Exit Sub
        End If

        If Trim(cmbcolor.Text) = "" Then
            XtraMessageBox.Show("Please Specify Item Color", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbcolor.Focus()
            Exit Sub
        End If

        If Trim(cmbUnit.Text) = "" Then
            XtraMessageBox.Show("Please Specify Unit Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbUnit.Focus()
            Exit Sub
        End If

        If Trim(cmbMfgName.EditValue) = "" Then
            XtraMessageBox.Show("Please Specify Menufacture Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbMfgName.Focus()
            Exit Sub
        End If

        If txtCode.Text = "" Then
            getCode()
        End If

        If txtbarcode.Text = "" Then
            getBarCode()
        Else
            If checkBarCode() = True Then
                MsgBox("BarCode Already Exists, Please Specify Another One", MsgBoxStyle.Critical)
                txtbarcode.Focus()
                Exit Sub
            End If
        End If

        Dim dmsg As DialogResult
        dmsg = MsgBox("Sure To Add Item ?", MsgBoxStyle.YesNo)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            Insert()
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub gcData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        Filldata()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Insert_setvalue()
        'setvalue()
    End Sub

    Private Sub Guna2GradientButton1_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        AllClear()
    End Sub

    Private Sub cmbUnit_Enter(sender As Object, e As EventArgs)
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            lkp.ShowPopup()
        End If
    End Sub

    Private Sub txtPurchasePrice_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtsalesprice.KeyPress, txtHSNCode.KeyPress, txtTaxPer.KeyPress, txtOPStock.KeyPress, txtPurchasePrice.KeyPress, txtMRP.KeyPress, txtAlterPrice.KeyPress, txtPCS.KeyPress, txtAddQty.KeyPress, txtDisc_Per.KeyPress, txtDisc_Amt.KeyPress, txttaxableamt.KeyPress, txtGstAmt.KeyPress, txtTotalAmt.KeyPress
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

    Private Sub txtItemName_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtCode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark.KeyPress, txtdescription.KeyPress, cmbUnit.KeyPress, cmbSize.KeyPress, cmbTaxType.KeyPress, cmbMfgName.KeyPress, cmbcolor.KeyPress, cmbcategory.KeyPress, btnSave.KeyPress, btnRefresh.KeyPress, btnAdd.KeyPress, cmbItemType.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbTaxType_Enter(sender As Object, e As EventArgs) Handles cmbTaxType.Enter, cmbItemType.Enter
        sender.DroppedDown = True
    End Sub

    Private Sub txtItemName_TextChanged(sender As Object, e As EventArgs) Handles txtItemName.TextChanged
        If gvData.Columns("ItemName") IsNot Nothing Then
            gvData.Columns("ItemName").FilterInfo = New ColumnFilterInfo("[ItemName] LIKE '%" & txtItemName.Text & "%'")
        End If
    End Sub

    Private Sub txtbarcode_TextChanged(sender As Object, e As EventArgs) Handles txtbarcode.TextChanged
        If gvData.Columns("BarCode") IsNot Nothing Then
            gvData.Columns("BarCode").FilterInfo = New ColumnFilterInfo("[BarCode] LIKE '%" & txtbarcode.Text & "%'")
        End If
    End Sub

    Private Sub btnRefresh_GotFocus(sender As Object, e As EventArgs) Handles btnSave.GotFocus, btnRefresh.GotFocus, btnAdd.GotFocus, btnClear.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

    Private Sub btnRefresh_Leave(sender As Object, e As EventArgs) Handles btnRefresh.Leave, btnAdd.Leave, btnSave.Leave, btnClear.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub txtbarcode_Leave(sender As Object, e As EventArgs) Handles txtsalesprice.Leave, txtRemark.Leave, txtOPStock.Leave, txtMRP.Leave, txtItemName.Leave, txtHSNCode.Leave, txtdescription.Leave, txtbarcode.Leave, txtAlterPrice.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_Leave(sender As Object, e As EventArgs) Handles cmbUnit.Leave, cmbSize.Leave, cmbMfgName.Leave, cmbcolor.Leave, cmbcategory.Leave
        Dim txt As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbTaxType_Leave(sender As Object, e As EventArgs) Handles cmbTaxType.Leave
        cmbTaxType.BackColor = Color.White
        cmbTaxType.ForeColor = Color.Black
    End Sub

    Private Sub txtDisc_Leave(sender As Object, e As EventArgs) Handles txtDisc_Per.Leave, txtDisc_Amt.Leave, txtAddQty.Leave, txtPCS.Leave, txtGstAmt.Leave, txttaxableamt.Leave, txtTotalAmt.Leave, txtPurchasePrice.Leave, txtTaxPer.Leave
        sender.BackColor = Color.MistyRose
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtbarcode_GotFocus(sender As Object, e As EventArgs) Handles txtTaxPer.GotFocus, txtAddQty.GotFocus, txtPCS.GotFocus, txtsalesprice.GotFocus, txtRemark.GotFocus, txtPurchasePrice.GotFocus, txtOPStock.GotFocus, txtMRP.GotFocus, txtItemName.GotFocus, txtHSNCode.GotFocus, txtdescription.GotFocus, txtbarcode.GotFocus, txtAlterPrice.GotFocus, txtDisc_Per.GotFocus, txtDisc_Amt.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_GotFocus(sender As Object, e As EventArgs) Handles cmbUnit.GotFocus, cmbSize.GotFocus, cmbMfgName.GotFocus, cmbcolor.GotFocus, cmbcategory.GotFocus
        Dim txt As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbTaxType_GotFocus(sender As Object, e As EventArgs) Handles cmbTaxType.GotFocus
        cmbTaxType.BackColor = Color.PaleGreen
        cmbTaxType.ForeColor = Color.Black
    End Sub

    Private Sub txtTaxPer_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs)
        If Val(txtTaxPer.Text) > 0 Then
            If cmbTaxType.SelectedIndex = -1 Then
                cmbTaxType.SelectedIndex = 0
            End If
        End If
    End Sub

    Private Sub txtHSNCode_TextChanged(sender As Object, e As EventArgs) Handles txtHSNCode.TextChanged
        If gvData.Columns("HSNCode") IsNot Nothing Then
            gvData.Columns("HSNCode").FilterInfo = New ColumnFilterInfo("[HSNCode] LIKE '%" & txtHSNCode.Text & "%'")
        End If
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "HelpItemMaster", Me)
    End Sub

    Private Sub cmbtype_Enter(sender As Object, e As EventArgs) Handles cmbUnit.Enter, cmbSize.Enter, cmbMfgName.Enter, cmbcolor.Enter, cmbcategory.Enter
        If TypeOf sender Is DevExpress.XtraEditors.LookUpEdit Then
            Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
            lkp.ShowPopup()
        End If
    End Sub

    Private Sub txtbarcode_DoubleClick(sender As Object, e As EventArgs) Handles txtbarcode.DoubleClick
        getBarCode()
    End Sub

    Private Sub txtPurchasePrice_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtPurchasePrice.Validating
        If txtMRP.Text = "" Then
            txtMRP.Text = Val(txtPurchasePrice.Text)
        End If
    End Sub

    Private Sub txtsalesprice_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtsalesprice.Validating
        If txtAlterPrice.Text = "" Then
            txtAlterPrice.Text = Val(txtsalesprice.Text)
        End If
    End Sub

    Private Sub txtAddQty_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs)
        If S_AllowNagativeSales = "No" And S_HelpItem = "FrmSaleMaster_Barcode" Then
            If Val(txtAddQty.Text) > Val(lblStk.Text) + Val(txtOPStock.Text) Then
                txtAddQty.Text = 0
                MsgBox("Stock Not Available " & vbCrLf & " Clostk: " & lblStk.Text, MsgBoxStyle.Information)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub txtCode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtItemName.KeyDown, txtCode.KeyDown, txtbarcode.KeyDown
        Select Case e.KeyCode
            Case Keys.Down
                If gvData.RowCount > 0 Then
                    gvData.Focus()
                    gvData.FocusedRowHandle = 0
                End If
                Exit Select
            Case Keys.Enter
                SendKeys.Send("{Tab}")
                Exit Select
        End Select
    End Sub

    Private Sub gvData_KeyDown(sender As Object, e As KeyEventArgs) Handles gvData.KeyDown
        If e.KeyCode = Keys.Enter Then
            If gvData.SelectedRowsCount = 1 Then
                Filldata()
            End If
        End If
    End Sub

    Private Sub cmbtype_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbUnit.KeyDown, cmbSize.KeyDown, cmbMfgName.KeyDown, cmbcolor.KeyDown, cmbcategory.KeyDown
        If e.KeyCode = Keys.F3 Then
            Select Case sender.Name
                Case "cmbtype"
                    S_insert_GroupMaster("Item Type", Trim(sender.text))
                    combofill(cmbSize, "select GroupId, GroupName From GroupMaster where GroupType='Item Type' order by DispSrNo", "Type")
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

    Private Sub cmbtype_ButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbUnit.ButtonClick, cmbSize.ButtonClick, cmbMfgName.ButtonClick, cmbcolor.ButtonClick, cmbcategory.ButtonClick
        SendKeys.Send("{F3}")
    End Sub

    Private Sub txtPCS_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtTotalAmt.Validating, txtTaxPer.Validating, txttaxableamt.Validating, txtPurchasePrice.Validating, txtPCS.Validating, txtGstAmt.Validating, txtDisc_Per.Validating, txtDisc_Amt.Validating, txtAddQty.Validating

        Try
            Dim ItemTot As Decimal

            If S_HelpItem = "FrmPurchaseMaster" Then
                ItemTot = Val(txtPurchasePrice.Text) * Val(txtAddQty.Text)
            Else
                ItemTot = Val(txtsalesprice.Text) * Val(txtAddQty.Text)
            End If

            ' ===== DISCOUNT =====
            If Trim(sender.Name) = "txtDisc_Per" Then
                txtDisc_Amt.Text = Format((ItemTot * Val(txtDisc_Per.Text)) / 100, "0.00")
            ElseIf sender.Name = "txtDisc_Amt" Then
                If ItemTot <> 0 Then
                    txtDisc_Per.Text = Format((Val(txtDisc_Amt.Text) / ItemTot) * 100, "0.00")
                End If
            End If

            ' ===== AFTER DISCOUNT =====
            Dim AfterDisc As Decimal = ItemTot - Val(txtDisc_Amt.Text)

            ' ===== GST =====
            If UCase(cmbTaxType.Text) = "INCLUSIVE" Then

                txttaxableamt.Text = Format(AfterDisc / (1 + (Val(txtTaxPer.Text) / 100)), "0.00")
                txtGstAmt.Text = Format(AfterDisc - Val(txttaxableamt.Text), "0.00")
                txtTotalAmt.Text = Format(AfterDisc, "0.00")

            Else ' EXCLUSIVE

                txttaxableamt.Text = Format(AfterDisc, "0.00")
                txtGstAmt.Text = Format((AfterDisc * Val(txtTaxPer.Text)) / 100, "0.00")
                txtTotalAmt.Text = Format(Val(txttaxableamt.Text) + Val(txtGstAmt.Text), "0.00")
            End If

        Catch ex As Exception
        End Try

    End Sub




#End Region

End Class