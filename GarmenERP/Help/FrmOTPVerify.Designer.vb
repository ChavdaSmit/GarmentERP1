<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmOTPVerify
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmOTPVerify))
        Me.txtOTP1 = New System.Windows.Forms.TextBox()
        Me.txtOTP2 = New System.Windows.Forms.TextBox()
        Me.txtOTP4 = New System.Windows.Forms.TextBox()
        Me.txtOTP3 = New System.Windows.Forms.TextBox()
        Me.lblotptext = New System.Windows.Forms.Label()
        Me.btnResend = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSubmit = New DevExpress.XtraEditors.SimpleButton()
        Me.SuspendLayout()
        '
        'txtOTP1
        '
        Me.txtOTP1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.txtOTP1.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txtOTP1.Location = New System.Drawing.Point(22, 37)
        Me.txtOTP1.Margin = New System.Windows.Forms.Padding(2)
        Me.txtOTP1.MaxLength = 1
        Me.txtOTP1.Multiline = True
        Me.txtOTP1.Name = "txtOTP1"
        Me.txtOTP1.Size = New System.Drawing.Size(48, 32)
        Me.txtOTP1.TabIndex = 0
        Me.txtOTP1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP2
        '
        Me.txtOTP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.txtOTP2.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txtOTP2.Location = New System.Drawing.Point(80, 37)
        Me.txtOTP2.Margin = New System.Windows.Forms.Padding(2)
        Me.txtOTP2.MaxLength = 1
        Me.txtOTP2.Multiline = True
        Me.txtOTP2.Name = "txtOTP2"
        Me.txtOTP2.Size = New System.Drawing.Size(48, 32)
        Me.txtOTP2.TabIndex = 1
        Me.txtOTP2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP4
        '
        Me.txtOTP4.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.txtOTP4.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txtOTP4.Location = New System.Drawing.Point(189, 37)
        Me.txtOTP4.Margin = New System.Windows.Forms.Padding(2)
        Me.txtOTP4.MaxLength = 1
        Me.txtOTP4.Multiline = True
        Me.txtOTP4.Name = "txtOTP4"
        Me.txtOTP4.Size = New System.Drawing.Size(48, 32)
        Me.txtOTP4.TabIndex = 3
        Me.txtOTP4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtOTP3
        '
        Me.txtOTP3.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!)
        Me.txtOTP3.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txtOTP3.Location = New System.Drawing.Point(133, 37)
        Me.txtOTP3.Margin = New System.Windows.Forms.Padding(2)
        Me.txtOTP3.MaxLength = 1
        Me.txtOTP3.Multiline = True
        Me.txtOTP3.Name = "txtOTP3"
        Me.txtOTP3.Size = New System.Drawing.Size(48, 32)
        Me.txtOTP3.TabIndex = 2
        Me.txtOTP3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblotptext
        '
        Me.lblotptext.AutoSize = True
        Me.lblotptext.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblotptext.ForeColor = System.Drawing.Color.Green
        Me.lblotptext.Location = New System.Drawing.Point(22, 6)
        Me.lblotptext.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblotptext.Name = "lblotptext"
        Me.lblotptext.Size = New System.Drawing.Size(139, 14)
        Me.lblotptext.TabIndex = 4
        Me.lblotptext.Text = "Please Collect OTP Email :-"
        '
        'btnResend
        '
        Me.btnResend.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnResend.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnResend.Appearance.Options.UseFont = True
        Me.btnResend.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnResend.ImageOptions.Image = CType(resources.GetObject("btnResend.ImageOptions.Image"), System.Drawing.Image)
        Me.btnResend.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnResend.Location = New System.Drawing.Point(138, 76)
        Me.btnResend.Name = "btnResend"
        Me.btnResend.Size = New System.Drawing.Size(88, 33)
        Me.btnResend.TabIndex = 5
        Me.btnResend.Text = "&Re-Send"
        '
        'btnSubmit
        '
        Me.btnSubmit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSubmit.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSubmit.Appearance.Options.UseFont = True
        Me.btnSubmit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnSubmit.ImageOptions.Image = CType(resources.GetObject("btnSubmit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSubmit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSubmit.Location = New System.Drawing.Point(35, 76)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(88, 33)
        Me.btnSubmit.TabIndex = 4
        Me.btnSubmit.Text = "&Submit"
        '
        'FrmOTPVerify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(263, 118)
        Me.Controls.Add(Me.btnResend)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.lblotptext)
        Me.Controls.Add(Me.txtOTP4)
        Me.Controls.Add(Me.txtOTP3)
        Me.Controls.Add(Me.txtOTP2)
        Me.Controls.Add(Me.txtOTP1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmOTPVerify"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "OTP Verify"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtOTP1 As TextBox
    Friend WithEvents txtOTP2 As TextBox
    Friend WithEvents txtOTP4 As TextBox
    Friend WithEvents txtOTP3 As TextBox
    Friend WithEvents lblotptext As Label
    Friend WithEvents btnResend As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSubmit As DevExpress.XtraEditors.SimpleButton
End Class
