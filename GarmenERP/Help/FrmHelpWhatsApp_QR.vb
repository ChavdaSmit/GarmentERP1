Imports OpenQA.Selenium
Imports OpenQA.Selenium.Support.UI
Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen
Imports OpenQA.Selenium.Chrome

Public Class FrmHelpWhatsApp_QR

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

    Public Sub CheckWhatsAppStatus()
        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Check WhatsApp Status")

        Dim driver As IWebDriver = LoadChromeDriver()
        Dim Message As String = "WhatsApp Connected SucessFully " & vbCrLf & " *PCName:" & My.Computer.Name & "*"
        Dim WhatsapppLink As String = "https://web.whatsapp.com/send/?phone=" & Trim(S_WhatsAppMobileNo) & "&text=" & Trim(Message) & "&type=phone_number&app_absent=0"
        driver.Navigate().GoToUrl(WhatsapppLink)
        Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

        Try
            Threading.Thread.Sleep(4000)
            Dim FoundCanvas As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@class='x1lliihq']")).ToList()
            'If Whatsapp Not Login
            If FoundCanvas.Count > 0 Then
                lblStatus.Text = "Pending"
            Else
                lblStatus.Text = "Connected"
                MsgBox("WhatsApp Already Connected", MsgBoxStyle.Information)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
        SplashScreenManager.CloseForm()
    End Sub

    Public Sub ConnectWhatsApp()
        If IsInternetConnected() = False Then
            Exit Sub
        End If

        SplashScreenManager.CloseForm(False)
        SplashScreenManager.ShowForm(GetType(WaitForm1))
        SplashScreenManager.Default.SetWaitFormDescription("Verify WhatsApp Status")

        'WhatsApp Connection
        S_driver = Nothing
        Dim driver As IWebDriver = LoadChromeDriver()
        Dim Message As String = "WhatsApp Connected SucessFully " & vbCrLf & " *PCName:" & My.Computer.Name & "*"
        Dim WhatsapppLink As String = "https://web.whatsapp.com/send/?phone=" & Trim(S_WhatsAppMobileNo) & "&text=" & Trim(Message) & "&type=phone_number&app_absent=0"
        driver.Navigate().GoToUrl(WhatsapppLink)
        Dim wait As New WebDriverWait(driver, TimeSpan.FromSeconds(10))

        Try
            Threading.Thread.Sleep(4000)
            Dim FoundScanScreen As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@class='x1lliihq']")).ToList()
            'If Whatsapp Not Login
            If FoundScanScreen.Count > 0 Then
                WhatsAppConnected_QR(driver, wait)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical)
        End Try
        SplashScreenManager.CloseForm(False)
    End Sub

    Public Sub WhatsAppConnected_QR(ByVal driver As IWebDriver, ByVal wait As WebDriverWait)
        'Wait To Get QRCode
        Dim Timer As Integer = 20
        Dim FoundQR As List(Of IWebElement) = driver.FindElements(By.TagName("canvas")).ToList()
        Do While FoundQR.Count = 0 And Timer < 20
            Application.DoEvents() ' Keep UI responsive
            Threading.Thread.Sleep(1000) ' Small delay to avoid CPU overuse
            FoundQR = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
            Timer += 1
        Loop
        If Timer = 10 Then
            lblStatus.Text = "Pending"
            MsgBox("Timeout WhatsApp QR Not Found", MsgBoxStyle.Information)
            Me.Close()
            Exit Sub
        End If

        'Get QR Image
        Threading.Thread.Sleep(2000)
        If System.IO.File.Exists(Application.StartupPath & "\GridLayout\Other\QR.png") Then
            System.IO.File.Delete(Application.StartupPath & "\GridLayout\Other\QR.png")
        End If
        Dim imgCaptcha As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//div[@class='x1lliihq']")))
        Dim screenshot As Screenshot = DirectCast(imgCaptcha, ITakesScreenshot).GetScreenshot()
        screenshot.SaveAsFile(Application.StartupPath & "\GridLayout\Other\QR.png")
        pbCode.BackgroundImage = Image.FromFile(Application.StartupPath & "\GridLayout\Other\QR.png")
        SplashScreenManager.CloseForm()

        'Check WhatsappLogin Give Time For QR scan 
        lblTime.Text = 100
        Dim FoundChat As List(Of IWebElement) = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
        Do While FoundChat.Count = 0 And Val(lblTime.Text) > 0
            Application.DoEvents()
            Threading.Thread.Sleep(1000) ' Small delay to avoid CPU overuse
            FoundChat = driver.FindElements(By.XPath("//div[@contenteditable='true'][@data-tab='10']")).ToList()
            lblTime.Text = Val(lblTime.Text - 1)
        Loop

        If Val(lblTime.Text) = 0 Then
            lblStatus.Text = "Pending"
            MsgBox("Timeout WhatsApp Not Connected", MsgBoxStyle.Information)
            Me.Close()
            Exit Sub
        Else
            lblStatus.Text = "Connected"
            Dim messageBox As IWebElement = wait.Until(Function(d) d.FindElement(By.XPath("//div[@contenteditable='true'][@data-tab='10']")))
            messageBox.SendKeys(Keys.Enter)
            MsgBox("WhatsApp Connected SucessFully", MsgBoxStyle.Information)
        End If
    End Sub

#End Region

#Region "Event"

    Private Sub FrmHelpQRScan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMobileNo.Text = Trim(S_WhatsAppMobileNo)
        txtMobileNo.Focus()
        'lblStatus.Text = "Pending"
        'pbCode.BackgroundImage = Nothing
        'lblTime.Text = 0

        If IsInternetConnected() = False Then
            Me.Close()
        End If

        If IsNothing(S_driver) = True Then
            Exit Sub
        End If

        If Trim(txtMobileNo.Text).Length <> 10 Then
            MsgBox("Please Enter 10 Digits Of MobileNo")
            txtMobileNo.Focus()
            Exit Sub
        End If
        CheckWhatsAppStatus()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Trim(txtMobileNo.Text).Length <> 10 Then
            MsgBox("Please Enter 10 Digits Of MobileNo")
            txtMobileNo.Focus()
            Exit Sub
        End If

        If Trim(txtMobileNo.Text) <> Trim(S_WhatsAppMobileNo) Then
            sql_query = "Update Settings SET SettingValue = " & Trim(txtMobileNo.Text) & " Where SettingName = 'WhatsApp: WhatsApp Mobile No' "
            obj.ExecuteScaler(sql_query)
            S_WhatsAppMobileNo = Trim(txtMobileNo.Text)
        End If

        ConnectWhatsApp()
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
                pbCode.BackgroundImage = Nothing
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