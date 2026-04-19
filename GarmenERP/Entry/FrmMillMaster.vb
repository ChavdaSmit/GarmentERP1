Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraSplashScreen
Imports Stimulsoft.Report

Public Class FrmMillMaster

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmMillMaster
    'Date:01/09/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim _exitEntryNo As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim dtMillDetail As New DataTable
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

    Public Sub combofill_Purchase(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "PurchaseId"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("PurchaseId").Visible = False
        cmbAll.Properties.View.Columns("LedgerName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub

    Public Sub fillItemData()
        Dim tmpItem As New Data.DataSet

        If S_ShowBranchWiseItem = "Yes" Then
            sql_query = "Select ItemId, Code, BarCode, ItemName, PurchasePrice As Rate, Unit, MRP, HSNCode, TaxPer, TaxType, ItemType, MfgBy From Products Where IsActive = 'True' And Flag <> 'Delete' And ItemType In ('Fabric') And BranchId = " & S_BranchId & "  order by Code "
        Else
            sql_query = "Select ItemId, Code, BarCode, ItemName, PurchasePrice As Rate, Unit, MRP, HSNCode, TaxPer, TaxType, ItemType, MfgBy From Products Where IsActive = 'True' And Flag <> 'Delete' And ItemType In ('Fabric') order by Code "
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

        repItemId.View.Columns("ItemName").Caption = "Fabric Name"
        repItemId.View.Columns("BarCode").Caption = "Barcode"
        repItemId.View.Columns("ItemName").Width = 250
        repItemId.View.Columns("TaxPer").Visible = False
        repItemId.BestFitWidth = 330
        repItemId.PopupFormSize = New Size(0, 280)
    End Sub

    Public Sub FillcolorData()
        Dim tmpItem As New Data.DataSet

        sql_query = "select GroupId, GroupName From GroupMaster where GroupType = 'Item Color' order by DispSrNo"
        obj.LoadData(sql_query, tmpItem)

        repColor.DataSource = tmpItem.Tables(0)
        repColor.ValueMember = "GroupName"
        repColor.DisplayMember = "GroupName"
        repColor.PopulateViewColumns()

        repColor.View.Columns("GroupId").Visible = False
        repColor.View.Columns("GroupName").Caption = "Color Name"
        repColor.BestFitWidth = 45
        repColor.PopupFormSize = New Size(0, 380)
    End Sub

    Public Sub gridfill(ByVal TopRows As String, ByVal filter As String)
        ds.Clear()

        Dim _TopRows As String
        If TopRows = "" Then
            _TopRows = ""
        Else
            _TopRows = "Top(" & TopRows & ")"
        End If

        sql_query = "Select " & _TopRows & " * From View_MillMaster Where LedgerName Like '%" & Trim(txtF_CustName.Text) & "%' And EntryDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) _
            & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And EntryType In ('Mill') And BranchId = " & S_BranchId & filter & " Order By MillId Desc"
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "MillMaster")
    End Sub

    Public Sub Filldata()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        If Val(lblMillId.Text) = Val(gvData.GetFocusedRowCellValue("MillId")) Then
            Exit Sub
        End If
        lblMillId.Text = gvData.GetFocusedRowCellValue("MillId")
        cmbEntryType.SelectedItem = 1
        txtEntryNo.Text = gvData.GetFocusedRowCellValue("EntryNo")
        dtpEntryDate.Value = gvData.GetFocusedRowCellValue("EntryDate")
        cmbEntryType.Text = gvData.GetFocusedRowCellValue("Entryype")
        cmbLedger.EditValue = gvData.GetFocusedRowCellValue("LedgerId")
        lblMobileNo.Text = "Mob :-" & cmbLedger.Properties.View.GetFocusedRowCellValue("MobileNo")
        lblGSTNo.Text = "GST No :-" & cmbLedger.Properties.View.GetFocusedRowCellValue("GSTNo")
        dtpDeliveryDate.Value = gvData.GetFocusedRowCellValue("DeliveryDate")

        txtTotalPCS.Text = gvData.GetFocusedRowCellValue("PCS")
        txtTotalQty.Text = gvData.GetFocusedRowCellValue("Qty")
        txtBillAmt.Text = gvData.GetFocusedRowCellValue("BillAmt")
        txtPayamt.Text = gvData.GetFocusedRowCellValue("PayAmt")
        txtDueAmt.Text = gvData.GetFocusedRowCellValue("DueAmt")
        txtRemark.Text = Trim(gvData.GetFocusedRowCellValue("Remark"))
        cmbPurchase.EditValue = Val(gvData.GetFocusedRowCellValue("PurchaseId"))

        fillItemDetails()
    End Sub

    Public Sub fillItemDetails()
        Dim dsDetail As New Data.DataSet
        sql_query = "Select * From View_MillDetail Where MillId = " & Val(lblMillId.Text)
        obj.LoadData(sql_query, dsDetail)

        GetDataTable_MillDetail()

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("MillDetailId") = dsDetail.Tables(0).Rows(i)("MillDetailId")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("MillId") = dsDetail.Tables(0).Rows(i)("MillId")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("ItemId") = dsDetail.Tables(0).Rows(i)("ItemId")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("Color") = dsDetail.Tables(0).Rows(i)("Color")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("SrNo") = i + 1
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("PCS") = dsDetail.Tables(0).Rows(i)("PCS")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("Qty") = dsDetail.Tables(0).Rows(i)("Qty")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("ItemRate") = dsDetail.Tables(0).Rows(i)("Rate")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("ItemTotal") = dsDetail.Tables(0).Rows(i)("Amount")
            dtMillDetail.Rows(dtMillDetail.Rows.Count - 1)("Remark") = dsDetail.Tables(0).Rows(i)("RemarkDetail")
            dtMillDetail.Rows.Add()
        Next

        gcMillDetail.DataSource = dtMillDetail.DefaultView
        gvMillDetail.BestFitColumns()

        RestoreLayout(gvMillDetail, "MillDetail")
    End Sub


    Public Sub AllClear()
        txtAdd.Clear()
        txtEntryNo.Clear()
        txtRemark.Clear()
        txtTotalQty.Clear()
        txtTotalPCS.Clear()
        txtBillAmt.Clear()
        txtPayamt.Clear()
        txtDueAmt.Clear()
        txtPayRemark.Clear()
        txtCreditAmt.Clear()
        txtTotalQty.Clear()
        txtTotalPCS.Clear()
        lblMillId.Text = 0
        cmbCrLedger.EditValue = 0
        cmbPurchase.EditValue = 0
        cmbEntryType.SelectedIndex = -1
        cmbLedger.EditValue = 0
        lblMobileNo.Text = "Mob :-"
        lblGSTNo.Text = "GST No :-"
        gcMillDetail.DataSource = Nothing
    End Sub

    Public Sub GetDataTable_MillDetail()
        dtMillDetail = New DataTable()
        dtMillDetail.Columns.Add("MillDetailId", GetType(Integer)).DefaultValue = 0
        dtMillDetail.Columns.Add("MillId", GetType(Integer)).DefaultValue = 0
        dtMillDetail.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dtMillDetail.Columns.Add("Color", GetType(String)).DefaultValue = ""
        dtMillDetail.Columns.Add("SrNo", GetType(Integer)).DefaultValue = 0
        dtMillDetail.Columns.Add("PCS", GetType(Double)).DefaultValue = 0
        dtMillDetail.Columns.Add("Qty", GetType(Double)).DefaultValue = 0
        dtMillDetail.Columns.Add("ItemRate", GetType(Double)).DefaultValue = 0
        dtMillDetail.Columns.Add("ItemTotal", GetType(Double)).DefaultValue = 0 ' 
        dtMillDetail.Columns.Add("Remark", GetType(String)).DefaultValue = ""

        dtMillDetail.Rows.Add()
        gcMillDetail.DataSource = dtMillDetail
        gvMillDetail.OptionsView.ColumnAutoWidth = False

        gvMillDetail.FocusedRowHandle = 1
        gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "SrNo", Val(gvMillDetail.RowCount - 1 + 1))
        RestoreLayout(gvMillDetail, "MillDetail")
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
        edit_ins = 1

        getBillNo() 'get Max BillNo
        GetDataTable_MillDetail()

        cmbEntryType.Text = "MILL"
        dtpEntryDate.Value = Now
        dtpEntryDate.Focus()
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

    Public Function checkEntryNo() As Boolean
        If edit_ins = 1 Then
            sql_query = "Select EntryNo From MillMaster Where BranchId = " & S_BranchId & " And EntryNo = '" & Trim(txtEntryNo.Text) _
            & "' And EntryDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And EntryType In ('Mill') "
            _exitEntryNo = obj.ExecuteScaler(sql_query)
            If Trim(txtEntryNo.Text) = _exitEntryNo Then
                Return True
            Else
                Return False
            End If
        Else
            sql_query = "Select EntryNo From MillMaster Where BranchId = " & S_BranchId & " And EntryNo = '" & Trim(txtEntryNo.Text) _
            & "' And EntryDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And EntryType In ('Mill') And MillId <> " & Val(lblMillId.Text)
            _exitEntryNo = obj.ExecuteScaler(sql_query)
            If Trim(txtEntryNo.Text) = _exitEntryNo Then
                Return True
            Else
                Return False
            End If
        End If
    End Function


    Public Sub getBillNo()
        sql_query = "Select isNull(Max(Cast(EntryNo As Int)),0) + 1 From MillMaster Where BranchId = " & S_BranchId _
            & " And EntryDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And EntryType In ('Mill') "
        txtEntryNo.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Sub DeleteMillDetailRow()
        Dim dr As DialogResult
        dr = MsgBox("Sure To Delete ?", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            If Val(gvMillDetail.GetRowCellValue(gvMillDetail.FocusedRowHandle, "MillDetailId")) > 0 Then
                sql_query = "Delete From MillDetail Where MillDetailId =" & Val(gvMillDetail.GetFocusedRowCellValue("MillDetailId"))
                obj.ExecuteScaler(sql_query)
            End If
            gvMillDetail.DeleteRow(gvMillDetail.FocusedRowHandle)
            For i As Integer = 0 To gvMillDetail.RowCount - 1
                gvMillDetail.SetRowCellValue(i, "SrNo", i + 1)
            Next
        End If
    End Sub

    Public Sub AddNewLine()
        gvMillDetail.AddNewRow()
        gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "SrNo", Val(gvMillDetail.RowCount - 1 + 1))
        gvMillDetail.FocusedColumn = gvMillDetail.Columns("SrNo")
    End Sub
#End Region

#Region "Funcation"

    Public Sub insert()
        obj.Prepare("SP_InsertMillMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsEntryNo", DType.varchar, Trim(txtEntryNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryType", DType.varchar, "MILL", ParaDirection.input, True) 'Trim(cmbEntryType.Text)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(cmbLedger.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDeliveryDate", DType.DateTime, Format(dtpDeliveryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTotalPcs", DType.float, Format(Val(txtTotalPCS.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTotalQty", DType.float, Format(Val(txtTotalQty.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBillAmt", DType.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPayAmt", DType.float, Format(Val(txtPayamt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDueAmt", DType.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsStatus", DType.varchar, Trim("Done"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsVId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, Val(cmbPurchase.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedBy", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreateSysName", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedDate", DType.DateTime, Format(Now, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        Dim MillId As Integer = obj.ExecuteCommand_GET()

        For i As Integer = 0 To gvMillDetail.RowCount - 1
            If IsDBNull(gvMillDetail.GetRowCellValue(i, "ItemId")) = False AndAlso Val(gvMillDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                Insert_MillDetail(i, MillId)
            End If
        Next

        Ac_Entry(MillId)
    End Sub

    Public Sub Insert_MillDetail(ByVal Row As Integer, ByVal _MillId As Integer)
        obj.Prepare("SP_InsertMillDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsMillId", DType.int, _MillId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemId", DType.int, Val(gvMillDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsColor", DType.varchar, Trim(gvMillDetail.GetRowCellValue(Row, "Color")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPCS", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "PCS")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsQty", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "Qty")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRate", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "ItemRate")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmount", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "ItemTotal")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark", DType.varchar, Trim(gvMillDetail.GetRowCellValue(Row, "Remark")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub Ac_Entry(ByVal MillId As Integer)
        Dim V_Id As Integer
        Dim V_No As Integer

        'CGST,SGST,IGST Entrey
        V_No = getV_No(V_JobWorkExpId)
        'InsertAc_GstEntrey(MillId, V_JobWorkExpId, V_No, cmbLedger.EditValue, S_INPUTCGST, Val(txtCGSTAmt.Text), "CGST")
        'InsertAc_GstEntrey(MillId, V_JobWorkExpId, V_No, cmbLedger.EditValue, S_INPUTSGST, Val(txtSGSTAmt.Text), "SGST")
        'InsertAc_GstEntrey(MillId, V_JobWorkExpId, V_No, cmbLedger.EditValue, S_INPUTIGST, Val(txtIGSTAmt.Text), "IGST")

        'For Mill JobworkExp Debit
        InsertAc_PaymentEntrey(MillId, V_JobWorkExpId, V_No, cmbLedger.EditValue, L_SalaryExpId, Val(txtBillAmt.Text), "JOBWORK", "JOBWORK")

        'For Payment Credit
        If Val(txtCreditAmt.Text) <= Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
            V_Id = getV_Id(Trim(cmbCrLedger.Text) & " PMT.")
            V_No = getV_No(V_Id)
            InsertAc_PaymentEntrey(MillId, V_Id, V_No, cmbCrLedger.EditValue, cmbLedger.EditValue, Val(txtCreditAmt.Text), "JOBWORK", Trim(cmbCrLedger.Text))
        End If

    End Sub

    Public Sub InsertAc_GstEntrey(ByVal MaxMillId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String)
        sql_query = "Select Isnull(max(SrNo),0) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(_VNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(_VId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsMillId", DType.int, Val(MaxMillId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, DrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, CrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "PURCHASE[Bill No:" & Val(txtEntryNo.Text) & " : Billdt.:" & dtpEntryDate.Value & "]", ParaDirection.input, True)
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
                    & " Where MillId = " & Val(MaxMillId)
        obj.ExeQueryExecute(sql_query)

    End Sub

    Public Sub UpdateAc_GstEntrey(ByVal MillId As Integer)
        'sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTCGST _
        '            & " , CrLedgerId = " & Val(cmbLedger.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_CGST")
        'obj.ExeQueryExecute(sql_query)

        'sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtSGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTSGST _
        '            & " , CrLedgerId = " & Val(cmbLedger.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_SGST")
        'obj.ExeQueryExecute(sql_query)

        'sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtIGSTAmt.Text), "0.00") & ", DrLedgerId = " & S_INPUTIGST _
        '            & " , CrLedgerId = " & Val(cmbLedger.EditValue) & " Where VId = " & gvData.GetFocusedRowCellValue("VId_IGST")
        'obj.ExeQueryExecute(sql_query)
        ''Update Purchase Entry '& " , DrLedgerId = " &
        'sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtBillAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtBillAmt.Text), "0.00") _
        '            & " , CrLedgerId = " & Val(cmbLedger.EditValue) & " , Amt = " & Val(txtBillAmt.Text) & ", Remark1 = 'PURCHASE[Bill No:" & Val(txtEntryNo.Text) & " : Billdt.:" & Format(dtpEntryDate.Value, "dd/MM/yyyy hh:mm tt") & "]' Where VId = " & gvData.GetFocusedRowCellValue("VId")
        'obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub InsertAc_PaymentEntrey(ByVal MaxMillId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String, ByVal TransMode As String)
        sql_query = "Select IsNull(Max(SrNo),0) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(_VNo), ParaDirection.input, True)
        If Val(txtCreditAmt.Text) > 0 Then
            obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpPayment.Value, S_DTMforSP), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(_VId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, Val(MaxMillId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, DrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, CrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, Val(Amt), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "Mill[Entry No:" & Trim(txtEntryNo.Text) & " : Entrydt.:" & Format(dtpEntryDate.Value, "dd/MM/yyyy HH:MM") & "]", ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, Trim(txtPayRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(TransMode), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        Dim MaxPaymentId As Integer = obj.Get_ExecuteCommand()

        'Update DueAmt In Purchase
        If TransMode = "JOBWORK" Then
            sql_query = "Update MillMaster Set VId = " & Val(MaxPaymentId) & " Where MillId = " & MaxMillId
            obj.ExecuteScaler(sql_query)
        Else
            sql_query = "Update MillMaster Set PayAmt = PayAmt + " & Format(Val(Amt), "0.00") & " , DueAmt = DueAmt - " & Format(Val(Amt), "0.00") & "  Where MillId = " & MaxMillId
            obj.ExecuteScaler(sql_query)
        End If
    End Sub

    Public Sub Edit()

        obj.Prepare("SP_UpdateMillMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpMillId", DType.int, Val(lblMillId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEntryNo", DType.varchar, Trim(txtEntryNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEntryType", DType.varchar, "MILL", ParaDirection.input, True) 'Trim(cmbEntryType.Text)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(cmbLedger.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDeliveryDate", DType.DateTime, Format(dtpDeliveryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTotalPcs", DType.float, Format(Val(txtTotalPCS.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTotalQty", DType.float, Format(Val(txtTotalQty.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBillAmt", DType.float, Format(Val(txtBillAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPayAmt", DType.float, Format(Val(txtPayamt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDueAmt", DType.float, Format(Val(txtDueAmt.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpStatus", DType.varchar, Trim("Done"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark1", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPurchaseId", DType.int, Val(cmbPurchase.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpUpdatedBy", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpUpdateSysName", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@UpUpdateSysTime", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.ExecuteCommand()

        For i As Integer = 0 To gvMillDetail.RowCount - 1
            If Val(gvMillDetail.GetRowCellValue(i, "MillDetailId")) > 0 Then
                edit_MillDetail(i)
            Else
                If Val(gvMillDetail.GetRowCellValue(i, "ItemId")) > 0 Then
                    Insert_MillDetail(i, Val(lblMillId.Text))
                End If
            End If
        Next

        'Update Paymentmaster if billamt update
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtBillAmt.Text), "0.00") & ", CrAmt = " & Format(Val(txtBillAmt.Text), "0.00") _
                    & " , CrLedgerId = " & Val(cmbLedger.EditValue) & " , Amt = " & Val(txtBillAmt.Text) & ", Remark1 = 'Mill[Bill No:" & Val(txtEntryNo.Text) & " : Billdt.:" & Format(dtpEntryDate.Value, "dd/MM/yyyy hh:mm tt") & "]' Where VId = " & gvData.GetFocusedRowCellValue("VId")
        obj.ExeQueryExecute(sql_query)
        'UpdateAc_GstEntrey(Val(lblMillId.Text))
    End Sub

    Public Sub edit_MillDetail(ByVal Row As Integer)
        obj.Prepare("SP_UpdateMillDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpMillId", DType.int, Val(lblMillId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMillDetailId", DType.int, Val(gvMillDetail.GetRowCellValue(Row, "MillDetailId")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemId", DType.int, Val(gvMillDetail.GetRowCellValue(Row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpColor", DType.varchar, Trim(gvMillDetail.GetRowCellValue(Row, "Color")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPCS", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "PCS")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpQty", DType.float, Val(gvMillDetail.GetRowCellValue(Row, "Qty")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRate", DType.float, Format(Val(gvMillDetail.GetRowCellValue(Row, "ItemRate")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAmount", DType.float, Format(Val(gvMillDetail.GetRowCellValue(Row, "ItemTotal")), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark", DType.varchar, Trim(gvMillDetail.GetRowCellValue(Row, "Remark")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub del()
        If Val(txtPayamt.Text) > 0 Then
            MsgBox("Payment already received. Cannot delete.", MsgBoxStyle.Information)
            Exit Sub
        End If

        sql_query = "Delete From MillMaster Where MillId =" & Val(lblMillId.Text)
        obj.ExecuteScaler(sql_query)

        sql_query = "Delete From MillDetail Where MillId =" & Val(lblMillId.Text)
        obj.ExecuteScaler(sql_query)

        'sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where MillId =" & Val(lblMillId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_CGST"))
        'obj.ExecuteScaler(sql_query)

        'sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where MillId =" & Val(lblMillId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_SGST"))
        'obj.ExecuteScaler(sql_query)

        'sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where MillId =" & Val(lblMillId.Text) & " And VId=" & Val(gvData.GetFocusedRowCellValue("VId_IGST"))
        'obj.ExecuteScaler(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where MasterId =" & Val(lblMillId.Text) & " And TransType = 'JOBWORK'"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub CellValueChanging()
        gvPurchaseDetail_CellValueChanging(Nothing, Nothing)
    End Sub
#End Region

#Region "Events"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
        Catch ex As Exception

        End Try
        If Trim(gvMillDetail.GetRowCellValue(0, "ItemId")) = "" Then
            XtraMessageBox.Show("Please Select Item", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            gvMillDetail.Focus()
            Exit Sub
        End If

        'If Trim(cmbEntryType.Text) = "" Then
        '    XtraMessageBox.Show("Please Specify Entry Type", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    cmbEntryType.Focus()
        '    Exit Sub
        'End If

        If Trim(txtEntryNo.Text) = "" Then
            XtraMessageBox.Show("Please Specify Bill No", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtEntryNo.Focus()
            Exit Sub
        End If

        If cmbLedger.EditValue = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedger.Focus()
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

        If checkEntryNo() = True Then
            MsgBox("Entry No Already Exists, Please Specify Another One", MsgBoxStyle.Critical)
            txtEntryNo.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            Edit()
        End If

        SplashScreenManager.CloseForm()
        MsgBox("Saved Succesfully " & vbCrLf & "EntryNo: " & Trim(txtEntryNo.Text), MsgBoxStyle.Information)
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
        SaveLayout(gvData, "MillMaster", Me)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        gridfill("", "")
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'If checkRightsToDelete("Purchase") = False Then
        '    XtraMessageBox.Show("Unable To Add record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        'If checkRightsToEdit("Purchase") = False Then
        '    XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        'If checkRightsToDelete("Purchase") = False Then
        '    XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ? " & vbCrLf & "Bill No: " & Trim(gvData.GetFocusedRowCellValue("EntryNo")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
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
        'If checkRightsToEdit("Purchase") = False Then
        '    XtraMessageBox.Show("Unable To Edit record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub FrmPurchasedemo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtime()

        GetDataTable_MillDetail()
        combofill_Ledger(cmbLedger, "select LedgerId, LedgerName, MobileNo, Address1, Address2, City, State, GSTNo, Taxation from LedgerMaster Where LedgerTId = 16", "Customer Name")
        combofill_ReciptLedger(cmbCrLedger, "select LedgerId, LedgerName From LedgerMaster Where LedgerTId in (7,8) ", "Payment Name")
        'combofill_Purchase(cmbPurchase, "Select PurchaseId, BillDate, 'BillNo:' + BillNo +' '+ LedgerName As LedgerName From View_PurchaseMaster Where Flag = '' And BillDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And PurchaseType Not In ('Debit Note') And BranchId = " & S_BranchId & " Order By PurchaseId Desc", "Purchase Bill")
        FillcolorData()
        fillItemData()

        btnAdd.Focus()
    End Sub

    Private Sub cmbLedgerName_Enter(sender As Object, e As EventArgs) Handles cmbLedger.Enter, cmbPurchase.Enter
        Dim lkp As DevExpress.XtraEditors.SearchLookUpEdit = sender
        lkp.ShowPopup()
    End Sub
    Private Sub cmbCrLedger_Enter(sender As Object, e As EventArgs) Handles cmbCrLedger.Enter
        Dim lkp As DevExpress.XtraEditors.LookUpEdit = sender
        lkp.ShowPopup()
    End Sub

    Private Sub cmbCrLedger_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtEntryNo.KeyPress, txtRemark.KeyPress, txtPayRemark.KeyPress, txtAdd.KeyPress, dtpToDate.KeyPress, dtpFromDate.KeyPress, dtpDeliveryDate.KeyPress, dtpEntryDate.KeyPress, dtpPayment.KeyPress, cmbEntryType.KeyPress, cmbLedger.KeyPress, cmbCrLedger.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        gvMillDetail.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvMillDetail.FocusedColumn.FieldName)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvMillDetail, "MillDetail", Me)
    End Sub

    Private Sub txtF_CustName_TextChanged(sender As Object, e As EventArgs) Handles txtF_CustName.TextChanged
        'gridfill("", "")
    End Sub

    Private Sub txtItemTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPayamt.KeyPress, txtTotalPCS.KeyPress, txtDueAmt.KeyPress, txtCreditAmt.KeyPress, txtBillAmt.KeyPress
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
        txt.BackColor = System.Drawing.Color.White
        txt.ForeColor = System.Drawing.Color.Black
    End Sub

    Private Sub txtF_CustName_Leave(sender As Object, e As EventArgs) Handles txtF_CustName.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.BackColor = System.Drawing.Color.PaleGreen
        txt.ForeColor = System.Drawing.Color.Black
    End Sub

    Private Sub gvMillDetail_ShownEditor(sender As Object, e As EventArgs) Handles gvMillDetail.ShownEditor
        Dim view As GridView = TryCast(sender, GridView)
        view.GridControl.BeginInvoke(New MethodInvoker(Sub()
                                                           Dim edit As DevExpress.XtraEditors.PopupBaseEdit = TryCast(view.ActiveEditor, DevExpress.XtraEditors.PopupBaseEdit)
                                                           If edit Is Nothing Then
                                                               Return
                                                           End If
                                                           edit.ShowPopup()
                                                       End Sub))
    End Sub

    Private Sub txtAdjustAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalQty.KeyPress, txtTotalPCS.KeyPress, txtCreditAmt.KeyPress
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

    Private Sub gvPurchaseDetail_CellValueChanging(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvMillDetail.CellValueChanging
        Try
            Dim gv As DevExpress.XtraGrid.Views.Grid.GridView = sender

            If gvMillDetail.FocusedRowHandle < 0 Then
                Exit Sub
            End If

            Dim dr As DataRow = gvMillDetail.GetFocusedDataRow()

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
        If Val(dr("Qty")) > 0 Then
            dr("ItemTotal") = Format(Val(dr("Qty")) * Val(dr("ItemRate")), "0.00")
        End If
        gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "ItemTotal", dr("ItemTotal"))
    End Sub

    Private Sub repItemId_EditValueChanged(sender As Object, e As EventArgs) Handles repColor.EditValueChanged, repItemId.EditValueChanged
        If cmbLedger.EditValue = 0 Then
            XtraMessageBox.Show("Please Select Mill Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedger.Focus()
            Exit Sub
        End If
        SendKeys.Send("{Tab}")
        'Try
        '    Dim editor As DevExpress.XtraEditors.SearchLookUpEdit = TryCast(sender, DevExpress.XtraEditors.SearchLookUpEdit)
        '    Dim _Barcode As Object = editor.Properties.View.GetFocusedRowCellValue("BarCode")
        '    Dim _code As Object = editor.Properties.View.GetFocusedRowCellValue("Code")
        '    Dim _ItemRate As Object = editor.Properties.View.GetFocusedRowCellValue("Rate")
        '    Dim _TaxPer As Object = editor.Properties.View.GetFocusedRowCellValue("TaxPer")
        '    Dim _TaxType As Object = editor.Properties.View.GetFocusedRowCellValue("TaxType")
        '    Dim _UOM As String = editor.Properties.View.GetFocusedRowCellValue("UOM")
        '    Dim _ItemName As String = editor.Properties.View.GetFocusedRowCellValue("ItemName")

        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "ItemName", _ItemName)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "BarCode", _Barcode)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "ItemCode", _code)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "Qty", Val(1))
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "ItemRate", _ItemRate)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "TaxPer", _TaxPer)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "TaxType", _TaxType)
        '    gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "UOM", Trim(_UOM))
        'Catch ex As Exception

        'End Try

        'gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "ItemTot", 0)
        'gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "Disc_Per", 0)
        'gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "Disc_Amt", 0)
        'gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "FinalTotal", 0)
        'gvMillDetail.SetRowCellValue(gvMillDetail.FocusedRowHandle, "Taxable_Amt", 0)
    End Sub

    Public Sub Textboxtotal()
        txtTotalPCS.Text = Format(Val(gvMillDetail.Columns("Qty").SummaryText), S_Rounding)
        txtTotalQty.Text = Format(Val(gvMillDetail.Columns("PCS").SummaryText), S_Rounding)
        txtBillAmt.Text = Format(Val(Val(gvMillDetail.Columns("ItemTotal").SummaryText)), S_PurchaseRounding)
        txtDueAmt.Text = Format(Val(Val(txtBillAmt.Text) - Val(txtPayamt.Text)), S_PurchaseRounding)
    End Sub

    Private Sub gvPurchaseDetail_FocusedColumnChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles gvMillDetail.FocusedColumnChanged
        Dim dr As DataRow = gvMillDetail.GetFocusedDataRow()
        If dr IsNot Nothing Then
            calc(dr)
        End If

        gvMillDetail.FocusedRowHandle = gvMillDetail.FocusedRowHandle
        gvMillDetail.RefreshData()
        gvMillDetail.UpdateSummary()
        Textboxtotal()
    End Sub

    Private Sub gvPurchaseDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles gvMillDetail.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                Select Case gvMillDetail.FocusedColumn.Name
                    Case "Remark"
                        If gvMillDetail.GetFocusedRowCellValue("ItemId") > 0 Then
                            Dim dmsg As DialogResult
                            dmsg = MsgBox("Sure To Add Item ?", MsgBoxStyle.YesNo)
                            If dmsg = Windows.Forms.DialogResult.Yes Then
                                AddNewLine()
                                gvMillDetail.ShowEditor()
                                SendKeys.Send("{F2}")
                            Else
                                '    txtCreditAmt.Text = Val(txtDueAmt.Text)
                                '    If cmbCrLedger.TabStop = True Then
                                '        cmbCrLedger.Focus()
                                '        Exit Sub
                                '    End If
                                '    Exit Sub
                                btnSave.Focus()
                            End If
                        End If
                        Exit Select
                    Case Else
                        If gvMillDetail.FocusedRowHandle = 0 Then
                            SendKeys.Send("{Tab}")
                        End If
                End Select
            Case Keys.Delete
                DeleteMillDetailRow()
                Exit Select
        End Select
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim sfd As New SaveFileDialog()
        If sfd.ShowDialog() = DialogResult.OK Then
            gvData.ExportToXls(sfd.FileName & ".xls")
        End If
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If Val(lblMillId.Text) <= 0 Then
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
            txtPayamt.Focus()
            Exit Sub
        End If

        sql_query = "Select IsNull(DueAmt,0) From MillMaster Where MillId = " & Val(lblMillId.Text)
        txtDueAmt.Text = obj.ExecuteScaler(sql_query)

        If Val(txtCreditAmt.Text) <= Val(txtDueAmt.Text) And Val(txtCreditAmt.Text) > 0 Then
            Dim V_Id, V_No As Integer
            V_Id = getV_Id(Trim(cmbCrLedger.Text) & " PMT.")
            V_No = getV_No(V_Id)

            InsertAc_PaymentEntrey(Val(lblMillId.Text), V_Id, V_No, cmbCrLedger.EditValue, cmbLedger.EditValue, Val(txtCreditAmt.Text), "JOBWORK", Trim(cmbCrLedger.Text))
            txtPayamt.Text = Format(Val(txtPayamt.Text) + Val(txtCreditAmt.Text), S_PurchaseRounding)
            txtDueAmt.Text = Format(Val(txtBillAmt.Text) - Val(txtPayamt.Text), S_PurchaseRounding)
            txtCreditAmt.Clear()
            txtPayRemark.Clear()
            gridfill("", "")
            MsgBox("Payment Suceesfully Bill No : " & Trim(txtEntryNo.Text), MsgBoxStyle.Information)
            Exit Sub
        End If

        MsgBox("Amount Can't Be greter Than DueAmt", MsgBoxStyle.Information)
    End Sub

    Private Sub AddNewLineToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddNewLineToolStripMenuItem.Click
        gvMillDetail.AddNewRow()
    End Sub

    Private Sub txtRefeance_Leave(sender As Object, e As EventArgs) Handles txtRemark.Leave, txtTotalPCS.Leave, txtCreditAmt.Leave, txtEntryNo.Leave, txtTotalQty.Leave, txtPayRemark.Leave
        sender.backcolor = System.Drawing.Color.White
        If sender.text = "txtRemark" Then
            gvMillDetail.Focus()
            gvMillDetail.FocusedRowHandle = 0
            gvMillDetail.FocusedColumn = ItemId
            gvMillDetail.ShowEditor()

            Dim editor As DevExpress.XtraEditors.SearchLookUpEdit = TryCast(gvMillDetail.ActiveEditor, DevExpress.XtraEditors.SearchLookUpEdit)

            If editor IsNot Nothing Then
                editor.ShowPopup()
            End If
        End If

    End Sub



    Private Sub txtRefeance_GotFocus(sender As Object, e As EventArgs) Handles txtRemark.GotFocus, txtTotalPCS.GotFocus, txtCreditAmt.GotFocus, txtEntryNo.GotFocus, txtTotalQty.GotFocus, txtPayRemark.GotFocus
        sender.backcolor = System.Drawing.Color.PaleGreen
    End Sub

    Private Sub cmbCrLedger_Leave(sender As Object, e As EventArgs) Handles cmbLedger.Leave, cmbCrLedger.Leave, cmbPurchase.Leave
        sender.backcolor = System.Drawing.Color.White
    End Sub

    Private Sub cmbCrLedger_GotFocus(sender As Object, e As EventArgs) Handles cmbCrLedger.GotFocus, cmbPurchase.GotFocus, cmbLedger.GotFocus
        sender.backcolor = System.Drawing.Color.PaleGreen
    End Sub

    Private Sub gvPurchaseDetail_RowCountChanged(sender As Object, e As EventArgs) Handles gvMillDetail.RowCountChanged
        Textboxtotal()
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        DeleteMillDetailRow()
    End Sub

    Private Sub txtCreditAmt_DoubleClick(sender As Object, e As EventArgs) Handles txtCreditAmt.DoubleClick
        txtCreditAmt.Text = Val(txtDueAmt.Text)
    End Sub

    Private Sub txtPayRemark_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtPayRemark.Validating
        btnSave.Focus()
    End Sub

    Private Sub cmbPurchase_EditValueChanged(sender As Object, e As EventArgs) Handles cmbPurchase.EditValueChanged
        If Val(cmbPurchase.EditValue) > 0 Then
            gvMillDetail.Focus()
            gvMillDetail.FocusedRowHandle = 0
            gvMillDetail.FocusedColumn = ItemId
            gvMillDetail.ShowEditor()

            Dim editor As DevExpress.XtraEditors.SearchLookUpEdit = TryCast(gvMillDetail.ActiveEditor, DevExpress.XtraEditors.SearchLookUpEdit)

            If editor IsNot Nothing Then
                editor.ShowPopup()
            End If
        End If
    End Sub

    Private Sub cmbLedgerName_EditValueChanged(sender As Object, e As EventArgs) Handles cmbLedger.EditValueChanged
        If cmbLedger.EditValue IsNot Nothing AndAlso Val(cmbLedger.EditValue) > 0 Then
            Dim dt As DataTable = TryCast(cmbLedger.Properties.DataSource, DataTable)
            If dt IsNot Nothing Then
                Dim dr() As DataRow = dt.Select("LedgerId = " & Val(cmbLedger.EditValue))
                If dr.Length > 0 Then
                    txtAdd.Text = (dr(0)("Address1")) & ", " &
                          (dr(0)("Address2")) & " " &
                          (dr(0)("City")) & ", " &
                          (dr(0)("State"))
                    lblMobileNo.Text = "Mob :- " & (dr(0)("MobileNo"))
                    lblGSTNo.Text = "GST No :- " & (dr(0)("GSTNo"))
                End If
                SendKeys.Send("{Tab}")
            End If
        End If
    End Sub

    Private Sub dtpToDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtpToDate.Validating, dtpFromDate.Validating
        gridfill("", "")
    End Sub

    Private Sub txtRemark_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtRemark.Validating
        If gvMillDetail.GetRowCellValue(0, "ItemId") = 0 Then
            gvMillDetail.FocusedColumn = gvMillDetail.Columns("ItemId")
            gvMillDetail.ShowEditor()
            SendKeys.Send("{F2}")
        End If
    End Sub

#End Region

End Class