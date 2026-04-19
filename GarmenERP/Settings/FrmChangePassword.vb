Imports GarmentERP.Admisson.ms
Imports DevExpress.XtraEditors

Public Class FrmChangePassword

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

#Region "Methods"
    Public Function getOldPassword()
        sql_query = "select userpwd from UserMaster where UserId = '" & loggedUserId & "'"
        Oldpwd = obj.ExecuteScaler(sql_query)
    End Function
#End Region

#Region "Funcation"
    Private Sub txtOldPassword_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOldPassword.GotFocus, txtNewPwd.GotFocus, txtConfirmPwd.GotFocus
        sender.BackColor = Color.White
    End Sub

    Private Sub txtOldPassword_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtOldPassword.LostFocus, txtNewPwd.LostFocus, txtConfirmPwd.LostFocus
        sender.BackColor = Color.Bisque
    End Sub

    Private Sub btnCansel_Click(sender As Object, e As EventArgs) Handles btnCansel.Click
        txtOldPassword.Text = ""
        txtNewPwd.Text = ""
        txtConfirmPwd.Text = ""
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        getOldPassword()
        If txtOldPassword.Text <> Oldpwd Then
            XtraMessageBox.Show("Old Password Invalid", "", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If

        If txtConfirmPwd.Text <> txtNewPwd.Text Then
            XtraMessageBox.Show("Password Mismatch", "Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtConfirmPwd.Clear()
            txtNewPwd.Clear()
            txtNewPwd.Focus()
            Exit Sub
        End If

        If txtOldPassword.Text = Oldpwd Then
            sql_query = "update UserMaster set userpwd='" & txtConfirmPwd.Text & "' Where UserId = '" & loggedUserId & "'"
            obj.ExecuteScaler(sql_query)
            XtraMessageBox.Show("Password Changed Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnCansel.PerformClick()
        End If

    End Sub

    Private Sub txtConfirmPwd_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtOldPassword.KeyPress, txtNewPwd.KeyPress, txtConfirmPwd.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send("{Tab}")
        End If
    End Sub

    Private Sub txtNewPwd_GotFocus(sender As Object, e As EventArgs) Handles txtOldPassword.GotFocus, txtNewPwd.GotFocus, txtConfirmPwd.GotFocus
        sender.BackColor = Color.PaleGreen
        sender.ForeColor = Color.Black
    End Sub

    Private Sub txtNewPwd_Leave(sender As Object, e As EventArgs) Handles txtOldPassword.Leave, txtNewPwd.Leave, txtConfirmPwd.Leave
        sender.Forecolor = Color.Black
        sender.BackColor = Color.FromArgb(255, 224, 192)
    End Sub

    Private Sub FrmChangePassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.VertSlide  ' You can use different types like VertSlide, Fade, etc.
        Guna2Transition1.MaxAnimationTime = 400
        Guna2Transition1.ShowSync(Me)
        txtOldPassword.Focus()
    End Sub

    Private Sub FrmChangePassword_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        txtOldPassword.Text = ""
        txtNewPwd.Text = ""
        txtConfirmPwd.Text = ""
    End Sub

    Private Sub Chkshowpwd_CheckedChanged(sender As Object, e As EventArgs) Handles Chkshowpwd.CheckedChanged
        If Chkshowpwd.Checked = True Then
            txtOldPassword.UseSystemPasswordChar = False
            txtNewPwd.UseSystemPasswordChar = False
            txtConfirmPwd.UseSystemPasswordChar = False
        Else
            txtOldPassword.UseSystemPasswordChar = True
            txtNewPwd.UseSystemPasswordChar = True
            txtConfirmPwd.UseSystemPasswordChar = True
        End If
    End Sub


#End Region

End Class