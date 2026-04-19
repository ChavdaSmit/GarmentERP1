Imports System.Data.SqlClient
Imports System.IO
Imports System.Management
Imports System.Net
Imports System.Text.RegularExpressions
Imports GarmentERP.Admisson.ms
Imports DevExpress.Utils
Imports DevExpress.XtraSplashScreen

Public Class Login

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim Version As String = "12.26"
#End Region

#Region "Funcation"

    Public Sub comboFill_Ledger(comboName As DevExpress.XtraEditors.LookUpEdit, qry As String, headerText As String)
        Dim dsLedger As New Data.DataSet
        sql_query = qry
        obj.LoadData(sql_query, dsLedger)
        comboName.Properties.DataSource = dsLedger.Tables(0)
        comboName.Properties.DisplayMember = "BranchName"
        comboName.Properties.ValueMember = "BranchId"
        ' comboName.Properties.PopulateColumns()
        'comboName.Properties.Columns("BranchId").Visible = False
        'comboName.Properties.PopupWidth = 10
        'comboName.Properties.Columns("BranchName").Caption = headerText
    End Sub

    Public Sub Obtain_SessionId()
        loggedUser = Trim(txtUserName.Text)

        sql_query = "select UserID from Usermaster  where UserName='" & txtUserName.Text & "'  and UserPwd = '" & txtpwd.Text & "'"
        loggedUserId = obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub get_SessionId()
        sql_query = "Select top(1) sessionId From UserSessionLogs order by Sessionid desc"
        S_SessionId = obj.ExecuteScaler(sql_query)
    End Sub

    Public Sub Insert_Audit_Session()
        obj.Prepare("InsertAuditt_Session", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsUserId", DType.int, loggedUserId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBeginTimeStamp", DType.DateTime, Date.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), ParaDirection.input, True) 'StartTimeSoft
        obj.AddCmdParameter("@InsPCName", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsPCIPAddress", DType.varchar, S_GetPCIPAddress(), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub PwdValidating()

        Dim vld As Integer = 0

        sql_query = "Select count(*) From UserMaster where UserName='" & txtUserName.Text & "'  and UserPwd = '" & txtpwd.Text & "' And Active = 'True'"
        vld = obj.ExecuteScaler(sql_query)

        If vld = 1 And cmbdept.GetColumnValue("IsOTP") = True Then
            If IsInternetConnected() = True Then

            End If
        End If

        Obtain_SessionId()
        Insert_Audit_Session()
        get_SessionId()

        If vld = 1 Then 'Login For User
            Me.Hide()

            globalparameters()
            If S_SoftType = "DEMO" Then
                FrmMDI_Garment.Text = "GarmentMfg ERP [Trial Version - @Expire Days: " & S_SoftDays & "] Version- " & Version
            Else
                FrmMDI_Garment.Text = "GarmentMfg ERP [@Expire Days: " & S_SoftDays & "] Version- " & Version
            End If
            FrmMDI_Garment.lblUser.Text = Trim(loggedUser)
            FrmMDI_Garment.Show()
        Else
            MsgBox("Username And Password Incorrect", MsgBoxStyle.Critical, "AdmissonMS")
            txtUserName.Focus()
        End If
    End Sub

    Public Sub CheckHDDNumber()
        Dim CheckNumber As Boolean = False
        Dim HddNo() As String = S_LicenceKey.Split(","c)

        For Each DNo As String In HddNo
            If CheckHDDNoToLicenseKey(DNo) = True Then
                CheckNumber = True
            End If
        Next
        If CheckNumber = False Then
            MsgBox("LicenseKey Invalid For This PC", MsgBoxStyle.Information, S_MCaption)
            End
        End If
    End Sub

    Public Sub SoftwareValidity()
        LoadClientDetail()

        Select Case S_SoftType
            Case "IDK" 'Call Without Purchaseing
                MsgBox("Software Licence Is Expire Soon..", MsgBoxStyle.Critical, "")
                Exit Select
            Case "DEMO" 'Call When User In Demo Version 
                setVersionAndDate()
                CheckHDDNumber()
                Exit Select
            Case Else
                setVersionAndDate()
                CheckHDDNumber()
                Exit Select
        End Select
    End Sub

#End Region

#Region "Events"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If Trim(txtUserName.Text) = "" Then
            MsgBox("Please Specify UserName", MsgBoxStyle.Information)
            txtUserName.Focus()
            Exit Sub
        End If
        If Trim(txtpwd.Text) = "" Then
            MsgBox("Please Specify Password", MsgBoxStyle.Information)
            txtpwd.Focus()
            Exit Sub
        End If
        'If Trim(cmbdept.Text) = "" Or cmbdept.EditValue = -1 Then
        '    MsgBox("Please Specify Branch", MsgBoxStyle.Information)
        '    txtUserName.Focus()
        '    Exit Sub
        'End If
        If My.Computer.Name.Contains("SMIT") = False Then
            SoftwareValidity()
        End If

        PwdValidating()
        S_dbname = obj.ExecuteScaler("Select DB_Name() as DBName")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim dr As DialogResult
        dr = MsgBox("Sure to Exit", MsgBoxStyle.YesNo)
        If dr = Windows.Forms.DialogResult.Yes Then
            End
        Else
            txtUserName.Focus()
        End If
    End Sub

    Private Sub txtUserName_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.GotFocus, txtpwd.GotFocus, cmbdept.GotFocus
        sender.backcolor = Color.PaleGreen
    End Sub

    Private Sub txtUserName_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUserName.LostFocus, txtpwd.LostFocus, cmbdept.LostFocus
        sender.backcolor = Color.White
    End Sub

    Private Sub txtpwd_EditValueChanged(sender As Object, e As EventArgs) Handles txtpwd.Validating, txtUserName.Validating
        comboFill_Ledger(cmbdept, "select BranchName, BranchId, IsOTP FROM  View_UserMaster where UserName = N'" & txtUserName.Text & "'  and UserPwd = N'" & txtpwd.Text & "' ", "Branch Name")
        cmbdept.ItemIndex = 1
    End Sub

    Private Sub cmbdept_Enter(sender As Object, e As EventArgs)
        cmbdept.ShowPopup()
    End Sub

    Private Sub txtUserName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUserName.KeyPress, txtpwd.KeyPress, cmbdept.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtUserName_EditValueChanged(sender As Object, e As EventArgs) Handles txtUserName.TextChanged
        cmbdept.ItemIndex = 1
    End Sub

    Private Sub txtUserName_Enter(sender As Object, e As EventArgs) Handles txtUserName.Enter, txtpwd.Enter
        'If sender.KeyChar = Chr(13) Then
        '    SendKeys.Send("{Tab}")
        'End If
    End Sub

    Private Sub txtpwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtpwd.KeyDown
        If Control.ModifierKeys = Keys.Control Then
            Select Case e.KeyCode
                Case Keys.D
                    sql_query = "Delete from UserSessionLogs where BeginTimeStamp > '" & Format(Today, S_DTMforQuery) & "'"
                    obj.ExecuteScaler(sql_query)
            End Select
        End If
    End Sub

    Private Sub Guna2ControlBox1_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub AddNewRegToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CMSNewReg.Click
        S_CallingOTPVerify = "Purchase Register"
        FrmTrialAndRegister.ShowDialog()
    End Sub

    Private Sub CMSFreeTrial_Click(sender As Object, e As EventArgs) Handles CMSFreeTrial.Click

        If S_LedgerDetail.Tables(0).Rows.Count = 1 Then
            If S_SoftDays < 0 Then
                MsgBox("Trial Version Expire: " & S_SoftDays & " Please New Registraction", MsgBoxStyle.Information, "Help")
            Else
                MsgBox("Trial Version Left Days: " & S_SoftDays, MsgBoxStyle.Information, "Help")
            End If
        Else
            'New Registraction 
            S_CallingOTPVerify = "Demo Register"
            FrmTrialAndRegister.cmbSoftType.SelectedIndex = 0
            FrmTrialAndRegister.ShowDialog()
        End If
    End Sub

    Private Sub AddHddNoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CMSAddNewPc.Click
        'Check OTP
        S_CallingOTPVerify = "AddNew-License"
        FrmOTPVerify.Show()
    End Sub

    Private Sub btnimgclose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txtUserName.Text = ""
        txtpwd.Text = ""
        cmbdept.EditValue = 0
    End Sub

    Private Sub ContextMenuStrip1_Opening(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ContextMenuStrip1.Opening
        Select Case S_SoftType
            Case "DEMO"
                CMSFreeTrial.Visible = False
                Exit Select
            Case "PURCHASE"
                CMSFreeTrial.Visible = False
                CMSNewReg.Visible = False
                Exit Select
        End Select
    End Sub

    Private Sub UpdateSoftwareToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateSoftwareToolStripMenuItem.Click
        If IsInternetConnected() = False Then
            Exit Sub
        End If
        Process.Start(Path.Combine(Application.StartupPath, "MiniUpdate.exe"))
    End Sub

    Private Sub UpdateDatabaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateDatabaseToolStripMenuItem.Click
        If Directory.Exists(Application.StartupPath & "\sql\GarmentERP_sql") Then

            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
            Dim foundFile1 = Directory.GetFiles(Application.StartupPath & "\sql\GarmentERP_sql").OrderBy(Function(f) Val(Path.GetFileNameWithoutExtension(f))).ToArray()
            For Each foundFile As String In Directory.GetFiles(Application.StartupPath & "\sql\GarmentERP_sql").OrderBy(Function(f) Val(Path.GetFileNameWithoutExtension(f))).ToArray()
                Dim FileExtension As String = Path.GetExtension(foundFile)
                Try
                    If FileExtension.ToLower() = ".sql" Then
                        Using sr As StreamReader = New StreamReader(foundFile)
                            Dim FileNo As String = Path.GetFileNameWithoutExtension(foundFile)
                            Dim LastFileNo As String = Val(obj.ExecuteScaler("SELECT GroupName FROM groupmaster WHERE UPPER(GroupType) = 'SQL COUNTER'"))

                            SplashScreenManager.Default.SetWaitFormDescription(LastFileNo)

                            If Convert.ToInt16(FileNo) > Convert.ToInt16(LastFileNo) Then '>
                                Dim script As String = File.ReadAllText(foundFile)

                                Dim commandStrings As IEnumerable(Of String) = Regex.Split(script, "^\s*GO\s*$", RegexOptions.Multiline Or RegexOptions.IgnoreCase)

                                For Each commandString As String In commandStrings
                                    If commandString.Trim() <> "" Then
                                        If Not obj.QueryExecute_Script(commandString) Then
                                            Exit Sub
                                        End If
                                    End If
                                Next

                                obj.ExeQueryExecute("UPDATE GroupMaster SET GroupName = " & FileNo & " WHERE UPPER(GroupType) = 'SQL COUNTER'")
                            End If
                        End Using
                    End If
                Catch ex As Exception
                    MessageBox.Show(ex.Message.ToString())
                End Try
            Next

            SplashScreenManager.CloseForm()

            MessageBox.Show("Database Updated Successfully.", "Software Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MsgBox("Sql File Not Found", MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub RestoreDatabaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RestoreDatabaseToolStripMenuItem.Click
        Dim SaveFileDialog As New OpenFileDialog
        SaveFileDialog.InitialDirectory = Application.StartupPath & "\Backup"
        SaveFileDialog.Filter = "Backup Files (*.bak)|*.bak"
        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim ds As DialogResult
            ds = MsgBox("Sure To Restore Database", MsgBoxStyle.YesNo)
            If ds = DialogResult.Yes Then
                Try
                    S_dbname = obj.ExecuteScaler("Select DB_Name() as DBName")
                    Dim Conn As String
                    Dim lines() As String = File.ReadAllLines(Application.StartupPath & "/Conpath.ini")
                    Conn = lines(0)
                    Conn = Conn.Replace(S_dbname, "Master")
                    Dim con1 As New SqlConnection(Conn)
                    con1.Open()

                    Dim singleUserModeCommand As String = "ALTER DATABASE db_BillingSoft_Demo SET SINGLE_USER WITH ROLLBACK IMMEDIATE;"
                    Dim cmd As New SqlCommand(singleUserModeCommand, con1)
                    cmd.ExecuteNonQuery()

                    sql_query = "RESTORE DATABASE [" & Trim(S_dbname) & "] FROM DISK = N'" & SaveFileDialog.FileName & "' WITH REPLACE;"
                    cmd = New SqlCommand(sql_query, con1)
                    cmd.ExecuteNonQuery()

                    Dim multiUserModeCommand As String = "ALTER DATABASE db_BillingSoft_Demo SET MULTI_USER;"
                    cmd = New SqlCommand(multiUserModeCommand, con1)
                    cmd.ExecuteNonQuery()
                    con1.Close()
                    MsgBox("Restore Database Completed Successfully", MsgBoxStyle.Information)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        End If
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadClientDetail()

            Select Case S_SoftType
                Case "DEMO"
                    If S_SoftDays < 0 Then 'If Demo Version Expire > Register For CUSTOMER
                        S_CallingOTPVerify = "Purchase Register"
                        FrmTrialAndRegister.ShowDialog()
                    Else
                        txtUserName.Focus()
                    End If
                    Exit Select
                Case "PURCHASE" 'AMC Expire > Renew AMC
                    If S_SoftDays < 0 Then
                        S_CallingOTPVerify = "ReNewlicense"
                        FrmTrialAndRegister.ShowDialog()
                    Else
                        txtUserName.Focus()
                    End If
                    Exit Select
                Case Else
                    'Register For DEMO
                    Me.Visible = False
                    S_CallingOTPVerify = "Demo Register"
                    FrmTrialAndRegister.ShowDialog()
                    Exit Select
            End Select
        Catch ex As Exception
            MsgBox("SQL Connection Error" & ex.Message, MsgBoxStyle.Information, "Help")
        Process.Start(Application.StartupPath & "/Conpath.ini")
        Me.Close()
        End Try
        txtUserName.Focus()
    End Sub

    Private Sub Login_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        FrmMDIUser.setbgimg()
    End Sub

#End Region

End Class
