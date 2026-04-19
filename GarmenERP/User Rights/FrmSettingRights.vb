Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmSettingRights

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmMiscMasterRights
    'Date:22/01/2024
#End Region

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim dsUser As New Data.DataSet
    Dim edit_ins As Integer = -1
    Dim dtable As New DataTable()
    Dim da As New DataTable()
    Dim dt As New DataTable()
#End Region

#Region "Methods"
    Public Sub gridfill()
        ds.Clear()
        datatable()
        sql_query = "Select  SettingName,SRights From Settings Where BranchId = " & grdUserList.GetFocusedRowCellValue("BranchId")
        obj.LoadData(sql_query, ds)

        'For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '    Dim dr As DataRow = dtable.NewRow
        '    dr(0) = ds.Tables(0).Rows(i)("Srights")
        '    dr(1) = ds.Tables(0).Rows(i)("SettingName")
        '    dtable.Rows.Add(dr)

        '    gcData.DataSource = dtable
        'Next

        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.Columns("SRights").OptionsColumn.AllowEdit = True
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()


    End Sub

    Public Sub gridfilluser()
        dsuser.Clear()

        dt = New DataTable
        dt.Columns.Add("BranchId")
        dt.Columns.Add("BranchName")

        gcUserData.DataSource = dt
        grdUserList.Columns("BranchId").Visible = False

        sql_query = "Select BranchId,BranchName From BranchMaster"
        obj.LoadData(sql_query, dsuser)

        For i As Integer = 0 To dsuser.Tables(0).Rows.Count - 1
            Dim dr As DataRow = dt.NewRow
            dr(0) = dsUser.Tables(0).Rows(i)("BranchId")
            dr(1) = dsUser.Tables(0).Rows(i)("BranchName")
            dt.Rows.Add(dr)

            gcUserData.DataSource = dt
        Next

        RestoreLayout(gvData, "SettingsUserRights")
        RestoreLayout(grdUserList, "SettingBranch.")
    End Sub

    Public Sub datatable()
        dtable = New DataTable()
        dtable.Columns.Add("SettingName", GetType(String))
        dtable.Columns.Add("SRights", GetType(Boolean))
        gcData.DataSource = dtable

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub edit()
        For i As Integer = 0 To gvData.RowCount - 1
            sql_query = "Update Settings Set Srights = '" & gvData.GetRowCellValue(i, "SRights") _
                    & "' Where SettingName = '" & gvData.GetRowCellValue(i, "SettingName") _
                    & "' And BranchId = " & grdUserList.GetFocusedRowCellValue("BranchId")

            obj.ExecuteScaler(sql_query)
        Next
        MsgBox("Settings Rights Saved SuceesFully", MessageBoxIcon.Information, MessageBoxButtons.OK)
    End Sub

#End Region

#Region "Events"
    Private Sub FrmMiscMasteRights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gridfilluser()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        edit()
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "SettingsUserRights", Me)
    End Sub
    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        grdUserList.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", grdUserList.FocusedColumn.FieldName)
    End Sub



    Private Sub gcUserData_Click(sender As Object, e As EventArgs) Handles gcUserData.Click
        Dim SelectRows() As Integer = grdUserList.GetSelectedRows

        If SelectRows.Length = 0 Then
            Exit Sub
        End If

        gridfill()
    End Sub

    Private Sub SaveLayoutUser_Click(sender As Object, e As EventArgs) Handles SaveLayoutUser.Click
        SaveLayout(grdUserList, "SettingBranch.", Me)
    End Sub



#End Region

End Class
