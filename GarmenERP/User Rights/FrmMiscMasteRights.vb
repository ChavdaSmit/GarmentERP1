Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns

Public Class FrmMiscMasteRights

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
    Dim edit_ins As Integer = -1
    Dim dtable As New DataTable()
#End Region

#Region "Methods"
    Public Sub gridfill()
        ds.Clear()
        datatable()
        sql_query = "Select URights,GroupName From GroupMaster Where GroupType = 'Group Master'"
        obj.LoadData(sql_query, ds)

        'For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '    dtable.Columns(dtable.Rows.Count - 1("URights")) = ds.Tables(0).Rows(i)("URights")
        '    dtable.Columns(dtable.Rows.Count - 1("URights")) = ds.Tables(0).Rows(i)("URights")
        'Next

        'For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
        '    Dim dt As DataRow = dtable.NewRow
        '    dt(0) = ds.Tables(0).Rows(i)("URights")
        '    dt(1) = ds.Tables(0).Rows(i)("GroupName")
        '    dtable.Rows.Add(dt)

        '    gcData.DataSource = dt
        'Next
        gcData.DataSource = ds.Tables(0).DefaultView
        gvData.Columns("URights").OptionsColumn.AllowEdit = True
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        RestoreLayout(gvData, "MiscMasterRights")
    End Sub

    Public Sub datatable()
        dtable = New DataTable()
        dtable.Columns.Add("URigts", GetType(Boolean))
        dtable.Columns.Add("GroupName", GetType(String))
        gcData.DataSource = dtable

        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()
    End Sub

    Public Sub edit()
        For i As Integer = 0 To gvData.RowCount - 1
            sql_query = "Update GroupMaster Set Urights = '" & gvData.GetRowCellValue(i, "URights") _
                & "' Where GroupName = '" & gvData.GetRowCellValue(i, "GroupName") & "'"
            obj.ExecuteScaler(sql_query)
        Next
        MsgBox("MiscMaster Rights Saved SuceesFully", MessageBoxIcon.Information, MessageBoxButtons.OK)
        Me.Close()
    End Sub

#End Region

#Region "Events"
    Private Sub FrmMiscMasteRights_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gridfill()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        edit()
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "MiscMasterRights", Me)
    End Sub

    Private Sub txtGroupName_GotFocus(sender As Object, e As EventArgs) Handles txtGroupName.GotFocus
        txtGroupName.BackColor = Color.Bisque
    End Sub

    Private Sub txtGroupName_LostFocus(sender As Object, e As EventArgs) Handles txtGroupName.LostFocus
        txtGroupName.BackColor = Color.White
    End Sub

    Private Sub RenameColumnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameColumnToolStripMenuItem.Click
        gvData.FocusedColumn.Caption = XtraInputBox.Show("Column Header Text", "Field Name", gvData.FocusedColumn.FieldName)
    End Sub

    Private Sub txtGroupName_EditValueChanged(sender As Object, e As EventArgs) Handles txtGroupName.EditValueChanged
        gvData.Columns("GroupName").FilterInfo = New ColumnFilterInfo("[GroupName] Like '%" & txtGroupName.Text & "%'")
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub


#End Region

End Class