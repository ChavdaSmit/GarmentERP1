Imports OpenQA.Selenium
Imports OpenQA.Selenium.Support.UI
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen

Public Class FrmHelpWhatsApp_Code

#Region "Comments"
    'Name:AdmissonsMS
    'Created By:Smit
    'Form:FrmChangePasword
    'Date:28/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim Oldpwd As String

#End Region

#Region "Method"

    Public Sub S_WhatsAppConnected_Code(ByVal driver As IWebDriver, ByVal wait As WebDriverWait)
        Dim button As IWebElement = driver.FindElement(By.XPath("//span[@data-icon='chevron']"))
        button.Click()
        Threading.Thread.Sleep(1000)

        'Enter Whatsapp PhoneNo
        Dim inputField As IWebElement = driver.FindElement(By.XPath("//input[@aria-label='Type your phone number.']"))
        inputField.Clear()
        inputField.SendKeys(Trim(S_WhatsAppMobileNo))
        Threading.Thread.Sleep(1000)

        Dim NextButton As IWebElement = driver.FindElement(By.XPath("//div[@gap='8' and contains(text(), 'Next')]"))
        NextButton.Click()
        Threading.Thread.Sleep(1000)

        'Show Link Code Refresh
        Dim FoundCode As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@aria-live='polite']")).ToList()
        If FoundCode.Count > 0 Then
            Dim RefreshCode As IWebElement = driver.FindElements(By.XPath("//div[@data-icon='refresh-large']"))
            RefreshCode.Click()
        End If

        Dim divElement As IWebElement = driver.FindElement(By.XPath("//div[@data-link-code]"))
        Dim dataLinkCode As String = divElement.GetAttribute("data-link-code")

        Dim WhatsAppCode As String() = dataLinkCode.Split(","c)
        lbl1.Text = WhatsAppCode(0)
        lbl2.Text = WhatsAppCode(1)
        lbl3.Text = WhatsAppCode(2)
        lbl4.Text = WhatsAppCode(3)
        lbl5.Text = "-"
        lbl6.Text = WhatsAppCode(4)
        lbl7.Text = WhatsAppCode(5)
        lbl8.Text = WhatsAppCode(6)
        lbl9.Text = WhatsAppCode(7)

        'Check WhatsappLogin
        Dim Timer As Integer = 0
        Dim FoundChat As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
        Do While FoundChat.Count = 0 And Timer < 10
            Application.DoEvents()
            Threading.Thread.Sleep(1000) ' Small delay to avoid CPU overuse
            FoundChat = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
            Timer += 1
        Loop

        If Timer = 10 Then
            MsgBox("WhatsApp Not Connected", MsgBoxStyle.Information)
            Exit Sub
        Else
            lblStatus.Text = "Connected"
            MsgBox("WhatsApp Connected SucessFully", MsgBoxStyle.Information)
        End If
    End Sub

#End Region

#Region "Event"

    Private Sub FrmHelpQRScan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMobileNo.Text = Trim(S_WhatsAppMobileNo)
        txtMobileNo.Focus()
        lbl1.Text = 0
        lbl2.Text = 0
        lbl3.Text = 0
        lbl4.Text = 0
        lbl5.Text = "-"
        lbl6.Text = 0
        lbl7.Text = 0
        lbl8.Text = 0
        lbl9.Text = 0
        lblStatus.Text = "Pending"
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Trim(txtMobileNo.Text).Length <> 10 Then
            MsgBox("Please Enter 10 Digits Of MobileNo")
            txtMobileNo.Focus()
            Exit Sub
        End If

        If Trim(txtMobileNo.Text) <> Trim(S_WhatsAppMobileNo) Then
            sql_query = "Update Settings SET SettingValue = " & Trim(txtMobileNo.Text) & " Where SettingName = 'WhatsApp Mobile No' "
            obj.ExecuteScaler(sql_query)
            S_WhatsAppMobileNo = Trim(txtMobileNo.Text)
        End If

        If IsInternetConnected() = False Then
            Exit Sub
        End If

        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Verify WhatsApp Status")
        If IsNothing(S_driver) = False Then
            Dim chromeProcesses As Process() = Process.GetProcessesByName("chromedriver")
            For Each proc As Process In chromeProcesses
                proc.Kill()
            Next
            S_driver.Quit()
            S_options = New Chrome.ChromeOptions
        End If
        Dim driver As IWebDriver = LoadChromeDriver()
        Dim Message As String = "WhatsApp Connected SucessFully " & vbCrLf & " *PCName:" & My.Computer.Name & "*"
        Dim WhatsapppLink As String = "https://web.whatsapp.com/send/?phone=" & Trim(S_WhatsAppMobileNo) & "&text=" & Trim(Message) & "&type=phone_number&app_absent=0"
        driver.Navigate().GoToUrl(WhatsapppLink)
        Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

        Try
            Threading.Thread.Sleep(7000)
            Dim FoundCanvas As List(Of IWebElement) = driver.FindElements(By.TagName("canvas")).ToList()
            'If Whatsapp Not Login
            If FoundCanvas.Count > 0 Then
                S_WhatsAppConnected_Code(driver, wait)
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub txtMobileNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtMobileNo.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If

        If e.KeyChar = Chr(8) Then
            Exit Sub
        End If

        If checkNumber(Asc(e.KeyChar)) = False Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub btnTestMessage_Click(sender As Object, e As EventArgs) Handles btnTestMessage.Click
        Dim TestMessageMobNo As String = InputBox("Enter Send Mobile No")

        If Trim(lblStatus.Text) <> "Connected" Then
            MsgBox("First Connect WhatsApp", MsgBoxStyle.Information)
            txtMobileNo.Focus()
            Exit Sub
        End If

        If Trim(TestMessageMobNo).Length <> 10 Then
            MsgBox("Please Enter 10 Digits Of MobileNo", MsgBoxStyle.Information)
            txtMobileNo.Focus()
            Exit Sub
        End If

        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Send Test Message")
        SendWhatsAppMsg(TestMessageMobNo, "Test Message", "")
        SplashScreenManager.CloseForm()
    End Sub

    Private Sub lblStatus_TextChanged(sender As Object, e As EventArgs) Handles lblStatus.TextChanged
        Select Case lblStatus.Text
            Case "Pending"

                lblStatus.ForeColor = Color.White
                lblStatus.BackColor = Color.FromArgb(255, 128, 128)
                btnTestMessage.Visible = False
                Exit Select
            Case "Connected"
                lblStatus.ForeColor = Color.FromArgb(0, 64, 0)
                lblStatus.BackColor = Color.FromArgb(192, 255, 192)
                btnTestMessage.Visible = True
                Exit Select
        End Select
    End Sub

    Private Sub btnVerify_Leave(sender As Object, e As EventArgs) Handles btnVerify.Leave
        sender.BorderThickness = 1
        sender.BorderColor = Color.Black
    End Sub

    Private Sub btnVerify_GotFocus(sender As Object, e As EventArgs) Handles btnVerify.GotFocus
        sender.BorderThickness = 2
        sender.BorderColor = Color.Green
    End Sub

#End Region

End Class