<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmHelpWhatsApp_Code
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmHelpWhatsApp_Code))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtMobileNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.lbl1 = New System.Windows.Forms.Label()
        Me.lbl2 = New System.Windows.Forms.Label()
        Me.lbl3 = New System.Windows.Forms.Label()
        Me.lbl4 = New System.Windows.Forms.Label()
        Me.lbl9 = New System.Windows.Forms.Label()
        Me.lbl8 = New System.Windows.Forms.Label()
        Me.lbl7 = New System.Windows.Forms.Label()
        Me.lbl6 = New System.Windows.Forms.Label()
        Me.lbl5 = New System.Windows.Forms.Label()
        Me.btnTestMessage = New DevExpress.XtraEditors.SimpleButton()
        Me.btnVerify = New Guna.UI2.WinForms.Guna2Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Name = "Label1"
        '
        'txtMobileNo
        '
        Me.txtMobileNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtMobileNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtMobileNo.BorderRadius = 3
        Me.txtMobileNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtMobileNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtMobileNo.DefaultText = ""
        resources.ApplyResources(Me.txtMobileNo, "txtMobileNo")
        Me.txtMobileNo.ForeColor = System.Drawing.Color.Black
        Me.txtMobileNo.MaxLength = 10
        Me.txtMobileNo.Name = "txtMobileNo"
        Me.txtMobileNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtMobileNo.PlaceholderText = "Enter Mobile No..."
        Me.txtMobileNo.SelectedText = ""
        '
        'lblGSTNo
        '
        resources.ApplyResources(Me.lblGSTNo, "lblGSTNo")
        Me.lblGSTNo.ForeColor = System.Drawing.Color.Black
        Me.lblGSTNo.Name = "lblGSTNo"
        '
        'lbl1
        '
        resources.ApplyResources(Me.lbl1, "lbl1")
        Me.lbl1.Name = "lbl1"
        '
        'lbl2
        '
        resources.ApplyResources(Me.lbl2, "lbl2")
        Me.lbl2.Name = "lbl2"
        '
        'lbl3
        '
        resources.ApplyResources(Me.lbl3, "lbl3")
        Me.lbl3.Name = "lbl3"
        '
        'lbl4
        '
        resources.ApplyResources(Me.lbl4, "lbl4")
        Me.lbl4.Name = "lbl4"
        '
        'lbl9
        '
        resources.ApplyResources(Me.lbl9, "lbl9")
        Me.lbl9.Name = "lbl9"
        '
        'lbl8
        '
        resources.ApplyResources(Me.lbl8, "lbl8")
        Me.lbl8.Name = "lbl8"
        '
        'lbl7
        '
        resources.ApplyResources(Me.lbl7, "lbl7")
        Me.lbl7.Name = "lbl7"
        '
        'lbl6
        '
        resources.ApplyResources(Me.lbl6, "lbl6")
        Me.lbl6.Name = "lbl6"
        '
        'lbl5
        '
        resources.ApplyResources(Me.lbl5, "lbl5")
        Me.lbl5.Name = "lbl5"
        '
        'btnTestMessage
        '
        Me.btnTestMessage.Appearance.Font = CType(resources.GetObject("btnTestMessage.Appearance.Font"), System.Drawing.Font)
        Me.btnTestMessage.Appearance.Options.UseFont = True
        Me.btnTestMessage.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnTestMessage.ImageOptions.Image = CType(resources.GetObject("btnTestMessage.ImageOptions.Image"), System.Drawing.Image)
        Me.btnTestMessage.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        resources.ApplyResources(Me.btnTestMessage, "btnTestMessage")
        Me.btnTestMessage.Name = "btnTestMessage"
        '
        'btnVerify
        '
        Me.btnVerify.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnVerify.BorderRadius = 2
        Me.btnVerify.BorderThickness = 1
        Me.btnVerify.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnVerify.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnVerify.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnVerify.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnVerify.FillColor = System.Drawing.Color.PowderBlue
        Me.btnVerify.FocusedColor = System.Drawing.Color.SteelBlue
        resources.ApplyResources(Me.btnVerify, "btnVerify")
        Me.btnVerify.ForeColor = System.Drawing.Color.Black
        Me.btnVerify.Image = CType(resources.GetObject("btnVerify.Image"), System.Drawing.Image)
        Me.btnVerify.Name = "btnVerify"
        '
        'lblStatus
        '
        resources.ApplyResources(Me.lblStatus, "lblStatus")
        Me.lblStatus.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblStatus.ForeColor = System.Drawing.Color.White
        Me.lblStatus.Name = "lblStatus"
        '
        'FrmHelpWhatsApp_Code
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lbl5)
        Me.Controls.Add(Me.btnTestMessage)
        Me.Controls.Add(Me.lbl9)
        Me.Controls.Add(Me.lbl8)
        Me.Controls.Add(Me.lbl7)
        Me.Controls.Add(Me.lbl6)
        Me.Controls.Add(Me.lbl4)
        Me.Controls.Add(Me.lbl3)
        Me.Controls.Add(Me.lbl2)
        Me.Controls.Add(Me.lbl1)
        Me.Controls.Add(Me.txtMobileNo)
        Me.Controls.Add(Me.lblGSTNo)
        Me.Controls.Add(Me.btnVerify)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmHelpWhatsApp_Code"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnVerify As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtMobileNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblGSTNo As Label
    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents lbl4 As Label
    Friend WithEvents lbl9 As Label
    Friend WithEvents lbl8 As Label
    Friend WithEvents lbl7 As Label
    Friend WithEvents lbl6 As Label
    Friend WithEvents btnTestMessage As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl5 As Label
    Friend WithEvents lblStatus As Label
End Class
