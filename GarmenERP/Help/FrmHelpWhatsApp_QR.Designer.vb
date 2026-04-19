<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHelpWhatsApp_QR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmHelpWhatsApp_QR))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtMobileNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.btnTestMessage = New DevExpress.XtraEditors.SimpleButton()
        Me.btnVerify = New Guna.UI2.WinForms.Guna2Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.pbCode = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTime = New System.Windows.Forms.Label()
        CType(Me.pbCode, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.ForeColor = System.Drawing.Color.Red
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
        'pbCode
        '
        resources.ApplyResources(Me.pbCode, "pbCode")
        Me.pbCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbCode.Name = "pbCode"
        Me.pbCode.TabStop = False
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Name = "Label2"
        '
        'lblTime
        '
        resources.ApplyResources(Me.lblTime, "lblTime")
        Me.lblTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblTime.Name = "lblTime"
        '
        'FrmHelpWhatsApp_QR
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.pbCode)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnTestMessage)
        Me.Controls.Add(Me.txtMobileNo)
        Me.Controls.Add(Me.lblGSTNo)
        Me.Controls.Add(Me.btnVerify)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmHelpWhatsApp_QR"
        CType(Me.pbCode, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnVerify As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtMobileNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblGSTNo As Label
    Friend WithEvents btnTestMessage As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblStatus As Label
    Friend WithEvents pbCode As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTime As Label
End Class
