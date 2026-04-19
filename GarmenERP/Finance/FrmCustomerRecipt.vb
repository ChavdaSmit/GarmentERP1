Imports System.IO
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns
Imports Stimulsoft.Report

Public Class FrmCustomerRecipt

#Region "Comments"
    'Name:Cash/Bank Transaction
    'Created By:Smit
    'Form:FrmPartyPayment
    'Date:22/02/2025
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim point As Boolean = False
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim exitBarCode As String
    Dim dtBillDetails As DataTable

#End Region

#Region "Methods"

    Public Sub combofill(ByVal cmbAll As DevExpress.XtraEditors.LookUpEdit, ByVal qry As String, ByVal HeaderText As String)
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

    Public Sub combofill_Searchlkp(ByVal Slkp As SearchLookUpEdit, ByVal qry As String, ByVal HeaderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        Slkp.Properties.DataSource = dscmb.Tables(0)
        Slkp.Properties.DisplayMember = "LedgerName"
        Slkp.Properties.ValueMember = "LedgerId"
        Slkp.Properties.PopulateViewColumns()
        Slkp.Properties.View.Columns("LedgerId").Visible = False
        Slkp.Properties.View.Columns("LedgerName").Caption = HeaderText
        Slkp.Properties.BestFitWidth = 1000
        Slkp.Properties.PopupFormSize = New Size(1000, 380)
    End Sub

    Public Sub gridfill()
        ds.Clear()

        sql_query = "Select * From View_PaymentMaster Where PFlag <> 'Delete' And EntryDate Between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) _
                  & "' And TransType = 'SALES' And TransMode <> 'SALES' And BranchId= " & S_BranchId
        obj.LoadData(sql_query, ds)

        gcData.DataSource = ds.Tables(0)
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("CrLedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("CrLedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "FrmSalesReceived")

        gvData.Columns("SrNo").Group()
        gvData.ExpandAllGroups()
    End Sub

    Public Sub GetInvoiceDetail(ByVal SalesId As String)
        Dim Filter As String = ""
        If Val(SalesId) > 0 Then
            Filter = " And SaleId = " & Val(SalesId)
        Else
            Filter = " And DueAmt > 0 "
        End If

        Dim dsDetail As New Data.DataSet
        GetDataTable_BillDetail()

        sql_query = "Select CAST(0 AS Bit) As YN,CAST(0 AS Decimal(10,2)) AS ReceivedAmount, * From View_SaleMaster Where LedgerId = " & Val(cmbCrLedger.EditValue) _
                    & " And Flag <> 'Delete' " & Filter & " And BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsDetail)

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtBillDetails.Rows.Add()
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("YN") = dsDetail.Tables(0).Rows(i)("YN")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("SalesId") = dsDetail.Tables(0).Rows(i)("SaleId")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("BillDate") = dsDetail.Tables(0).Rows(i)("BillDate")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("InvoiceNo") = dsDetail.Tables(0).Rows(i)("InvoiceNo")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("BillNo") = dsDetail.Tables(0).Rows(i)("BillNo")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("CreditDays") = dsDetail.Tables(0).Rows(i)("CreditDays")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("DueDate") = dsDetail.Tables(0).Rows(i)("DueDate")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("LedgerId") = dsDetail.Tables(0).Rows(i)("LedgerId")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("LedgerCode") = dsDetail.Tables(0).Rows(i)("LedgerCode")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("LedgerName") = dsDetail.Tables(0).Rows(i)("LedgerName")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("Address1") = dsDetail.Tables(0).Rows(i)("Address1")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("City") = dsDetail.Tables(0).Rows(i)("City")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("MobileNo") = dsDetail.Tables(0).Rows(i)("MobileNo")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("GSTNo") = dsDetail.Tables(0).Rows(i)("GSTNo")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("Feright") = dsDetail.Tables(0).Rows(i)("Feright")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("BillAmt") = dsDetail.Tables(0).Rows(i)("BillAmt")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("RecivedAmt") = dsDetail.Tables(0).Rows(i)("RecivedAmt")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("DueAmt") = dsDetail.Tables(0).Rows(i)("DueAmt")
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("ReceivedAmount") = Val(txtAmount.Text)
            dtBillDetails.Rows(dtBillDetails.Rows.Count - 1)("OutstandingAmount") = Val(dsDetail.Tables(0).Rows(i)("DueAmt"))
        Next
        'Fire When Filldata
        If edit_ins = 0 Then
            dtBillDetails.Rows(0)("YN") = True
            dtBillDetails.Rows(0)("ReceivedAmount") = Val(gvData.GetFocusedRowCellValue("Amt"))
            dtBillDetails.Rows(0)("OutstandingAmount") = Val(gvDetail.GetFocusedRowCellValue("BillAmt")) - Val(gvDetail.GetFocusedRowCellValue("RecivedAmt"))
            UpdateSummary()
        End If

        gcDetail.DataSource = dtBillDetails
        gvDetail.OptionsView.ColumnAutoWidth = False
        gvDetail.BestFitColumns()

        RestoreLayout(gvDetail, "FrmSalesReceived_BillDetail")

        FormatGrid()
    End Sub

    Public Sub FormatGrid()
        For Each columns As DevExpress.XtraGrid.Columns.GridColumn In gvDetail.Columns
            Select Case columns.Name
                Case "colYN", "colReceivedAmount", "YN", "ReceivedAmount"
                    gvDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = True
                    gvDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = False
                    gvDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = True
                    Exit Select
                Case Else
                    gvDetail.Columns(columns.FieldName).OptionsColumn.AllowFocus = False
                    gvDetail.Columns(columns.FieldName).OptionsColumn.ReadOnly = True
                    gvDetail.Columns(columns.FieldName).OptionsColumn.AllowEdit = False
                    Exit Select
            End Select
        Next
        gvDetail.Columns("BillDate").DisplayFormat.FormatString = "dd/MM/yyyy HH:MM tt"
        gvDetail.Columns("LedgerName").Summary.Remove(gvDetail.Columns("LedgerName").SummaryItem)
        gvDetail.Columns("BillAmt").Summary.Remove(gvDetail.Columns("BillAmt").SummaryItem)
        gvDetail.Columns("RecivedAmt").Summary.Remove(gvDetail.Columns("RecivedAmt").SummaryItem)
        gvDetail.Columns("DueAmt").Summary.Remove(gvDetail.Columns("DueAmt").SummaryItem)
        gvDetail.Columns("ReceivedAmount").Summary.Remove(gvDetail.Columns("ReceivedAmount").SummaryItem)
        gvDetail.Columns("OutstandingAmount").Summary.Remove(gvDetail.Columns("OutstandingAmount").SummaryItem)

        gvDetail.Columns("LedgerName").Summary.Add(DevExpress.Data.SummaryItemType.Count, "LedgerName", "Total:  {0}")
        gvDetail.Columns("BillAmt").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "BillAmt", "{0}")
        gvDetail.Columns("RecivedAmt").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "RecivedAmt", "{0}")
        gvDetail.Columns("DueAmt").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DueAmt", "{0}")
        gvDetail.Columns("ReceivedAmount").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "ReceivedAmount", "{0}")
        gvDetail.Columns("OutstandingAmount").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "OutstandingAmount", "{0}")
    End Sub

    Public Sub GetDataTable_BillDetail()
        dtBillDetails = New DataTable()
        dtBillDetails.Columns.Add("YN", GetType(Boolean)).DefaultValue = False
        dtBillDetails.Columns.Add("SalesId", GetType(Integer)).DefaultValue = 0
        dtBillDetails.Columns.Add("BillDate", GetType(DateTime)).DefaultValue = DBNull.Value
        dtBillDetails.Columns.Add("InvoiceNo", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("BillNo", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("CreditDays", GetType(Integer)).DefaultValue = 0
        dtBillDetails.Columns.Add("DueDate", GetType(DateTime)).DefaultValue = DBNull.Value
        dtBillDetails.Columns.Add("LedgerId", GetType(Integer)).DefaultValue = 0
        dtBillDetails.Columns.Add("LedgerCode", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("LedgerName", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("Address1", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("City", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("MobileNo", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("GSTNo", GetType(String)).DefaultValue = ""
        dtBillDetails.Columns.Add("Feright", GetType(Double)).DefaultValue = 0
        dtBillDetails.Columns.Add("BillAmt", GetType(Double)).DefaultValue = 0
        dtBillDetails.Columns.Add("RecivedAmt", GetType(Double)).DefaultValue = 0
        dtBillDetails.Columns.Add("DueAmt", GetType(Double)).DefaultValue = 0
        dtBillDetails.Columns.Add("ReceivedAmount", GetType(Double)).DefaultValue = 0
        dtBillDetails.Columns.Add("OutstandingAmount", GetType(Double)).DefaultValue = 0

        gcDetail.DataSource = dtBillDetails
        gvDetail.OptionsView.ColumnAutoWidth = True
        gvDetail.BestFitColumns()

        RestoreLayout(gvDetail, "FrmSalesReceived_BillDetail")
    End Sub

    Public Sub loadtime()
        gridfill()
        GetDataTable_BillDetail()

        gbMainDetail.Enabled = False
        TabDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
    End Sub

    Public Sub addClickTime()
        gbMainDetail.Enabled = True
        TabDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        edit_ins = 1
        cmbCrLedger.ReadOnly = False

        getSrNo()
        cmbCrLedger.Focus()
    End Sub

    Public Sub editClickTime()
        gbMainDetail.Enabled = True
        TabDetail.Enabled = True
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = True
        btnCansel.Enabled = True
        btnClose.Enabled = True
        Filldata()

        edit_ins = 0
    End Sub

    Public Sub deleteClickTime()
        gridfill()
        gbMainDetail.Enabled = False
        TabDetail.Enabled = False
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
        TabDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()
        edit_ins = -1
        gridfill()
        AllClear()
    End Sub

    Public Sub cancelClickTime()
        gbMainDetail.Enabled = False
        TabDetail.Enabled = False
        gcData.Enabled = True

        btnAdd.Enabled = True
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

    Public Sub Filldata()
        If gvData.GetFocusedRowCellValue("VId") < 1 Then
            Exit Sub
        End If
        lblVId.Text = gvData.GetFocusedRowCellValue("VId")
        txtSrNo.Text = gvData.GetFocusedRowCellValue("SrNo")
        dtpEntryDate.Value = gvData.GetFocusedRowCellValue("EntryDate")
        cmbDrLedger.EditValue = gvData.GetFocusedRowCellValue("DrLedgerId")
        cmbCrLedger.EditValue = gvData.GetFocusedRowCellValue("CrLedgerId")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark2")
        txtAmount.Text = gvData.GetFocusedRowCellValue("Amt")
        cmbCrLedger.ReadOnly = True
        GetInvoiceDetail(gvData.GetFocusedRowCellValue("SalesId"))
        txtAmount.Focus()
    End Sub

    Public Sub AllClear()
        txtSrNo.Clear()
        dtpEntryDate.Value = Today
        cmbDrLedger.EditValue = 0
        cmbCrLedger.EditValue = 0
        txtRemark.Clear()
        txtOutstanding.Text = 0
        txtAmount.Text = 0
        gcDetail.DataSource = Nothing
    End Sub

    Public Sub getSrNo()
        sql_query = "Select Convert(Varchar(255),isNull(Max(SrNo),0) + 1) From PaymentMaster Where PFlag <> 'Delete' And BranchId = " & S_BranchId
        txtSrNo.Text = obj.ExecuteScaler(sql_query)
    End Sub

    Public Function getV_Id(ByVal V_Name As String) As Integer
        sql_query = "Select V_Id From Vouchers Where V_Name = '" & V_Name & "'"
        Return obj.ExecuteScaler(sql_query)
    End Function

    Public Function getV_No(ByVal V_Id As Integer) As Integer
        sql_query = "Select IsNull(Max(VNo),0) From PaymentMaster Where V_Id = " & V_Id & " And EntryDate Between '" & Format(M_YrStart, S_DTMforQuery) & "' And '" & Format(M_YrEnd, S_DTMforQuery) & "'"
        Return (obj.ExecuteScaler(sql_query) + 1)
    End Function

    Public Sub Insert()
        Dim V_Id, V_No As Integer
        V_Id = getV_Id(Trim(cmbDrLedger.Text) & " PMT.")

        For i As Integer = 0 To gvDetail.RowCount - 1
            If Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")) > 0 Then
                V_No = getV_No(V_Id)
                obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
                obj.AddCmdParameter("@InsSrNo", DType.int, Val(txtSrNo.Text), ParaDirection.input, True)
                obj.AddCmdParameter("@InsVNo", DType.int, Val(V_No), ParaDirection.input, True)
                obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
                obj.AddCmdParameter("@InsV_Id", DType.int, Val(V_Id), ParaDirection.input, True)
                obj.AddCmdParameter("@InsMasterId", DType.int, 0, ParaDirection.input, True)
                obj.AddCmdParameter("@InsPurchaseId", DType.int, 0, ParaDirection.input, True)
                obj.AddCmdParameter("@InsSalesId", DType.int, Val(gvDetail.GetRowCellValue(i, "SalesId")), ParaDirection.input, True)
                obj.AddCmdParameter("@InsTransType", DType.varchar, "SALES", ParaDirection.input, True)
                obj.AddCmdParameter("@InsDrLedgerId", DType.int, Val(cmbDrLedger.EditValue), ParaDirection.input, True)
                obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")), "0.00"), ParaDirection.input, True)
                obj.AddCmdParameter("@InsCrLedgerId", DType.int, Val(cmbCrLedger.EditValue), ParaDirection.input, True)
                obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")), "0.00"), ParaDirection.input, True)
                obj.AddCmdParameter("@InsAmt", DType.float, Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")), ParaDirection.input, True)
                obj.AddCmdParameter("@InsRemark1", DType.varchar, Trim("SALES[Bill No:" & Val(gvDetail.GetRowCellValue(i, "BillNo")) & " : Billdt.:" & gvDetail.GetRowCellValue(i, "BillDate") & "]"), ParaDirection.input, True)
                obj.AddCmdParameter("@InsRemark2", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
                obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(cmbDrLedger.Text), ParaDirection.input, True)
                obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
                obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
                obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
                obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
                obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
                obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
                obj.ExecuteCommand()

                'Update DueAmt In Purchase
                sql_query = "Update SaleMaster Set RecivedAmt = RecivedAmt + " & Format(Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")), "0.00") _
                & " , DueAmt = DueAmt - " & Format(Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")), "0.00") & " Where SaleId = " & Val(gvDetail.GetRowCellValue(i, "SalesId"))
                obj.ExecuteScaler(sql_query)
            End If
        Next
    End Sub

    Public Sub Edit()
        Dim V_Id, V_No As Integer
        If Trim(gvData.GetFocusedRowCellValue("CrLedgerId")) <> Val(cmbDrLedger.EditValue) Then
            V_Id = getV_Id(Trim(cmbDrLedger.Text) & " PMT.")
            V_No = getV_No(V_Id)
        Else
            V_Id = gvData.GetFocusedRowCellValue("V_Id")
            V_No = gvData.GetFocusedRowCellValue("VNo")
        End If

        obj.Prepare("SP_UpdatePaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpVId", DType.int, Val(lblVId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSrNo", DType.int, Val(txtSrNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpVNo", DType.int, Val(V_No), ParaDirection.input, True)
        obj.AddCmdParameter("@UpEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@UpV_Id", DType.int, Val(V_Id), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMasterId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpPurchaseId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpSalesId", DType.int, Val(gvData.GetFocusedRowCellValue("SalesId")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTransType", DType.varchar, "PURCHASE", ParaDirection.input, True)
        obj.AddCmdParameter("@UpDrLedgerId", DType.int, Val(cmbDrLedger.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCrLedgerId", DType.int, Val(cmbCrLedger.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCrAmt", DType.float, Format(Val(txtAmount.Text), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpAmt", DType.float, Val(txtAmount.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark1", DType.varchar, Trim("PURCHASE[Bill No:" & Val(gvDetail.GetRowCellValue(0, "BillNo")) & " : Billdt.:" & gvDetail.GetRowCellValue(0, "BillDate") & "]"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpRemark2", DType.varchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTransMode", DType.varchar, Trim(cmbDrLedger.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

        'Update DueAmt In Purchase
        Dim OustAmt As Decimal = Format(Val(gvDetail.GetRowCellValue(0, "OutstandingAmount")), "0.00")
        sql_query = "Update SaleMaster Set RecivedAmt = " & Format(Val(gvDetail.GetRowCellValue(0, "BillAmt")) - Val(OustAmt), "0.00") _
                & " , DueAmt = " & OustAmt & " Where SaleId = " & Val(gvData.GetFocusedRowCellValue("SalesId"))
        obj.ExecuteScaler(sql_query)

    End Sub

    Public Sub del()
        'Update DueAmt In Purchase
        sql_query = "Update SaleMaster Set RecivedAmt = RecivedAmt - " & Format(Val(gvData.GetFocusedRowCellValue("Amt")), "0.00") _
                & " , DueAmt = DueAmt + " & Format(Val(gvData.GetFocusedRowCellValue("Amt")), "0.00") & " Where SaleId = " & Val(gvData.GetFocusedRowCellValue("SalesId"))
        obj.ExecuteScaler(sql_query)

        'Delete Payment Entry
        sql_query = "Update PaymentMaster  Set PFlag = 'Delete' Where VId=" & Val(gvData.GetFocusedRowCellValue("VId"))
        obj.ExecuteScaler(sql_query)
    End Sub


    Public Sub CheckValidating()
        For i As Integer = 0 To gvDetail.RowCount - 1
            Dim DueAmt, PayAmt As Decimal
            If edit_ins = 0 Then
                DueAmt = Val(gvDetail.GetRowCellValue(i, "DueAmt")) + Val(gvData.GetFocusedRowCellValue("Amt"))
                PayAmt = Val(gvDetail.GetRowCellValue(i, "ReceivedAmount"))
            Else
                DueAmt = Val(gvDetail.GetRowCellValue(i, "DueAmt"))
                PayAmt = Val(gvDetail.GetRowCellValue(i, "ReceivedAmount"))
            End If

            If gvDetail.GetRowCellValue(i, "YN") = True Then ''Fire When ReceivedAmount Less Then DueAmt
                If Val(DueAmt) >= Val(PayAmt) Then
                    If Val(gvDetail.GetRowCellValue(i, "ReceivedAmount")) = 0 Then 'Fire When YN Check And AMount Is 0
                        gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(DueAmt))
                        gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(DueAmt))
                    Else
                        gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(DueAmt - PayAmt))
                    End If
                Else 'Fire When ReceivedAmount Greater Then DueAmt
                    gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(0))
                    gvDetail.FocusedRowHandle = i
                    MsgBox("Payment Amount Can't Be Grater Then DueAmt", MsgBoxStyle.Information)
                    Exit Sub
                End If
            Else 'Fire When YN Check False And Amount Is Change
                If gvDetail.GetRowCellValue(i, "ReceivedAmount") > 0 Then
                    gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(0))
                    gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(DueAmt))
                    gvDetail.FocusedRowHandle = i
                    gvDetail.FocusedColumn.Name = "YN"
                    ' MsgBox("Please Check YN Column", MsgBoxStyle.Information)
                    Exit Sub
                End If
            End If
        Next
        UpdateSummary()
    End Sub

    Public Sub UpdateSummary()
        gvDetail.UpdateSummary()
        txtAmount.Text = Format(Val(gvDetail.Columns("ReceivedAmount").SummaryText), "0.00")
        txtOutstanding.Text = Format(Val(gvDetail.Columns("OutstandingAmount").SummaryText), "0.00")
    End Sub
#End Region

#Region "Events"

    Private Sub FrmHelpItemMaster_Shown(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFromDate.Value = M_YrStart
        dtpToDate.Value = M_YrEnd
        loadtime()
        combofill(cmbDrLedger, "Select LedgerId, LedgerName From LedgerMaster where LedgerTId In (7,8)", "Trans Name")
        combofill_Searchlkp(cmbCrLedger, "Select LedgerId, LedgerName, Address1, City, MobileNo, GSTNo From LedgerMaster where LedgerTId In (2)", "Party Name")
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If CheckRightsToAdd("Customer Recipt") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If checkRightsToEdit("Customer Recipt") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If checkRightsToDelete("Customer Recipt") = False Then
            XtraMessageBox.Show("Unable To Delete record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim dr As DialogResult
        dr = XtraMessageBox.Show("Sure To Delete ? " & vbCrLf & "Sr No: " & Trim(gvData.GetFocusedRowCellValue("SrNo")), S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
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

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If gvDetail.RowCount <= 0 Then
            XtraMessageBox.Show("Party Bill Not Found", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            gcDetail.Focus()
            Exit Sub
        End If

        If Val(cmbDrLedger.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Trans Mode", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbDrLedger.Focus()
            Exit Sub
        End If

        If Val(cmbCrLedger.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Party Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbCrLedger.Focus()
            Exit Sub
        End If

        If Val(txtAmount.Text) = 0 Then
            XtraMessageBox.Show("Please Enter Amount", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtAmount.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            Insert()
        Else
            Edit()
        End If

        Dim SRNo As String = Trim(txtSrNo.Text)
        saveClickTime()
        MsgBox("Saved Succesfully " & vbCrLf & "SrNo:" & SRNo, MsgBoxStyle.Information)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        gridfill()
    End Sub

    Private Sub gcData_Click(sender As Object, e As EventArgs) Handles gvData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        edit_ins = 0
        Filldata()
        btnCansel.Enabled = True
        btnClose.Enabled = True
        btnEdit.Enabled = True
        btnDelete.Enabled = True
        btnSave.Enabled = False
        btnAdd.Enabled = False

    End Sub

    Private Sub gcData_DoubleClick(sender As Object, e As EventArgs) Handles gvData.DoubleClick
        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If

        editClickTime()
    End Sub

    Private Sub cmbDrLedger_EditValueChanged(sender As Object, e As EventArgs) Handles cmbDrLedger.Validating
        If edit_ins = 1 Then
            If Val(cmbDrLedger.EditValue) > 0 And Val(cmbCrLedger.EditValue) > 0 Then
                GetInvoiceDetail("")
                UpdateSummary()
                txtAmount.Focus()
            End If
        End If
    End Sub

    Private Sub cmbCrLedger_EditValueChanged(sender As Object, e As EventArgs) Handles cmbCrLedger.EditValueChanged
        If Val(cmbCrLedger.EditValue) > 0 Then
            cmbDrLedger.Focus()
        End If
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SelectAllToolStripMenuItem.Click
        For i As Integer = 0 To gvDetail.RowCount - 1
            gvDetail.SetRowCellValue(i, "YN", True)
            gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(gvDetail.GetRowCellValue(i, "DueAmt")))
            gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(0))
        Next
        UpdateSummary()
    End Sub

    Private Sub UnSelectAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnSelectAllToolStripMenuItem.Click
        For i As Integer = 0 To gvDetail.RowCount - 1
            gvDetail.SetRowCellValue(i, "YN", False)
            gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(0))
            gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(gvDetail.GetRowCellValue(i, "DueAmt")))
        Next
        UpdateSummary()
    End Sub

    Private Sub gvDetail_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvDetail.FocusedRowChanged
        If Val(cmbCrLedger.EditValue) > 0 Then
            CheckValidating()
        End If
    End Sub

    Private Sub gvDetail_FocusedColumnChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles gvDetail.FocusedColumnChanged
        If Val(cmbCrLedger.EditValue) > 0 Then
            CheckValidating()
        End If
    End Sub

    Private Sub txtAmount_Validating(sender As Object, e As EventArgs) Handles txtAmount.Validating

        'Splitting Amt As Per 
        Dim totamt As Decimal = Val(txtAmount.Text)
        Dim SplitAmt As Decimal = totamt
        Dim NextRow As Integer = -1

        UnSelectAllToolStripMenuItem.PerformClick()
        For i As Integer = 0 To gvDetail.RowCount - 1
            Dim DueAmt As Decimal = 0
            If edit_ins = 0 Then
                DueAmt = Val(gvDetail.GetRowCellValue(i, "DueAmt")) + Val(gvData.GetFocusedRowCellValue("Amt"))
            Else
                DueAmt = Val(gvDetail.GetRowCellValue(i, "DueAmt"))
            End If
            If Val(SplitAmt) >= Val(DueAmt) Then
                gvDetail.SetRowCellValue(i, "YN", True)
                gvDetail.SetRowCellValue(i, "ReceivedAmount", Val(DueAmt))
                gvDetail.SetRowCellValue(i, "OutstandingAmount", Val(0))
                SplitAmt -= DueAmt
                NextRow = i
            Else
                Exit For
            End If
        Next

        If Val(SplitAmt) > 0 Then
            Dim dueAmt As Decimal = 0
            If edit_ins = 0 Then
                dueAmt = Val(gvDetail.GetRowCellValue(NextRow + 1, "DueAmt")) + Val(gvData.GetFocusedRowCellValue("Amt"))
            Else
                dueAmt = Val(gvDetail.GetRowCellValue(NextRow + 1, "DueAmt"))
            End If
            gvDetail.SetRowCellValue(NextRow + 1, "YN", True)
            gvDetail.SetRowCellValue(NextRow + 1, "ReceivedAmount", Val(SplitAmt))
            gvDetail.SetRowCellValue(NextRow + 1, "OutstandingAmount", Val(dueAmt) - Val(SplitAmt))
        End If
        UpdateSummary()
    End Sub

    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSrNo.KeyPress, txtOutstanding.KeyPress, txtAmount.KeyPress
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

    Private Sub dtpStartDate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemark.KeyPress, dtpEntryDate.KeyPress, dtpToDate.KeyPress, cmbDrLedger.KeyPress, dtpEntryDate.KeyPress, cmbCrLedger.KeyPress, txtF_LedgerName.KeyPress, txtF_SrNo.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub cmbCrLedger_Enter(sender As Object, e As EventArgs) Handles cmbDrLedger.Enter
        cmbDrLedger.ShowPopup()
    End Sub

    Private Sub cmbDrLedger_Enter(sender As Object, e As EventArgs) Handles cmbCrLedger.Enter
        cmbCrLedger.ShowPopup()
    End Sub

    Private Sub txtF_LedgerName_TextChanged(sender As Object, e As EventArgs) Handles txtF_LedgerName.TextChanged
        If gvData.Columns("CrLedgerName") IsNot Nothing Then
            gvData.Columns("CrLedgerName").FilterInfo = New ColumnFilterInfo("[CrLedgerName] LIKE '%" & txtF_LedgerName.Text & "%'")
        End If
    End Sub

    Private Sub txtF_SrNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_SrNo.TextChanged
        If gvData.Columns("SrNo") IsNot Nothing Then
            gvData.Columns("SrNo").FilterInfo = New ColumnFilterInfo("[SrNo] = " & txtF_SrNo.Text & "")
        End If
    End Sub

    Private Sub txtF_BillNo_TextChanged(sender As Object, e As EventArgs) Handles txtF_BillNo.TextChanged
        If gvData.Columns("Remark1") IsNot Nothing Then
            Dim Filter As String = "sales[bill No:" & txtF_BillNo.Text
            gvData.Columns("Remark1").FilterInfo = New ColumnFilterInfo("[Remark1] LIKE N'%" & Filter & "%'")
        End If
    End Sub

    Private Sub txtRemark_GotFocus(sender As Object, e As EventArgs) Handles txtRemark.GotFocus, txtAmount.GotFocus
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtRemark_Leave(sender As Object, e As EventArgs) Handles txtRemark.Leave, txtAmount.Leave
        Dim txt As TextBox = TryCast(sender, TextBox)
        txt.BackColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_GotFocus(sender As Object, e As EventArgs) Handles cmbDrLedger.GotFocus, cmbCrLedger.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbtype_Leave(sender As Object, e As EventArgs) Handles cmbDrLedger.Leave, cmbCrLedger.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Change Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "FrmSalesReceived", Me)
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        RenameColumn(gvDetail)
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        ExportToExcel(gvDetail)
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        SaveLayout(gvDetail, "FrmSalesReceived_BillDetail", Me)
    End Sub

    Private Sub dtpFromDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtpToDate.Validating, dtpFromDate.Validating
        gridfill()
    End Sub

#End Region

End Class