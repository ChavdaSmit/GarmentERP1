Imports System.IO
Imports GarmentERP.AMSConnClass
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraSplashScreen
Imports System.Threading
Imports Stimulsoft.Report

Public Class FrmSales_Barcode

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmPurchaseMaster
    'Date:01/09/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim MaxSaleId As Integer
    Dim point As Boolean = False
    Dim _exitBillNo As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim UploadPdfPath As String
    Dim dtInvoiceDetail As New DataTable
    Dim tmpItemRate As Double
    Dim IsPrint As Boolean = False
    Dim IsPreview As Boolean = False
    Dim IsHold As Boolean = False
    Dim UpHold As Boolean = False
    Dim LedgerDetail As DevExpress.XtraEditors.SearchLookUpEdit
    Dim isEnterPressed As Boolean = False
    Dim CallingFiled, CallingMenu As String
    Dim _DefaultSP, _DefaultDrLedger, _DefaultSeries, _DefaultSalesType, _DefaultLedgerCode As String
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

    Public Sub combofill_SP(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("LedgerId").Visible = False
        cmbAll.Properties.Columns("LedgerName").Caption = HeaderText
    End Sub

    Public Sub combofill_ReciptLedger(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateColumns()
        cmbAll.Properties.Columns("LedgerId").Visible = False
        cmbAll.Properties.Columns("GroupName").Visible = False
        cmbAll.Properties.Columns("LedgerName").Caption = HraderText
        cmbAll.Properties.PopupWidth = 200
    End Sub

    Public Sub UpdateFiledSetting(ByVal TextBoxName As String, ByVal FiledType As String, ByVal FiledValue As String)
        sql_query = "Update FieldSettings SET " & FiledType & " = '" & FiledValue & "' Where TextBoxName = '" & TextBoxName & "' And UserId = " & loggedUserId
        obj.ExeQueryExecute(sql_query)
        'Dim textbox As TextBox = CType(Me.Controls(TextBoxName), TextBox)
        MsgBox("Filed Setting Updated", MsgBoxStyle.Information)
    End Sub

    Public Sub fillItemData()
        Dim tmpItem As New Data.DataSet
        Dim _filter As String = ""


        If S_ShowBranchWiseItem = "Yes" Then
            _filter = "And BranchId = " & S_BranchId
        End If

        sql_query = "Select ItemId, Code, BarCode, ItemName, SalesPrice As Rate, Unit, MRP, HSNCode, TaxPer, TaxType, ItemType, MfgBy From Products Where IsActive = 'True' And Flag <> 'Delete' " & _filter & "  order by Code "
        obj.LoadData(sql_query, tmpItem)

        repItemId.DataSource = tmpItem.Tables(0)
        repItemId.ValueMember = "ItemId"
        repItemId.DisplayMember = "ItemName"
        repItemId.PopulateViewColumns()

        repItemId.View.Columns("ItemId").Visible = False
        repItemId.View.Columns("Code").Visible = False
        repItemId.View.Columns("BarCode").Visible = True
        repItemId.View.Columns("Unit").Visible = False
        repItemId.View.Columns("MRP").Visible = False
        repItemId.View.Columns("TaxType").Visible = False
        repItemId.View.Columns("ItemType").Visible = False
        repItemId.View.Columns("MfgBy").Visible = False

        repItemId.View.Columns("ItemName").Caption = "Item Name"
        repItemId.View.Columns("BarCode").Caption = "Barcode"
        repItemId.View.Columns("ItemName").Width = 300
        repItemId.BestFitWidth = 300
        repItemId.PopupFormSize = New Size(0, 380)
    End Sub

    Public Sub gridfill(ByVal TopRows As String)
        ds.Clear()

        Dim _TopRows As String
        If TopRows = "" Then
            _TopRows = ""
        Else
            _TopRows = "Top(" & TopRows & ")"
        End If

        sql_query = "Select " & _TopRows & " * From View_SaleMaster Where SaleType In ('Tax Invoice', 'Retail Invoice', 'Other') And Flag In ('','Cansel') And LedgerName Like '%" & Trim(txtF_CustName.Text) & "%' And BillNo Like '%" & Trim(txtF_BillNo.Text) _
            & "%' And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And SaleType Not In ('Credit Note') " _
            & " And MobileNo Like '%" & Trim(txtF_MobileNo.Text) & "%' And BranchId= " & S_BranchId & " Order By SaleId Desc"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"
        gvData.Columns("BillDate").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime

        RestoreLayout(gvData, "FrmSalesBarcode")
    End Sub

    Public Sub FormatGrid()

        For Each columns As DevExpress.XtraGrid.Columns.GridColumn In gvSaleDetail.Columns
            Select Case columns.Name
                Case "ItemId", "BarCode", "ItemName", "Qty", "ItemRate", "Disc_Per", "Disc_Amt", "Remark", "Remark1", "Remark2", "Remark3", "Remark4"
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = True
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = False
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = True
                    Exit Select
                Case Else
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = False
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = True
                    gvSaleDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = False
                    Exit Select
            End Select
        Next

    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        lblSaleId.Text = gvData.GetFocusedRowCellValue("SaleId")
        cmbSaleType.Text = gvData.GetFocusedRowCellValue("SaleType")
        cmbSeries.EditValue = gvData.GetFocusedRowCellValue("Series")
        lblLedgerId.Text = gvData.GetFocusedRowCellValue("LedgerId")
        txtLedgerName.Text = gvData.GetFocusedRowCellValue("LedgerName")
        txtAdd.Text = "Code:- " & gvData.GetFocusedRowCellValue("LedgerCode") & ", " _
                    & "MobileNo:- " & gvData.GetFocusedRowCellValue("MobileNo") & " " _
                    & "State:- " & gvData.GetFocusedRowCellValue("State")
        lblTaxtion.Text = gvData.GetFocusedRowCellValue("Taxation")
        'lblMobileNo.Text = "Mob :-" & gvData.GetFocusedRowCellValue("MobileNo")
        'lblGSTNo.Text = "GST No :-" & gvData.GetFocusedRowCellValue("GSTNo")
        txtRefeance.Text = gvData.GetFocusedRowCellValue("Reference")
        txtBillNo.Text = gvData.GetFocusedRowCellValue("BillNo")
        dtpBillDate.EditValue = gvData.GetFocusedRowCellValue("BillDate")
        txtCreditDays.Text = gvData.GetFocusedRowCellValue("CreditDays")
        dtpDueDate.Value = gvData.GetFocusedRowCellValue("DueDate")
        txtItemTotal.Text = gvData.GetFocusedRowCellValue("ItemTotal")
        txtDiscPer.Text = gvData.GetFocusedRowCellValue("DiscPer")
        txtDiscAmt.Text = gvData.GetFocusedRowCellValue("DiscAmt")
        txtTaxableAmt.Text = gvData.GetFocusedRowCellValue("TaxableAmt")
        txtCGSTPer.Text = gvData.GetFocusedRowCellValue("CGSTPer")
        txtCGSTAmt.Text = gvData.GetFocusedRowCellValue("CGSTAmt")
        txtSGSTPer.Text = gvData.GetFocusedRowCellValue("SGSTPer")
        txtSGSTAmt.Text = gvData.GetFocusedRowCellValue("SGSTAmt")
        txtIGSTPer.Text = gvData.GetFocusedRowCellValue("IGSTPer")
        txtIGSTAmt.Text = gvData.GetFocusedRowCellValue("IGSTAmt")
        txtAdjustAmt.Text = gvData.GetFocusedRowCellValue("AdjustAmt")
        txtFeright.Text = gvData.GetFocusedRowCellValue("Feright")
        txtBillAmt.Text = Format(gvData.GetFocusedRowCellValue("BillAmt"), S_SaleRounding)
        txtRecivedAmt.Text = Format(gvData.GetFocusedRowCellValue("RecivedAmt"), S_SaleRounding)
        txtDueAmt.Text = Format(gvData.GetFocusedRowCellValue("DueAmt"), S_SaleRounding)
        txtRemark.Text = Trim(gvData.GetFocusedRowCellValue("Remark"))
        cmbSP.EditValue = gvData.GetFocusedRowCellValue("SPId")

        fillItemDetails()
        GetPaymentHistory()
    End Sub

    Public Sub fillItemDetails()
        Dim dsDetail As New Data.DataSet
        sql_query = " Select * From SaleDetail Where SaleId = " & Val(lblSaleId.Text) & " And SdFlag <> 'Delete' Order By SrNo"
        obj.LoadData(sql_query, dsDetail)

        GetDataTable_SalesDetail()

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SaleDetailId") = dsDetail.Tables(0).Rows(i)("SaleDetailId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SaleId") = dsDetail.Tables(0).Rows(i)("SaleId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemId") = dsDetail.Tables(0).Rows(i)("ItemId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SrNo") = dsDetail.Tables(0).Rows(i)("SrNo")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("BarCode") = dsDetail.Tables(0).Rows(i)("BarCode")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemCode") = dsDetail.Tables(0).Rows(i)("ItemCode")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemName") = dsDetail.Tables(0).Rows(i)("ItemName")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Qty") = dsDetail.Tables(0).Rows(i)("Qty")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("UOM") = dsDetail.Tables(0).Rows(i)("UOM")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemRate") = dsDetail.Tables(0).Rows(i)("ItemRate")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemTot") = dsDetail.Tables(0).Rows(i)("ItemTot")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Disc_Per") = dsDetail.Tables(0).Rows(i)("Disc_Per")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Disc_Amt") = dsDetail.Tables(0).Rows(i)("Disc_Amt")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Taxable_Amt") = dsDetail.Tables(0).Rows(i)("Taxable_Amt")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("TaxType") = dsDetail.Tables(0).Rows(i)("TaxType")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("TaxPer") = dsDetail.Tables(0).Rows(i)("TaxPer")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("CGST_Per") = dsDetail.Tables(0).Rows(i)("CGST_Per")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("CGST_Amt") = dsDetail.Tables(0).Rows(i)("CGST_Amt")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SGST_Per") = Val(dsDetail.Tables(0).Rows(i)("SGST_Per"))
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SGST_Amt") = dsDetail.Tables(0).Rows(i)("SGST_Amt")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("IGST_Per") = dsDetail.Tables(0).Rows(i)("IGST_Per")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("IGST_Amt") = dsDetail.Tables(0).Rows(i)("IGST_Amt")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("FinalTotal") = dsDetail.Tables(0).Rows(i)("FinalTotal")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Remark") = dsDetail.Tables(0).Rows(i)("Remark")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Remark1") = dsDetail.Tables(0).Rows(i)("Remark1")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Remark2") = dsDetail.Tables(0).Rows(i)("Remark2")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Remark3") = dsDetail.Tables(0).Rows(i)("Remark3")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("Remark4") = dsDetail.Tables(0).Rows(i)("Remark4")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("RefLedgerId") = dsDetail.Tables(0).Rows(i)("RefLedgerId")

            dtInvoiceDetail.Rows.Add()
        Next

        gvSaleDetail.SetRowCellValue(gvSaleDetail.RowCount - 1, "SrNo", Val(gvSaleDetail.RowCount - 1 + 1))
        gcSaleDetail.DataSource = dtInvoiceDetail.DefaultView
        gvSaleDetail.BestFitColumns()
        gvSaleDetail.Columns("Clostk").Visible = False

        RestoreLayout(gvSaleDetail, "SaleDetail")
        FormatGrid()
    End Sub

    Public Sub AllClear()
        txtAdd.Clear()
        txtRefeance.Clear()
        txtBillNo.Clear()
        txtCreditDays.Clear()
        txtRemark.Clear()
        txtItemTotal.Clear()
        txtDiscPer.Clear()
        txtDiscAmt.Clear()
        txtTaxableAmt.Clear()
        txtCGSTPer.Clear()
        txtCGSTAmt.Clear()
        txtSGSTPer.Clear()
        txtSGSTAmt.Clear()
        txtIGSTPer.Clear()
        txtIGSTAmt.Clear()
        txtAdjustAmt.Clear()
        txtFeright.Clear()
        txtBillAmt.Clear()
        txtRecivedAmt.Clear()
        txtDueAmt.Clear()
        txtPayRemark.Clear()
        txtDebitAmt.Clear()

        cmbSP.EditValue = 0
        cmbDrLedger.EditValue = 0
        cmbSaleType.SelectedIndex = -1
        cmbSeries.EditValue = 0
        lblLedgerId.Text = 0
        txtLedgerName.Text = ""
        lblSaleId.Text = 0
        'lblMobileNo.Text = "Mob :-"
        'lblGSTNo.Text = "GST No :-"
        gcSaleDetail.DataSource = Nothing
        gcOrder.DataSource = Nothing
        gcPayment.DataSource = Nothing
    End Sub

    Public Sub GetDataTable_SalesDetail()
        dtInvoiceDetail = New DataTable()
        dtInvoiceDetail.Columns.Add("SaleDetailId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("SaleId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("SrNo", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("BarCode", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("ItemCode", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("ItemName", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Qty", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("UOM", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("ItemRate", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("ItemTot", GetType(Double)).DefaultValue = 0 ' 
        dtInvoiceDetail.Columns.Add("Disc_Per", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("Disc_Amt", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("Taxable_Amt", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("TaxType", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("TaxPer", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("CGST_Per", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("CGST_Amt", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("SGST_Per", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("SGST_Amt", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("IGST_Per", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("IGST_Amt", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("FinalTotal", GetType(Double)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("Remark", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark1", GetType(String)).DefaultValue = 0 '""
        dtInvoiceDetail.Columns.Add("Remark2", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark3", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark4", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("RefLedgerId", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Clostk", GetType(Double)).DefaultValue = 0

        dtInvoiceDetail.Rows.Add()
        gcSaleDetail.DataSource = dtInvoiceDetail
        gvSaleDetail.OptionsView.ColumnAutoWidth = False

        gvSaleDetail.Columns("Qty").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvSaleDetail.Columns("TaxPer").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvSaleDetail.Columns("Disc_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvSaleDetail.Columns("CGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvSaleDetail.Columns("SGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvSaleDetail.Columns("IGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvSaleDetail.FocusedRowHandle = 1
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SrNo", Val(gvSaleDetail.RowCount - 1 + 1))
        RestoreLayout(gvSaleDetail, "SaleDetail")
        FormatGrid()
    End Sub

    Public Sub loadtime()
        dtpFromDate.Value = M_YrStart
        dtpToDate.Value = M_YrEnd

        gridfill(S_TopRows)
        gbMainDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = True
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        pnviewdata.Dock = Dock.Fill
    End Sub

    Public Sub addClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnPay.Enabled = False
        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnPay.Visible = False
        gcPayment.Visible = False
        lblPayment.Visible = False
        pnviewdata.Visible = False
        lblorder.Visible = True
        gcOrder.Visible = True
        getBillNo() 'get Max BillNo
        gridFillHoldDetail()

        If Val(txtCreditDays.Text) < 1 Then
            txtCreditDays.Text = 1
        End If

        cmbSaleType.Text = Trim(_DefaultSalesType)
        cmbSeries.EditValue = Trim(_DefaultSeries)
        cmbSP.Text = Trim(_DefaultSP)
        cmbDrLedger.Text = Trim(_DefaultDrLedger)

        GetDataTable_SalesDetail()
        edit_ins = 1

        If Val(_DefaultLedgerCode) > 0 Then
            Dim dr As DataRow() = ds_Customer.Tables(0).Select("LedgerCode = " & _DefaultLedgerCode)
            lblLedgerId.Text = Val(dr(0)("LedgerId"))
            txtLedgerName.Text = dr(0)("LedgerName")
            txtAdd.Text = "" & Trim(dr(0)("Address1")) & " " _
                     & Trim(dr(0)("Address2")) & " " _
                     & Trim(dr(0)("City")) & "," & Trim(dr(0)("State"))
            lblTaxtion.Text = Trim(dr(0)("Taxation"))
            gvSaleDetail.Focus()
            gvSaleDetail.FocusedColumn.FieldName = "BarCode"
        Else
            S_HelpLedger = "FrmSales_Barcode"
            FrmHelpLedgerMaster.ShowDialog()
        End If
    End Sub

    Public Sub editClickTime()
        gbMainDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnPay.Enabled = True
        btnPay.Visible = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        gcPayment.Visible = True
        lblPayment.Visible = True
        pnviewdata.Visible = False
        lblorder.Visible = False
        gcOrder.Visible = False

        Filldata()
        pnviewdata.Visible = False

        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill(S_TopRows)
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

        btnPay.Enabled = True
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

    Public Function checkBillNo() As Boolean
        If edit_ins = 1 Then
            sql_query = "Select BillNo From SaleMaster Where Flag = '' And BranchId = " & S_BranchId & " And BillNo = " & Trim(txtBillNo.Text) _
            & "And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And Series = '" & cmbSeries.Text & "'"
            _exitBillNo = obj.ExecuteScaler(sql_query)
            If Trim(txtBillNo.Text) = _exitBillNo Then
                Return True
            Else
                Return False
            End If
        Else
            sql_query = "Select BillNo From SaleMaster Where Flag = '' And BranchId = " & S_BranchId & " And BillNo = " & Trim(txtBillNo.Text) _
            & "And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And Series = '" & cmbSeries.Text & "' And SaleId <> " & Val(lblSaleId.Text)
            _exitBillNo = obj.ExecuteScaler(sql_query)
            If Trim(txtBillNo.Text) = _exitBillNo Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Public Sub AddNewLine()
        If Val(gvSaleDetail.GetFocusedRowCellValue("ItemId")) > 0 Then
            gvSaleDetail.AddNewRow()
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SrNo", Val(gvSaleDetail.RowCount - 1 + 1))
            gvSaleDetail.FocusedColumn = ItemId
            SendKeys.Send("{F2}")
        End If
    End Sub

    Public Sub getBillNo()
        sql_query = "Select ISNULL(Max(Cast(BillNo As Int)), 0) + 1  From SaleMaster Where Flag Not In ('Delete','Hold') And BranchId = " & S_BranchId _
            & " And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And Series = '" & cmbSeries.Text & "'"
        txtBillNo.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(Cast(VNo As Int)),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function

    Public Sub GetOrderHistory()
        Dim dshistory As New Data.DataSet
        sql_query = "select Top(7) '@BillNo:' + BillNo + ' [' + ItemName + ' ( ' + Cast(Qty as varchar) + ' * ' + Cast(itemRate as varchar) + ' ) '  As ItemDetail, DiscAmt, FinalTotal From View_SaleDetail Where SdFlag = '' And LedgerId = " & Val(lblLedgerId.Text)
        obj.LoadData(sql_query, dshistory)

        gcOrder.DataSource = dshistory.Tables(0)
        gvOrder.OptionsView.ColumnAutoWidth = False
        gvOrder.BestFitColumns()
    End Sub

    Public Sub GetPaymentHistory()
        Dim dsPayment As New Data.DataSet
        sql_query = "Select VId,SalesId, EntryDate As PaymentDate, DrLedgerName As TransType ,DrAmt As Amt From View_PaymentMaster Where PFlag <> 'Delete' And TransType='SALES' And SalesId  = " & Val(lblSaleId.Text) & "  And CrLedgerid = " & Val(lblLedgerId.Text)
        obj.LoadData(sql_query, dsPayment)

        gcPayment.DataSource = dsPayment.Tables(0)
        gvOrder.OptionsView.ColumnAutoWidth = False
        gvPayment.Columns("SalesId").Visible = False
        gvPayment.Columns("VId").Visible = False
        gvPayment.BestFitColumns()

        RestoreLayout(gvPayment, "SalesMaster_Payment")
    End Sub

    Public Sub Textboxtotal()
        'If Bill Wise Discount 
        If Val(txtDiscPer.Text) <> 0 Then
            txtItemTotal.Text = Format(Val(gvSaleDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtDiscAmt.Text = Format(Val(Val(txtItemTotal.Text) * Val(txtDiscPer.Text) / 100), S_Rounding)
            txtTaxableAmt.Text = Format(Val(Val(txtItemTotal.Text) - Val(txtDiscAmt.Text)), S_Rounding)
            If gvSaleDetail.GetRowCellValue(0, "TaxType") = "Inclusive" Then
                Dim Taxper As Decimal = Val(txtCGSTPer.Text) + Val(txtSGSTPer.Text) + Val(txtIGSTPer.Text)
                txtTaxableAmt.Text = Format(Val(txtTaxableAmt.Text) / (1 + (Val(txtIGSTPer.Text) / 100)), S_Rounding)
                txtCGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtCGSTPer.Text) / 100), S_Rounding)
                txtSGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtSGSTPer.Text) / 100), S_Rounding)
                txtIGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtIGSTPer.Text) / 100), S_Rounding)
            Else
                txtCGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtCGSTPer.Text) / 100), S_Rounding)
                txtSGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtSGSTPer.Text) / 100), S_Rounding)
                txtIGSTAmt.Text = Format(Val(txtTaxableAmt.Text * Val(txtIGSTPer.Text) / 100), S_Rounding)
            End If
            txtBillAmt.Text = Format(Val(Val(txtTaxableAmt.Text) + Val(txtCGSTAmt.Text) + Val(txtSGSTAmt.Text) + Val(txtIGSTAmt.Text)) + Val(txtAdjustAmt.Text) + Val(txtFeright.Text), S_SaleRounding)
            txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtRecivedAmt.Text)), S_SaleRounding)
        Else 'Item Wise Calculation
            txtItemTotal.Text = Format(Val(gvSaleDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtDiscAmt.Text = Format(Val(gvSaleDetail.Columns("Disc_Amt").SummaryText), S_Rounding)
            txtTaxableAmt.Text = Format(Val(gvSaleDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtCGSTPer.Text = Val(gvSaleDetail.GetRowCellValue(0, "CGST_Per"))
            txtCGSTAmt.Text = Format(Val(gvSaleDetail.Columns("CGST_Amt").SummaryText), S_Rounding)
            txtSGSTPer.Text = Val(gvSaleDetail.GetRowCellValue(0, "SGST_Per"))
            txtSGSTAmt.Text = Format(Val(gvSaleDetail.Columns("SGST_Amt").SummaryText), S_Rounding)
            txtIGSTPer.Text = Val(gvSaleDetail.GetRowCellValue(0, "IGST_Per"))
            txtIGSTAmt.Text = Format(Val(gvSaleDetail.Columns("IGST_Amt").SummaryText), S_Rounding)
            txtBillAmt.Text = Format(Val(Val(gvSaleDetail.Columns("FinalTotal").SummaryText) + Val(txtAdjustAmt.Text) + Val(txtFeright.Text)), S_SaleRounding)
            txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtRecivedAmt.Text)), S_SaleRounding)
            txtDebitAmt.Text = Val(txtDueAmt.Text)
        End If
    End Sub

    Public Sub gridFillHoldDetail()
        Dim dshold As New Data.DataSet

        sql_query = "Select * From View_SaleMaster Where Flag = 'Hold' And BranchId = " & S_BranchId & " Order By SaleId Desc"
        obj.LoadData(sql_query, dshold)

        gcHold.DataSource = dshold.Tables(0).DefaultView
        gvHold.OptionsView.ColumnAutoWidth = False
        gvHold.BestFitColumns()

        gvHold.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvHold.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvHold, "SalesMaster_Hold")
    End Sub

    Public Sub CellValueChanging()
        gvSalesDetail_CellValueChanging(Nothing, Nothing)
        Textboxtotal()
    End Sub

#End Region

#Region "Funcation"
    Public Sub insert()
        obj.Prepare("SP_InsertSaleMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSaleType", Dtype.varchar, Trim(cmbSaleType.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDocDate", Dtype.DateTime, Format(dtpBillDate.EditValue, S_DTMforSP & " HH:MM tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSeries", Dtype.varchar, Trim(cmbSeries.EditValue), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsInvoiceNo", Dtype.varchar, Trim(cmbSeries.Text) & "" & Trim(txtBillNo.Text), ParaDirection.Input, True) '
        obj.AddCmdParameter("@InsBillNo", Dtype.varchar, Trim(txtBillNo.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsBillDate", Dtype.DateTime, Format(dtpBillDate.EditValue, S_DTMforSP & " HH:MM tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCreditDays", Dtype.int, Val(txtCreditDays.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDueDate", Dtype.DateTime, Format(dtpDueDate.Value, S_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsLedgerId", Dtype.int, Val(lblLedgerId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsReference", Dtype.varchar, Trim(txtRefeance.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsItemTotal", Dtype.float, Format(Val(txtItemTotal.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDiscPer", Dtype.float, Format(Val(txtDiscPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDiscAmt", Dtype.float, Format(Val(txtDiscAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTaxableAmt", Dtype.float, Format(Val(txtTaxableAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCGSTPer", Dtype.float, Format(Val(txtCGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCGSTAmt", Dtype.float, Format(Val(txtCGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSGSTPer", Dtype.float, Format(Val(txtSGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSGSTAmt", Dtype.float, Format(Val(txtSGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsIGSTPer", Dtype.float, Format(Val(txtIGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsIGSTAmt", Dtype.float, Format(Val(txtIGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsAdjustAmt", Dtype.float, Format(Val(txtAdjustAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsFeright", Dtype.float, Format(Val(txtFeright.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsBillAmt", Dtype.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRecivedAmt", Dtype.float, Format(Val(txtRecivedAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDueAmt", Dtype.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.Input, True)
        If Val(txtDebitAmt.Text) > 0 Then
            obj.AddCmdParameter("@InsPaymentMode", Dtype.varchar, Trim(txtDebitAmt.Text & " By [" & cmbDrLedger.Text & "]"), ParaDirection.Input, True)
        Else
            obj.AddCmdParameter("@InsPaymentMode", Dtype.varchar, "", ParaDirection.Input, True)
        End If
        obj.AddCmdParameter("@InsFlag", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark", Dtype.varchar, Trim(txtRemark.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsOther1", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsOther2", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsOther3", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsOther4", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVId", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVId_CGST", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVId_SGST", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVId_IGST", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Name", Dtype.varchar, My.Computer.Name, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Time", Dtype.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCurruser", Dtype.varchar, loggedUser, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsBranchId", Dtype.int, S_BranchId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCId", Dtype.int, S_CId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSPId", Dtype.int, cmbSP.EditValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSPName", Dtype.varchar, Trim(cmbSP.Text), ParaDirection.Input, True)
        obj.ExecuteCommand()

        sql_query = "Select SaleId From SaleMaster Where BranchId = " & S_BranchId & " order by SaleId Desc"
        MaxSaleId = obj.ExecuteScaler(sql_query)
        lblSaleId.Text = MaxSaleId
        For i As Integer = 0 To gvSaleDetail.RowCount - 1
            If Val(gvSaleDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                Insert_PurchaseDetail(i, MaxSaleId)
            End If
        Next

        Ac_Entrey(MaxSaleId)
    End Sub

    Public Sub Insert_PurchaseDetail(ByVal Row As Integer, ByVal _SaleId As Integer)
        obj.Prepare("SP_InsertSaleDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@SaleId", Dtype.int, _SaleId, ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemId", Dtype.int, Val(gvSaleDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@SrNo", Dtype.int, Val(gvSaleDetail.GetRowCellValue(Row, "SrNo")), ParaDirection.Input, True)
        obj.AddCmdParameter("@BarCode", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "BarCode")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemCode", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "ItemCode")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemName", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "ItemName")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Qty", Dtype.float, Val(gvSaleDetail.GetRowCellValue(Row, "Qty")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UOM", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "UOM")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemRate", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "ItemRate")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemTot", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "ItemTot")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Disc_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Disc_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Disc_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Disc_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Taxable_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Taxable_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@TaxType", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "TaxType")), ParaDirection.Input, True)
        obj.AddCmdParameter("@TaxPer", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "TaxPer")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@CGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "CGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@CGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "CGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@SGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "SGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@SGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "SGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@IGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "IGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@IGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "IGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@FinalTotal", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "FinalTotal")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark1", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark1")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark2", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark2")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark3", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark3")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark4", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark4")), ParaDirection.Input, True)
        obj.AddCmdParameter("@SdFlag", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@RefLedgerId", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "RefLedgerId")), ParaDirection.Input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub Ac_Entrey(ByVal InvId As Integer)
        Dim _PType As String
        Dim V_Id As Integer
        Dim V_No As Integer
        Select Case cmbSaleType.Text
            Case "Tax Invoice"
                V_Id = getV_Id("Sale (Tax Invoice)")
                V_No = getV_No(V_Id)
                _PType = "Sale (Tax Invoice)"
                Exit Select
            Case "Retail Invoice"
                V_Id = getV_Id("Sale (Retail)")
                V_No = getV_No(V_Id)
                _PType = "Sale (Retail)"
                Exit Select
            Case "Other"
                V_Id = getV_Id("Sale (Other)")
                V_No = getV_No(V_Id)
                _PType = "Sale (Other)"
                Exit Select
        End Select

        'CGST,SGST,IGST Entrey
        InsertAc_GstEntrey(InvId, V_Id, V_No, S_OUTPUTCGST, lblLedgerId.Text, Val(txtCGSTAmt.Text), "CGST")
        InsertAc_GstEntrey(InvId, V_Id, V_No, S_OUTPUTSGST, lblLedgerId.Text, Val(txtSGSTAmt.Text), "SGST")
        InsertAc_GstEntrey(InvId, V_Id, V_No, S_OUTPUTIGST, lblLedgerId.Text, Val(txtIGSTAmt.Text), "IGST")
        'For Sales
        Dim CrLedger As Integer = Val(obj.ExecuteScaler("Select LedgerId From LedgerMaster Where LedgerName = '" & Trim(_PType) & "'"))
        InsertAc_PaymentEntrey(InvId, V_Id, V_No, CrLedger, lblLedgerId.Text, Val(txtBillAmt.Text), "SALES", "SALES")

        'For Payment
        If Val(txtDebitAmt.Text) <= Val(txtDueAmt.Text) And Val(txtDebitAmt.Text) > 0 Then
            V_Id = getV_Id(Trim(cmbDrLedger.Text) & " RCPT.")
            V_No = getV_No(V_Id)
            InsertAc_PaymentEntrey(InvId, V_Id, V_No, lblLedgerId.Text, cmbDrLedger.EditValue, Val(txtDebitAmt.Text), "SALES", Trim(cmbDrLedger.Text))
        End If

    End Sub

    Public Sub InsertAc_GstEntrey(ByVal MaxSaleId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String)
        sql_query = "Select Isnull(max(SrNo),0) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", Dtype.int, Val(_MaxSrNo), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVNo", Dtype.int, Val(_VNo), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsEntryDate", Dtype.DateTime, Format(dtpBillDate.EditValue, S_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsV_Id", Dtype.int, Val(_VId), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsMasterId", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsPurchaseId", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSalesId", Dtype.int, Val(MaxSaleId), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTransType", Dtype.varchar, Trim(TransType), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDrLedgerId", Dtype.int, DrledgerId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDrAmt", Dtype.float, Format(Val(Amt), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCrLedgerId", Dtype.int, CrledgerId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCrAmt", Dtype.float, Format(Val(Amt), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsAmt", Dtype.float, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark1", Dtype.varchar, "Sale[Bill No:" & Val(txtBillNo.Text) & " : Billdt.:" & dtpBillDate.EditValue & "]", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark2", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTransMode", Dtype.varchar, Trim(TransType), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsPFlag", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Name", Dtype.varchar, My.Computer.Name, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Time", Dtype.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_IP", Dtype.nvarchar, S_GetPCIPAddress, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsBranchId", Dtype.int, S_BranchId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCId", Dtype.int, S_CId, ParaDirection.Input, True)
        obj.ExecuteCommand()

        'Update GstId In Sales
        sql_query = "Select Max(IsNull(VId,0)) From PaymentMaster Where TransType = '" & TransType & "' And BranchId = " & S_BranchId
        Dim _MaxVId = Val(obj.ExecuteScaler(sql_query))

        sql_query = "Update SaleMaster Set VId_" & TransType & " = " & _MaxVId _
                    & " Where SaleId = " & Val(MaxSaleId)
        obj.ExeQueryExecute(sql_query)

    End Sub

    Public Sub UpdateAc_GstEntrey(ByVal SaleId As Integer)
        Dim gv As New GridView
        If IsHold = True Then
            gv = gvHold
        Else
            gv = gvData
        End If
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtCGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtCGSTAmt.Text), "0.00") & ", CrLedgerId = " & S_OUTPUTCGST _
                    & " , DrLedgerId = " & Val(lblLedgerId.Text) & " Where VId = " & gv.GetFocusedRowCellValue("VId_CGST")
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrLedgerId = " & S_OUTPUTSGST _
                    & " , DrLedgerId = " & Val(lblLedgerId.Text) & " Where VId = " & gv.GetFocusedRowCellValue("VId_SGST")
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", CrLedgerId = " & S_OUTPUTIGST _
                    & " , DrLedgerId = " & Val(lblLedgerId.Text) & " Where VId = " & gv.GetFocusedRowCellValue("VId_IGST")
        obj.ExeQueryExecute(sql_query)
        'Update Purchase Entry
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtBillAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtBillAmt.Text), "0.00") _
                    & ", DrLedgerId = " & Val(lblLedgerId.Text) & " , Amt = " & Val(txtBillAmt.Text) & ", Remark1 = 'SALES[Bill No:" & Val(txtBillNo.Text) & " : Billdt.:" & Format(dtpBillDate.EditValue, "dd/MM/yyyy hh:mm tt") & "]' Where VId = " & gv.GetFocusedRowCellValue("VId")
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub InsertAc_PaymentEntrey(ByVal MaxSaleId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String, ByVal TransMode As String)
        sql_query = "Select Max(IsNull(SrNo,0)) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", Dtype.int, Val(_MaxSrNo), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsVNo", Dtype.int, Val(_VNo), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsEntryDate", Dtype.DateTime, Format(dtpPayment.Value, S_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsV_Id", Dtype.int, Val(_VId), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsMasterId", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsPurchaseId", Dtype.int, 0, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSalesId", Dtype.int, Val(MaxSaleId), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTransType", Dtype.varchar, Trim(TransType), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDrLedgerId", Dtype.int, DrledgerId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsDrAmt", Dtype.float, Format(Val(Amt), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCrLedgerId", Dtype.int, CrledgerId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCrAmt", Dtype.float, Format(Val(Amt), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsAmt", Dtype.float, Val(Amt), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark1", Dtype.varchar, "SALES[Bill No:" & Val(txtBillNo.Text) & " : Billdt.:" & Format(dtpBillDate.EditValue, "dd/MM/yyyy hh:mm tt") & "]", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsRemark2", Dtype.varchar, Trim(txtPayRemark.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsTransMode", Dtype.varchar, Trim(TransMode), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsPFlag", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Name", Dtype.varchar, My.Computer.Name, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_Time", Dtype.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@InsSys_IP", Dtype.nvarchar, S_GetPCIPAddress, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsBranchId", Dtype.int, S_BranchId, ParaDirection.Input, True)
        obj.AddCmdParameter("@InsCId", Dtype.int, S_CId, ParaDirection.Input, True)
        obj.ExecuteCommand()

        'Update DueAmt In Purchase
        If TransMode = "SALES" Then
            Dim MaxPaymentId As Integer = obj.ExecuteScaler("Select Max(isnull(VId,0)) From PaymentMaster Where TransMode = 'SALES'")
            sql_query = "Update SaleMaster Set VId = " & Val(MaxPaymentId) & " Where SaleId = " & MaxSaleId
            obj.ExecuteScaler(sql_query)
        Else
            sql_query = "Update SaleMaster Set RecivedAmt = RecivedAmt + " & Format(Val(Amt), "0.00") & " , DueAmt = DueAmt - " & Format(Val(Amt), "0.00") & "  Where SaleId = " & MaxSaleId
            obj.ExecuteScaler(sql_query)
        End If
    End Sub

    Public Sub Edit()

        obj.Prepare("SP_UpdateSaleMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpSaleId", Dtype.int, Val(lblSaleId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSaleType", Dtype.varchar, Trim(cmbSaleType.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDocDate", Dtype.DateTime, Format(dtpBillDate.EditValue, S_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSeries", Dtype.varchar, Trim(cmbSeries.EditValue), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpInvoiceNo", Dtype.varchar, Trim(cmbSeries.Text) & "-" & Trim(txtBillNo.Text), ParaDirection.Input, True) '
        obj.AddCmdParameter("@UpBillNo", Dtype.varchar, Trim(txtBillNo.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpBillDate", Dtype.DateTime, Format(dtpBillDate.EditValue, S_DTMforSP & " HH:MM tt"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpCreditDays", Dtype.int, Val(txtCreditDays.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDueDate", Dtype.DateTime, Format(dtpDueDate.Value, S_DTMforSP), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpLedgerId", Dtype.int, Val(lblLedgerId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpReference", Dtype.varchar, Trim(txtRefeance.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpItemTotal", Dtype.float, Format(Val(txtItemTotal.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDiscPer", Dtype.float, Format(Val(txtDiscPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDiscAmt", Dtype.float, Format(Val(txtDiscAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpTaxableAmt", Dtype.float, Format(Val(txtTaxableAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpCGSTPer", Dtype.float, Format(Val(txtCGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpCGSTAmt", Dtype.float, Format(Val(txtCGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSGSTPer", Dtype.float, Format(Val(txtSGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSGSTAmt", Dtype.float, Format(Val(txtSGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpIGSTPer", Dtype.float, Format(Val(txtIGSTPer.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpIGSTAmt", Dtype.float, Format(Val(txtIGSTAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpAdjustAmt", Dtype.float, Format(Val(txtAdjustAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpFeright", Dtype.float, Format(Val(txtFeright.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpBillAmt", Dtype.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpRecivedAmt", Dtype.float, Format(Val(txtRecivedAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpDueAmt", Dtype.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpRemark", Dtype.varchar, Trim(txtRemark.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpOther1", Dtype.varchar, Trim(cmbSP.EditValue), ParaDirection.Input, True)
        obj.AddCmdParameter("@UpOther2", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@UpOther3", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@UpOther4", Dtype.varchar, "", ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSPId", Dtype.int, cmbSP.EditValue, ParaDirection.Input, True)
        obj.AddCmdParameter("@UpSPName", Dtype.varchar, Trim(cmbSP.Text), ParaDirection.Input, True)
        obj.ExecuteCommand()

        For i As Integer = 0 To gvSaleDetail.RowCount - 1
            If Val(gvSaleDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                edit_PurchaseDetail(i)
            End If
        Next
        'If Added New Item
        For i As Integer = 0 To gvSaleDetail.RowCount - 1
            If Val(gvSaleDetail.GetRowCellValue(i, "ItemId")) > 0 And Val(gvSaleDetail.GetRowCellValue(i, "SaleDetailId")) <= 0 Then
                Insert_PurchaseDetail(i, Val(lblSaleId.Text))
            End If
        Next

        UpdateAc_GstEntrey(Val(lblSaleId.Text))
    End Sub

    Public Sub edit_PurchaseDetail(ByVal Row As Integer)
        obj.Prepare("SP_UpdateSaleDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@SaleDetailId", Dtype.int, Val(gvSaleDetail.GetRowCellValue(Row, "SaleDetailId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@SaleId", Dtype.int, Val(lblSaleId.Text), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemId", Dtype.int, Val(gvSaleDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.Input, True)
        obj.AddCmdParameter("@SrNo", Dtype.int, Val(gvSaleDetail.GetRowCellValue(Row, "SrNo")), ParaDirection.Input, True)
        obj.AddCmdParameter("@BarCode", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "BarCode")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemCode", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "ItemCode")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemName", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "ItemName")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Qty", Dtype.float, Val(gvSaleDetail.GetRowCellValue(Row, "Qty")), ParaDirection.Input, True)
        obj.AddCmdParameter("@UOM", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "UOM")), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemRate", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "ItemRate")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@ItemTot", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "ItemTot")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Disc_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Disc_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Disc_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Disc_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Taxable_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "Taxable_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@TaxType", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "TaxType")), ParaDirection.Input, True)
        obj.AddCmdParameter("@TaxPer", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "TaxPer")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@CGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "CGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@CGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "CGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@SGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "SGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@SGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "SGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@IGST_Per", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "IGST_Per")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@IGST_Amt", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "IGST_Amt")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@FinalTotal", Dtype.float, Format(Val(gvSaleDetail.GetRowCellValue(Row, "FinalTotal")), "0.00"), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark1", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark1")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark2", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark2")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark3", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark3")), ParaDirection.Input, True)
        obj.AddCmdParameter("@Remark4", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "Remark4")), ParaDirection.Input, True)
        obj.AddCmdParameter("@RefLedgerId", Dtype.varchar, Trim(gvSaleDetail.GetRowCellValue(Row, "RefLedgerId")), ParaDirection.Input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Update SaleMaster Set Flag = 'Delete' Where SaleId=" & Val(lblSaleId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update SaleDetail Set SdFlag = 'Delete' Where SaleId=" & Val(lblSaleId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_CGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_SGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_IGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And TransType = 'SALES'"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub GetDeleteBillEntry()
        sql_query = "Update SaleMaster SET Flag = '' Where SaleId = " & Val(lblSaleId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update SaleDetail Set SdFlag = '' Where SaleId=" & Val(lblSaleId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = '' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_CGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = '' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_SGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = '' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_IGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = '' Where SalesId=" & Val(lblSaleId.Text) & " And TransType = 'SALES'"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub prepareInvoice(ByVal _SaleId As Integer, ByVal rptName As String, ByVal print As Boolean, ByVal Preview As Boolean, ByVal exportToPDF As Boolean, ByVal Uploadpath As String)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & rptName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next

        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId
        stiRptV.Item("Filter") = " SaleId = " & _SaleId
        stiRptV.Item("AmtInWord") = AmtInWord(Val(gvData.GetFocusedRowCellValue("BillAmt")))

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()

        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", print)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDIUser

        If print = True Then
            stiRptV.Print(True)
        End If

        If Preview = True Then
            frmRpt.Show()
        End If

        If exportToPDF = True Then
            If S_UpPathExpPdf = "" Then
                If Not Directory.Exists(Application.StartupPath & "\Sales_Bill") Then
                    Directory.CreateDirectory(Application.StartupPath & "\Sales_Bill")
                End If
                If Not Directory.Exists(Application.StartupPath & "\Sales_Bill\" & M_YrSuffix) Then
                    Directory.CreateDirectory(Application.StartupPath & "\Sales_Bill\" & M_YrSuffix)
                End If
            Else
                If Not Directory.Exists(UploadPdfPath & "\Sales_Bill") Then
                    Directory.CreateDirectory(Application.StartupPath & "\Sales_Bill")
                End If
                If Not Directory.Exists(UploadPdfPath & "\Sales_Bill\" & M_YrSuffix) Then
                    Directory.CreateDirectory(Application.StartupPath & "\Sales_Bill\" & M_YrSuffix)
                End If
            End If

            stiRptV.ExportDocument(StiExportFormat.Pdf, Uploadpath)
            Exit Sub
        End If
    End Sub

#End Region

#Region "Events"
    Private Sub FrmSales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()
        If cmbSP.Visible = True Then
            combofill_SP(cmbSP, "Select LedgerId, LedgerName From LedgerMaster Where LedgerTId = 13 Order by LedgerName", "SalesMen")
        End If
        combofill(cmbSeries, "Select GroupId, GroupName From GroupMaster where GroupType='Series' order by DispSrNo", "Series")
        combofill_ReciptLedger(cmbDrLedger, "select LedgerId, LedgerName From LedgerMaster Where LedgerTId in (7,8) ", "Payment Name")
        fillItemData()
        txtF_CustName.Focus()
        btnAdd.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
        Catch ex As Exception

        End Try

        If Trim(cmbSaleType.Text) = "" Then
            XtraMessageBox.Show("Please Specify Purchase Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbSaleType.Focus()
            Exit Sub
        End If

        If Trim(txtBillNo.Text) = "" Then
            XtraMessageBox.Show("Please Specify Bill No", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBillNo.Focus()
            Exit Sub
        End If

        If lblLedgerId.Text = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If

        If Trim(cmbSeries.ItemIndex) = -1 And cmbSeries.Visible = True Then
            XtraMessageBox.Show("Please Select Invoice Series", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbSeries.Focus()
            Exit Sub
        End If

        If Val(txtCreditDays.Text) <= 0 Then
            XtraMessageBox.Show("Please Specify Minimum 1 Credit Days", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtCreditDays.Focus()
            Exit Sub
        End If

        If Trim(cmbSP.Text) = "" And cmbSP.Visible = True Then
            XtraMessageBox.Show("Please Select SalesMen", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbSP.Focus()
            cmbSP.ShowPopup()
            Exit Sub
        End If

        If edit_ins = 1 Then
            If Val(txtDebitAmt.Text) <= Val(txtDueAmt.Text) And Val(txtDebitAmt.Text) > 0 Then
                If cmbDrLedger.EditValue = 0 Then
                    MsgBox("Please Select Payment Name Otherwise Enter 0 Amount", MsgBoxStyle.Critical)
                    cmbDrLedger.Focus()
                    Exit Sub
                End If
            End If
        End If

        If checkBillNo() = True Then
            MsgBox("Bill No Already Exists, Please Specify Another One", MsgBoxStyle.Critical)
            txtBillNo.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            Edit()
        End If

        'Save PDF
        If S_SaveTimeExpPdf = "Yes" Then
            If S_UpPathExpPdf = "" Then
                UploadPdfPath = Application.StartupPath & "\Sales_Bill\" & M_YrSuffix & "\" & txtBillNo.Text & ".Pdf"
            Else
                UploadPdfPath = S_UpPathExpPdf & "\Sales_Bill\" & M_YrSuffix & "\" & txtBillNo.Text & ".Pdf"
            End If
            prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, False, False, True, UploadPdfPath)
        End If

        'Hold Invoice
        If IsHold = True Then
            IsHold = False
            MsgBox("Hold: BillNo:" & Trim(txtBillNo.Text), MsgBoxStyle.Information)
            sql_query = "Update SaleMaster SET Flag = 'Hold' Where SaleId = " & Val(lblSaleId.Text)
            obj.ExecuteScaler(sql_query)
            gridFillHoldDetail()
        Else
            If UpHold = True Then
                UpHold = False
                sql_query = "Update SaleMaster Set Flag = '' Where SaleId=" & Val(lblSaleId.Text)
                obj.ExecuteScaler(sql_query)
            End If
            MsgBox("Detail Saved Succesfully " & vbCrLf & "BillNo:" & Trim(txtBillNo.Text), MsgBoxStyle.Information)
        End If

        'Print Invoice
        If IsPrint = True Then
            IsPrint = False
            prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, True, False, False, "")
        End If

        'Send WhatsApp Meassage
        If S_SaveTimeSendWhatsApp = "Yes" And edit_ins = 1 Then
            Dim dr As DialogResult
            dr = XtraMessageBox.Show("Send To WhatsApp ? " & vbCrLf & "Bill No: " & Trim(txtBillNo.Text), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If dr = Windows.Forms.DialogResult.Yes Then
                SplashScreenManager.CloseForm(False)
                SplashScreenManager.ShowForm(GetType(WaitForm1))
                SplashScreenManager.Default.SetWaitFormDescription("Send WhatsApp Invoice")

                Dim messageBody As String = $"Hi {Trim(txtLedgerName.Text)}, {vbCrLf}" &
                                $"Thank you for shopping with {S_BranchName}!{vbCrLf}"

                Dim WhatsaAppInvoicePdf As String
                'If Already Invoice Save Then Not Prepareinvoice
                If S_SaveTimeExpPdf = "Yes" Then
                    WhatsaAppInvoicePdf = UploadPdfPath
                Else
                    WhatsaAppInvoicePdf = Application.StartupPath & "\Sales_Bill\" & M_YrSuffix & "\" & txtBillNo.Text & ".Pdf"
                    prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, False, False, True, WhatsaAppInvoicePdf)
                End If
                SendWhatsAppMsg(Trim(lblMobileNo.Text), messageBody, WhatsaAppInvoicePdf)

                SplashScreenManager.CloseForm()
            End If
        End If

        'View Invoice entry Mode -Edit
        If IsPreview = True Then
            IsPreview = False
            prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, False, True, False, "")
            'pnviewdata.Dock = Dock.Fill
            'pnviewdata.Visible = False
            'gcData.Enabled = True
            'edit_ins = 0
            'fillItemDetails()
            'Exit Sub
        End If

        saveClickTime()
        btnAdd_Click(Nothing, Nothing)
    End Sub

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        'Dim ds As New DialogResult
        'ds = MsgBox("Sure To Save Entry", MsgBoxStyle.YesNo, S_MCaption)
        'If ds = DialogResult.Yes Then
        IsPrint = True
        btnSave.PerformClick()
        'End If
    End Sub

    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        'Dim ds As New DialogResult
        'ds = MsgBox("Sure To Save Entry", MsgBoxStyle.YesNo, S_MCaption)
        'If ds = DialogResult.Yes Then
        IsPreview = True
        btnSave.PerformClick()
        'End If
    End Sub

    Private Sub btnViewData_Click(sender As Object, e As EventArgs) Handles btnViewData.Click
        If edit_ins = -1 Then
            pnviewdata.Dock = Dock.Fill
            pnviewdata.Visible = True
            gcData.Enabled = True
        Else
            Dim dmsg As DialogResult
            dmsg = MsgBox("Sure To View Without Saving Data ?", MsgBoxStyle.YesNo)
            If dmsg = Windows.Forms.DialogResult.Yes Then
                cancelClickTime()
                pnviewdata.Dock = Dock.Fill
                pnviewdata.Visible = True
                gcData.Enabled = True
                gcData.Focus()
            End If
        End If

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Sales") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Sales") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Sales") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ? " & vbCrLf & "Bill No: " & Trim(gvData.GetFocusedRowCellValue("BillNo")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            deleteClickTime()
        End If
    End Sub

    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCansel.Click
        cancelClickTime()
        btnAdd_Click(Nothing, Nothing)
        cmbSeries.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        gridfill("")
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub cmbSeries_Enter(sender As Object, e As EventArgs) Handles cmbSeries.Enter, cmbDrLedger.Enter, cmbSP.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub cmbCrLedger_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark.KeyPress, cmbSP.KeyPress, txtRefeance.KeyPress, txtPayRemark.KeyPress, txtAdd.KeyPress, dtpToDate.KeyPress, dtpPayment.KeyPress, dtpFromDate.KeyPress, dtpDueDate.KeyPress, dtpBillDate.KeyPress, cmbSeries.KeyPress, cmbSaleType.KeyPress, cmbDrLedger.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub
    'upi://pay?pa=9016181337@ptsbi&pn=chavda%20smit&am=800&t n=Bill8&cu=INR
    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmSalesBarcode", Me)
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        gvSaleDetail.FocusedColumn.Caption = XtraInputBox.Show("Change Column Name", "Field Name", gvSaleDetail.FocusedColumn.FieldName)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvSaleDetail, "SaleDetail", Me)
    End Sub

    Private Sub txtF_CustName_TextChanged(sender As Object, e As EventArgs) Handles txtF_CustName.TextChanged, txtF_BillNo.TextChanged, txtF_MobileNo.TextChanged
        If gvData.Columns.Count > 0 Then
            gridfill("")
        End If
    End Sub

    Private Sub txtCreditDays_TextChanged(sender As Object, e As EventArgs) Handles txtCreditDays.TextChanged
        dtpDueDate.Value = dtpBillDate.EditValue.AddDays(Val(txtCreditDays.Text))
    End Sub

    Private Sub dtpDueDate_Validating(sender As Object, e As EventArgs) Handles dtpDueDate.Validating
        txtCreditDays.Text = DateDiff(DateInterval.Day, dtpBillDate.EditValue, dtpDueDate.Value)
    End Sub

    Private Sub txtItemTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTaxableAmt.KeyPress, txtSGSTPer.KeyPress, txtSGSTAmt.KeyPress, txtRecivedAmt.KeyPress, txtItemTotal.KeyPress, txtIGSTPer.KeyPress, txtIGSTAmt.KeyPress, txtFeright.KeyPress, txtDueAmt.KeyPress, txtDiscPer.KeyPress, txtDiscAmt.KeyPress, txtDebitAmt.KeyPress, txtCreditDays.KeyPress, txtCGSTPer.KeyPress, txtCGSTAmt.KeyPress, txtBillNo.KeyPress, txtBillAmt.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = "0"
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

    Private Sub gvSalesDetail_ShownEditor(sender As Object, e As EventArgs) Handles gvSaleDetail.ShownEditor
        Dim view As GridView = TryCast(sender, GridView)
        view.GridControl.BeginInvoke(New MethodInvoker(Sub()
                                                           Dim edit As DevExpress.XtraEditors.PopupBaseEdit = TryCast(view.ActiveEditor, DevExpress.XtraEditors.PopupBaseEdit)
                                                           If edit Is Nothing Then
                                                               Return
                                                           End If
                                                           edit.ShowPopup()
                                                       End Sub))
    End Sub

    Private Sub txtAdjustAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAdjustAmt.KeyPress, txtF_MobileNo.KeyPress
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

    End Sub

    Private Sub gvSalesDetail_CellValueChanging(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvSaleDetail.CellValueChanging
        Try
            Dim gv As DevExpress.XtraGrid.Views.Grid.GridView = sender
            Dim dr As DataRow = gvSaleDetail.GetFocusedDataRow()

            If Not dr Is Nothing Then
                If dr("ItemRate") Is DBNull.Value Then
                    Exit Sub
                End If

                If Val(dr("ItemRate")) = 0 Then
                    Exit Sub
                End If
                calc(dr)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub calc(ByVal dr As DataRow)
        If dr("Qty") IsNot DBNull.Value Then
            dr("ItemTot") = Format(Val(dr("Qty")) * Val(dr("ItemRate")), "0.00")
            If gvSaleDetail.FocusedColumn.FieldName = "Disc_Per" Then
                If Val(txtDiscPer.Text) <> 0 Then
                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Per", 0)
                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Amt", 0)
                    MsgBox("Bill Wise Discount Is Can't Gerater Then 0", MsgBoxStyle.Information)
                    txtDiscPer.Focus()
                    Exit Sub
                End If
            End If
            dr("Disc_Amt") = Format(Val(dr("ItemTot")) * Val(dr("Disc_Per") / 100), "0.00")
            dr("Taxable_Amt") = Format(Val(dr("ItemTot")) - Val(dr("Disc_Amt")), "0.00")
        End If

        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))

        'Calculate SGST+CGST (Inclusive/Exclusive)
        If UCase(lblTaxtion.Text) = "SGST+CGST" Then
            Dim tmpTaxstate As String = "Within State"
            If gvSaleDetail.GetFocusedRowCellValue("TaxType") = "Inclusive" Then
                Dim tmpTaxPer As Double = Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer") / 2)
                Dim tmpExlusiveTaxbleAmt As Double = dr("Taxable_Amt") / (1 + (Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer")) / 100))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Per", Val(tmpTaxPer))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Per", Val(tmpTaxPer))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Amt", 0)
                dr("Taxable_Amt") = Format(dr("Taxable_Amt") - Val(dr("CGST_Amt") + Val(dr("SGST_Amt")) + dr("IGST_Amt")), "0.00")
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))
            Else
                Dim tmpTaxPer As Double = Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer") / 2)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Per", Val(tmpTaxPer))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Per", Val(tmpTaxPer))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Amt", 0)
            End If
        Else 'Calculate IGST (Inclusive/Exclusive)
            Dim tmptaxstate As String = "Outside State"
            If gvSaleDetail.GetFocusedRowCellValue("TaxType") = "Inclusive" Then
                Dim tmpTaxPer As Double = 1 + (Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer")) / 100)
                Dim tmpExlusiveTaxbleAmt As Double = dr("Taxable_Amt") / (1 + (Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer")) / 100))

                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Amt", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Amt", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Per", Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer")))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))

                dr("Taxable_Amt") = Format(dr("Taxable_Amt") - Val(dr("CGST_Amt") + Val(dr("SGST_Amt")) + dr("IGST_Amt")), "0.00")
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))
            Else
                Dim tmpTaxPer As Double = Val(gvSaleDetail.GetFocusedRowCellValue("TaxPer"))

                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "CGST_Amt", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Per", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SGST_Amt", 0)
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Per", Val(tmpTaxPer))
                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "IGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
            End If
        End If

        If Val(dr("Taxable_Amt")) > 0 Then
            dr("FInalTotal") = Val(Val(dr("Taxable_Amt") + Val(dr("CGST_Amt")) + Val(dr("SGST_Amt")) + Val(dr("IGST_Amt"))))
        Else
            dr("FInalTotal") = 0
        End If

        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemTot", dr("ItemTot"))
        'gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Amt", dr("Disc_Amt"))
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "FInalTotal", dr("FInalTotal"))

    End Sub

    Private Sub repItemId_EditValueChanged(sender As Object, e As EventArgs) Handles repItemId.EditValueChanged
        If Val(lblLedgerId.Text) = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtLedgerName.Focus()
            Exit Sub
        End If

        Try
            Dim editor As DevExpress.XtraEditors.SearchLookUpEdit = TryCast(sender, DevExpress.XtraEditors.SearchLookUpEdit)
            Dim tmpItemId As Object = editor.Properties.View.GetFocusedRowCellValue("ItemId")
            Dim Clostk As Decimal
            Dim tmpQty As Object = 1
            'Check Closing Stk
            If gvSaleDetail.Columns("Clostk").Visible = True And tmpItemId > 0 Then
                Clostk = S_GetClosingStk(Today.Date, Val(tmpItemId))
                Dim UseQty As Decimal = tmpQty
                For i As Integer = 0 To gvSaleDetail.RowCount - 1
                    If Val(gvSaleDetail.GetRowCellValue(i, "ItemId")) = Val(tmpItemId) Then
                        UseQty += gvSaleDetail.GetRowCellValue(i, "Qty")
                    End If
                Next

                If UCase(S_AllowNagativeSales) = "NO" Then
                    If UseQty > Clostk Then
                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemId", 0)
                        MsgBox("Stock Not Available " & vbCrLf & " Stock Qty = " & Clostk, MsgBoxStyle.Information)
                        Exit Sub
                    End If
                End If
            End If

            Dim _Barcode As Object = editor.Properties.View.GetFocusedRowCellValue("BarCode")
            Dim _code As Object = editor.Properties.View.GetFocusedRowCellValue("Code")
            Dim _ItemRate As Object = editor.Properties.View.GetFocusedRowCellValue("Rate")
            Dim _TaxPer As Object = editor.Properties.View.GetFocusedRowCellValue("TaxPer")
            Dim _TaxType As Object = editor.Properties.View.GetFocusedRowCellValue("TaxType")
            Dim _UOM As String = editor.Properties.View.GetFocusedRowCellValue("Unit")
            Dim _ItemName As String = editor.Properties.View.GetFocusedRowCellValue("ItemName")

            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemName", _ItemName)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "BarCode", _Barcode)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemCode", _code)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Qty", tmpQty)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemRate", _ItemRate)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "TaxPer", _TaxPer)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "TaxType", _TaxType)
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "UOM", Trim(_UOM))
            gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Clostk", Val(Clostk))
        Catch ex As Exception

        End Try

        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemTot", 0)
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Per", 0)
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Amt", 0)
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "FinalTotal", 0)
        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Taxable_Amt", 0)
        SendKeys.Send("{TAB}")
    End Sub

    Private Sub gvSalesDetail_FocusedColumnChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles gvSaleDetail.FocusedColumnChanged
        Dim dr As DataRow = gvSaleDetail.GetFocusedDataRow()
        If dr IsNot Nothing Then
            calc(dr)
        End If

        If gvSaleDetail.FocusedRowHandle = gvSaleDetail.RowCount - 1 Then
            gvSaleDetail.FocusedRowHandle = gvSaleDetail.FocusedRowHandle + 1
            gvSaleDetail.RefreshData()
            gvSaleDetail.UpdateSummary()
        End If
        Textboxtotal()
    End Sub

    Private Sub btnNewLine_Click(sender As Object, e As EventArgs) Handles btnNewLine.Click
        AddNewLine()
    End Sub

    Private Sub cmbPurchaseType_Leave(sender As Object, e As EventArgs)
        cmbSeries.Focus()
        cmbSeries.EditValue = 1
    End Sub

    Private Sub gvSalesDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles gvSaleDetail.KeyDown
        Try
            Select Case gvSaleDetail.FocusedColumn.Name
                Case "Qty"
                    If S_AllowNagativeSales = "No" Then
                        Dim tmpNewQty As Decimal = Val(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue)
                        Dim tmpOldQty As Integer = gvSaleDetail.GetFocusedRowCellValue("Qty")
                        Dim tmpCloStk As Decimal = Val(gvSaleDetail.GetFocusedRowCellValue("Clostk"))
                        Dim tmpItemId As Integer = Val(gvSaleDetail.GetFocusedRowCellValue("ItemId"))
                        For i As Integer = 0 To gvSaleDetail.RowCount - 1
                            If Val(gvSaleDetail.GetRowCellValue(i, "ItemId")) = Val(tmpItemId) And gvSaleDetail.FocusedRowHandle <> i Then
                                tmpNewQty += gvSaleDetail.GetRowCellValue(i, "Qty")
                            End If
                        Next
                        If tmpNewQty > tmpCloStk Then
                            gvSaleDetail.SetFocusedRowCellValue("Qty", tmpOldQty)
                            MsgBox("Stock Not Available " & vbCrLf & " Stock Qty = " & tmpCloStk, MsgBoxStyle.Information)
                            Exit Sub
                        End If
                    End If
                    Exit Select
                Case "Disc_Per"
                    If IsNothing(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue) = False Then
                        Dim Disc_Per As Decimal = Val(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue)
                        Dim ItemTot As Decimal = Val(gvSaleDetail.GetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemTot"))
                        Dim Disc_Amt As Decimal = Format((ItemTot * Disc_Per) / 100, "0.00")
                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Amt", Format(Disc_Amt, "0.00"))
                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Per", Disc_Per)
                    End If
                    Exit Select
                Case "Disc_Amt"
                    If IsNothing(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue) = False Then
                        Dim Disc_Amt As Decimal = Val(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue)
                        Dim ItemTot As Decimal = Val(gvSaleDetail.GetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemTot"))
                        Dim Disc_Per As Decimal = Format((Disc_Amt / ItemTot) * 100, "0.00")
                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Per", Disc_Per)
                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Disc_Amt", Format(Disc_Amt, "0.00"))
                    End If
                    Exit Select
            End Select

            ' Press Enter
            Select Case e.KeyCode
                Case 13
                    Select Case gvSaleDetail.FocusedColumn.Name
                        Case "Remark"
                            Dim dmsg As DialogResult
                            dmsg = MsgBox("Sure To Add Item ?", MsgBoxStyle.YesNo)
                            If dmsg = Windows.Forms.DialogResult.Yes Then
                                AddNewLine()
                            Else
                                txtDebitAmt.Text = Val(txtDueAmt.Text)
                                If cmbDrLedger.TabStop = True Then
                                    cmbDrLedger.Focus()
                                    cmbDrLedger.ShowPopup()
                                    Exit Sub
                                End If
                            End If
                            Exit Select
                        Case "Disc_Amt"
                            AddNewLine()
                            Exit Select
                        Case "BarCode"
                            If gvSaleDetail.FocusedColumn.FieldName = "BarCode" Then
                                Dim dsitem As New Data.DataSet
                                Dim Barcode As String = DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue
                                sql_query = "Select * From Products where BarCode = '" & Trim(Barcode) & "' And IsActive = 'True' And Flag = '' And BranchId = " & S_BranchId
                                obj.LoadData(sql_query, dsitem)

                                If Val(dsitem.Tables(0).Rows.Count) = 1 Then
                                    '=====================
                                    'Check Stock
                                    If gvSaleDetail.Columns("Clostk").Visible = True Then
                                        Dim Clostk As Decimal = S_GetClosingStk(Today.Date, Val(dsitem.Tables(0).Rows(0)("ItemId")))
                                        gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Clostk", Val(Clostk))
                                        If S_AllowNagativeSales = "No" Then
                                            If Clostk <= 0 Then
                                                gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "BarCode", "")
                                                MsgBox("Stock Not Available " & vbCrLf & " Clostk: " & Clostk, MsgBoxStyle.Information)
                                                Exit Sub
                                            End If
                                        End If
                                    End If

                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "BarCode", Trim(dsitem.Tables(0).Rows(0)("BarCode")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemId", Val(dsitem.Tables(0).Rows(0)("ItemId")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemName", Trim(dsitem.Tables(0).Rows(0)("ItemName")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemCode", Trim(dsitem.Tables(0).Rows(0)("Code")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "Qty", Val(1))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "ItemRate", Val(dsitem.Tables(0).Rows(0)("SalesPrice")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "TaxPer", Val(dsitem.Tables(0).Rows(0)("TaxPer")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "TaxType", Trim(dsitem.Tables(0).Rows(0)("TaxType")))
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "UOM", Trim(dsitem.Tables(0).Rows(0)("Unit")))
                                    gvSalesDetail_CellValueChanging(Nothing, Nothing)
                                    '========================
                                    gvSaleDetail.AddNewRow()
                                    gvSaleDetail.SetRowCellValue(gvSaleDetail.FocusedRowHandle, "SrNo", Val(gvSaleDetail.RowCount - 1 + 1))
                                    gvSaleDetail.FocusedRowHandle = gvSaleDetail.FocusedRowHandle + 1
                                    gvSaleDetail.FocusedColumn.FieldName = "BarCode"
                                Else
                                    MsgBox("BarCode Not found", MsgBoxStyle.Information)
                                    'Dim dr As DialogResult
                                    'dr = MsgBox("Add New Item ?", MsgBoxStyle.YesNo)
                                    'If dr = Windows.Forms.DialogResult.Yes Then
                                    '    btnNewItem.PerformClick()
                                    'End If
                                End If
                            End If
                        Case Else
                            SendKeys.Send("{TAB}")
                            Exit Select
                    End Select
                    Exit Select
                Case 46  'Keys.Delete
                    Dim dr As DialogResult
                    dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
                    If dr = Windows.Forms.DialogResult.Yes Then
                        If Val(gvSaleDetail.GetRowCellValue(gvSaleDetail.FocusedRowHandle, "SaleDetailId")) > 0 Then
                            sql_query = "Update SaleDetail Set SdFlag = 'Delete' Where SaleDetailId=" & Val(gvSaleDetail.GetFocusedRowCellValue("SaleDetailId"))
                            obj.ExecuteScaler(sql_query)
                        End If
                        'Set SRno
                        gvSaleDetail.DeleteRow(gvSaleDetail.FocusedRowHandle)
                        For i As Integer = 0 To gvSaleDetail.RowCount - 1
                            gvSaleDetail.SetRowCellValue(i, "SrNo", i + 1)
                        Next
                    End If
                    Exit Select
            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbPurchaseType_Enter(sender As Object, e As EventArgs) Handles cmbSaleType.Enter
        cmbSaleType.DroppedDown = True
        If cmbSeries.EditValue = "" Then
            cmbSeries.EditValue = 1
        End If
    End Sub

    Private Sub txtRemark_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtRemark.Validating
        If cmbSP.Visible = True And cmbSP.TabStop = True Then
            cmbSP.Focus()
            Exit Sub
        End If
        gvSaleDetail.FocusedColumn = ItemId
        gvSaleDetail.ShowEditor()
    End Sub

    Private Sub txtAdjustAmt_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtFeright.Validating, txtAdjustAmt.Validating
        Textboxtotal()
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If Val(lblSaleId.Text) <= 0 Then
            MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            gvData.Focus()
            Exit Sub
        End If

        If cmbDrLedger.EditValue = 0 Then
            MsgBox("Please Select Cash/Bank", MsgBoxStyle.Information)
            cmbDrLedger.Focus()
            Exit Sub
        End If

        If Val(txtDebitAmt.Text) = 0 Then
            MsgBox("Please Specify Payment Amt.", MsgBoxStyle.Information)
            txtRecivedAmt.Focus()
            Exit Sub
        End If

        sql_query = "Select DueAmt From SaleMaster Where SaleId = " & Val(lblSaleId.Text)
        txtDueAmt.Text = obj.ExecuteScaler(sql_query)

        If Val(txtDebitAmt.Text) <= Val(txtDueAmt.Text) And Val(txtDebitAmt.Text) > 0 Then
            Dim V_Id, V_No As Integer
            V_Id = getV_Id(Trim(cmbDrLedger.Text) & " RCPT.")
            V_No = getV_No(V_Id)

            InsertAc_PaymentEntrey(Val(lblSaleId.Text), V_Id, V_No, lblLedgerId.Text, cmbDrLedger.EditValue, Val(txtDebitAmt.Text), "SALES", Trim(cmbDrLedger.Text))

            sql_query = "Update SaleMaster Set paymentMode = paymentMode + ', " & Trim(txtDebitAmt.Text) & " By [" & cmbDrLedger.Text & "]' Where SaleId = " & Val(lblSaleId.Text)
            obj.ExecuteScaler(sql_query)

            txtRecivedAmt.Text = Val(txtRecivedAmt.Text) + Val(txtDebitAmt.Text)
            txtDueAmt.Text = Val(txtBillAmt.Text) - Val(txtRecivedAmt.Text)
            txtDebitAmt.Clear()
            txtPayRemark.Clear()
            gridfill("")
            GetPaymentHistory()
            MsgBox("Payment Recived Suceesfully [Bill No : " & Val(txtBillNo.Text) & "]", MsgBoxStyle.Information)
        Else
            MsgBox("Amount Can't Be greter Then DueAmt", MsgBoxStyle.Information)
            txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtRecivedAmt.Text)), S_SaleRounding)
            txtDebitAmt.Focus()
        End If

    End Sub

    Private Sub ViewInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewInvoiceToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, False, True, False, "")
        Else
            MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub DownloadAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DownloadAllToolStripMenuItem.Click
        Dim sfd As New FolderBrowserDialog()
        sfd.Description = "Select a Folder"
        If sfd.ShowDialog() = DialogResult.OK Then
            UploadPdfPath = sfd.SelectedPath
        Else
            Exit Sub
        End If
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Download Invoice")

        For i As Integer = 0 To gvData.RowCount - 1
            prepareInvoice(Val(gvData.GetRowCellValue(i, "SaleId")), S_SaleReportFileName, False, False, True, UploadPdfPath & "\" & gvData.GetRowCellValue(i, "BillNo") & ".Pdf")
        Next
        SplashScreenManager.CloseForm()

        MsgBox("All Invoice Download SucessFully In: " & UploadPdfPath, MsgBoxStyle.Information)
    End Sub

    Private Sub gcPayment_KeyDown(sender As Object, e As KeyEventArgs) Handles gcPayment.KeyDown
        Dim dr As DialogResult
        If e.KeyCode = 46 Then
            dr = XtraMessageBox.Show("Sure To Delete ?", S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If dr = Windows.Forms.DialogResult.Yes Then
                Dim tmpPaymode As String = gvData.GetFocusedRowCellValue("PaymentMode")
                Dim tmpCollect As String = Val(gvPayment.GetFocusedRowCellValue("Amt")) & " By [" & Trim(gvPayment.GetFocusedRowCellValue("TransType")) & "]"
                Dim tmpsplit As String = tmpPaymode.Replace(tmpCollect, "")
                tmpsplit = tmpsplit.Replace(", ,", "")
                'Change Recevied Due Amt
                sql_query = "Update SaleMaster Set PaymentMode = '" & tmpsplit & "', RecivedAmt = RecivedAmt - " & Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00") & " , DueAmt = DueAmt + " & Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00") & "  Where SaleId = " & Val(gvPayment.GetFocusedRowCellValue("SalesId"))
                obj.ExecuteScaler(sql_query)
                'Delete Payment Entry
                sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvPayment.GetFocusedRowCellValue("VId"))
                obj.ExecuteScaler(sql_query)
                txtRecivedAmt.Text = Val(txtRecivedAmt.Text) - Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00")
                txtDueAmt.Text = Val(txtDueAmt.Text) + Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00")
                gvPayment.DeleteRow(gvPayment.FocusedRowHandle)
                gridfill("")
            End If
        End If
    End Sub

    Private Sub txtF_BillNo_Leave(sender As Object, e As EventArgs) Handles txtF_CustName.Leave, txtF_BillNo.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtF_BillNo_GotFocus(sender As Object, e As EventArgs) Handles txtF_CustName.GotFocus, txtF_BillNo.GotFocus
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtFeright_Leave(sender As Object, e As EventArgs) Handles txtTaxableAmt.Leave, txtSGSTPer.Leave, txtRemark.Leave, txtRefeance.Leave, txtPayRemark.Leave, txtIGSTPer.Leave, txtFeright.Leave, txtDiscPer.Leave, txtDiscAmt.Leave, txtDebitAmt.Leave, txtCreditDays.Leave, txtCGSTPer.Leave, txtBillNo.Leave, txtAdjustAmt.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtFeright_GotFocus(sender As Object, e As EventArgs) Handles txtTaxableAmt.GotFocus, txtSGSTPer.GotFocus, txtRemark.GotFocus, txtRefeance.GotFocus, txtPayRemark.GotFocus, txtIGSTPer.GotFocus, txtFeright.GotFocus, txtDiscPer.GotFocus, txtDiscAmt.GotFocus, txtDebitAmt.GotFocus, txtCreditDays.GotFocus, txtCGSTPer.GotFocus, txtBillNo.GotFocus, txtAdjustAmt.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbSeries_Leave(sender As Object, e As EventArgs) Handles cmbSeries.Leave, cmbDrLedger.Leave
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.White
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub cmbSeries_GotFocus(sender As Object, e As EventArgs) Handles cmbSeries.GotFocus, cmbDrLedger.GotFocus
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        lkp.BackColor = Color.PaleGreen
        lkp.ForeColor = Color.Black
    End Sub

    Private Sub lblLedgerId_TextChanged(sender As Object, e As EventArgs) Handles lblLedgerId.TextChanged, lblTaxtion.TextChanged

        If Val(lblLedgerId.Text) > 0 Then
            GetOrderHistory()
            SendKeys.Send("{Tab}")
        End If

        If S_SaleGST = "No" Then
            Label10.Visible = False
            Label11.Visible = False
            Label12.Visible = False
            txtCGSTPer.Visible = False
            txtCGSTAmt.Visible = False
            txtSGSTPer.Visible = False
            txtSGSTAmt.Visible = False
            txtIGSTPer.Visible = False
            txtIGSTAmt.Visible = False
            gvSaleDetail.Columns("SGST_Per").Visible = False
            gvSaleDetail.Columns("SGST_Amt").Visible = False
            gvSaleDetail.Columns("CGST_Per").Visible = False
            gvSaleDetail.Columns("CGST_Amt").Visible = False
            gvSaleDetail.Columns("IGST_Per").Visible = False
            gvSaleDetail.Columns("IGST_Amt").Visible = False
            Exit Sub
        End If

        If UCase(lblTaxtion.Text) = "SGST+CGST" Then
            Label10.Visible = True
            Label11.Visible = True
            Label12.Visible = False
            gvSaleDetail.Columns("SGST_Per").Visible = True
            gvSaleDetail.Columns("SGST_Amt").Visible = True
            gvSaleDetail.Columns("CGST_Per").Visible = True
            gvSaleDetail.Columns("CGST_Amt").Visible = True
            gvSaleDetail.Columns("IGST_Per").Visible = False
            gvSaleDetail.Columns("IGST_Amt").Visible = False
            txtCGSTPer.Visible = True
            txtCGSTAmt.Visible = True
            txtSGSTPer.Visible = True
            txtSGSTAmt.Visible = True
            txtIGSTPer.Visible = False
            txtIGSTAmt.Visible = False
        ElseIf UCase(lblTaxtion.Text) = "IGST" Then
            gvSaleDetail.Columns("SGST_Per").Visible = False
            gvSaleDetail.Columns("SGST_Amt").Visible = False
            gvSaleDetail.Columns("CGST_Per").Visible = False
            gvSaleDetail.Columns("CGST_Amt").Visible = False
            gvSaleDetail.Columns("IGST_Per").Visible = True
            gvSaleDetail.Columns("IGST_Amt").Visible = True
            gvSaleDetail.Columns("Remark").Visible = True
            Label10.Visible = False
            Label11.Visible = False
            Label12.Visible = True
            txtCGSTPer.Visible = False
            txtCGSTAmt.Visible = False
            txtSGSTPer.Visible = False
            txtSGSTAmt.Visible = False
            txtIGSTPer.Visible = True
            txtIGSTAmt.Visible = True
        End If
    End Sub

    Private Sub txtLedgerName_Keydown(sender As Object, e As KeyEventArgs) Handles txtLedgerName.KeyDown
        Select Case e.KeyCode
            Case 13
                SendKeys.Send("{Tab}")
                Exit Select
            Case Else
                S_HelpLedger = "FrmSales_Barcode"
                FrmHelpLedgerMaster.ShowDialog()
                Exit Select
        End Select
    End Sub


    Private Sub PrintInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintInvoiceToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("SaleId") = Val(lblSaleId.Text) Then
                prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, True, False, False, "")
            Else
                MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub ShowDownloadInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowDownloadInvoiceToolStripMenuItem.Click
        Try
            If S_UpPathExpPdf = "" Then
                Process.Start("explorer.exe", Application.StartupPath & "\Sales_Bill\" & M_YrSuffix)
            Else
                Process.Start("explorer.exe", S_UpPathExpPdf & "\Sales_Bill\" & M_YrSuffix)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub gvData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        If checkRightsToEdit("Sales") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click
        lblSaleId.Text = Val(gvData.GetFocusedRowCellValue("SaleId"))
        btnEdit.Enabled = True
        btnDelete.Enabled = True
    End Sub

    Private Sub txtBillAmt_TextChanged(sender As Object, e As EventArgs) Handles txtBillAmt.TextChanged
        If Val(txtBillAmt.Text) = 0 Then
            lblBillAmt.Text = "0.00"
        Else
            lblBillAmt.Text = Format(Val(txtBillAmt.Text), "0.00")
        End If
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            If Val(gvSaleDetail.GetRowCellValue(gvSaleDetail.FocusedRowHandle, "SaleDetailId")) > 0 Then
                sql_query = "Update SaleDetail Set SdFlag = 'Delete' Where SaleDetailId=" & Val(gvSaleDetail.GetFocusedRowCellValue("SaleDetailId"))
                obj.ExecuteScaler(sql_query)
            End If
            gvSaleDetail.DeleteRow(gvSaleDetail.FocusedRowHandle)
            'Set SRno
            For i As Integer = 0 To gvSaleDetail.RowCount - 1
                gvSaleDetail.SetRowCellValue(i, "SrNo", i + 1)
            Next
        End If
    End Sub

    Private Sub FrmSales_Barcode_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If S_SaleGST = "No" Then
            txtCGSTPer.Visible = False
            txtCGSTAmt.Visible = False
            txtSGSTPer.Visible = False
            txtSGSTAmt.Visible = False
            txtIGSTPer.Visible = False
            txtIGSTAmt.Visible = False
        End If

        Dim dsFiledSetting As New Data.DataSet
        Dim TextBox As TextBox
        sql_query = "Select * From FieldSettings Where FormName = 'Sales_BarCode' And UserId = " & loggedUserId
        obj.LoadData(sql_query, dsFiledSetting)
        For i As Integer = 0 To dsFiledSetting.Tables(0).Rows.Count - 1
            If Trim(dsFiledSetting.Tables(0).Rows(i)("TextBoxName")).Contains("txt") Then
                Dim Control1 As System.Windows.Forms.Control = gbMainDetail.Controls("txtBillNo")
                TextBox = CType(Control1, TextBox)
            End If
            Select Case dsFiledSetting.Tables(0).Rows(i)("TextBoxName")
                Case "txtBillNo"
                    'txtBillNo.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    'lblBillNo.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    txtBillNo.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    txtBillNo.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    txtBillNo.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        lblBillNo.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
                Case "dtpBillDate"
                    dtpBillDate.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    lblDate.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    dtpBillDate.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    dtpBillDate.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        lblDate.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
                Case "dtpDueDate"
                    dtpDueDate.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    lblDueDate.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    dtpDueDate.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    dtpDueDate.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        lblDueDate.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
                Case "txtLedgerName"
                    ' TextBox.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    txtLedgerName.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    txtLedgerName.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    txtLedgerName.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        lblCustName.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    If dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString() <> "" Then
                        _DefaultLedgerCode = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                    End If
                    Exit Select
                Case "btnNewItem"
                    btnNewItem.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    btnNewItem.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    Exit Select
                Case "btnHold"
                    btnHold.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    gcHold.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    btnHold.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    gcHold.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    Exit Select
                Case "lblOrder"
                    lblorder.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    gcOrder.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    Exit Select
                Case "txtAdjustAmt", "txtFeright"
                    TextBox.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    Exit Select
                Case "lblPayment"
                    lblPayment.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    gcPayment.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    Exit Select
                Case "txtDiscPer", "txtDiscAmt"
                    TextBox.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    TextBox.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    TextBox.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    TextBox.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    Exit Select
                Case "cmbDrLedger"
                    If dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString() <> "" Then
                        cmbDrLedger.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                        _DefaultDrLedger = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                    End If
                    cmbDrLedger.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    cmbDrLedger.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    cmbDrLedger.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    Exit Select
                Case "txtDebitAmt", "txtPayRemark"
                    TextBox.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    TextBox.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    TextBox.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    Exit Select
                Case "cmbSaleType"
                    cmbSaleType.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    cmbSaleType.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    If dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString() <> "" Then
                        cmbSaleType.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                        _DefaultSalesType = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                    End If
                    Exit Select
                Case "cmbSeries"
                    cmbSeries.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    gvData.Columns("Series").Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    cmbSeries.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    cmbSeries.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString() <> "" Then
                        cmbSeries.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText")
                        _DefaultSeries = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                    End If
                    Exit Select
                Case "txtCreditDays"
                    txtCreditDays.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    lblCreditDays.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    ' TextBox.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    txtCreditDays.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    txtCreditDays.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    IIf(dsFiledSetting.Tables(0).Rows(i)("DefaultText") = "", "", TextBox.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText"))
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        txtCreditDays.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
                Case "txtRemark"
                    txtRemark.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    lblRemark.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    ' TextBox.Enabled = dsFiledSetting.Tables(0).Rows(i)("Enable")
                    txtRemark.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    txtRemark.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    IIf(dsFiledSetting.Tables(0).Rows(i)("DefaultText") = "", "", TextBox.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText"))
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        txtRemark.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
                    Exit Select
                Case "cmbSP"
                    cmbSP.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    lblSMen.Visible = dsFiledSetting.Tables(0).Rows(i)("Visible")
                    cmbSP.ReadOnly = dsFiledSetting.Tables(0).Rows(i)("Readonly")
                    cmbSP.TabStop = dsFiledSetting.Tables(0).Rows(i)("TabStop")
                    If dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString() <> "" Then
                        cmbSaleType.Text = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                        _DefaultSP = dsFiledSetting.Tables(0).Rows(i)("DefaultText").ToString()
                    End If
                    If dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString() <> "" Then
                        lblSMen.Text = dsFiledSetting.Tables(0).Rows(i)("FiledText").ToString()
                    End If
                    Exit Select
            End Select
        Next
        btnAdd.Focus()
    End Sub

    Private Sub btnHold_Click(sender As Object, e As EventArgs) Handles btnHold.Click
        txtDebitAmt.Text = 0
        IsHold = True
        btnSave.PerformClick()
    End Sub

    'Order Detail
    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
        RenameColumn(gvOrder)
    End Sub

    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem6.Click
        ExportToExcel(gvOrder)
    End Sub

    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem7.Click
        SaveLayout(gvOrder, "SalesMaster_Order", Me)
    End Sub
    'Payment Detail
    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem9.Click
        RenameColumn(gvPayment)
    End Sub

    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
        ExportToExcel(gvPayment)
    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        SaveLayout(gvPayment, "SalesMaster_Payment", Me)
    End Sub

    Private Sub DeletePayToolMenuStrip_Click(sender As Object, e As EventArgs) Handles DeletePayToolMenuStrip.Click
        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ?" & vbCrLf & Trim(gvPayment.GetFocusedRowCellValue("TransType")) & "=" & Val(gvPayment.GetFocusedRowCellValue("Amt")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            'Change Recevied Due Amt
            sql_query = "Update SaleMaster Set RecivedAmt = RecivedAmt - " & Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00") & " , DueAmt = DueAmt + " & Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00") & "  Where SaleId = " & Format(Val(gvPayment.GetFocusedRowCellValue("SalesId")), "0.00")
            obj.ExecuteScaler(sql_query)
            'Delete Payment Entry
            sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where SalesId=" & Val(lblSaleId.Text) & " And VId=" & Val(gvPayment.GetFocusedRowCellValue("VId"))
            obj.ExecuteScaler(sql_query)
            txtRecivedAmt.Text = Val(txtRecivedAmt.Text) - Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00")
            txtDueAmt.Text = Val(txtDueAmt.Text) + Format(Val(gvPayment.GetFocusedRowCellValue("Amt")), "0.00")
            gvPayment.DeleteRow(gvPayment.FocusedRowHandle)
        End If
    End Sub
    'Hold Detail
    Private Sub ToolStripMenuItem13_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem13.Click
        RenameColumn(gvHold)
    End Sub

    Private Sub ToolStripMenuItem14_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem14.Click
        ExportToExcel(gvHold)
    End Sub

    Private Sub ToolStripMenuItem15_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem15.Click
        SaveLayout(gvHold, "SalesMaster_Hold", Me)
    End Sub

    Private Sub ToolStripMenuItem12_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem12.Click
        'Delete Invoice
        If checkRightsToDelete("Sales") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ? " & vbCrLf & "Bill No: " & Trim(gvHold.GetFocusedRowCellValue("BillNo")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dr = Windows.Forms.DialogResult.Yes Then
            del()
            gridFillHoldDetail()
        End If
    End Sub

    Private Sub gvHold_DoubleClick(sender As Object, e As EventArgs) Handles gvHold.DoubleClick
        If gvHold.FocusedRowHandle < 0 Then
            Exit Sub
        End If
        Dim dmsg As DialogResult
        dmsg = MsgBox("Sure To Edit Hold Entry ?", MsgBoxStyle.YesNo)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            AllClear()
            getBillNo()
            lblSaleId.Text = gvHold.GetFocusedRowCellValue("SaleId")
            cmbSaleType.Text = gvHold.GetFocusedRowCellValue("SaleType")
            cmbSeries.Text = gvHold.GetFocusedRowCellValue("Series")
            lblLedgerId.Text = gvHold.GetFocusedRowCellValue("LedgerId")
            txtLedgerName.Text = gvHold.GetFocusedRowCellValue("LedgerName")
            txtAdd.Text = "Code:- " & gvData.GetFocusedRowCellValue("LedgerCode") & ", " _
                    & "MobileNo:- " & gvData.GetFocusedRowCellValue("MobileNo") & " " _
                    & "State:- " & gvData.GetFocusedRowCellValue("State")
            'lblMobileNo.Text = "Mob :-" & gvHold.GetFocusedRowCellValue("MobileNo")
            'lblGSTNo.Text = "GST No :-" & gvHold.GetFocusedRowCellValue("GSTNo")
            'txtBillNo.Text = gvHold.GetFocusedRowCellValue("BillNo")
            txtRefeance.Text = gvHold.GetFocusedRowCellValue("Reference")
            dtpBillDate.EditValue = gvHold.GetFocusedRowCellValue("BillDate")
            txtCreditDays.Text = gvHold.GetFocusedRowCellValue("CreditDays")
            dtpDueDate.Value = gvHold.GetFocusedRowCellValue("DueDate")

            txtItemTotal.Text = gvHold.GetFocusedRowCellValue("ItemTotal")
            txtDiscPer.Text = gvHold.GetFocusedRowCellValue("DiscPer")
            txtDiscAmt.Text = gvHold.GetFocusedRowCellValue("DiscAmt")
            txtTaxableAmt.Text = gvHold.GetFocusedRowCellValue("TaxableAmt")
            txtCGSTPer.Text = gvHold.GetFocusedRowCellValue("CGSTPer")
            txtCGSTAmt.Text = gvHold.GetFocusedRowCellValue("CGSTAmt")
            txtSGSTPer.Text = gvHold.GetFocusedRowCellValue("SGSTPer")
            txtSGSTAmt.Text = gvHold.GetFocusedRowCellValue("SGSTAmt")
            txtIGSTPer.Text = gvHold.GetFocusedRowCellValue("IGSTPer")
            txtIGSTAmt.Text = gvHold.GetFocusedRowCellValue("IGSTAmt")
            txtAdjustAmt.Text = gvHold.GetFocusedRowCellValue("AdjustAmt")
            txtFeright.Text = gvHold.GetFocusedRowCellValue("Feright")
            txtBillAmt.Text = Format(gvHold.GetFocusedRowCellValue("BillAmt"), S_SaleRounding)
            txtRecivedAmt.Text = Format(gvHold.GetFocusedRowCellValue("RecivedAmt"), S_SaleRounding)
            txtDueAmt.Text = Format(gvHold.GetFocusedRowCellValue("DueAmt"), S_SaleRounding)
            txtRemark.Text = Trim(gvHold.GetFocusedRowCellValue("Remark"))
            edit_ins = 0
            UpHold = True
            fillItemDetails()
            GetPaymentHistory()
            lblTaxtion.Text = ""
            lblTaxtion.Text = gvHold.GetFocusedRowCellValue("Taxation")
            gcPayment.Visible = True
            lblPayment.Visible = True
        End If

    End Sub

    Private Sub ChangeLabelNameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChangeLabelNameToolStripMenuItem.Click
        Dim labelName As String = XtraInputBox.Show("Change Textbox Label Name", "Label Name", "")
        If labelName <> "" Then
            UpdateFiledSetting(CallingFiled, "FiledText", labelName)
        End If
    End Sub

    Private Sub DefalutValueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DefalutValueToolStripMenuItem.Click
        Dim DefaultText As String = XtraInputBox.Show("Enter Default Value", "Default Value", "")
        If DefaultText <> "" Then
            UpdateFiledSetting(CallingFiled, "DefaultText", DefaultText)
        End If
    End Sub

    Private Sub TabStopTrueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TabStopTrueToolStripMenuItem.Click
        UpdateFiledSetting(CallingFiled, "TabStop", True)
    End Sub

    Private Sub TabStopFalseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TabStopFalseToolStripMenuItem.Click
        UpdateFiledSetting(CallingFiled, "TabStop", False)
    End Sub

    Private Sub VisibleTrueToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles VisibleTrueToolStripMenuItem1.Click
        UpdateFiledSetting(CallingFiled, "Visible", True)
    End Sub

    Private Sub VisibleFalseToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles VisibleFalseToolStripMenuItem1.Click
        UpdateFiledSetting(CallingFiled, "Visible", False)
    End Sub

    Private Sub EnableFalseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnableFalseToolStripMenuItem.Click
        UpdateFiledSetting(CallingFiled, "Enable", False)
    End Sub

    Private Sub EnableTrueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnableTrueToolStripMenuItem.Click
        UpdateFiledSetting(CallingFiled, "Enable", True)
    End Sub

    Private Sub ReadonlyFalseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReadonlyFalseToolStripMenuItem2.Click
        UpdateFiledSetting(CallingFiled, "Readonly", False)
    End Sub

    Private Sub TextToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TextToolStripMenuItem.Click
        If Val(gvData.GetFocusedRowCellValue("SaleId")) = Val(lblSaleId.Text) Then
            If Trim(gvData.GetFocusedRowCellValue("MobileNo")).Length = 10 Then
                SplashScreenManager.CloseForm(False)
                SplashScreenManager.ShowForm(GetType(WaitForm1))
                SplashScreenManager.Default.SetWaitFormDescription("Send Message")

                Dim messageBody As String = $"Hi {Trim(gvData.GetFocusedRowCellValue("LedgerName"))}, {vbCrLf}" &
                                $"Thank you for shopping with {S_BranchName}!{vbCrLf}"

                SendWhatsAppMsg(Trim(gvData.GetFocusedRowCellValue("MobileNo")), messageBody, "")

                SplashScreenManager.CloseForm()
            Else
                MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub SendInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InvoiceToolStripMenuItem.Click
        If Val(gvData.GetFocusedRowCellValue("SaleId")) = Val(lblSaleId.Text) Then
            If Trim(gvData.GetFocusedRowCellValue("MobileNo")).Length = 10 Then
                SplashScreenManager.CloseForm(False)
                SplashScreenManager.ShowForm(GetType(WaitForm1))
                SplashScreenManager.Default.SetWaitFormDescription("Send WhatsApp Invoice")

                Dim messageBody As String = $"Hi {Trim(gvData.GetFocusedRowCellValue("LedgerName"))}, {vbCrLf}" &
                                $"Thank you for shopping with {S_BranchName}!{vbCrLf}"

                Dim WhatsaAppInvoicePdf As String = Application.StartupPath & "\Sales_Bill\" & M_YrSuffix & "\" & txtBillNo.Text & ".Pdf"
                prepareInvoice(Val(lblSaleId.Text), S_SaleReportFileName, False, False, True, WhatsaAppInvoicePdf)
                SendWhatsAppMsg(Trim(gvData.GetFocusedRowCellValue("MobileNo")), messageBody, WhatsaAppInvoicePdf)

                SplashScreenManager.CloseForm()
            End If
        Else
            MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub gvSaleDetail_RowCountChanged(sender As Object, e As EventArgs) Handles gvSaleDetail.RowCountChanged
        Textboxtotal()
    End Sub

    Private Sub txtDebitAmt_DoubleClick(sender As Object, e As EventArgs) Handles txtDebitAmt.DoubleClick
        txtDebitAmt.Text = Format(Val(txtDueAmt.Text), S_Rounding)
    End Sub

    Private Sub CanselInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CanselInvoiceToolStripMenuItem.Click
        Dim dmsg As DialogResult
        If gvData.GetFocusedRowCellValue("Flag") = "Cansel" Then
            dmsg = MsgBox("Sure To Uncansel Invoice ?", MsgBoxStyle.YesNo)
            If dmsg = Windows.Forms.DialogResult.Yes Then
                GetDeleteBillEntry()
                gridfill("")
                MsgBox(" BillNo:" & Trim(gvData.GetFocusedRowCellValue("BillNo") & vbCrLf & "UnCansel Invoice SucessFully"), MsgBoxStyle.Information)
            End If
        Else
            dmsg = MsgBox("Sure To Cansel Invoice ?", MsgBoxStyle.YesNo) 'Cansel Invoice
            If dmsg = Windows.Forms.DialogResult.Yes Then
                If Val(gvData.GetFocusedRowCellValue("RecivedAmt")) > 0 Then
                    MsgBox("Payment Recive Bill Can't be Cansel", MsgBoxStyle.Information)
                Else
                    del()
                    sql_query = "Update SaleMaster SET Flag = 'Cansel' Where SaleId = " & Val(lblSaleId.Text)
                    obj.ExecuteScaler(sql_query)

                    sql_query = "Update SaleDetail Set SdFlag = 'Cansel' Where SaleId=" & Val(lblSaleId.Text)
                    obj.ExecuteScaler(sql_query)

                    gridfill("")
                    MsgBox(" BillNo:" & Trim(gvData.GetFocusedRowCellValue("BillNo") & vbCrLf & "Cansel Invoice SucessFully"), MsgBoxStyle.Information)
                End If
            End If
        End If
    End Sub


    Private Sub gvData_RowStyle(sender As Object, e As RowStyleEventArgs) Handles gvData.RowStyle
        Dim view As GridView = TryCast(sender, GridView)
        Select Case view.GetRowCellValue(e.RowHandle, "Flag")
            Case "Cansel"
                If view.GetRowCellValue(e.RowHandle, "Flag") = "Cansel" Then
                    e.Appearance.BackColor = Color.PaleGreen
                Else
                    e.Appearance.BackColor = Color.Empty
                End If
                Exit Select
        End Select
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        exitClickTime()
    End Sub

    Private Sub CMSSalesData_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles CMSSalesData.Opening
        If UCase(S_CanselInvOption) = "YES" Then
            CanselInvoiceToolStripMenuItem.Visible = True
            If gvData.GetFocusedRowCellValue("Flag") = "Cansel" Then
                CanselInvoiceToolStripMenuItem.Text = "UnCansel Invoice"
            Else
                CanselInvoiceToolStripMenuItem.Text = "Cansel Invoice"
            End If
        Else
            CanselInvoiceToolStripMenuItem.Visible = False
        End If
    End Sub

    Private Sub dtpFromDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpToDate.ValueChanged, dtpFromDate.ValueChanged
        gridfill("")
    End Sub

    Private Sub cmbSeries_EditValueChanged(sender As Object, e As EventArgs) Handles cmbSeries.EditValueChanged
        getBillNo()
    End Sub

    Private Sub txtDebitAmt_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtDebitAmt.Validating
        btnSave.Focus()
    End Sub

    Private Sub dtpBillDate_Click(sender As Object, e As EventArgs) Handles dtpBillDate.Click
        dtpBillDate.ShowPopup()
    End Sub

    Private Sub btnAddNewSalesMen_Click(sender As Object, e As EventArgs) Handles btnAddNewSalesMen.Click
        S_HelpLedger = "FrmSales_BarcodeSalesMen"
        FrmHelpLedgerMaster.ShowDialog()
        combofill_SP(cmbSP, "Select LedgerId, LedgerName From LedgerMaster Where LedgerTId = 13 Order by LedgerName", "SalesMen")
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean

        If keyData = Keys.F9 Then
            btnSave_Click(Nothing, Nothing)
            Return True
        End If

        If keyData = Keys.F10 Then
            btnprint_Click(Nothing, Nothing)
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub btnNewItem_Click(sender As Object, e As EventArgs) Handles btnNewItem.Click
        If gvSaleDetail.GetRowCellValue(gvSaleDetail.RowCount - 1, "ItemId") > 0 Then
            gvSaleDetail.AddNewRow()
        End If
        gvSaleDetail.FocusedRowHandle = gvSaleDetail.RowCount - 1
        S_HelpItem = "FrmSaleMaster_Barcode"
        FrmHelpItemMaster.ShowDialog()
    End Sub

    Private Sub ReadonlyTrueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReadonlyTrueToolStripMenuItem2.Click
        UpdateFiledSetting(CallingFiled, "Readonly", True)
    End Sub

    Private Sub cmbSP_MouseUp(sender As Object, e As MouseEventArgs) Handles txtDebitAmt.MouseUp, txtPayRemark.MouseUp, lblorder.MouseUp, lblPayment.MouseUp, txtLedgerName.MouseUp, txtRemark.MouseUp, cmbSaleType.MouseUp, cmbSeries.MouseUp, txtCreditDays.MouseUp, cmbSP.MouseUp, txtDiscPer.MouseUp, txtDiscAmt.MouseUp, cmbDrLedger.MouseUp, cmbSaleType.MouseUp, btnHold.MouseUp, lblorder.MouseUp, txtAdjustAmt.MouseUp, txtFeright.MouseUp, txtBillNo.MouseUp, dtpBillDate.MouseUp, dtpDueDate.MouseUp, btnNewItem.MouseUp
        If e.Button = MouseButtons.Right Then
            'All ToolMenuStrip Visible
            ChangeLabelNameToolStripMenuItem.Visible = True
            DefalutValueToolStripMenuItem.Visible = True
            TabStopToolStripMenuItem.Visible = True
            VisibleToolStripMenuItem.Visible = True
            ReadonlyToolStripMenuItem.Visible = True
            EnableToolStripMenuItem.Visible = False
            'ToolMenuStrip Visible As Per Setting
            Select Case sender.Name
                Case "txtBillNo"
                    CallingFiled = sender.Name
                    EnableToolStripMenuItem.Visible = False
                    VisibleToolStripMenuItem.Visible = False
                    DefalutValueToolStripMenuItem.Visible = False
                    Exit Select
                Case "dtpBillDate", "dtpDueDate"
                    CallingFiled = sender.Name
                    EnableToolStripMenuItem.Visible = True
                    DefalutValueToolStripMenuItem.Visible = False
                    Exit Select
                Case "txtLedgerName"
                    CallingFiled = sender.Name
                    DefalutValueToolStripMenuItem.Visible = True
                    Exit Select
                Case "btnNewItem", "btnHold", "lblorder", "txtAdjustAmt", "lblPayment", "txtFeright"
                    CallingFiled = sender.Name
                    ChangeLabelNameToolStripMenuItem.Visible = False
                    DefalutValueToolStripMenuItem.Visible = False
                    TabStopToolStripMenuItem.Visible = False
                    ReadonlyToolStripMenuItem.Visible = False
                    Exit Select
                Case "txtDiscPer", "txtDiscAmt"
                    CallingFiled = sender.Name
                    ChangeLabelNameToolStripMenuItem.Visible = False
                    Exit Select
                Case "cmbDrLedger", "txtDebitAmt", "txtPayRemark"
                    CallingFiled = sender.Name
                    ChangeLabelNameToolStripMenuItem.Visible = False
                    VisibleToolStripMenuItem.Visible = False
                    Exit Select
                Case "cmbSaleType", "cmbSeries", "cmbSP"
                    EnableToolStripMenuItem.Visible = True
                    ReadonlyToolStripMenuItem.Visible = False
                    CallingFiled = sender.Name
                    Exit Select
                Case "txtCreditDays", "txtRemark"
                    CallingFiled = sender.Name
                    Exit Select
                Case Else
                    CallingFiled = "MisMatch"
                    Exit Select
            End Select

            If CallingFiled <> "MisMatch" Then
                CMSUiSetting.Show(sender, e.Location)
            End If
        End If
    End Sub

    Private Sub cmbSP_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbSP.Validating
        If UCase(S_BracodeBaseMang) = "YES" Then
            gvSaleDetail.FocusedColumn = BarCode
            gvSaleDetail.ShowEditor()
        Else
            gvSaleDetail.FocusedColumn = ItemId
            gvSaleDetail.ShowEditor()
        End If
    End Sub

    Private Sub txtDiscPer_Validating(sender As Object, e As EventArgs) Handles txtDiscPer.Validating, txtDiscPer.Validating, txtDiscAmt.Validating
        'Check ItemWise Discount ?
        If Val(gvSaleDetail.Columns("Disc_Amt").SummaryText) > 0 Then 'And Val(txtDiscPer.Text) > 0
            MsgBox("Only One Accept ItemWise Disc Or BillWise Disc", MsgBoxStyle.Information)
            txtDiscPer.Text = 0
            txtDiscAmt.Text = Format(Val(gvSaleDetail.Columns("Disc_Amt").SummaryText), S_Rounding)
        Else
            If sender.name = "txtDiscAmt" Then
                txtDiscPer.Text = Format(Val(txtDiscAmt.Text / txtItemTotal.Text) * 100, S_Rounding)
            End If
            Textboxtotal()
        End If
    End Sub

#End Region

End Class