Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen

Public Class FrmOTPVerify

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String

#End Region

#Region "method"
       Public Sub EmailSent()
        If S_EmailUser = "" Then
            LoadEmail()
        End If

        S_OTPValid = False
        S_OTPNo = GenrateOTP()
        'Send Mail
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Send Email...")
        Select Case S_CallingOTPVerify
            Case "Demo Register"
                Dim EmailHeader As String = "Trial Registration OTP is: " & S_OTPNo & ""
                Dim EmailBody As String = "                    
                        <html>
                            <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
                                <div style='max-width: 600px; margin: auto; background-color: #ffffff; padding: 30px; border-radius: 10px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>
            
                                    <h2 style='color: #2c3e50;'>Welcome to Rangeela Infotech</h2>
            
                                    <p>Dear <strong>" & Trim(FrmTrialAndRegister.txtClientName.Text) & "</strong>,</p>
            
                                    <p>Thank you for registering for a trial with <strong>Rangeela Infotech</strong>. We're excited to have you onboard!</p>
            
                                    <p style='font-size: 16px; margin-top: 20px;'>
                                        <strong>🔐 Your OTP:</strong> 
                                        <span style='font-size: 20px; color: #007BFF;'><strong>" & S_OTPNo & "</strong></span>
                                    </p>
            
                                    <p><strong>👤 Username:</strong> DEMO</p>
                                    <p><strong>🔑 Password:</strong> DEMO</p>
            
                                    <p style='margin-top: 20px;'>We are happy to arrange a demo of the software for you. If you have any queries related to setup, feel free to connect with us.</p>
            
                                    <p style='margin-top: 30px;'>
                                        <strong>📞 Contact Us:</strong><br/>
                                        <a href='mailto:rangeelainfotech@gmail.com' style='color: #007BFF; text-decoration: none;'>📧 rangeelainfotech@gmail.com</a><br/>
                                        <a href='tel:+919016181337' style='color: #007BFF; text-decoration: none;'>📱 +91 9016181337</a>
                                    </p>
            
                                    <p style='margin-top: 30px;'>Best regards,<br/>
                                    The <strong>Rangeela Infotech</strong> Team</p>
                                </div>
                            </body>
                        </html>"

                'Send Demo Email
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, FrmTrialAndRegister.txtEmail.Text, EmailHeader, EmailBody, "")
                lblotptext.Text = "Please Collect OTP Email :-" & vbCrLf & FrmTrialAndRegister.txtEmail.Text
                Exit Select
            Case "Purchase Register"
                Dim EmailHeader As String = "Software Purchase OTP Is: " & S_OTPNo & ""
                Dim EmailBody As String = "
                    <html>
                        <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                            <div style='max-width: 600px; margin: auto; background: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>
            
                                <h2 style='color: #2c3e50; border-bottom: 2px solid #007BFF; padding-bottom: 8px;'>Request Purchase Register</h2>
            
                                <p><strong>Request Date:</strong> " & Format(Date.Now, "dd/MM/yyyy") & "</p>
                                <p><strong>Expire Date:</strong> " & Format(Date.Now.AddDays(365), "dd/MM/yyyy") & "</p>
                                <p><strong>Client Name:</strong> " & Trim(FrmTrialAndRegister.txtClientName.Text) & "</p>
                                <p><strong>Business Name:</strong> " & Trim(FrmTrialAndRegister.txtBusinessName.Text) & "</p>
                                <p><strong>Mobile No:</strong> " & Trim(FrmTrialAndRegister.txtMobileNo.Text) & "</p>
                                <p><strong>Email Id:</strong> " & Trim(FrmTrialAndRegister.txtEmail.Text) & "</p>
            
                                <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
            
                                <p style='margin-top: 20px;'>Best regards,<br/>
                                The <strong>Rangeela Infotech</strong> Team<br/>
                                <a href='mailto:rangeelainfotech@gmail.com' style='color: #007BFF; text-decoration: none;'>rangeelainfotech@gmail.com</a></p>
                            </div>
                        </body>
                    </html>"
                ' Send Email for Software Purchase with OTP
                Dim ToEmail As String = S_EmailUser
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, ToEmail, EmailHeader, EmailBody, "")
                lblotptext.Text = "Please Collect OTP Email :-" & vbCrLf & ToEmail
                Exit Select
            Case "AddNew-License"
                LoadClientDetail()
                Dim EmailHeader As String = "Add New-Licence OTP Is: " & S_OTPNo & ""
                Dim EmailBody As String = "
                <html>
                    <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                        <div style='max-width: 600px; margin: auto; background: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>
            
                            <h2 style='color: #2c3e50; border-bottom: 2px solid #28a745; padding-bottom: 8px;'>Request New Licence</h2>
            
                            <p><strong>Client Name:</strong> " & Trim(S_LedgerDetail.Tables(0).Rows(0)("ClientName")) & "</p>
                            <p><strong>Business Name:</strong> " & Trim(S_LedgerDetail.Tables(0).Rows(0)("BusinessName")) & "</p>
                            <p><strong>Mobile No:</strong> " & Trim(S_LedgerDetail.Tables(0).Rows(0)("MobileNo")) & "</p>
                            <p><strong>Email Id:</strong> " & Trim(S_LedgerDetail.Tables(0).Rows(0)("Email")) & "</p>
                            <p><strong>PC Name:</strong> " & Trim(My.Computer.Name) & "</p>
            
                            <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
            
                            <p style='margin-top: 20px;'>Best regards,<br/>
                            The <strong>Rangeela Infotech</strong> Team<br/>
                            <a href='mailto:rangeelainfotech@gmail.com' style='color: #28a745; text-decoration: none;'>rangeelainfotech@gmail.com</a></p>
                        </div>
                    </body>
                </html>"

                ' Send Email for Software Purchase with OTP
                Dim ToEmail As String = S_EmailUser
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, ToEmail, EmailHeader, EmailBody, "")
                lblotptext.Text = "Please Collect OTP Email :-" & vbCrLf & ToEmail
                Exit Select
            Case "AddDays"
                Dim startDate As Date = Date.Now
                Dim endDate As Date = FrmTrialAndRegister.dtpAddDays.Value
                Dim EmailHeader As String = "Add-Days OTP is: " & S_OTPNo & ""
                Dim EmailBody As String = "
                    <html>
                        <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                            <div style='max-width: 600px; margin: auto; background: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 0 10px rgba(0,0,0,0.1);'>

                                <h2 style='color: #2c3e50; border-bottom: 2px solid #ff7f50; padding-bottom: 8px;'>Request To Add Days</h2>
            
                                <p><strong>Request Date:</strong> " & Format(Date.Now, "dd/MM/yyyy") & "</p>
                                <p><strong>Days (New Expiry Date):</strong> " & Format(FrmTrialAndRegister.dtpAddDays.Value, "dd/MM/yyyy") & "</p>
                                <p><strong>Days Remaining:</strong> " & DateDiff(DateInterval.Day, startDate, endDate) & "</p>
            
                                <p><strong>Client Name:</strong> " & Trim(FrmTrialAndRegister.txtClientName.Text) & "</p>
                                <p><strong>Business Name:</strong> " & Trim(FrmTrialAndRegister.txtBusinessName.Text) & "</p>
                                <p><strong>Mobile No:</strong> " & Trim(FrmTrialAndRegister.txtMobileNo.Text) & "</p>
                                <p><strong>Email Id:</strong> " & Trim(FrmTrialAndRegister.txtEmail.Text) & "</p>

                                <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />

                                <p style='margin-top: 20px;'>Best regards,<br/>
                                The <strong>Rangeela Infotech</strong> Team<br/>
                                <a href='mailto:rangeelainfotech@gmail.com' style='color: #ff7f50; text-decoration: none;'>rangeelainfotech@gmail.com</a></p>
                            </div>
                        </body>
                    </html>"
                ' Send Email for Software Purchase with OTP
                Dim ToEmail As String = S_EmailUser
                sendEmail(S_EmailUser, S_EmailPwd, S_EmailHost, S_EmailPort, S_EmailSsl, ToEmail, EmailHeader, EmailBody, "")
                lblotptext.Text = "Please Collect OTP Email :-" & vbCrLf & ToEmail
                Exit Select
        End Select
        '---------------
        SplashScreenManager.CloseForm(False)
        txtOTP1.Focus()
    End Sub

#End Region

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtOTP1.Text = "" Then
            XtraMessageBox.Show("OTP Can't Be Blank", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtOTP1.Focus()
            Exit Sub
        End If

        If txtOTP2.Text = "" Then
            XtraMessageBox.Show("OTP Can't Be Blank", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtOTP2.Focus()
            Exit Sub
        End If

        If txtOTP3.Text = "" Then
            XtraMessageBox.Show("OTP Can't Be Blank", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtOTP3.Focus()
            Exit Sub
        End If

        If txtOTP4.Text = "" Then
            XtraMessageBox.Show("OTP Can't Be Blank", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtOTP4.Focus()
            Exit Sub
        End If

        Dim ValidOTP As String = txtOTP1.Text & "" & txtOTP2.Text & "" & txtOTP3.Text & "" & txtOTP4.Text

        If S_OTPNo = ValidOTP Then
            'Set value
            Select Case S_CallingOTPVerify
                Case "Demo Register", "Purchase Register"
                    S_OTPValid = True
                    S_CallingOTPVerify = ""
                    Me.Close()
                    Exit Select
                Case "AddNew-License"
                    'Add HDDNumber In Sql Sample
                    S_OTPValid = True
                    S_CallingOTPVerify = ""
                    Dim HddNumber As String = GetHDDNo()
                    If S_LicenceKey.Contains(HddNumber) Then
                        MsgBox("Licence Already Exits", MessageBoxIcon.Information, S_MCaption)
                    Else
                        sql_query = " Update  LedgerDetail SET LicenseKey = LicenseKey + ',' + '" & HddNumber & "'"
                        obj.ExeQueryExecute(sql_query)
                        MsgBox("New PC License Add SucessFully", MessageBoxIcon.Information, S_MCaption)
                    End If
                    Me.Close()
                Case "AddDays"
                    S_OTPValid = True
                    S_CallingOTPVerify = ""
                    Dim ValidDateCode As String = GetLicenseCodeToDate(Format(FrmTrialAndRegister.dtpAddDays.Value, "dd/MM/yyyy"))
                    sql_query = "Update LedgerDetail SET LicenseCode = '" & ValidDateCode & "'"
                    obj.ExeQueryExecute(sql_query)
                    FrmTrialAndRegister.Close()
                    Login.Show()
                    Me.Close()
                    Exit Select
            End Select
        Else
            XtraMessageBox.Show("Try again: " & vbCrLf & "Incorrect OTP", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtOTP1.Clear()
            txtOTP2.Clear()
            txtOTP3.Clear()
            txtOTP4.Clear()
            txtOTP1.Focus()
            S_OTPValid = False
        End If
    End Sub

    Private Sub txtOTP4_Leave(sender As Object, e As EventArgs) Handles txtOTP4.Leave, txtOTP3.Leave, txtOTP2.Leave, txtOTP1.Leave
        Dim txtBox As TextBox = TryCast(sender, TextBox)
        txtBox.BackColor = Color.White
    End Sub

    Private Sub txtOTP4_GotFocus(sender As Object, e As EventArgs) Handles txtOTP4.GotFocus, txtOTP3.GotFocus, txtOTP2.GotFocus, txtOTP1.GotFocus
        Dim txtBox As TextBox = TryCast(sender, TextBox)
        txtBox.BackColor = Color.PaleGreen
    End Sub

    Private Sub FrmOTPVerify_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'FrmTrialAndRegister.Visible = False
        EmailSent()
    End Sub

    Private Sub FrmOTPVerify_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        S_OTPNo = ""
    End Sub

    Private Sub btnResend_Click(sender As Object, e As EventArgs) Handles btnResend.Click
        txtOTP1.Text = ""
        txtOTP2.Text = ""
        txtOTP3.Text = ""
        txtOTP4.Text = ""

        EmailSent()
    End Sub

    Private Sub txtOTP1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOTP4.KeyPress, txtOTP3.KeyPress, txtOTP2.KeyPress, txtOTP1.KeyPress
        Dim txtBox As TextBox = TryCast(sender, TextBox)
        'If txtBox.Text.Length = 1 Then
        SendKeys.Send("{Tab}")
        'End If
    End Sub
End Class