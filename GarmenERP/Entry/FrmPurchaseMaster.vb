Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraSplashScreen
Imports Stimulsoft.Report

Public Class FrmPurchaseMaster

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmPurchaseMaster
    'Date:01/09/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim _exitBillNo As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim dtInvoiceDetail As New DataTable
    Dim tmpItemRate As Double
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
        'cmbAll.Properties.Columns("GroupId").Visible = False
        'cmbAll.Properties.Columns("GroupName").Caption = HeaderText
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

    Public Sub combofill_Ledger(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("LedgerId").Visible = False
        cmbAll.Properties.View.Columns("Taxation").Visible = False
        cmbAll.Properties.View.Columns("Address2").Visible = False
        cmbAll.Properties.View.Columns("GSTNo").Visible = False
        cmbAll.Properties.View.Columns("LedgerName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub

    Public Sub fillItemData()
        Dim tmpItem As New Data.DataSet

        If S_ShowBranchWiseItem = "Yes" Then
            sql_query = "Select ItemId, Code, BarCode, ItemName, PurchasePrice As Rate, Unit, MRP, HSNCode, TaxPer, TaxType, ItemType, MfgBy From Products Where IsActive = 'True' And Flag <> 'Delete' And ItemType In ('Fabric','Material') And BranchId = " & S_BranchId & "  order by Code "
        Else
            sql_query = "Select ItemId, Code, BarCode, ItemName, PurchasePrice As Rate, Unit, MRP, HSNCode, TaxPer, TaxType, ItemType, MfgBy From Products Where IsActive = 'True' And Flag <> 'Delete' And ItemType In ('Fabric','Material') order by Code "
        End If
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
        repItemId.View.Columns("ItemName").Width = 250
        repItemId.View.Columns("TaxPer").Width = 80
        repItemId.BestFitWidth = 530
        repItemId.PopupFormSize = New Size(0, 380)
    End Sub

    Public Sub gridfill(ByVal TopRows As String, ByVal filter As String)
        ds.Clear()

        Dim _TopRows As String
        If TopRows = "" Then
            _TopRows = ""
        Else
            _TopRows = "Top(" & TopRows & ")"
        End If

        sql_query = "Select " & _TopRows & " * From View_PurchaseMaster Where Flag = '' And LedgerName Like '%" & Trim(txtF_CustName.Text) & "%' And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And BranchId = " & S_BranchId & filter & " Order By PurchaseId Desc"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        'gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        'gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "PurchaseMaster")
    End Sub

    Public Sub FormatGrid()

        For Each columns As DevExpress.XtraGrid.Columns.GridColumn In gvPurchaseDetail.Columns
            Select Case columns.Name
                Case "ItemId", "BarCode", "ItemName", "Qty", "ItemRate", "Disc_Per", "Disc_Amt", "Remark", "Remark1", "Remark2", "Remark3", "Remark4"
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = True
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = False
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = True
                    Exit Select
                Case Else
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = False
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = True
                    gvPurchaseDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = False
                    Exit Select
            End Select
        Next

    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        If Val(lblPurchaseId.Text) = Val(gvData.GetFocusedRowCellValue("PurchaseId")) Then
            Exit Sub
        End If
        lblPurchaseId.Text = gvData.GetFocusedRowCellValue("PurchaseId")
        cmbPurchaseType.Text = gvData.GetFocusedRowCellValue("PurchaseType")
        cmbSeries.Text = gvData.GetFocusedRowCellValue("Series")
        cmbLedgerName.EditValue = gvData.GetFocusedRowCellValue("LedgerId")
        'txtAdd.Text = "" & cmbLedgerName.Properties.View.GetFocusedRowCellValue("Address1") & " " _
        '                 & cmbLedgerName.Properties.View.GetFocusedRowCellValue("Address2") & " " _
        '                 & cmbLedgerName.Properties.View.GetFocusedRowCellValue("City") & "," & cmbLedgerName.Properties.View.GetFocusedRowCellValue("State")
        lblTaxtion.Text = cmbLedgerName.Properties.View.GetFocusedRowCellValue("Taxation")
        lblMobileNo.Text = "Mob :-" & cmbLedgerName.Properties.View.GetFocusedRowCellValue("MobileNo")
        lblGSTNo.Text = "GST No :-" & cmbLedgerName.Properties.View.GetFocusedRowCellValue("GSTNo")
        cmbConsigneeId.EditValue = gvData.GetFocusedRowCellValue("ConsigneeId")
        'txtConsigneeDetail.Text = "" & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("Address1") & " ," _
        '                 & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("Address2") & " " _
        '                 & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("City") & "," & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("State") _
        '                 & vbCrLf & "Mob:" & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("MobileNo") & "GSTNo:" & cmbConsigneeId.Properties.View.GetFocusedRowCellValue("GSTNo")
        txtRefeance.Text = gvData.GetFocusedRowCellValue("Reference")
        txtBillNo.Text = gvData.GetFocusedRowCellValue("BillNo")
        txtInvoiceNo.Text = gvData.GetFocusedRowCellValue("InvoiceNo")
        dtpBillDate.Value = gvData.GetFocusedRowCellValue("BillDate")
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
        txtBillAmt.Text = gvData.GetFocusedRowCellValue("BillAmt")
        txtPaidAmt.Text = gvData.GetFocusedRowCellValue("PaidAmt")
        txtDueAmt.Text = gvData.GetFocusedRowCellValue("DueAmt")
        txtRemark.Text = Trim(gvData.GetFocusedRowCellValue("Remark"))

        fillItemDetails()
    End Sub

    Public Sub fillItemDetails()
        Dim dsDetail As New Data.DataSet
        sql_query = "Select * From View_PurchaseDetail Where PurchaseId = " & Val(lblPurchaseId.Text) & " And PdFlag <> 'Delete' Order By SrNo"
        obj.LoadData(sql_query, dsDetail)

        GetDataTable_PurchaseDetail()

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("PurchaseDetailId") = dsDetail.Tables(0).Rows(i)("PurchaseDetailId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("PurchaseId") = dsDetail.Tables(0).Rows(i)("PurchaseId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemId") = dsDetail.Tables(0).Rows(i)("ItemId")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("SrNo") = dsDetail.Tables(0).Rows(i)("SrNo")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("BarCode") = dsDetail.Tables(0).Rows(i)("BarCode")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemCode") = dsDetail.Tables(0).Rows(i)("ItemCode")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("ItemName") = dsDetail.Tables(0).Rows(i)("ItemName")
            dtInvoiceDetail.Rows(dtInvoiceDetail.Rows.Count - 1)("PCS") = dsDetail.Tables(0).Rows(i)("PCS")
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

        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.RowCount - 1, "SrNo", Val(gvPurchaseDetail.RowCount - 1 + 1))
        gcPurchaseDetail.DataSource = dtInvoiceDetail.DefaultView
        gvPurchaseDetail.BestFitColumns()

        RestoreLayout(gvPurchaseDetail, "PurchaseDetail")
    End Sub


    Public Sub AllClear()
        txtAdd.Clear()
        txtRefeance.Clear()
        txtBillNo.Clear()
        txtInvoiceNo.Clear()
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
        txtPaidAmt.Clear()
        txtDueAmt.Clear()
        txtPayRemark.Clear()
        txtCreditAmt.Clear()
        lblPurchaseId.Text = 0
        cmbCrLedger.EditValue = 0
        gvPurchaseDetail.UpdateSummary()
        cmbPurchaseType.SelectedIndex = -1
        cmbSeries.EditValue = 0
        cmbLedgerName.EditValue = 0
        cmbConsigneeId.EditValue = 0
        lblMobileNo.Text = "Mob :-"
        lblGSTNo.Text = "GST No :-"
        txtConsigneeDetail.Clear()
        gcPurchaseDetail.DataSource = Nothing
    End Sub

    Public Sub GetDataTable_PurchaseDetail()
        dtInvoiceDetail = New DataTable()
        dtInvoiceDetail.Columns.Add("PurchaseDetailId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("PurchaseId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("SrNo", GetType(Integer)).DefaultValue = 0
        dtInvoiceDetail.Columns.Add("BarCode", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("ItemCode", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("ItemName", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("PCS", GetType(Double)).DefaultValue = 0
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
        dtInvoiceDetail.Columns.Add("Remark1", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark2", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark3", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("Remark4", GetType(String)).DefaultValue = ""
        dtInvoiceDetail.Columns.Add("RefLedgerId", GetType(String)).DefaultValue = ""

        dtInvoiceDetail.Rows.Add()
        gcPurchaseDetail.DataSource = dtInvoiceDetail
        gvPurchaseDetail.OptionsView.ColumnAutoWidth = False

        gvPurchaseDetail.Columns("Qty").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvPurchaseDetail.Columns("TaxPer").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvPurchaseDetail.Columns("Disc_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvPurchaseDetail.Columns("CGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvPurchaseDetail.Columns("SGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
        gvPurchaseDetail.Columns("IGST_Per").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvPurchaseDetail.FocusedRowHandle = 1
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(gvPurchaseDetail.RowCount - 1 + 1))
        RestoreLayout(gvPurchaseDetail, "PurchaseDetail")
        FormatGrid()
    End Sub

    Public Sub loadtime()
        dtpFromDate.Value = M_YrStart
        dtpToDate.Value = M_YrEnd

        gridfill(S_TopRows, "")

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

        btnPay.Enabled = False
        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnPay.Visible = False

        getBillNo() 'get Max BillNo

        txtCreditDays.Text = 1
        cmbPurchaseType.Text = S_DefaultPurchaseType
        cmbSeries.EditValue = S_DefaultPurchaseSeries

        GetDataTable_PurchaseDetail()
        edit_ins = 1
        dtpBillDate.Focus()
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

        Filldata()

        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill(S_TopRows, "")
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

        gridfill("", "")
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
            sql_query = "Select InvoiceNo From PurchaseMaster Where Flag <> 'Delete' And BranchId = " & S_BranchId & " And InvoiceNo = '" & Trim(txtBillNo.Text) _
            & "' And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') "
            _exitBillNo = obj.ExecuteScaler(sql_query)
            If Trim(txtInvoiceNo.Text) = _exitBillNo Then
                Return True
            Else
                Return False
            End If
        Else
            sql_query = "Select InvoiceNo From PurchaseMaster Where Flag <> 'Delete' And BranchId = " & S_BranchId & " And InvoiceNo = '" & Trim(txtBillNo.Text) _
            & "' And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And PurchaseId <> " & Val(lblPurchaseId.Text)
            _exitBillNo = obj.ExecuteScaler(sql_query)
            If Trim(txtInvoiceNo.Text) = _exitBillNo Then
                Return True
            Else
                Return False
            End If
        End If
    End Function


    Public Sub getBillNo()
        sql_query = "Select isNull(Max(Cast(InvoiceNo As Int)),0) + 1 From PurchaseMaster Where Flag <> 'Delete' And BranchId = " & S_BranchId _
            & " And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') "
        txtBillNo.Text = Val(obj.ExecuteScaler(sql_query))
        txtInvoiceNo.Text = txtBillNo.Text
    End Sub

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(VNo),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function

    Public Sub DeleteSalesDetailRow()
        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            If Val(gvPurchaseDetail.GetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "PurchaseDetailId")) > 0 Then
                sql_query = "Update PurchaseDetail Set PdFlag = 'Delete' Where PurchaseDetailId=" & Val(gvPurchaseDetail.GetFocusedRowCellValue("PurchaseDetailId"))
                obj.ExecuteScaler(sql_query)
            End If
            gvPurchaseDetail.DeleteRow(gvPurchaseDetail.FocusedRowHandle)
            For i As Integer = 0 To gvPurchaseDetail.RowCount - 1
                gvPurchaseDetail.SetRowCellValue(i, "SrNo", i + 1)
            Next
        End If
    End Sub

    Public Sub AddNewLine()
        gvPurchaseDetail.AddNewRow()
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(gvPurchaseDetail.RowCount - 1 + 1))
        gvPurchaseDetail.FocusedColumn = ItemId
    End Sub
#End Region

#Region "Funcation"

    Public Sub insert()
        obj.Prepare("SP_InsertPurchaseMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsPurchaseType", DType.varchar, Trim(cmbPurchaseType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDocDate", DType.DateTime, Format(dtpBillDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSeries", DType.varchar, Trim(cmbSeries.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsInvoiceNo", DType.varchar, Trim(txtInvoiceNo.Text), ParaDirection.input, True) '
        obj.AddCmdParameter("@InsBillNo", DType.varchar, Trim(txtBillNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBillDate", DType.DateTime, Format(dtpBillDate.Value, S_DTMforSP & " HH:MM tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreditDays", DType.int, Val(txtCreditDays.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDueDate", DType.DateTime, Format(dtpDueDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(cmbLedgerName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsConsigneeId", DType.int, Val(cmbConsigneeId.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsReference", DType.varchar, Trim(txtRefeance.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemTotal", DType.float, Format(Val(txtItemTotal.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDiscPer", DType.float, Format(Val(txtDiscPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDiscAmt", DType.float, Format(Val(txtDiscAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxableAmt", DType.float, Format(Val(txtTaxableAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCGSTPer", DType.float, Format(Val(txtCGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCGSTAmt", DType.float, Format(Val(txtCGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSGSTPer", DType.float, Format(Val(txtSGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSGSTAmt", DType.float, Format(Val(txtSGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIGSTPer", DType.float, Format(Val(txtIGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsIGSTAmt", DType.float, Format(Val(txtIGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAdjustAmt", DType.float, Format(Val(txtAdjustAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsFeright", DType.float, Format(Val(txtFeright.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBillAmt", DType.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPaidAmt", DType.float, Format(Val(txtPaidAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDueAmt", DType.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.input, True)
        If Val(txtCreditAmt.Text) > 0 Then
            obj.AddCmdParameter("@InsPaymentMode", DType.varchar, Trim(txtCreditAmt.Text & " Advance [" & cmbCrLedger.Text & "]"), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsPaymentMode", DType.varchar, "", ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther3", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsOther4", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsVId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsVId_CGST", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsVId_SGST", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsVId_IGST", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurruser", DType.varchar, loggedUser, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        Dim MaxPurchaseId As Integer = obj.ExecuteCommand_GET()

        'sql_query = "Select PurchaseId From PurchaseMaster order by PurchaseId Desc"
        'Dim MaxPurchaseId As Integer = obj.ExecuteScaler(sql_query)
        For i As Integer = 0 To gvPurchaseDetail.RowCount - 1
            If IsDBNull(gvPurchaseDetail.GetRowCellValue(i, "ItemId")) = False AndAlso Val(gvPurchaseDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                Insert_PurchaseDetail(i, MaxPurchaseId)
            End If
        Next

        Ac_Entry(MaxPurchaseId)
    End Sub

    Public Sub Insert_PurchaseDetail(ByVal Row As Integer, ByVal _PurchaseId As Integer)
        obj.Prepare("SP_InsertPurchaseDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@PurchaseId", DType.int, _PurchaseId, ParaDirection.input, True)
        obj.AddCmdParameter("@ItemId", DType.int, Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@SrNo", DType.int, Val(gvPurchaseDetail.GetRowCellValue(Row, "SrNo")), ParaDirection.input, True)
        obj.AddCmdParameter("@BarCode", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "BarCode")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemCode", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "ItemCode")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemName", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "ItemName")), ParaDirection.input, True)
        obj.AddCmdParameter("@PCS", DType.float, Val(gvPurchaseDetail.GetRowCellValue(Row, "PCS")), ParaDirection.input, True)
        obj.AddCmdParameter("@Qty", DType.float, Val(gvPurchaseDetail.GetRowCellValue(Row, "Qty")), ParaDirection.input, True)
        obj.AddCmdParameter("@UOM", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "UOM")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemRate", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemRate")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemTot", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemTot")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Disc_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Disc_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Disc_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Disc_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Taxable_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Taxable_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@TaxType", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "TaxType")), ParaDirection.input, True)
        obj.AddCmdParameter("@TaxPer", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "TaxPer")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@CGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "CGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@CGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "CGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@SGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "SGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@SGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "SGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@IGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "IGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@IGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "IGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@FinalTotal", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "FinalTotal")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark1", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark1")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark2", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark2")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark3", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark3")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark4", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark4")), ParaDirection.input, True)
        obj.AddCmdParameter("@PdFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@RefLedgerId", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "RefLedgerId")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub Ac_Entry(ByVal InvId As Integer)
        Dim _PType As String
        Dim V_Id As Integer
        Dim V_No As Integer
        Select Case cmbPurchaseType.Text
            Case "Tax Invoice"
                V_Id = getV_Id("Purchase (Tax Invoice)")
                V_No = getV_No(V_Id)
                _PType = "Purchase (Tax Invoice)"
                Exit Select
            Case "Retail Invoice"
                V_Id = getV_Id("Purchase (Retail)")
                V_No = getV_No(V_Id)
                _PType = "Purchase(Retail)"
                Exit Select
            Case "Other"
                V_Id = getV_Id("Purchase (Other)")
                V_No = getV_No(V_Id)
                _PType = "Purchase (Other)"
                Exit Select
        End Select

        'CGST,SGST,IGST Entrey
        InsertAc_GstEntrey(InvId, V_Id, V_No, cmbLedgerName.EditValue, S_INPUTCGST, Val(txtCGSTAmt.Text), "CGST")
        InsertAc_GstEntrey(InvId, V_Id, V_No, cmbLedgerName.EditValue, S_INPUTSGST, Val(txtSGSTAmt.Text), "SGST")
        InsertAc_GstEntrey(InvId, V_Id, V_No, cmbLedgerName.EditValue, S_INPUTIGST, Val(txtIGSTAmt.Text), "IGST")
        'For Purchase
        Dim CrLedger As Integer = Val(obj.ExecuteScaler("Select * From LedgerMaster Where LedgerName = '" & Trim(_PType) & "'"))
        InsertAc_PaymentEntrey(InvId, V_Id, V_No, cmbLedgerName.EditValue, CrLedger, Val(txtBillAmt.Text), "PURCHASE", "PURCHASE")

        'For Payment
        If Val(txtCreditAmt.Text) <= Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
            V_Id = getV_Id(Trim(cmbCrLedger.Text) & " PMT.")
            V_No = getV_No(V_Id)
            InsertAc_PaymentEntrey(InvId, V_Id, V_No, cmbCrLedger.EditValue, cmbLedgerName.EditValue, Val(txtCreditAmt.Text), "PURCHASE", Trim(cmbCrLedger.Text))
        End If

    End Sub

    Public Sub InsertAc_GstEntrey(ByVal MaxPurchaseId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String)
        sql_query = "Select Isnull(max(SrNo),0) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(_VNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpBillDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(_VId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, Val(MaxPurchaseId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, DrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, CrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "PURCHASE[Bill No:" & Val(txtBillNo.Text) & " : Billdt.:" & dtpBillDate.Value & "]", ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

        'Update GstId In Purchase
        sql_query = "Select Max(IsNull(VId,0)) From PaymentMaster Where TransType = '" & TransType & "' And BranchId = " & S_BranchId
        Dim _MaxVId = Val(obj.ExecuteScaler(sql_query))

        sql_query = "Update PurchaseMaster Set VId_" & TransType & " = " & _MaxVId _
                    & " Where PurchaseId = " & Val(MaxPurchaseId)
        obj.ExeQueryExecute(sql_query)

    End Sub

    Public Sub UpdateAc_GstEntrey(ByVal PurchaseId As Integer)
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTCGST _
                    & " , CrLedgerId = " & Val(cmbLedgerName.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_CGST")
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTSGST _
                    & " , CrLedgerId = " & Val(cmbLedgerName.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_SGST")
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTIGST _
                    & " , CrLedgerId = " & Val(cmbLedgerName.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_IGST")
        obj.ExeQueryExecute(sql_query)
        'Update Purchase Entry '& " , DrLedgerId = " &
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtBillAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtBillAmt.Text), "0.00") _
                    & " , CrLedgerId = " & Val(cmbLedgerName.EditValue) & " , Amt = " & Val(txtBillAmt.Text) & ", Remark1 = 'PURCHASE[Bill No:" & Val(txtBillNo.Text) & " : Billdt.:" & Format(dtpBillDate.Value, "dd/MM/yyyy hh:mm tt") & "]' Where VId = " & gvData.GetFocusedRowCellValue("VId")
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub InsertAc_PaymentEntrey(ByVal MaxPurchaseId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String, ByVal TransMode As String)
        sql_query = "Select Max(IsNull(SrNo,0)) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(_VNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpPayment.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(_VId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, Val(MaxPurchaseId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, DrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, CrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, Val(Amt), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "PURCHASE[Bill No:" & Trim(txtBillNo.Text) & " : Billdt.:" & Format(dtpBillDate.Value, "dd/MM/yyyy HH:MM") & "]", ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, Trim(txtPayRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(TransMode), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

        'Update DueAmt In Purchase
        If TransMode = "PURCHASE" Then
            Dim MaxPaymentId As Integer = obj.ExecuteScaler("Select Max(isnull(VId,0)) From PaymentMaster Where TransMode = 'PURCHASE'")
            sql_query = "Update PurchaseMaster Set VId = " & Val(MaxPaymentId) & " Where PurchaseId = " & MaxPurchaseId
            obj.ExecuteScaler(sql_query)
        Else
            sql_query = "Update PurchaseMaster Set PaidAmt = PaidAmt + " & Format(Val(Amt), "0.00") & " , DueAmt = DueAmt - " & Format(Val(Amt), "0.00") & "  Where PurchaseId = " & MaxPurchaseId
            obj.ExecuteScaler(sql_query)
        End If
    End Sub

    Public Sub Edit()

        obj.Prepare("SP_UpdatePurchaseMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpPurchaseId", DType.int, Val(lblPurchaseId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPurchaseType", DType.varchar, Trim(cmbPurchaseType.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDocDate", DType.DateTime, Format(dtpBillDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSeries", DType.varchar, Trim(cmbSeries.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpInvoiceNo", DType.varchar, Trim(txtInvoiceNo.Text), ParaDirection.input, True) '
        obj.AddCmdParameter("@UpBillNo", DType.varchar, Trim(txtBillNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBillDate", DType.DateTime, Format(dtpBillDate.Value, S_DTMforSP & " HH:MM tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCreditDays", DType.int, Val(txtCreditDays.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDueDate", DType.DateTime, Format(dtpDueDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(cmbLedgerName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpConsigneeId", DType.int, Val(cmbConsigneeId.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpReference", DType.varchar, Trim(txtRefeance.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemTotal", DType.float, Format(Val(txtItemTotal.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDiscPer", DType.float, Format(Val(txtDiscPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDiscAmt", DType.float, Format(Val(txtDiscAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxableAmt", DType.float, Format(Val(txtTaxableAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCGSTPer", DType.float, Format(Val(txtCGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCGSTAmt", DType.float, Format(Val(txtCGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSGSTPer", DType.float, Format(Val(txtSGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSGSTAmt", DType.float, Format(Val(txtSGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpIGSTPer", DType.float, Format(Val(txtIGSTPer.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpIGSTAmt", DType.float, Format(Val(txtIGSTAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAdjustAmt", DType.float, Format(Val(txtAdjustAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpFeright", DType.float, Format(Val(txtFeright.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBillAmt", DType.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPaidAmt", DType.float, Format(Val(txtPaidAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDueAmt", DType.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther3", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpOther4", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@Upd_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@Upd_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@Upd_By", DType.varchar, loggedUser, ParaDirection.input, True)
        obj.ExecuteCommand()

        For i As Integer = 0 To gvPurchaseDetail.RowCount - 1
            If Val(gvPurchaseDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                edit_PurchaseDetail(i)
            End If
        Next
        'If Added New Item
        For i As Integer = 0 To gvPurchaseDetail.RowCount - 1
            If Val(gvPurchaseDetail.GetRowCellValue(i, "ItemId")) > 0 And Val(gvPurchaseDetail.GetRowCellValue(i, "PurchaseDetailId")) <= 0 Then
                Insert_PurchaseDetail(i, Val(lblPurchaseId.Text))
            End If
        Next

        UpdateAc_GstEntrey(Val(lblPurchaseId.Text))
    End Sub

    Public Sub edit_PurchaseDetail(ByVal Row As Integer)
        obj.Prepare("SP_UpdatePurchaseDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@PurchaseDetailId", DType.int, Val(gvPurchaseDetail.GetRowCellValue(Row, "PurchaseDetailId")), ParaDirection.input, True)
        obj.AddCmdParameter("@PurchaseId", DType.int, Val(lblPurchaseId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemId", DType.int, Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@SrNo", DType.int, Val(gvPurchaseDetail.GetRowCellValue(Row, "SrNo")), ParaDirection.input, True)
        obj.AddCmdParameter("@BarCode", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "BarCode")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemCode", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "ItemCode")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemName", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "ItemName")), ParaDirection.input, True)
        obj.AddCmdParameter("@PCS", DType.float, Val(gvPurchaseDetail.GetRowCellValue(Row, "PCS")), ParaDirection.input, True)
        obj.AddCmdParameter("@Qty", DType.float, Val(gvPurchaseDetail.GetRowCellValue(Row, "Qty")), ParaDirection.input, True)
        obj.AddCmdParameter("@UOM", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "UOM")), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemRate", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemRate")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@ItemTot", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "ItemTot")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Disc_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Disc_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Disc_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Disc_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Taxable_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "Taxable_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@TaxType", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "TaxType")), ParaDirection.input, True)
        obj.AddCmdParameter("@TaxPer", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "TaxPer")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@CGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "CGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@CGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "CGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@SGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "SGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@SGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "SGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@IGST_Per", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "IGST_Per")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@IGST_Amt", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "IGST_Amt")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@FinalTotal", DType.float, Format(Val(gvPurchaseDetail.GetRowCellValue(Row, "FinalTotal")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark1", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark1")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark2", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark2")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark3", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark3")), ParaDirection.input, True)
        obj.AddCmdParameter("@Remark4", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "Remark4")), ParaDirection.input, True)
        obj.AddCmdParameter("@RefLedgerId", DType.varchar, Trim(gvPurchaseDetail.GetRowCellValue(Row, "RefLedgerId")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        sql_query = "Update PurchaseMaster Set Flag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PurchaseDetail Set PdFlag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_CGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_SGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_IGST"))
        obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where PurchaseId=" & Val(lblPurchaseId.Text) & " And TransType = 'PURCHASE'"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub CellValueChanging()
        gvPurchaseDetail_CellValueChanging(Nothing, Nothing)
    End Sub
#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            SplashScreenManager.ShowForm(GetType(WaitForm1))
        Catch ex As Exception

        End Try

        If Val(gvPurchaseDetail.GetRowCellValue(0, "ItemId")) <= 0 Then
            XtraMessageBox.Show("Please Select Item", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            gvPurchaseDetail.Focus()
            Exit Sub
        End If

        If Trim(cmbPurchaseType.Text) = "" Then
            XtraMessageBox.Show("Please Specify Purchase Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbPurchaseType.Focus()
            Exit Sub
        End If

        If Trim(txtBillNo.Text) = "" Then
            XtraMessageBox.Show("Please Specify Bill No", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBillNo.Focus()
            Exit Sub
        End If

        If cmbLedgerName.EditValue = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedgerName.Focus()
            Exit Sub
        End If

        If cmbConsigneeId.EditValue = 0 Then
            XtraMessageBox.Show("Please Select Shiping Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbConsigneeId.Focus()
            Exit Sub
        End If

        'If Trim(cmbSeries.Text) = "" Then
        '    XtraMessageBox.Show("Please Select Invoice Series", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbSeries.Focus()
        '    Exit Sub
        'End If

        If Val(txtCreditDays.Text) <= 0 Then
            XtraMessageBox.Show("Please Specify Minimum 1 Credit Days", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtCreditDays.Focus()
            Exit Sub
        End If

        If Val(txtCreditAmt.Text) > Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
            MsgBox("Payment Amount Can't Be greter Than DueAmt", MsgBoxStyle.Information)
            txtCreditAmt.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            If Val(txtCreditAmt.Text) <= Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
                If cmbCrLedger.EditValue = 0 Then
                    MsgBox("Please Select Payment Name Otherwise Enter 0 Amount", MsgBoxStyle.Critical)
                    cmbCrLedger.Focus()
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

        SplashScreenManager.CloseForm()
        MsgBox("Saved Succesfully " & vbCrLf & "BillNo:" & Trim(txtBillNo.Text), MsgBoxStyle.Information)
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
        SaveLayout(gvData, "PurchaseMaster", Me)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        gridfill("", "")
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If checkRightsToDelete("Purchase") = False Then
            XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Purchase") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Purchase") = False Then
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
        If checkRightsToEdit("Purchase") = False Then
            XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub FrmPurchasedemo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()

        GetDataTable_PurchaseDetail()
        combofill(cmbSeries, "select GroupId, GroupName From GroupMaster where GroupType='Series' order by DispSrNo", "Series")
        combofill_Ledger(cmbLedgerName, "select LedgerId, LedgerName, MobileNo, Address1, Address2, City, State, GSTNo, Taxation from LedgerMaster Where LedgerTId = 1", "Customer Name")
        combofill_Ledger(cmbConsigneeId, "select LedgerId, LedgerName, MobileNo, Address1, Address2, City, State, GSTNo, Taxation from LedgerMaster Where LedgerTId In (16)", "Mill Name")
        combofill_ReciptLedger(cmbCrLedger, "select LedgerId, LedgerName From LedgerMaster Where LedgerTId in (7,8) ", "Payment Name")
        fillItemData()

        cmbPurchaseType.Text = S_DefaultPurchaseType
        cmbSeries.EditValue = S_DefaultPurchaseSeries
        btnAdd.Focus()
    End Sub

    Private Sub cmbLedgerName_Enter(sender As Object, e As EventArgs) Handles cmbLedgerName.Enter, cmbConsigneeId.Enter
        Dim lkp As DevExpress.XtraEditors.SearchLookUpEdit = sender
        lkp.ShowPopup()
    End Sub
    Private Sub cmbCrLedger_Enter(sender As Object, e As EventArgs) Handles cmbSeries.Enter, cmbCrLedger.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub cmbCrLedger_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBillNo.KeyPress, txtRemark.KeyPress, txtRefeance.KeyPress, txtPayRemark.KeyPress, txtAdd.KeyPress, dtpToDate.KeyPress, dtpFromDate.KeyPress, dtpDueDate.KeyPress, dtpBillDate.KeyPress, dtpPayment.KeyPress, cmbSeries.KeyPress, cmbPurchaseType.KeyPress, cmbLedgerName.KeyPress, cmbConsigneeId.KeyPress, cmbCrLedger.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        gvPurchaseDetail.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvPurchaseDetail.FocusedColumn.FieldName)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvPurchaseDetail, "PurchaseDetail", Me)
    End Sub

    Private Sub txtF_CustName_TextChanged(sender As Object, e As EventArgs) Handles txtF_CustName.TextChanged
        gridfill("", "")
    End Sub

    Private Sub txtCreditDays_TextChanged(sender As Object, e As EventArgs) Handles txtCreditDays.TextChanged
        dtpDueDate.Value = dtpBillDate.Value.AddDays(Val(txtCreditDays.Text))
    End Sub

    Private Sub dtpDueDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtpDueDate.Validating
        txtCreditDays.Text = DateDiff(DateInterval.Day, dtpBillDate.Value, dtpDueDate.Value)
    End Sub

    Private Sub txtItemTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTaxableAmt.KeyPress, txtSGSTPer.KeyPress, txtSGSTAmt.KeyPress, txtPaidAmt.KeyPress, txtItemTotal.KeyPress, txtIGSTPer.KeyPress, txtIGSTAmt.KeyPress, txtFeright.KeyPress, txtDueAmt.KeyPress, txtDiscPer.KeyPress, txtDiscAmt.KeyPress, txtCreditDays.KeyPress, txtCreditAmt.KeyPress, txtCGSTPer.KeyPress, txtCGSTAmt.KeyPress, txtBillAmt.KeyPress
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


    Private Sub txtF_CustName_GotFocus(sender As Object, e As EventArgs) Handles txtF_CustName.GotFocus
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtF_CustName_Leave(sender As Object, e As EventArgs) Handles txtF_CustName.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    'Private Sub gvPurchaseDetail_ShownEditor(sender As Object, e As EventArgs) Handles gvPurchaseDetail.ShownEditor
    '    Dim view As GridView = TryCast(sender, GridView)
    '    view.GridControl.BeginInvoke(New MethodInvoker(Sub()
    '                                                       Dim edit As DevExpress.XtraEditors.PopupBaseEdit = TryCast(view.ActiveEditor, DevExpress.XtraEditors.PopupBaseEdit)
    '                                                       If edit Is Nothing Then
    '                                                           Return
    '                                                       End If
    '                                                       edit.ShowPopup()
    '                                                   End Sub))
    'End Sub

    Private Sub txtAdjustAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAdjustAmt.KeyPress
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

    Private Sub gvPurchaseDetail_CellValueChanging(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvPurchaseDetail.CellValueChanging
        Try
            Dim gv As DevExpress.XtraGrid.Views.Grid.GridView = sender

            If gvPurchaseDetail.FocusedRowHandle < 0 Then
                Exit Sub
            End If

            Dim dr As DataRow = gvPurchaseDetail.GetFocusedDataRow()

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
            If Val(dr("Qty")) > 0 Then
                dr("ItemTot") = Format(Val(dr("Qty")) * Val(dr("ItemRate")), "0.00")
                'Check If Bill Wise Dicount Then Not Enter ItemWise
                If gvPurchaseDetail.FocusedColumn.FieldName = "Disc_Per" Or gvPurchaseDetail.FocusedColumn.FieldName = "Disc_Amt" Then
                    If Val(txtDiscPer.Text) <> 0 Then
                        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Per", 0)
                        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Amt", 0)
                        MsgBox("Bill Wise Discount Is Can't Gerater Then 0", MsgBoxStyle.Information)
                        txtDiscPer.Focus()
                        Exit Sub
                    End If
                End If
                dr("Disc_Amt") = Format(Val(dr("ItemTot")) * Val(dr("Disc_Per") / 100), "0.00")
                dr("Taxable_Amt") = Format(Val(dr("ItemTot")) - Val(dr("Disc_Amt")), "0.00")
            End If
        End If

        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))

        If UCase(lblTaxtion.Text) = "SGST+CGST" Then
            Dim tmpTaxstate As String = "Within State"
            If gvPurchaseDetail.GetFocusedRowCellValue("TaxType") = "Inclusive" Then
                Dim tmpTaxPer As Double = Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer") / 2)
                Dim tmpExlusiveTaxbleAmt As Double = dr("Taxable_Amt") / (1 + (Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer")) / 100))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Per", Val(tmpTaxPer))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Per", Val(tmpTaxPer))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Amt", 0)
                dr("Taxable_Amt") = Format(dr("Taxable_Amt") - Val(dr("CGST_Amt") + Val(dr("SGST_Amt")) + dr("IGST_Amt")), "0.00")
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))
            Else
                Dim tmpTaxPer As Double = Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer") / 2)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Per", Val(tmpTaxPer))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Per", Val(tmpTaxPer))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Amt", 0)
            End If
        Else 'Calculate IGST (Inclusive/Exclusive)
            Dim tmptaxstate As String = "Outside State"
            If gvPurchaseDetail.GetFocusedRowCellValue("TaxType") = "Inclusive" Then
                Dim tmpTaxPer As Double = 1 + (Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer")) / 100)
                Dim tmpExlusiveTaxbleAmt As Double = dr("Taxable_Amt") / (1 + (Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer")) / 100))

                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Amt", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Amt", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Per", Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer")))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Amt", Format(tmpExlusiveTaxbleAmt * Val(tmpTaxPer) / 100, "0.00"))

                dr("Taxable_Amt") = Format(dr("Taxable_Amt") - Val(dr("CGST_Amt") + Val(dr("SGST_Amt")) + dr("IGST_Amt")), "0.00")
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Taxable_Amt", dr("Taxable_Amt"))
            Else
                Dim tmpTaxPer As Double = Val(gvPurchaseDetail.GetFocusedRowCellValue("TaxPer"))

                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "CGST_Amt", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Per", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SGST_Amt", 0)
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Per", Val(tmpTaxPer))
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "IGST_Amt", Format(dr("Taxable_Amt") * Val(tmpTaxPer) / 100, "0.00"))
            End If
        End If

        If Val(dr("Taxable_Amt")) > 0 Then
            dr("FInalTotal") = Val(Val(dr("Taxable_Amt") + Val(dr("CGST_Amt")) + Val(dr("SGST_Amt")) + Val(dr("IGST_Amt"))))
        End If

        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemTot", dr("ItemTot"))
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "FInalTotal", dr("FInalTotal"))
    End Sub

    Private Sub repItemId_EditValueChanged(sender As Object, e As EventArgs) Handles repItemId.EditValueChanged
        If cmbLedgerName.EditValue = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedgerName.Focus()
            Exit Sub
        End If

        Try
            Dim editor As DevExpress.XtraEditors.SearchLookUpEdit = TryCast(sender, DevExpress.XtraEditors.SearchLookUpEdit)
            Dim _Barcode As Object = editor.Properties.View.GetFocusedRowCellValue("BarCode")
            Dim _code As Object = editor.Properties.View.GetFocusedRowCellValue("Code")
            Dim _ItemRate As Object = editor.Properties.View.GetFocusedRowCellValue("Rate")
            Dim _TaxPer As Object = editor.Properties.View.GetFocusedRowCellValue("TaxPer")
            Dim _TaxType As Object = editor.Properties.View.GetFocusedRowCellValue("TaxType")
            Dim _UOM As String = editor.Properties.View.GetFocusedRowCellValue("UOM")
            Dim _ItemName As String = editor.Properties.View.GetFocusedRowCellValue("ItemName")

            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemName", _ItemName)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "BarCode", _Barcode)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemCode", _code)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Qty", Val(1))
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemRate", _ItemRate)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "TaxPer", _TaxPer)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "TaxType", _TaxType)
            gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "UOM", Trim(_UOM))
        Catch ex As Exception

        End Try

        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemTot", 0)
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Per", 0)
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Amt", 0)
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "FinalTotal", 0)
        gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Taxable_Amt", 0)
    End Sub

    Public Sub Textboxtotal()
        'If Bill Wise Discount

        If Val(txtDiscPer.Text) <> 0 Then
            txtItemTotal.Text = Format(Val(gvPurchaseDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtDiscAmt.Text = Format(Val(Val(txtItemTotal.Text) * Val(txtDiscPer.Text) / 100), "00")
            txtTaxableAmt.Text = Format(Val(Val(txtItemTotal.Text) - Val(txtDiscAmt.Text)), S_Rounding)
            If gvPurchaseDetail.GetRowCellValue(0, "TaxType") = "Inclusive" Then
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
            txtBillAmt.Text = Format(Val(Val(txtTaxableAmt.Text) + Val(txtCGSTAmt.Text) + Val(txtSGSTAmt.Text) + Val(txtIGSTAmt.Text)) + Val(txtAdjustAmt.Text) + Val(txtFeright.Text), S_PurchaseRounding)
            txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtPaidAmt.Text)), S_PurchaseRounding)
        Else 'Item Wise Calculation
            'gvPurchaseDetail.UpdateSummary()
            txtItemTotal.Text = Format(Val(gvPurchaseDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtDiscAmt.Text = Format(Val(gvPurchaseDetail.Columns("Disc_Amt").SummaryText), S_Rounding)
            txtTaxableAmt.Text = Format(Val(gvPurchaseDetail.Columns("Taxable_Amt").SummaryText), S_Rounding)
            txtCGSTPer.Text = Val(gvPurchaseDetail.GetRowCellValue(0, "CGST_Per"))
            txtCGSTAmt.Text = Format(Val(gvPurchaseDetail.Columns("CGST_Amt").SummaryText), S_Rounding)
            txtSGSTPer.Text = Val(gvPurchaseDetail.GetRowCellValue(0, "SGST_Per"))
            txtSGSTAmt.Text = Format(Val(gvPurchaseDetail.Columns("SGST_Amt").SummaryText), S_Rounding)
            txtIGSTPer.Text = Val(gvPurchaseDetail.GetRowCellValue(0, "IGST_Per"))
            txtIGSTAmt.Text = Format(Val(gvPurchaseDetail.Columns("IGST_Amt").SummaryText), S_Rounding)
            txtBillAmt.Text = Format(Val(Val(gvPurchaseDetail.Columns("FinalTotal").SummaryText) + Val(txtAdjustAmt.Text) + Val(txtFeright.Text)), S_PurchaseRounding)
            txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtPaidAmt.Text)), S_PurchaseRounding)
        End If
    End Sub

    'Private Sub cmbLedgerName_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles cmbLedgerName.Validating
    '    If Val(cmbLedgerName.EditValue) <> 0 Then
    '        txtAdd.Text = "" & cmbLedgerName.Properties.View.GetFocusedRow("Address1") & " ," _
    '                         & cmbLedgerName.Properties.View.GetFocusedRow("Address2") & " " _
    '                         & cmbLedgerName.Properties.View.GetFocusedRow("City") & "," & cmbLedgerName.Properties.View.GetFocusedRow("State")
    '        lblMobileNo.Text = "Mob :-" & cmbLedgerName.Properties.View.GetFocusedRow("MobileNo")
    '        lblGSTNo.Text = "GST No :-" & cmbLedgerName.Properties.View.GetFocusedRow("GSTNo")
    '        lblTaxtion.Text = cmbLedgerName.Properties.View.GetFocusedRow("Taxation")

    '        If UCase(lblTaxtion.Text) = "SGST+CGST" Then
    '            lblCGST.Visible = True
    '            lblSGST.Visible = True
    '            lblIGST.Visible = False
    '            gvPurchaseDetail.Columns("SGST_Per").Visible = True
    '            gvPurchaseDetail.Columns("SGST_Amt").Visible = True
    '            gvPurchaseDetail.Columns("CGST_Per").Visible = True
    '            gvPurchaseDetail.Columns("CGST_Amt").Visible = True
    '            gvPurchaseDetail.Columns("IGST_Per").Visible = False
    '            gvPurchaseDetail.Columns("IGST_Amt").Visible = False
    '            txtCGSTPer.Visible = True
    '            txtCGSTAmt.Visible = True
    '            txtSGSTPer.Visible = True
    '            txtSGSTAmt.Visible = True
    '            txtIGSTPer.Visible = False
    '            txtIGSTAmt.Visible = False
    '        ElseIf UCase(lblTaxtion.Text) = "IGST" Then
    '            gvPurchaseDetail.Columns("SGST_Per").Visible = False
    '            gvPurchaseDetail.Columns("SGST_Amt").Visible = False
    '            gvPurchaseDetail.Columns("CGST_Per").Visible = False
    '            gvPurchaseDetail.Columns("CGST_Amt").Visible = False
    '            gvPurchaseDetail.Columns("IGST_Per").Visible = True
    '            gvPurchaseDetail.Columns("IGST_Amt").Visible = True
    '            gvPurchaseDetail.Columns("Remark").Visible = True
    '            lblCGST.Visible = False
    '            lblSGST.Visible = False
    '            lblIGST.Visible = True
    '            txtCGSTPer.Visible = False
    '            txtCGSTAmt.Visible = False
    '            txtSGSTPer.Visible = False
    '            txtSGSTAmt.Visible = False
    '            txtIGSTPer.Visible = True
    '            txtIGSTAmt.Visible = True
    '        End If
    '        dtpBillDate.Focus()
    '    End If
    'End Sub

    Private Sub gvPurchaseDetail_FocusedColumnChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles gvPurchaseDetail.FocusedColumnChanged
        Dim dr As DataRow = gvPurchaseDetail.GetFocusedDataRow()
        If dr IsNot Nothing Then
            calc(dr)
        End If

        gvPurchaseDetail.FocusedRowHandle = gvPurchaseDetail.FocusedRowHandle
        gvPurchaseDetail.RefreshData()
        gvPurchaseDetail.UpdateSummary()
        Textboxtotal()
    End Sub

    Private Sub lblTaxtion_TextChanged(sender As Object, e As EventArgs) Handles lblTaxtion.TextChanged, cmbLedgerName.TextChanged
        'If S_SaleGST = "No" Then
        '    lblCGST.Visible = False
        '    lblSGST.Visible = False
        '    lblIGST.Visible = False
        '    txtCGSTPer.Visible = False
        '    txtCGSTAmt.Visible = False
        '    txtSGSTPer.Visible = False
        '    txtSGSTAmt.Visible = False
        '    txtIGSTPer.Visible = False
        '    txtIGSTAmt.Visible = False
        '    gvPurchaseDetail.Columns("SGST_Per").Visible = False
        '    gvPurchaseDetail.Columns("SGST_Amt").Visible = False
        '    gvPurchaseDetail.Columns("CGST_Per").Visible = False
        '    gvPurchaseDetail.Columns("CGST_Amt").Visible = False
        '    gvPurchaseDetail.Columns("IGST_Per").Visible = False
        '    gvPurchaseDetail.Columns("IGST_Amt").Visible = False
        '    Exit Sub
        'End If

        If UCase(lblTaxtion.Text) = "SGST+CGST" Then
            lblCGST.Visible = True
            lblSGST.Visible = True
            lblIGST.Visible = False
            gvPurchaseDetail.Columns("SGST_Per").Visible = True
            gvPurchaseDetail.Columns("SGST_Amt").Visible = True
            gvPurchaseDetail.Columns("CGST_Per").Visible = True
            gvPurchaseDetail.Columns("CGST_Amt").Visible = True
            gvPurchaseDetail.Columns("IGST_Per").Visible = False
            gvPurchaseDetail.Columns("IGST_Amt").Visible = False
            txtCGSTPer.Visible = True
            txtCGSTAmt.Visible = True
            txtSGSTPer.Visible = True
            txtSGSTAmt.Visible = True
            txtIGSTPer.Visible = False
            txtIGSTAmt.Visible = False
        ElseIf UCase(lblTaxtion.Text) = "IGST" Then
            gvPurchaseDetail.Columns("SGST_Per").Visible = False
            gvPurchaseDetail.Columns("SGST_Amt").Visible = False
            gvPurchaseDetail.Columns("CGST_Per").Visible = False
            gvPurchaseDetail.Columns("CGST_Amt").Visible = False
            gvPurchaseDetail.Columns("IGST_Per").Visible = True
            gvPurchaseDetail.Columns("IGST_Amt").Visible = True
            gvPurchaseDetail.Columns("Remark").Visible = True
            lblCGST.Visible = False
            lblSGST.Visible = False
            lblIGST.Visible = True
            txtCGSTPer.Visible = False
            txtCGSTAmt.Visible = False
            txtSGSTPer.Visible = False
            txtSGSTAmt.Visible = False
            txtIGSTPer.Visible = True
            txtIGSTAmt.Visible = True
        End If
    End Sub

    Private Sub gvPurchaseDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles gvPurchaseDetail.KeyDown
        Try
            If gvPurchaseDetail.FocusedColumn.FieldName = "Disc_Amt" Then
                Dim Disc_Amt As Decimal = Val(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue)
                Dim ItemTot As Decimal = Val(gvPurchaseDetail.GetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemTot"))
                Dim Disc_Per As Decimal = Format((Disc_Amt / ItemTot) * 100, "0.00")
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Per", Disc_Per)
            End If
            If gvPurchaseDetail.FocusedColumn.FieldName = "Disc_Per" Then
                Dim Disc_Per As Decimal = Val(DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue)
                Dim ItemTot As Decimal = Val(gvPurchaseDetail.GetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemTot"))
                Dim Disc_Amt As Decimal = Format((ItemTot * Disc_Per) / 100, "0.00")
                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Disc_Amt", Format(Disc_Amt, "0.00"))
            End If
        Catch ex As Exception

        End Try

        Select Case e.KeyCode
            Case Keys.Enter
                Select Case gvPurchaseDetail.FocusedColumn.Name
                    Case "Remark"
                        gvPurchaseDetail.FocusedRowHandle = gvPurchaseDetail.FocusedRowHandle + 1
                        If gvPurchaseDetail.GetRowCellValue(gvPurchaseDetail.RowCount - 1, "ItemRate") < 1 Then
                            Exit Sub
                        Else
                            Dim dmsg As DialogResult
                            dmsg = MsgBox("Sure To Add Item ?", MsgBoxStyle.YesNo)
                            If dmsg = Windows.Forms.DialogResult.Yes Then
                                AddNewLine()
                                SendKeys.Send("{F2}")
                            Else
                                txtCreditAmt.Text = Val(txtDueAmt.Text)
                                If cmbCrLedger.TabStop = True Then
                                    cmbCrLedger.Focus()
                                    Exit Sub
                                End If
                                Exit Sub
                            End If
                        End If
                        Exit Select
                    Case "BarCode"
                        If gvPurchaseDetail.FocusedColumn.FieldName = "BarCode" Then
                            Dim dsitem As New Data.DataSet
                            Dim Barcode As String = DirectCast(sender, DevExpress.XtraGrid.Views.Grid.GridView).EditingValue
                            sql_query = "Select * From Products where BarCode = '" & Trim(Barcode) & "' And IsActive = 'True' And Flag = '' And BranchId = " & S_BranchId
                            obj.LoadData(sql_query, dsitem)
                            If Val(dsitem.Tables(0).Rows.Count) = 1 Then
                                Dim dr As DataRow = dsitem.Tables(0).Select().FirstOrDefault()
                                '=====================
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "BarCode", Trim(dr("BarCode")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemId", Trim(dr("ItemId")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemName", Trim(dr("ItemName")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemCode", Trim(dr("Code")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "Qty", Val(1))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "ItemRate", Val(dr("PurchasePrice")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "TaxPer", Val(dr("TaxPer")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "TaxType", Trim(dr("TaxType")))
                                gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "UOM", Trim(dr("Unit")))
                                gvPurchaseDetail_CellValueChanging(Nothing, Nothing)
                                '========================
                                If gvPurchaseDetail.FocusedRowHandle = gvPurchaseDetail.RowCount - 1 Then
                                    gvPurchaseDetail.AddNewRow()
                                    gvPurchaseDetail.SetRowCellValue(gvPurchaseDetail.FocusedRowHandle, "SrNo", Val(gvPurchaseDetail.RowCount - 1 + 1))
                                End If
                                gvPurchaseDetail.FocusedRowHandle = gvPurchaseDetail.FocusedRowHandle + 1
                                gvPurchaseDetail.FocusedColumn.FieldName = "BarCode"
                            Else
                                MsgBox("BarCode Not found", MsgBoxStyle.Information)
                            End If
                        End If
                    Case Else
                        SendKeys.Send("{TAB}")
                        Exit Select
                End Select
                Exit Select
            Case Keys.Delete
                DeleteSalesDetailRow()
                Exit Select
        End Select

    End Sub

    Private Sub cmbPurchaseType_Enter(sender As Object, e As EventArgs) Handles cmbPurchaseType.Enter
        cmbPurchaseType.DroppedDown = True
        If cmbSeries.EditValue = "" Then
            cmbSeries.EditValue = 1
        End If
    End Sub

    Private Sub gcPurchaseDetail_Enter(sender As Object, e As EventArgs) Handles gcPurchaseDetail.Enter
        If gvPurchaseDetail.FocusedColumn.FieldName = "Remark" And Keys.Enter And edit_ins = 1 Then
            cmbCrLedger.Focus()
            Exit Sub
        End If

        gvPurchaseDetail.FocusedColumn = ItemId
        SendKeys.Send("{F2}")
    End Sub


    Private Sub txtAdjustAmt_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtFeright.Validating, txtAdjustAmt.Validating
        txtBillAmt.Text = Format(Val(Val(gvPurchaseDetail.Columns("FinalTotal").SummaryText) + Val(txtAdjustAmt.Text) + Val(txtFeright.Text)), S_PurchaseRounding)
        txtDueAmt.Text = Format((Val(txtBillAmt.Text) - Val(txtPaidAmt.Text)), S_PurchaseRounding)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If Val(lblPurchaseId.Text) <= 0 Then
            MsgBox("Please Select Record Properly", MsgBoxStyle.Information)
            gvData.Focus()
            Exit Sub
        End If

        If cmbCrLedger.EditValue = 0 Then
            MsgBox("Please Select Cash/Bank", MsgBoxStyle.Information)
            cmbCrLedger.Focus()
            Exit Sub
        End If

        If Val(txtCreditAmt.Text) = 0 Then
            MsgBox("Please Specify Payment Amt.", MsgBoxStyle.Information)
            txtPaidAmt.Focus()
            Exit Sub
        End If

        sql_query = "Select IsNull(DueAmt,0) From PurchaseMaster Where PurchaseId = " & Val(lblPurchaseId.Text)
        txtDueAmt.Text = obj.ExecuteScaler(sql_query)

        If Val(txtCreditAmt.Text) <= Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
            Dim V_Id, V_No As Integer
            V_Id = getV_Id(Trim(cmbCrLedger.Text) & " PMT.")
            V_No = getV_No(V_Id)

            InsertAc_PaymentEntrey(Val(lblPurchaseId.Text), V_Id, V_No, cmbCrLedger.EditValue, cmbLedgerName.EditValue, Val(txtCreditAmt.Text), "PURCHASE", Trim(cmbCrLedger.Text))
            txtPaidAmt.Text = Format(Val(txtPaidAmt.Text) + Val(txtCreditAmt.Text), S_PurchaseRounding)
            txtDueAmt.Text = Format(Val(txtBillAmt.Text) - Val(txtPaidAmt.Text), S_PurchaseRounding)
            txtCreditAmt.Clear()
            txtPayRemark.Clear()
            gridfill("", "")
            MsgBox("Payment Suceesfully Bill No : " & Trim(txtBillNo.Text), MsgBoxStyle.Information)
            Exit Sub
        End If

        MsgBox("Amount Can't Be greter Than DueAmt", MsgBoxStyle.Information)
    End Sub

    Public Sub prepareInvoice(ByVal _PurchaseId As Integer, ByVal print As Boolean, ByVal Preview As Boolean, ByVal rptName As String, ByVal exportToPDF As Boolean, ByVal Uploadpath As String)
        Dim stiRptV As New StiReport()
        'Dim inp As Integer = InputBox("1.Sep,2-OCT,3.Nov", 1)
        'Dim filename As String
        'Select Case inp
        '    Case 1
        '        filename = "SalarySlip_Synnova_9.mrt"
        '        Exit Select
        '    Case 2
        '        filename = "SalarySlip_Synnova_10.mrt"
        '        Exit Select
        '    Case 3
        '        filename = "SalarySlip_Synnova_11.mrt"
        '        Exit Select
        'End Select
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\" & rptName) '& rptName
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next

        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId
        stiRptV.Item("Filter") = " PurchaseId = " & _PurchaseId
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
            If Not Directory.Exists(Application.StartupPath & "\Purchase_Bill") Then
                Directory.CreateDirectory(Application.StartupPath & "\Purchase_Bill")
            End If

            If Not Directory.Exists(Application.StartupPath & "\Purchase_Bill\" & M_YrSuffix) Then
                Directory.CreateDirectory(Application.StartupPath & "\Purchase_Bill\" & M_YrSuffix)
            End If

            stiRptV.ExportDocument(StiExportFormat.Pdf, Uploadpath)
            Exit Sub
        End If
    End Sub

    Private Sub ViewInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewInvoiceToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("PurchaseId") = Val(lblPurchaseId.Text) Then
                prepareInvoice(Val(lblPurchaseId.Text), False, True, S_PurchaseRepoortFileName, False, "")
            Else
                MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub DownloadAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DownloadAllToolStripMenuItem.Click
        Dim UploadPdfPath As String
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
            prepareInvoice(Val(lblPurchaseId.Text), False, False, S_PurchaseRepoortFileName, True, UploadPdfPath & "\" & gvData.GetRowCellValue(i, "BillNo") & ".Pdf")
        Next
        SplashScreenManager.CloseForm(False)
        MsgBox("All Invoice Download SucessFully In: " & UploadPdfPath, MsgBoxStyle.Information)
    End Sub

    Private Sub AddNewLineToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddNewLineToolStripMenuItem.Click
        gvPurchaseDetail.AddNewRow()
    End Sub

    Private Sub txtRefeance_Leave(sender As Object, e As EventArgs) Handles txtSGSTPer.Leave, txtRemark.Leave, txtRefeance.Leave, txtIGSTPer.Leave, txtFeright.Leave, txtDiscPer.Leave, txtDiscAmt.Leave, txtCreditDays.Leave, txtCreditAmt.Leave, txtCGSTPer.Leave, txtBillNo.Leave, txtAdjustAmt.Leave, txtPayRemark.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub txtRefeance_GotFocus(sender As Object, e As EventArgs) Handles txtSGSTPer.GotFocus, txtRemark.GotFocus, txtRefeance.GotFocus, txtIGSTPer.GotFocus, txtFeright.GotFocus, txtDiscPer.GotFocus, txtDiscAmt.GotFocus, txtCreditDays.GotFocus, txtCreditAmt.GotFocus, txtCGSTPer.GotFocus, txtBillNo.GotFocus, txtAdjustAmt.GotFocus, txtPayRemark.GotFocus
        sender.backcolor = Color.PaleGreen
    End Sub

    Private Sub cmbCrLedger_Leave(sender As Object, e As EventArgs) Handles cmbSeries.Leave, cmbLedgerName.Leave, cmbCrLedger.Leave, cmbConsigneeId.Leave
        sender.backcolor = Color.White
    End Sub

    Private Sub cmbCrLedger_GotFocus(sender As Object, e As EventArgs) Handles cmbSeries.GotFocus, cmbCrLedger.GotFocus
        sender.backcolor = Color.PaleGreen
    End Sub

    Private Sub PrintInvoiceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintInvoiceToolStripMenuItem.Click
        If gvData.FocusedRowHandle >= 0 Then
            If gvData.GetFocusedRowCellValue("PurchaseId") = Val(lblPurchaseId.Text) Then
                prepareInvoice(Val(lblPurchaseId.Text), True, False, S_PurchaseRepoortFileName, False, "")
            Else
                MsgBox("Please Select  Record Properly", MsgBoxStyle.Information)
            End If
        End If
    End Sub

    Private Sub txtDiscPer_Validating(sender As Object, e As EventArgs) Handles txtDiscPer.Validating, txtDiscAmt.Validating
        'Check ItemWise Discount ?
        If Val(gvPurchaseDetail.Columns("Disc_Amt").SummaryText) > 0 Then 'And Val(txtDiscPer.Text) > 0
            MsgBox("Only One Accept ItemWise Disc Or BillWise Disc", MsgBoxStyle.Information)
            txtDiscPer.Text = 0
            txtDiscAmt.Text = Format(Val(gvPurchaseDetail.Columns("Disc_Amt").SummaryText), S_Rounding)
        Else
            If sender.name = "txtDiscAmt" Then
                txtDiscPer.Text = Format(Val(txtDiscAmt.Text / txtItemTotal.Text) * 100, S_Rounding)
            End If
            Textboxtotal()
        End If
    End Sub

    Private Sub btnNewItem_Click(sender As Object, e As EventArgs) Handles btnNewItem.Click
        If gvPurchaseDetail.GetRowCellValue(gvPurchaseDetail.RowCount - 1, "ItemId") > 0 Then
            gvPurchaseDetail.AddNewRow()
        End If
        gvPurchaseDetail.FocusedRowHandle = gvPurchaseDetail.RowCount - 1
        S_HelpItem = "FrmPurchaseMaster"
        FrmHelpItemMaster.ShowDialog()
        btnNewItem.Focus()
    End Sub

    Private Sub gvPurchaseDetail_RowCountChanged(sender As Object, e As EventArgs) Handles gvPurchaseDetail.RowCountChanged
        Textboxtotal()
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        DeleteSalesDetailRow()
    End Sub

    Private Sub txtCreditAmt_DoubleClick(sender As Object, e As EventArgs) Handles txtCreditAmt.DoubleClick
        txtCreditAmt.Text = Val(txtDueAmt.Text)
    End Sub

    Private Sub UploadBillToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UploadBillToolStripMenuItem.Click
        S_CallingDocumentMaster = "PurchaseMaster"
        If FrmDocument.Visible = True Then
            FrmDocument.Close()
        End If
        FrmDocument.ShowDialog()
    End Sub

    Private Sub btnNewItem_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles btnNewItem.Validating
        gvPurchaseDetail.FocusedColumn = ItemId
        gvPurchaseDetail.ShowEditor()
    End Sub

    Private Sub txtPayRemark_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtPayRemark.Validating
        btnSave.Focus()
    End Sub

    Private Sub cmbLedgerName_EditValueChanged(sender As Object, e As EventArgs) Handles cmbLedgerName.EditValueChanged
        If cmbLedgerName.EditValue IsNot Nothing AndAlso Val(cmbLedgerName.EditValue) > 0 Then
            Dim dt As DataTable = TryCast(cmbLedgerName.Properties.DataSource, DataTable)
            If dt IsNot Nothing Then
                Dim dr() As DataRow = dt.Select("LedgerId = " & Val(cmbLedgerName.EditValue))
                If dr.Length > 0 Then
                    txtAdd.Text = (dr(0)("Address1")) & ", " &
                          (dr(0)("Address2")) & " " &
                          (dr(0)("City")) & ", " &
                          (dr(0)("State"))
                    lblMobileNo.Text = "Mob :- " & (dr(0)("MobileNo"))
                    lblGSTNo.Text = "GST No :- " & (dr(0)("GSTNo"))
                    lblTaxtion.Text = (dr(0)("Taxation"))
                End If
                SendKeys.Send("{Tab}")
            End If

            If UCase(lblTaxtion.Text) = "SGST+CGST" Then
                lblCGST.Visible = True
                lblSGST.Visible = True
                lblIGST.Visible = False
                gvPurchaseDetail.Columns("SGST_Per").Visible = True
                gvPurchaseDetail.Columns("SGST_Amt").Visible = True
                gvPurchaseDetail.Columns("CGST_Per").Visible = True
                gvPurchaseDetail.Columns("CGST_Amt").Visible = True
                gvPurchaseDetail.Columns("IGST_Per").Visible = False
                gvPurchaseDetail.Columns("IGST_Amt").Visible = False
                txtCGSTPer.Visible = True
                txtCGSTAmt.Visible = True
                txtSGSTPer.Visible = True
                txtSGSTAmt.Visible = True
                txtIGSTPer.Visible = False
                txtIGSTAmt.Visible = False
            ElseIf UCase(lblTaxtion.Text) = "IGST" Then
                gvPurchaseDetail.Columns("SGST_Per").Visible = False
                gvPurchaseDetail.Columns("SGST_Amt").Visible = False
                gvPurchaseDetail.Columns("CGST_Per").Visible = False
                gvPurchaseDetail.Columns("CGST_Amt").Visible = False
                gvPurchaseDetail.Columns("IGST_Per").Visible = True
                gvPurchaseDetail.Columns("IGST_Amt").Visible = True
                gvPurchaseDetail.Columns("Remark").Visible = True
                lblCGST.Visible = False
                lblSGST.Visible = False
                lblIGST.Visible = True
                txtCGSTPer.Visible = False
                txtCGSTAmt.Visible = False
                txtSGSTPer.Visible = False
                txtSGSTAmt.Visible = False
                txtIGSTPer.Visible = True
                txtIGSTAmt.Visible = True
            End If
        End If
    End Sub

    Private Sub txtF_Barcode_TextChanged(sender As Object, e As EventArgs) Handles txtF_Barcode.TextChanged
        gridfill("", " And PurchaseId In (Select PurchaseId From View_PurchaseDetail Where Barcode Like '%" & Trim(txtF_Barcode.Text) & "')")
    End Sub

    Private Sub btnAddNewVendor_Click(sender As Object, e As EventArgs) Handles btnAddNewVendor.Click
        S_HelpLedger = "FrmPurchaseMaster"
        FrmHelpLedgerMaster.ShowDialog()
        txtRefeance.Focus()
    End Sub

    Private Sub cmbShipLedger_EditValueChanged(sender As Object, e As EventArgs) Handles cmbConsigneeId.EditValueChanged
        If cmbConsigneeId.EditValue IsNot Nothing AndAlso Val(cmbConsigneeId.EditValue) > 0 Then

            Dim dt As DataTable = TryCast(cmbConsigneeId.Properties.DataSource, DataTable)

            If dt IsNot Nothing Then
                Dim dr() As DataRow = dt.Select("LedgerId = " & Val(cmbConsigneeId.EditValue))

                If dr.Length > 0 Then
                    txtConsigneeDetail.Text =
                (dr(0)("Address1")) & ", " &
                (dr(0)("Address2")) & " " &
                (dr(0)("City")) & ", " &
                (dr(0)("State")) & vbCrLf &
                "Mob: " & (dr(0)("MobileNo")) &
                " GSTNo: " & (dr(0)("GSTNo"))
                End If
                SendKeys.Send("{Tab}")
            End If
        End If
    End Sub
#End Region

End Class