Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen
Imports Guna.UI2.WinForms

Public Class FrmHelpUPI

#Region "Comments"
    'Name:BillingSoft
    'Created By:Smit
    'Form:FrmUPI
    'Date:11/01/2025
#End Region

#Region "Declartion"

    Dim obj As New AMSConnClass
    Dim sql_query As String
    Dim ds As New Data.DataSet
    Dim edit_ins As Integer = 0
#End Region


#Region "Method"
    Public Sub Insert()

        obj.Prepare("SP_InsertLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@InsCode", DType.int, Val(0), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsLedgerTId", DType.int, 7, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress1", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsAddress2", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCity", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPinCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsState", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountry", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsFaxNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsEMail", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCustType", DType.nvarchar, "Bank", ParaDirection.input, True)
        obj.AddCmdParameter("@InsMobileNo2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBeneficiaryName", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcType", DType.nvarchar, "UPI", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAcNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsIFSCCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsMICRCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsBankAddress", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactPerson", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcContactNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsAcEmailId", DType.varchar, Trim(txtUPIId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@InsTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsGSTNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsPANNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsTaxation", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@InsProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@InsBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsCId", DType.int, S_CId, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Name", DType.varchar, My.Computer.Name, ParaDirection.input, True)
        obj.AddCmdParameter("@InsSys_Time", DType.DateTime, Date.Now.ToString(S_DTMforSP & " HH:mm:ss tt"), ParaDirection.input, True)
        obj.AddCmdParameter("@InsCurrUsr", DType.nvarchar, loggedUser, ParaDirection.input, True)
        obj.AddCmdParameter("@InsIsActive", DType.Bit, "True", ParaDirection.input, True)
        obj.AddCmdParameter("@InsCountryCode", DType.varchar, "+91", ParaDirection.input, True)
        obj.ExecuteCommand()
    End Sub

    Public Sub edit()
        obj.Prepare("SP_UpdateLedgerMaster", SpType.StoredProcedure)
        obj.AddCmdParameter("@UpCode", DType.int, Val(0), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerTId", DType.int, 7, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress1", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpAddress2", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCity", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPinCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpState", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpCountry", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPhoneNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpFaxNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpEMail", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBirthDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpAnniDate", DType.DateTime, DBNull.Value, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCustType", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMobileNo2", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBeneficiaryName", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcType", DType.nvarchar, "Bank", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAcNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpIFSCCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpMICRCode", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankName", DType.nvarchar, Trim(txtBankName.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBankAddress", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactPerson", DType.nvarchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcContactNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpAcEmailId", DType.varchar, Trim(txtUPIId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpTranSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPromoSMS", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpGSTNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpPANNo", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpTaxation", DType.varchar, "", ParaDirection.input, True)
        obj.AddCmdParameter("@UpProcessId", DType.int, 0, ParaDirection.input, True)
        obj.AddCmdParameter("@UpIsActive", DType.int, 1, ParaDirection.input, True)
        obj.AddCmdParameter("@UpLedgerId", DType.int, Val(lblLedgerId.Text), ParaDirection.input, True)
        obj.AddCmdParameter("@UpBranchId", DType.int, S_BranchId, ParaDirection.input, True)
        obj.AddCmdParameter("@UpCId", DType.int, S_CId, ParaDirection.input, True)
        obj.ExecuteCommand()

    End Sub

#End Region

#Region "Event"
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtBankName.Text = "" Then
            XtraMessageBox.Show("Please Enter Bank Name", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtBankName.BorderColor = Color.Red
            txtBankName.Focus()
            Exit Sub
        End If

        If txtUPIId.Text = "" Then
            XtraMessageBox.Show("Please Enter UPIId", S_MCaption, MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtUPIId.BorderColor = Color.Red
            txtUPIId.Focus()
            Exit Sub
        End If

        If edit_ins = 1 Then
            insert()
        Else
            Edit()
        End If
        Me.Close()
    End Sub

    Private Sub FrmHelpGSTVerify_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        txtBankName.ReadOnly = False
        txtUPIId.Text = ""
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub FrmHelpUPI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtBankName.Focus()
    End Sub

    Private Sub txtUPIId_Leave(sender As Object, e As EventArgs) Handles txtUPIId.Leave, txtBankName.Leave
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.White
        txt.ForeColor = Color.Black
    End Sub

    Private Sub txtUPIId_GotFocus(sender As Object, e As EventArgs) Handles txtUPIId.GotFocus, txtBankName.GotFocus
        Dim txt As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        txt.FillColor = Color.PaleGreen
        txt.ForeColor = Color.Black
    End Sub

    Private Sub btnSubmit_GotFocus(sender As Object, e As EventArgs) Handles btnSubmit.GotFocus, btnClose.GotFocus
        Dim btn As Guna.UI2.WinForms.Guna2Button = TryCast(sender, Guna.UI2.WinForms.Guna2Button)
        btn.BorderThickness = 2
        btn.BorderColor = Color.Green
    End Sub

    Private Sub btnSubmit_Leave(sender As Object, e As EventArgs) Handles btnSubmit.Leave, btnClose.Leave
        Dim btn As Guna.UI2.WinForms.Guna2Button = TryCast(sender, Guna.UI2.WinForms.Guna2Button)
        btn.BorderThickness = 1
        btn.BorderColor = Color.Black
    End Sub

    Private Sub FrmHelpUPI_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtBankName.Text = ""
        txtUPIId.Text = ""
        ds.Clear()
        sql_query = "Select * From View_LedgerMaster Where LedgerTId in (7,8) And BankAcType = 'UPI' And BranchId= " & S_BranchId
        obj.LoadData(sql_query, ds)

        If ds.Tables(0).Rows.Count = 1 Then
            txtBankName.Text = ds.Tables(0).Rows(0)("LedgerName")
            txtUPIId.Text = ds.Tables(0).Rows(0)("AcEmailId")
            lblLedgerId.Text = ds.Tables(0).Rows(0)("LedgerId")
            edit_ins = 0
        Else
            edit_ins = 1
        End If
    End Sub

    Private Sub txtBankName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUPIId.KeyPress, txtBankName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

#End Region

End Class