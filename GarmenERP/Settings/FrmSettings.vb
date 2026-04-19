Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Columns

Public Class FrmSettings

#Region "Declartion"
    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim SItems As New DataTable
    Dim ds As New Data.DataSet
#End Region

#Region "Methods"

    Public Sub SDataTable()
        SItems = New DataTable()
        SItems.Columns.Add("SettingId", GetType(Integer)).DefaultValue = 0
        SItems.Columns.Add("SettingName", GetType(String)).DefaultValue = ""
        SItems.Columns.Add("SettingValue", GetType(String)).DefaultValue = ""
        SItems.Columns.Add("IsActive", GetType(String)).DefaultValue = ""

        gcData.DataSource = SItems
        gvData.OptionsView.ColumnAutoWidth = False

    End Sub
    Public Sub edit()
        For i As Integer = 0 To SItems.Rows.Count - 1
            obj.Prepare("SP_UpdateSettings", SpType.StoredProcedure)
            obj.AddCmdParameter("@UpSettingName", DType.varchar, Trim(gvData.GetRowCellValue(i, "SettingName")), ParaDirection.input, True)
            obj.AddCmdParameter("@UpSettingValue", DType.varchar, Trim(gvData.GetRowCellValue(i, "SettingValue")), ParaDirection.input, True)
            obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
            obj.AddCmdParameter("@UpSettingId", DType.int, Val(gvData.GetRowCellValue(i, "SettingId")), ParaDirection.input, True)
            obj.ExecuteCommand()
        Next

        LoadSettings()

        MsgBox("Settings Updated Successfully", MsgBoxStyle.Information) '
    End Sub

    Public Sub SDeatil()
        ds.Clear()

        sql_query = "select * From Settings where BranchId =" & S_BranchId & " And IsActive = 'True' order by SettingId"
        obj.LoadData(sql_query, ds)

        SDataTable()

        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            SItems.Rows.Add()
            SItems.Rows(SItems.Rows.Count - 1)("SettingId") = ds.Tables(0).Rows(i)("SettingId")
            SItems.Rows(SItems.Rows.Count - 1)("SettingName") = ds.Tables(0).Rows(i)("SettingName")
            SItems.Rows(SItems.Rows.Count - 1)("SettingValue") = ds.Tables(0).Rows(i)("SettingValue")
            SItems.Rows(SItems.Rows.Count - 1)("IsActive") = ds.Tables(0).Rows(i)("IsActive")
        Next
        gcData.DataSource = SItems
        gvData.OptionsView.ColumnAutoWidth = False
        gvData.BestFitColumns()

        RestoreLayout(gvData, "SettingsMaster" & S_BranchName)
    End Sub

    Private Sub FrmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SDeatil()
        txtSetting.Text = ""
        txtSetting.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim dmsg As DialogResult
        dmsg = XtraMessageBox.Show("Sure To Save Setting", S_MCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If dmsg = Windows.Forms.DialogResult.Yes Then
            edit()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub SaveLayoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveLayoutToolStripMenuItem.Click
        SaveLayout(gvData, "SettingsMaster" & S_BranchName, Me)
    End Sub

    Private Sub txtSetting_TextChanged(sender As Object, e As EventArgs) Handles txtSetting.TextChanged
        gvData.Columns("SettingName").FilterInfo = New ColumnFilterInfo("[SettingName] Like '%" & txtSetting.Text & "%'")
    End Sub

    Private Sub txtSetting_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSetting.KeyPress
        SDeatil()
    End Sub
    Private Sub txtSetting_Leave(sender As Object, e As EventArgs) Handles txtSetting.Leave
        sender.BackColor = Color.White
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtSetting_GotFocus(sender As Object, e As EventArgs) Handles txtSetting.GotFocus
        sender.BackColor = Color.FromArgb(192, 255, 192)
        sender.ForeColor = Color.Black
    End Sub

#End Region

End Class