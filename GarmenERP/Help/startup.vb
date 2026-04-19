Imports System.Data.SqlClient
Imports System.IO

Public NotInheritable Class startup
    Private Sub startup_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Me.Visible = False

        Try
            'Dim Conn As String
            'Dim lines() As String = File.ReadAllLines(Application.StartupPath & "/Conpath.ini")
            'Conn = lines(0)
            'If Conn.Contains("Encrypt") = True Then
            '    Conn = Conn.Replace("Encrypt", "Pwd=BLS@.2025") '"Pwd=Land@.786"
            'End If
            'Dim con1 As New SqlConnection(Conn)
            'con1.Open()
            'con1.Close()
            LoadClientDetail()

            Select Case S_SoftType
                Case "DEMO"
                    If S_SoftDays < 0 Then 'If Demo Version Expire > Register For CUSTOMER
                        S_CallingOTPVerify = "Purchase Register"
                        FrmTrialAndRegister.ShowDialog()
                    Else
                        Login.Show()
                    End If
                    Exit Select
                Case "PURCHASE" 'AMC Expire > Renew AMC
                    If S_SoftDays < 0 Then
                        S_CallingOTPVerify = "ReNewlicense"
                        FrmTrialAndRegister.ShowDialog()
                    Else
                        Login.Show()
                    End If
                    Exit Select
                Case Else
                    'Register For DEMO
                    Me.Visible = False
                    S_CallingOTPVerify = "Demo Register"
                    FrmTrialAndRegister.ShowDialog()
                    Exit Select
            End Select
            Me.Hide()
        Catch ex As Exception
            MsgBox("SQL Connection Error" & ex.Message, MsgBoxStyle.Information, "Help")
            Process.Start(Application.StartupPath & "/Conpath.ini")
            Me.Close()
        End Try

        Me.Visible = False
    End Sub
End Class
