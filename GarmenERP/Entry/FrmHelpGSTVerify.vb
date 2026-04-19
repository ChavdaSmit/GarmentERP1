Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen
Imports Guna.UI2.WinForms

Public Class FrmHelpGSTVerify

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmCashBank
    'Date:29/01/2024
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Trim(txtGSTNo.Text.Length) <> 15 Then
            XtraMessageBox.Show("Please Enter 15 digits Of GSTINNO", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtGSTNo.BorderColor = Color.Red
            txtGSTNo.Focus()
        Else
            SplashScreenManager.CloseForm(False)
            SplashScreenManager.ShowForm(GetType(WaitForm1))
            SplashScreenManager.Default.SetWaitFormDescription("Check GSTNo Status")
            GstDetails = FetchGSTDetails_Official(Trim(txtGSTNo.Text))
        End If
    End Sub

    Private Sub txtGSTNo_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles txtGSTNo.Validating
        If txtGSTNo.Text.Length = 15 Then
            txtGSTNo.BorderColor = Color.Green
            lblmsg.Text = ""
        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtcapCode.Text.Length <= 0 Then
            XtraMessageBox.Show("Please Enter ValidCapchat", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtcapCode.BorderColor = Color.Red
            txtcapCode.Focus()
        Else
            isCaptchaEntered = True
        End If
    End Sub

    Private Sub FrmHelpGSTVerify_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        txtGSTNo.ReadOnly = False
        txtGSTNo.Text = ""
        Load()
    End Sub


#End Region

#Region "Method"
    Public Sub Load()
        lblmsg.Text = ""
        txtcapCode.Clear()
        txtcapCode.BorderColor = Color.DarkGray
        btnFetchData.Visible = False
        Pbcapture.Image = Nothing
        txtcapCode.ReadOnly = True
        txtGSTNo.ReadOnly = False
    End Sub

    Private Sub btnFetchData_Click(sender As Object, e As EventArgs) Handles btnFetchData.Click
        If lblmsg.Text.Contains("Invalid") = False Then
            FrmCustomerMaster.FillGstDetail()
            FrmBranchMaster.FillGstDetail()
            Me.Close()
        End If
        'If GstDetails("GstStatus") = "Active" Then
        '    FrmCustomerMaster.txtFax.Text = "Active"
        'Else
        '    FrmCustomerMaster.txtFax.Text = "Non-Active"
        'End If
        'FrmCustomerMaster.txtLedgerName.Text = Trim(GstDetails("BusinessName"))
        'FrmCustomerMaster.txtGSTNo.Text = Trim(txtGSTNo.Text)
        'Dim Address As String() = GstDetails("Address").Split(","c)
        'FrmCustomerMaster.txtAdd1.Text = Trim(Address(0) & "," & Address(1))
        'FrmCustomerMaster.txtAdd2.Text = Trim(Address(2) & "," & Address(3))
        'FrmCustomerMaster.cmbstate.Text = GstDetails("State")
        'FrmCustomerMaster.cmbcity.Text = Trim(Address(Address.Length - 3))
        'FrmCustomerMaster.txtPincode.Text = Trim(Address(Address.Length - 1))
        'FrmCustomerMaster.txtPANNo.Text = txtGSTNo.Text.Substring(2, 10)
        '' FrmCustomerMaster.cmbcity.Text = GstDetails("Zone")
        'FrmCustomerMaster.cmbcountry.Text = "INDIA"
    End Sub

    Private Sub lblmsg_TextChanged(sender As Object, e As EventArgs) Handles lblmsg.TextChanged
        If lblmsg.Text.Contains("Invalid") = False Then
            btnFetchData.Visible = True
        Else
            btnFetchData.Visible = False
        End If
    End Sub

    Private Sub btnSubmit_GotFocus(sender As Object, e As EventArgs) Handles btnSubmit.GotFocus
        btnSubmit.FillColor = Color.PowderBlue
    End Sub

    Private Sub btnFetchData_GotFocus(sender As Object, e As EventArgs) Handles btnFetchData.GotFocus
        btnFetchData.FillColor = Color.PowderBlue
    End Sub

    Private Sub btnSubmit_lostFocus(sender As Object, e As EventArgs) Handles btnSubmit.GotFocus
        btnSubmit.FillColor = Color.FromArgb(33, 42, 57)
    End Sub

    Private Sub btnFetchData_LostFocus(sender As Object, e As EventArgs) Handles btnFetchData.LostFocus
        btnFetchData.FillColor = Color.FromArgb(33, 42, 57)
    End Sub

    Private Sub FrmHelpGSTVerify_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.Transparent  ' You can use different types like VertSlide, Fade, etc.
        Guna2Transition1.MaxAnimationTime = 500
        Guna2Transition1.ShowSync(Me)
        Load()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub



#End Region

End Class