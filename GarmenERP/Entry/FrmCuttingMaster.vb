Imports GarmentERP.Admisson.ms
Imports System.IO
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports Stimulsoft.Report

Public Class FrmCuttingMaster

#Region "Declaration"
    Dim ds As New Data.DataSet
    Dim dsCuttingMaster As New Data.DataSet
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1
    Dim existCode As String
    Dim oldCode As String
    Dim dtItemSize As New DataTable
    Dim IsFromLoad As Boolean = False
#End Region

#Region "Method"

    Public Sub combofill_Ledger(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "LedgerName"
        cmbAll.Properties.ValueMember = "LedgerId"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("LedgerId").Visible = False
        cmbAll.Properties.View.Columns("LedgerName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub

    Public Sub combofill_Pattern(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "ItemName"
        cmbAll.Properties.ValueMember = "Code"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("ItemName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub

    Public Sub combofill_Fabric(ByVal cmbAll As DevExpress.XtraEditors.SearchLookUpEdit, ByVal qry As String, ByVal HraderText As String)
        Dim dscmb As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dscmb)
        cmbAll.Properties.DataSource = dscmb.Tables(0)
        cmbAll.Properties.DisplayMember = "ItemName"
        cmbAll.Properties.ValueMember = "ItemId"
        cmbAll.Properties.PopulateViewColumns()
        cmbAll.Properties.View.Columns("ItemId").Visible = False
        cmbAll.Properties.View.Columns("ItemName").Caption = HraderText
        cmbAll.Properties.View.BestFitColumns()
    End Sub

    Public Sub gridFill(ByVal filter As String)
        dsCuttingMaster.Clear()

        sql_query = "Select * From View_CuttingMaster Where Entrydate between '" & Format(dtpFromDate.Value, S_DTMforQuery) & "' And '" & Format(dtpToDate.Value, S_DTMforQuery) & "' And BranchId = " & S_BranchId & filter
        obj.LoadData(sql_query, dsCuttingMaster)
        gcData.DataSource = dsCuttingMaster.Tables(0).DefaultView

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        gvData.Columns("LedgerName").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
        gvData.Columns("LedgerName").SummaryItem.DisplayFormat = "Total: {0}"

        RestoreLayout(gvData, "CuttingMaster_Layout")
    End Sub


    Public Sub fillData()
        If gvData.FocusedRowHandle < 0 Then
            Exit Sub
        End If

        If Val(lblCuttingId.Text) = Val(gvData.GetFocusedRowCellValue("CuttingId")) Then
            Exit Sub
        End If

        lblCuttingId.Text = gvData.GetFocusedRowCellValue("CuttingId")
        txtEntryNo.Text = gvData.GetFocusedRowCellValue("EntryNo")
        cmbLedgerName.EditValue = gvData.GetFocusedRowCellValue("LedgerId")
        cmbPatternCode.EditValue = gvData.GetFocusedRowCellValue("Code")
        txtRemark.Text = gvData.GetFocusedRowCellValue("Remark")
        cmbFabricId.EditValue = gvData.GetFocusedRowCellValue("ItemId")
        txtWastageQty.Text = gvData.GetFocusedRowCellValue("WastageQty")
        txtPano.Text = gvData.GetFocusedRowCellValue("Pano")
        txtKG.Text = gvData.GetFocusedRowCellValue("KG")
        txtGSM.Text = gvData.GetFocusedRowCellValue("GSM")
        txtLayer.Text = gvData.GetFocusedRowCellValue("Layer")
        txtQty.Text = gvData.GetFocusedRowCellValue("Qty")
        txtWage.Text = gvData.GetFocusedRowCellValue("Wage")
        txtExtraWage.Text = gvData.GetFocusedRowCellValue("ExtraWage")
        txtTotalWage.Text = gvData.GetFocusedRowCellValue("TotalWage")
        Fill_CuttingDetail()
    End Sub

    Public Sub insert()
        obj.Prepare("SP_InsertCuttingMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsEntryNo", DType.int, Val(txtEntryNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, dtpEntryDate.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(cmbLedgerName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWorkType", DType.varchar, "CUTTING", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCode", DType.varchar, Trim(cmbPatternCode.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemId", DType.int, Val(cmbFabricId.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsKG", DType.float, Val(txtKG.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPano", DType.float, Val(txtPano.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSM", DType.float, Val(txtGSM.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLayer", DType.float, Val(txtLayer.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsQty", DType.int, Val(txtQty.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWastageQty", DType.float, Val(txtWastageQty.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWage", DType.float, Val(txtWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsExtraWage", DType.float, Val(txtExtraWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTotalWage", DType.float, Val(txtTotalWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemarks", DType.nvarchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedBy", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedDate", DType.DateTime, Now, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCreatedSysName", DType.varchar, Environment.MachineName, ParaDirection.input, True)
        Dim tmpMaxCuttingId As Integer = obj.Get_ExecuteCommand()

        For i As Integer = 0 To gvSize.RowCount - 1
            insert_CuttingDetail(i, tmpMaxCuttingId)
        Next

        Ac_Entry(tmpMaxCuttingId)
    End Sub

    Public Sub insert_CuttingDetail(ByVal row As Integer, tmpcuttingId As Integer)
        Dim tmpbarcode As String = "CUT-" & tmpcuttingId & "-" & Trim(gvSize.GetRowCellValue(row, "Size"))
        obj.Prepare("SP_InsertCuttingDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCuttingId", DType.int, tmpcuttingId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemId", DType.int, Val(gvSize.GetRowCellValue(row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBarcode", DType.nvarchar, tmpbarcode, ParaDirection.input, True)
        obj.AddCmdParameter("@InsQty", DType.int, Val(gvSize.GetRowCellValue(row, "Qty")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub Ac_Entry(ByVal tmpCuttingId As Integer)
        Dim V_No As Integer = getV_No(V_JobWorkExpId)
        'For Cutting JobworkExp Debit
        InsertAc_PaymentEntrey(tmpCuttingId, V_JobWorkExpId, V_No, cmbLedgerName.EditValue, L_SalaryExpId, Val(txtTotalWage.Text), "JOBWORK", "JOBWORK")
    End Sub

    Public Sub InsertAc_PaymentEntrey(ByVal MaxCuttingId As Integer, ByVal _VId As Integer, ByVal _VNo As Integer, ByVal CrledgerId As Integer, ByVal DrledgerId As Integer, ByVal Amt As Double, ByVal TransType As String, ByVal TransMode As String)
        sql_query = "Select IsNull(Max(SrNo),0) + 1 From PaymentMaster"
        Dim _MaxSrNo = Val(obj.ExecuteScaler(sql_query))

        obj.Prepare("SP_InsertPaymentMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsSrNo", DType.int, Val(_MaxSrNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsVNo", DType.int, Val(_VNo), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, Format(dtpEntryDate.Value, S_DTMforSP), ParaDirection.input, True)
        obj.AddCmdParameter("@InsV_Id", DType.int, Val(_VId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMasterId", DType.int, Val(MaxCuttingId), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPurchaseId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSalesId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransType", DType.varchar, Trim(TransType), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrLedgerId", DType.int, DrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsDrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrLedgerId", DType.int, CrledgerId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCrAmt", DType.float, Format(Val(Amt), "0.00"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsAmt", DType.float, Val(Amt), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark1", DType.varchar, "Cutting[Entry No:" & Trim(txtEntryNo.Text) & " : Entrydt.:" & Format(dtpEntryDate.Value, "dd/MM/yyyy HH:MM") & "]", ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemark2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsTransMode", DType.varchar, Trim(TransMode), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPFlag", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Format(Today, "dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_IP", DType.nvarchar, S_GetPCIPAddress, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        Dim MaxPaymentId As Integer = obj.Get_ExecuteCommand()

        'Update VId In CuttingMaster for Ref
        sql_query = "Update CuttingMaster Set VId = " & Val(MaxPaymentId) & " Where CuttingId = " & MaxCuttingId
        obj.ExecuteScaler(sql_query)
    End Sub


    Public Sub edit()
        obj.Prepare("SP_UpdateCuttingMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCuttingId", DType.int, Val(lblCuttingId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryNo", DType.int, Val(txtEntryNo.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsEntryDate", DType.DateTime, dtpEntryDate.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerId", DType.int, Val(cmbLedgerName.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWorkType", DType.varchar, "CUTTING", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCode", DType.varchar, Trim(cmbPatternCode.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsItemId", DType.int, Val(cmbFabricId.EditValue), ParaDirection.input, True)
        obj.AddCmdParameter("@InsKG", DType.float, Val(txtKG.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsPano", DType.float, Val(txtPano.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSM", DType.float, Val(txtGSM.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLayer", DType.float, Val(txtLayer.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsQty", DType.int, Val(txtQty.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWastageQty", DType.float, Val(txtWastageQty.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsWage", DType.float, Val(txtWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsExtraWage", DType.float, Val(txtExtraWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTotalWage", DType.float, Val(txtTotalWage.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsRemarks", DType.nvarchar, Trim(txtRemark.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsUpdatedBy", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsUpdatedDate", DType.DateTime, Now, ParaDirection.input, True)
        obj.AddCmdParameter("@InsUpdatedSysName", DType.varchar, Environment.MachineName, ParaDirection.input, True)
        obj.ExecuteCommand()

        For i As Integer = 0 To gvSize.RowCount - 1
            edit_CuttingDetail(i, Val(lblCuttingId.Text))
        Next

        'Update Paymentmaster if billamt update
        sql_query = "Update PaymentMaster Set DrAmt = " & Format(Val(txtTotalWage.Text), "0.00") & ", CrAmt = " & Format(Val(txtTotalWage.Text), "0.00") _
                    & " , CrLedgerId = " & Val(cmbLedgerName.EditValue) & " , Amt = " & Val(txtTotalWage.Text) & ", Remark1 = 'Cutting[Bill No:" & Val(txtEntryNo.Text) & " : Billdt.:" & Format(dtpEntryDate.Value, "dd/MM/yyyy hh:mm tt") & "]' Where VId = " & gvData.GetFocusedRowCellValue("VId")
        obj.ExeQueryExecute(sql_query)
    End Sub

    Public Sub edit_CuttingDetail(ByVal row As Integer, tmpcuttingId As Integer)
        obj.Prepare("SP_UpdateCuttingDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpCuttingDetailId", DType.int, Val(gvSize.GetRowCellValue(row, "CuttingDetailId")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpCuttingId", DType.int, tmpcuttingId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpItemId", DType.int, Val(gvSize.GetRowCellValue(row, "ItemId")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBarcode", DType.nvarchar, Trim(gvSize.GetRowCellValue(row, "BarCode")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpQty", DType.int, Val(gvSize.GetRowCellValue(row, "Qty")), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub GetDataTable_ItemSize()
        dtItemSize = New DataTable()
        dtItemSize.Columns.Add("CuttingDetailId", GetType(Integer)).DefaultValue = 0
        dtItemSize.Columns.Add("ItemId", GetType(Integer)).DefaultValue = 0
        dtItemSize.Columns.Add("BarCode", GetType(String)).DefaultValue = ""
        dtItemSize.Columns.Add("Size", GetType(String)).DefaultValue = ""
        dtItemSize.Columns.Add("Qty", GetType(Decimal)).DefaultValue = 0

        gcSize.DataSource = dtItemSize
        gvSize.OptionsView.ColumnAutoWidth = False

        gvSize.FocusedRowHandle = 1
        RestoreLayout(gvSize, "CuttingDetail_Size")
    End Sub

    Public Sub Fillsize()
        Dim dsDetail As New Data.DataSet
        sql_query = "Select ItemId, ItemSize From View_ItemMaster Where Code = '" & Trim(cmbPatternCode.EditValue) & "' And BranchId = " & S_BranchId
        obj.LoadData(sql_query, dsDetail)

        GetDataTable_ItemSize()

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtItemSize.Rows.Add()
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("CuttingDetailId") = 0
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("ItemId") = dsDetail.Tables(0).Rows(i)("ItemId")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("BarCode") = ""
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("Size") = dsDetail.Tables(0).Rows(i)("ItemSize")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("Qty") = 0
        Next

        gcSize.DataSource = dtItemSize.DefaultView
        gvSize.BestFitColumns()

        RestoreLayout(gvSize, "CuttingDetail_Size")
        gvSize.Columns("BarCode").Visible = False
    End Sub

    Public Sub Fill_CuttingDetail()
        Dim dsDetail As New Data.DataSet
        sql_query = "Select * From View_CuttingDetail Where CuttingId = " & Val(lblCuttingId.Text)
        obj.LoadData(sql_query, dsDetail)

        GetDataTable_ItemSize()

        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
            dtItemSize.Rows.Add()
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("CuttingDetailId") = dsDetail.Tables(0).Rows(i)("CuttingDetailId")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("ItemId") = dsDetail.Tables(0).Rows(i)("ItemId")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("BarCode") = dsDetail.Tables(0).Rows(i)("BarCode")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("Size") = dsDetail.Tables(0).Rows(i)("ItemSize")
            dtItemSize.Rows(dtItemSize.Rows.Count - 1)("Qty") = dsDetail.Tables(0).Rows(i)("Qty")
        Next

        gcSize.DataSource = dtItemSize.DefaultView
        gvSize.BestFitColumns()

        RestoreLayout(gvSize, "CuttingDetail_Size")
        gvSize.Columns("BarCode").Visible = True
    End Sub

    Public Sub del()
        sql_query = "Delete From CuttingMaster Where CuttingId = " & Val(lblCuttingId.Text)
        obj.ExeQueryExecute(sql_query)

        sql_query = "Delete From CuttingDetail Where CuttingId = " & Val(lblCuttingId.Text)
        obj.ExeQueryExecute(sql_query)

        sql_query = "Update PaymentMaster Set PFlag = 'Delete' Where VId =" & Val(gvData.GetFocusedRowCellValue("VId")) & " And TransType = 'JOBWORK'"
        obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub GetMaxDispNo()
        sql_query = "Select IsNull(Max(Cast(EntryNo As Int)),0) + 1 From CuttingMaster Where BranchId = " & S_BranchId
        txtEntryNo.Text = Val(obj.ExecuteScaler(sql_query))
    End Sub

    Public Sub loadTime()
        gridFill("")

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        gcData.Enabled = True
        gcData.Enabled = True

        gbInfo.Enabled = False

        IsFromLoad = True
    End Sub

    Public Sub addClickTime()
        gbInfo.Enabled = True
        gcData.Enabled = False
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        edit_ins = 1


        GetMaxDispNo()

        dtpEntryDate.Value = Today
        dtpEntryDate.Focus()
    End Sub

    Public Sub AllClear()
        lblCuttingId.Text = 0
        txtKG.Clear()
        txtEntryNo.Clear()
        cmbLedgerName.EditValue = 0
        cmbPatternCode.EditValue = ""
        txtRemark.Clear()
        txtItemDetail.Text = ""
        cmbFabricId.EditValue = 0
        txtWastageQty.Clear()
        txtPano.Clear()
        txtGSM.Clear()
        txtLayer.Clear()
        txtQty.Clear()
        txtWage.Clear()
        txtExtraWage.Clear()
        txtTotalWage.Clear()
        gcSize.DataSource = Nothing
    End Sub

    Public Sub editClickTime()
        gbInfo.Enabled = True
        gcData.Enabled = False
        gcData.Enabled = False

        btnAdd.Enabled = False
        btnEdit.Enabled = False
        btnSave.Enabled = True
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True

        edit_ins = 0
    End Sub

    Public Sub saveClickTime()
        gridFill("")

        gbInfo.Enabled = False
        gcData.Enabled = True
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        AllClear()

        edit_ins = -1
    End Sub

    Public Sub deleteClickTime()
        gridFill("")
        gbInfo.Enabled = False
        gcData.Enabled = True
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
        btnAdd.Focus()

        AllClear()

        edit_ins = -1
    End Sub

    Public Sub cancelClickTime()
        gridFill("")
        gbInfo.Enabled = False
        gcData.Enabled = True
        gcData.Enabled = True

        btnAdd.Enabled = True
        btnEdit.Enabled = False
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnCancel.Enabled = True
        btnClose.Enabled = True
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
                         & " And ProcessId <> " & lblCuttingId.Text & " And BranchId = " & S_BranchId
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
        dtpFromDate.Value = M_YrStart
        dtpToDate.Value = M_YrEnd

        loadTime()

        combofill_Ledger(cmbLedgerName, "select LedgerId, LedgerName, MobileNo from LedgerMaster Where LedgerTId = 15", "Master Name")

        sql_query = "SELECT Code, ItemName, Color, HSNCode, CatelogId FROM Products " &
                    "WHERE ItemType IN ('Pattern') AND Flag <> 'Delete' And BranchId = " & S_BranchId & " " &
                    "GROUP BY Code, ItemName, Color, HSNCode, CatelogId"
        combofill_Pattern(cmbPatternCode, sql_query, "PatternCode")

        sql_query = "Select  ItemId, Code, ItemName, HSNCode From View_ItemMaster Where Flag <> 'Delete' And ItemType In ('Fabric') And BranchId = " & S_BranchId & " Order By ItemId Desc"
        combofill_Fabric(cmbFabricId, sql_query, "FabricName")

        btnAdd.Focus()
    End Sub

    Private Sub btnAdd_Click(sender As System.Object, e As System.EventArgs) Handles btnAdd.Click
        'If CheckRightsToAdd("Groups") = False Then
        '    XtraMessageBox.Show("Unable To Add  Record", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        addClickTime()
    End Sub

    Private Sub btnEdit_Click(sender As System.Object, e As System.EventArgs) Handles btnEdit.Click
        '    If checkRightsToEdit("Groups") = False Then
        '        XtraMessageBox.Show("Unable To Edit  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '        Exit Sub
        '    End If

        editClickTime()
    End Sub

    Private Sub btnSave_Click(sender As System.Object, e As System.EventArgs) Handles btnSave.Click

        If Trim(txtEntryNo.Text) = "" Then
            XtraMessageBox.Show("Please Specify Entry No", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtEntryNo.Focus()
            Exit Sub
        End If

        If Val(cmbLedgerName.EditValue) = 0 Then
            XtraMessageBox.Show("Please Select Master Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbLedgerName.Focus()
            cmbLedgerName.ShowPopup()
            Exit Sub
        End If

        If Trim(cmbPatternCode.Text) = "" Then
            XtraMessageBox.Show("Please Select PatternName", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbPatternCode.Focus()
            cmbPatternCode.ShowPopup()
            Exit Sub
        End If

        If Trim(cmbFabricId.Text) = "" Then
            XtraMessageBox.Show("Please Select FabricName", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbFabricId.Focus()
            cmbFabricId.ShowPopup()
            Exit Sub
        End If

        If Val(txtQty.Text) = 0 Then
            XtraMessageBox.Show("Please Enter PC", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtQty.Focus()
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
        sql_query = "Select IsNull(IssueNo,'') As IssueNo From WorkIssue Where CuttingDetailId In (Select CuttingDetailId From CuttingDetail Where CUttingId = " & lblCuttingId.Text & ")"
        Dim tmpIssueNo As String = obj.ExecuteScaler(sql_query)
        If tmpIssueNo <> "" Then
            MsgBox("Cutting Entry cannot be deleted because it is used in Work Issue " & vbCrLf & " Issue No: " & tmpIssueNo, MsgBoxStyle.Exclamation, "Delete Not Allowed")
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

    Private Sub gvMisc_Click(sender As System.Object, e As System.EventArgs) Handles gvData.Click
        Dim selectedRows() As Integer = gvData.GetSelectedRows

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

    Private Sub gvMisc_DoubleClick(sender As System.Object, e As System.EventArgs) Handles gvData.DoubleClick
        'If checkRightsToEdit("Groups") = False Then
        '    XtraMessageBox.Show("Unable To Edit  Record", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    Exit Sub
        'End If

        Dim selectedRows() As Integer = gvData.GetSelectedRows

        If selectedRows.Length = 0 Then
            Exit Sub
        End If
        fillData()

        editClickTime()
    End Sub

    Private Sub gvMisc_KeyUp(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles gvData.KeyUp
        Dim selectedRows() As Integer = gvData.GetSelectedRows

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
        gridFill("")
    End Sub

    Private Sub ExportToExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportToExcelToolStripMenuItem.Click
        ExportToExcel(gvData)
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "CuttingMaster_Layout", Me)
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        RenameColumn(gvData)
    End Sub

    Private Sub cmbPatternName_EditValueChanged(sender As Object, e As EventArgs) Handles cmbPatternCode.EditValueChanged
        If cmbPatternCode.EditValue IsNot Nothing AndAlso Trim(cmbPatternCode.EditValue) <> "" Then
            Dim dt As DataTable = TryCast(cmbPatternCode.Properties.DataSource, DataTable)
            If dt IsNot Nothing Then
                Dim dr() As DataRow = dt.Select("Code = '" & Trim(cmbPatternCode.EditValue) & "'")
                If dr.Length > 0 Then
                    txtItemDetail.Text = "Color:- " & Trim(dr(0)("Color"))
                    If edit_ins = 1 Then
                        sql_query = "Select ItemId From Products Where Code = '" & Trim(cmbPatternCode.EditValue) & "'"
                        Dim tmpItemid As Integer = Val(obj.ExecuteScaler(sql_query))
                        txtWage.Text = GetWorkRate(cmbLedgerName.EditValue, 1, tmpItemid)
                    End If
                    SendKeys.Send("{Tab}")
                End If
                Fillsize()
            End If
        End If
    End Sub

    Private Sub cmbFabricId_EditValueChanged(sender As Object, e As EventArgs) Handles cmbFabricId.EditValueChanged, cmbLedgerName.EditValueChanged
        If sender.EditValue IsNot Nothing AndAlso Trim(sender.EditValue) <> "" Then
            SendKeys.Send("{Tab}")
        End If
    End Sub


    Private Sub txtEntryNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dtpEntryDate.KeyPress, txtRemark.KeyPress, txtItemDetail.KeyPress, txtEntryNo.KeyPress, cmbPatternCode.KeyPress, cmbLedgerName.KeyPress, cmbFabricId.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtKG_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtWage.KeyPress, txtWastageQty.KeyPress, txtTotalWage.KeyPress, txtQty.KeyPress, txtPano.KeyPress, txtLayer.KeyPress, txtKG.KeyPress, txtGSM.KeyPress, txtExtraWage.KeyPress
        If e.KeyChar = Chr(13) Then
            If Trim(sender.Text) = "" Then
                sender.Text = "0"
            End If
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If

        If e.KeyChar = "."c Then
            If sender.Text.Contains(".") Then
                e.Handled = True
            End If
            Exit Sub
        End If

        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub txtEntryNo_Leave(sender As Object, e As EventArgs) Handles txtWastageQty.Leave, txtWage.Leave, txtRemark.Leave, txtPano.Leave, txtLayer.Leave, txtKG.Leave, txtGSM.Leave, txtExtraWage.Leave, txtEntryNo.Leave, cmbPatternCode.Leave, cmbLedgerName.Leave, cmbFabricId.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtEntryNo_GotFocus(sender As Object, e As EventArgs) Handles txtWastageQty.GotFocus, txtWage.GotFocus, txtRemark.GotFocus, txtPano.GotFocus, txtLayer.GotFocus, txtKG.GotFocus, txtGSM.GotFocus, txtExtraWage.GotFocus, txtEntryNo.GotFocus, cmbPatternCode.GotFocus, cmbLedgerName.GotFocus, cmbFabricId.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub cmbLedgerName_Enter(sender As Object, e As EventArgs) Handles cmbPatternCode.Enter, cmbLedgerName.Enter, cmbFabricId.Enter
        sender.showpopup()
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtWage.TextChanged, txtQty.TextChanged, txtExtraWage.TextChanged
        txtTotalWage.Text = (Val(txtQty.Text) * Val(txtWage.Text)) + Val(txtExtraWage.Text)
    End Sub

    Private Sub gvSize_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvSize.CellValueChanged
        Dim total As Integer = 0

        For i As Integer = 0 To gvSize.RowCount - 1
            total += Val(gvSize.GetRowCellValue(i, "Qty"))
        Next

        txtQty.Text = total.ToString()
    End Sub

    Private Sub txtWastageQty_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtWastageQty.Validating
        gvSize.Focus()
        gvSize.FocusedRowHandle = 0
        gvSize.FocusedColumn = gvSize.Columns("Qty")
    End Sub

    Private Sub dtpFromDate_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dtpToDate.Validating, dtpFromDate.Validating
        gridFill("")
    End Sub

    Private Sub PrintBarCodeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintBarCodeToolStripMenuItem.Click
        PrepareBarCode(True)
    End Sub
    Public Sub PrepareBarCode(ByVal Print As Boolean)
        Dim stiRptV As New StiReport()
        stiRptV.Load(Strings.Left(Application.StartupPath, Len(Application.StartupPath) - 9) & "Report\Cutting_" & S_BarCodeReportFileName)
        stiRptV.Compile()

        For Each item As Stimulsoft.Report.Dictionary.StiSqlDatabase In stiRptV.CompiledReport.Dictionary.Databases
            item.ConnectionString = S_Stumul_ConnectionString
        Next
        '======= Load BarCode ========
        Dim _ds As New DataSet1()
        Dim row As Integer = 0
        Dim dsbarcode As New DataSet

        sql_query = "Select * From View_CuttingDetail Where Qty > 0 And CuttingId = " & Val(lblCuttingId.Text)
        obj.LoadData(sql_query, dsbarcode)

        For i As Integer = 0 To dsbarcode.Tables(0).Rows.Count - 1
            Dim dr As DataRow = dsbarcode.Tables(0).Rows(i)
            _ds.Tables("BarCode").Rows.Add()
            _ds.Tables("BarCode").Rows(row)("ItemId") = Val(dr("ItemId"))
            _ds.Tables("BarCode").Rows(row)("Code") = Trim(cmbPatternCode.EditValue)
            _ds.Tables("BarCode").Rows(row)("BarCode") = Trim(dr("BarCode"))
            _ds.Tables("BarCode").Rows(row)("ItemName") = Trim(dr("ItemName"))
            _ds.Tables("BarCode").Rows(row)("Description") = Trim(dr("Description"))
            _ds.Tables("BarCode").Rows(row)("ItemType") = Trim(dr("ItemType"))
            _ds.Tables("BarCode").Rows(row)("Category") = Trim(dr("Category"))
            _ds.Tables("BarCode").Rows(row)("Unit") = Trim(dr("Unit"))
            _ds.Tables("BarCode").Rows(row)("HSNCode") = Trim(dr("HSNCode"))
            _ds.Tables("BarCode").Rows(row)("OPStock") = Val(dr("Qty"))
            _ds.Tables("BarCode").Rows(row)("PurchasePrice") = Val(dr("PurchasePrice"))
            _ds.Tables("BarCode").Rows(row)("MRP") = Val(dr("MRP"))
            _ds.Tables("BarCode").Rows(row)("SalesPrice") = Val(dr("SalesPrice"))
            _ds.Tables("BarCode").Rows(row)("MfgBy") = Trim(dr("MfgBy"))
            _ds.Tables("BarCode").Rows(row)("Remark") = Trim(dr("Remark"))
            _ds.Tables("BarCode").Rows(row)("Color") = Trim(dr("Color"))
            _ds.Tables("BarCode").Rows(row)("SKUId") = Trim(dr("SKUId"))
            _ds.Tables("BarCode").Rows(row)("Size") = Trim(dr("ItemSize"))
            _ds.Tables("BarCode").Rows(row)("CatelogId") = Trim(dr("CatelogId"))
            _ds.Tables("BarCode").Rows(row)("CName") = Trim(S_BranchName)
            row += 1
        Next  '==============================

        stiRptV.RegData("Barcode", _ds.Tables(0))
        stiRptV.Item("BranchId") = " BranchId = " & S_BranchId

        stiRptV.Render(False)
        stiRptV.Dictionary.Synchronize()
        Dim frmRpt As New FrmReportViewer_Stimul("", Nothing, "", Print)
        frmRpt.StiViwerControl.Report = stiRptV
        frmRpt.StiViwerControl.Refresh()
        frmRpt.MdiParent = FrmMDI_Garment
        If Print = True Then
            stiRptV.Print(True)
        Else
            frmRpt.Show()
        End If
    End Sub

    Private Sub ViewBarCodeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewBarCodeToolStripMenuItem.Click
        PrepareBarCode(False)
    End Sub

    Private Sub txtF_Barcode_TextChanged(sender As Object, e As EventArgs) Handles txtF_Barcode.TextChanged
        If IsFromLoad = True Then
            gridFill(" And CuttingId In (Select CuttingId From CuttingDetail Where BarCode Like '%" & Trim(txtF_Barcode.Text) & "%')")
        End If
    End Sub

#End Region

End Class