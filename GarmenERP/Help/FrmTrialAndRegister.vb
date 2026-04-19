Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmTrialAndRegister

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmRegistraction
    'Date:01/12/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim edit_ins As Integer = -1

#End Region

#Region "Method"
    Public Sub Insert()
        Dim DB_Name = obj.ExecuteScaler("Select DB_Name() as DBName")
        obj.Prepare("SP_InsertLedgerDetail", SpType.StoredProcedure)

        obj.AddCmdParameter("@InsClientName", DType.varchar, Trim(txtClientName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBusinessName", DType.nvarchar, Trim(txtBusinessName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsSoftwareName", DType.varchar, "GarmentERP", ParaDirection.input, True)
        obj.AddCmdParameter("@InsEmail", DType.nvarchar, Trim(txtEmail.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, Trim(txtMobileNo.Text), ParaDirection.input, True)
        If cmbSoftType.Text = "DEMO" Then
            obj.AddCmdParameter("@InsDemoDate", DType.DateTime, Format(dtpStartDate.Value, S_DTMforSP), ParaDirection.input, True)
            obj.AddCmdParameter("@InsStartDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@InsSoftType", DType.varchar, Trim(cmbSoftType.Text), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@InsDemoDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@InsStartDate", DType.DateTime, Format(dtpStartDate.Value, S_DTMforSP), ParaDirection.input, True)
            obj.AddCmdParameter("@InsSoftType", DType.varchar, Trim(cmbSoftType.Text), ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@InsSoftVersion", DType.nvarchar, "STD", ParaDirection.input, True)
        obj.AddCmdParameter("@InsLicenseKey", DType.nvarchar, GetHDDNo(), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLicenseCode", DType.nvarchar, GetLicenseCodeToDate(Format(dtpExipreDate.Value, "dd/MM/yyyy")), ParaDirection.input, True)
        obj.AddCmdParameter("@InsDatabaseName", DType.varchar, Trim(DB_Name), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub Edit()
        Dim DB_Name = obj.ExecuteScaler("Select DB_Name() as DBName")
        obj.Prepare("SP_UpdateLedgerDetail", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpClientId", DType.varchar, Val(lblClientId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpClientName", DType.varchar, Trim(txtClientName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBusinessName", DType.nvarchar, Trim(txtBusinessName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpSoftwareName", DType.varchar, "GarmentERP", ParaDirection.input, True)
        obj.AddCmdParameter("@UpEmail", DType.nvarchar, Trim(txtEmail.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo", DType.varchar, Trim(txtMobileNo.Text), ParaDirection.input, True)
        If cmbSoftType.Text = "DEMO" Then
            obj.AddCmdParameter("@UpStartDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
            obj.AddCmdParameter("@UpSoftType", DType.varchar, Trim(cmbSoftType.Text), ParaDirection.input, True)
        Else
            obj.AddCmdParameter("@UpStartDate", DType.DateTime, Format(dtpStartDate.Value, S_DTMforSP), ParaDirection.input, True)
            obj.AddCmdParameter("@UpSoftType", DType.varchar, Trim(cmbSoftType.Text), ParaDirection.input, True)
        End If
        obj.AddCmdParameter("@UpSoftVersion", DType.nvarchar, "STD", ParaDirection.input, True)
        obj.AddCmdParameter("@UpLicenseKey", DType.nvarchar, GetHDDNo(), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLicenseCode", DType.nvarchar, GetLicenseCodeToDate(Format(dtpExipreDate.Value, "dd/MM/yyyy")), ParaDirection.input, True)
        obj.AddCmdParameter("@UpDatabaseName", DType.varchar, Trim(DB_Name), ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

#End Region

#Region "Event"

    Private Sub FrmTrialAndRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmail()
        Select Case S_CallingOTPVerify
            Case "Demo Register"
                cmbSoftType.SelectedIndex = 0
                Exit Select
            Case "Purchase Register"
                LoadClientDetail()
                If S_LedgerDetail.Tables(0).Rows.Count = 1 Then
                    S_CallingOTPVerify = "Purchase Register"
                    lblClientId.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("ClientId"))
                    txtClientName.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("ClientName"))
                    txtBusinessName.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("BusinessName"))
                    txtEmail.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("Email"))
                    txtMobileNo.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("MobileNo"))
                    dtpStartDate.Value = Today
                    dtpExipreDate.Value = Today.AddDays(365)
                    cmbSoftType.Items.Clear()
                    cmbSoftType.Items.Add("PURCHASE")
                    cmbSoftType.SelectedIndex = 0
                End If
                Exit Sub
            Case "ReNewlicense"
                LoadClientDetail()
                If S_LedgerDetail.Tables(0).Rows.Count = 1 Then
                    S_CallingOTPVerify = "Purchase Register"
                    lblClientId.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("ClientId"))
                    txtClientName.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("ClientName"))
                    txtBusinessName.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("BusinessName"))
                    txtEmail.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("Email"))
                    txtMobileNo.Text = Trim(S_LedgerDetail.Tables(0).Rows(0)("MobileNo"))
                    dtpStartDate.Value = Today
                    dtpExipreDate.Value = Today.AddDays(365)
                    cmbSoftType.Items.Clear()
                    cmbSoftType.Items.Add("ReNewlicense")
                    cmbSoftType.SelectedIndex = 0
                End If
                Exit Select
        End Select
        txtClientName.Focus()
    End Sub

    Private Sub btnTrial_Click(sender As Object, e As EventArgs) Handles btnTrial.Click
        If Trim(txtClientName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Client Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtClientName.Focus()
            Exit Sub
        End If

        If Trim(txtBusinessName.Text) = "" Then
            XtraMessageBox.Show("Please Specify Business Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBusinessName.Focus()
            Exit Sub
        End If

        If Trim(txtEmail.Text) = "" Then
            XtraMessageBox.Show("Please Specify Email Address", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtEmail.Focus()
            Exit Sub
        End If

        'Inser Client Detail As DEMO
        If cmbSoftType.Text = "DEMO" Then ' Send Email After Registraction
            S_CallingOTPVerify = "Demo Register"
        Else
            S_CallingOTPVerify = "Purchase Register"
        End If
        FrmOTPVerify.ShowDialog()

        If S_OTPValid = True Then
            'If Demo To Client Then Update/Dairect Purchase Then Insert
            If Val(lblClientId.Text) > 0 Then
                Edit()
            Else
                Insert()
            End If
            If cmbSoftType.Text = "DEMO" Then ' Send Email After Registraction
                MsgBox(" 7-Days Free Trial Demo Version SucessFully ", MessageBoxIcon.Information, S_MCaption)
                Me.Visible = False
                Login.Show()
            Else
                MsgBox("Registraction SucessFully " & vbCrLf & " Welcome To BillingLand Software Familly", MessageBoxIcon.Information, S_MCaption)
                Me.Visible = False
                Login.Show()
            End If
        End If
    End Sub

    Private Sub cmbSoftType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSoftType.SelectedIndexChanged
        Select Case cmbSoftType.Text
            Case "DEMO"
                dtpExipreDate.Value = Today.AddDays(6)
                btnTrial.Text = "Get 7-Days Free DEMO"
                Exit Select
            Case "PURCHASE"
                dtpExipreDate.Value = Today.AddDays(365)
                btnTrial.Text = "Purchase"
                lblFormName.Text = "-------------------- Purchase License --------------------"
                Exit Select
            Case "ReNewlicense"
                btnTrial.Text = "ReNew"
                lblFormName.Text = "-------------------- ReNew-License --------------------"
                Exit Select
            Case "Add"
                dtpAddDays.Visible = True
                lblFormName.Text = "-------------------- Add Days --------------------"
                Exit Select
        End Select
    End Sub

    Private Sub txtEmail_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtEmail.Validating
        If cmbSoftType.Text = "DEMO" Then
            MsgBox("Please Note OTP Sent On Email So Write Correct Email", MessageBoxIcon.Information, S_MCaption)
        End If
    End Sub

    Private Sub btnTrial_GotFocus(sender As Object, e As EventArgs) Handles btnTrial.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

    Private Sub btnTrial_Leave(sender As Object, e As EventArgs) Handles btnTrial.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub txtClientName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMobileNo.KeyPress, txtEmail.KeyPress, txtClientName.KeyPress, txtBusinessName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub AddDaysToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddDaysToolStripMenuItem.Click
        If lblClientId.Text > 0 Then
            dtpAddDays.Value = Today.AddDays(Val(InputBox("Enter Add Days", "AddDays")))
            S_CallingOTPVerify = "AddDays"
            FrmOTPVerify.ShowDialog()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub txtClientName_GotFocus(sender As Object, e As EventArgs) Handles txtMobileNo.GotFocus, txtEmail.GotFocus, txtClientName.GotFocus, txtBusinessName.GotFocus
        sender.Fillcolor = Color.PaleGreen
    End Sub

    Private Sub txtClientName_Leave(sender As Object, e As EventArgs) Handles txtMobileNo.Leave, txtEmail.Leave, txtClientName.Leave, txtBusinessName.Leave
        sender.Fillcolor = Color.White
    End Sub

#End Region

End Class