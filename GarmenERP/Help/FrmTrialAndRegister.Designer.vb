<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTrialAndRegister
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTrialAndRegister))
        Me.dtpAddDays = New System.Windows.Forms.DateTimePicker()
        Me.lblClientId = New System.Windows.Forms.Label()
        Me.cmbSoftType = New System.Windows.Forms.ComboBox()
        Me.CMS = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddDaysToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Guna2CustomGradientPanel2 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnTrial = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpExipreDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.txtBusinessName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtMobileNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtClientName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblFormName = New System.Windows.Forms.Label()
        Me.Guna2CustomGradientPanel1 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CMS.SuspendLayout()
        Me.Guna2CustomGradientPanel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2CustomGradientPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dtpAddDays
        '
        Me.dtpAddDays.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpAddDays.CustomFormat = "dd/MM/yyyy"
        Me.dtpAddDays.Enabled = False
        Me.dtpAddDays.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpAddDays.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpAddDays.Location = New System.Drawing.Point(421, 326)
        Me.dtpAddDays.Name = "dtpAddDays"
        Me.dtpAddDays.ShowCheckBox = True
        Me.dtpAddDays.Size = New System.Drawing.Size(146, 27)
        Me.dtpAddDays.TabIndex = 7
        Me.dtpAddDays.TabStop = False
        Me.dtpAddDays.Visible = False
        '
        'lblClientId
        '
        Me.lblClientId.AutoSize = True
        Me.lblClientId.BackColor = System.Drawing.Color.DimGray
        Me.lblClientId.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblClientId.Location = New System.Drawing.Point(252, 45)
        Me.lblClientId.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblClientId.Name = "lblClientId"
        Me.lblClientId.Size = New System.Drawing.Size(52, 13)
        Me.lblClientId.TabIndex = 306
        Me.lblClientId.Text = "lblClientId"
        Me.lblClientId.Visible = False
        '
        'cmbSoftType
        '
        Me.cmbSoftType.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbSoftType.ContextMenuStrip = Me.CMS
        Me.cmbSoftType.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.cmbSoftType.FormattingEnabled = True
        Me.cmbSoftType.Items.AddRange(New Object() {"DEMO", "PURCHASE"})
        Me.cmbSoftType.Location = New System.Drawing.Point(572, 326)
        Me.cmbSoftType.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbSoftType.Name = "cmbSoftType"
        Me.cmbSoftType.Size = New System.Drawing.Size(90, 25)
        Me.cmbSoftType.TabIndex = 8
        '
        'CMS
        '
        Me.CMS.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMS.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMS.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddDaysToolStripMenuItem})
        Me.CMS.Name = "ContextMenuStrip1"
        Me.CMS.Size = New System.Drawing.Size(134, 26)
        '
        'AddDaysToolStripMenuItem
        '
        Me.AddDaysToolStripMenuItem.Name = "AddDaysToolStripMenuItem"
        Me.AddDaysToolStripMenuItem.Size = New System.Drawing.Size(133, 22)
        Me.AddDaysToolStripMenuItem.Text = "Add Days"
        '
        'Label5
        '
        Me.Label5.AccessibleRole = System.Windows.Forms.AccessibleRole.Cursor
        Me.Label5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.ContextMenuStrip = Me.CMS
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(572, 307)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 17)
        Me.Label5.TabIndex = 305
        Me.Label5.Text = "Software Type"
        Me.Label5.Visible = False
        '
        'Guna2CustomGradientPanel2
        '
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.dtpAddDays)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.PictureBox2)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.lblClientId)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.cmbSoftType)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.Label5)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.btnTrial)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.Label3)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.Label4)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.dtpExipreDate)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.dtpStartDate)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.txtBusinessName)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.txtEmail)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.txtMobileNo)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.txtClientName)
        Me.Guna2CustomGradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Guna2CustomGradientPanel2.Location = New System.Drawing.Point(-1, 47)
        Me.Guna2CustomGradientPanel2.Name = "Guna2CustomGradientPanel2"
        Me.Guna2CustomGradientPanel2.Size = New System.Drawing.Size(686, 364)
        Me.Guna2CustomGradientPanel2.TabIndex = 315
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.InitialImage = CType(resources.GetObject("PictureBox2.InitialImage"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(0, 267)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(181, 94)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 288
        Me.PictureBox2.TabStop = False
        '
        'btnTrial
        '
        Me.btnTrial.BackColor = System.Drawing.Color.Transparent
        Me.btnTrial.BorderRadius = 4
        Me.btnTrial.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnTrial.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnTrial.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTrial.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTrial.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnTrial.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnTrial.ForeColor = System.Drawing.Color.White
        Me.btnTrial.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnTrial.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnTrial.Location = New System.Drawing.Point(254, 172)
        Me.btnTrial.Name = "btnTrial"
        Me.btnTrial.Size = New System.Drawing.Size(176, 41)
        Me.btnTrial.TabIndex = 6
        Me.btnTrial.Text = "Get 7-Days Free DEMO"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(317, 125)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(95, 18)
        Me.Label3.TabIndex = 303
        Me.Label3.Text = "Expire Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(70, 125)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 18)
        Me.Label4.TabIndex = 302
        Me.Label4.Text = "Start Date"
        '
        'dtpExipreDate
        '
        Me.dtpExipreDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpExipreDate.Enabled = False
        Me.dtpExipreDate.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpExipreDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpExipreDate.Location = New System.Drawing.Point(418, 121)
        Me.dtpExipreDate.Name = "dtpExipreDate"
        Me.dtpExipreDate.ShowCheckBox = True
        Me.dtpExipreDate.Size = New System.Drawing.Size(146, 27)
        Me.dtpExipreDate.TabIndex = 5
        Me.dtpExipreDate.TabStop = False
        '
        'dtpStartDate
        '
        Me.dtpStartDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpStartDate.Enabled = False
        Me.dtpStartDate.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStartDate.Location = New System.Drawing.Point(160, 121)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.ShowCheckBox = True
        Me.dtpStartDate.Size = New System.Drawing.Size(146, 27)
        Me.dtpStartDate.TabIndex = 4
        '
        'txtBusinessName
        '
        Me.txtBusinessName.BackColor = System.Drawing.Color.Transparent
        Me.txtBusinessName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtBusinessName.BorderRadius = 3
        Me.txtBusinessName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBusinessName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBusinessName.DefaultText = ""
        Me.txtBusinessName.Font = New System.Drawing.Font("Verdana", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBusinessName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtBusinessName.Location = New System.Drawing.Point(336, 37)
        Me.txtBusinessName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBusinessName.MaxLength = 50
        Me.txtBusinessName.Name = "txtBusinessName"
        Me.txtBusinessName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBusinessName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtBusinessName.PlaceholderText = "Enter Your Business Name..."
        Me.txtBusinessName.SelectedText = ""
        Me.txtBusinessName.Size = New System.Drawing.Size(259, 29)
        Me.txtBusinessName.TabIndex = 1
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Transparent
        Me.txtEmail.BorderColor = System.Drawing.Color.DarkGray
        Me.txtEmail.BorderRadius = 3
        Me.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEmail.DefaultText = ""
        Me.txtEmail.Font = New System.Drawing.Font("Verdana", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtEmail.Location = New System.Drawing.Point(70, 76)
        Me.txtEmail.Margin = New System.Windows.Forms.Padding(4)
        Me.txtEmail.MaxLength = 50
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtEmail.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtEmail.PlaceholderText = "Enter Your Email..."
        Me.txtEmail.SelectedText = ""
        Me.txtEmail.Size = New System.Drawing.Size(259, 29)
        Me.txtEmail.TabIndex = 2
        '
        'txtMobileNo
        '
        Me.txtMobileNo.BackColor = System.Drawing.Color.Transparent
        Me.txtMobileNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtMobileNo.BorderRadius = 3
        Me.txtMobileNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtMobileNo.DefaultText = ""
        Me.txtMobileNo.Font = New System.Drawing.Font("Verdana", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMobileNo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtMobileNo.Location = New System.Drawing.Point(335, 76)
        Me.txtMobileNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtMobileNo.MaxLength = 10
        Me.txtMobileNo.Name = "txtMobileNo"
        Me.txtMobileNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtMobileNo.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtMobileNo.PlaceholderText = "Enter Your PhoneNo..."
        Me.txtMobileNo.SelectedText = ""
        Me.txtMobileNo.Size = New System.Drawing.Size(259, 29)
        Me.txtMobileNo.TabIndex = 3
        '
        'txtClientName
        '
        Me.txtClientName.BackColor = System.Drawing.Color.Transparent
        Me.txtClientName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtClientName.BorderRadius = 3
        Me.txtClientName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtClientName.DefaultText = ""
        Me.txtClientName.Font = New System.Drawing.Font("Verdana", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtClientName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtClientName.Location = New System.Drawing.Point(70, 37)
        Me.txtClientName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtClientName.MaxLength = 50
        Me.txtClientName.Name = "txtClientName"
        Me.txtClientName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtClientName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtClientName.PlaceholderText = "Enter Your Name..."
        Me.txtClientName.SelectedText = ""
        Me.txtClientName.Size = New System.Drawing.Size(259, 29)
        Me.txtClientName.TabIndex = 0
        '
        'lblFormName
        '
        Me.lblFormName.AutoSize = True
        Me.lblFormName.BackColor = System.Drawing.Color.Transparent
        Me.lblFormName.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFormName.ForeColor = System.Drawing.Color.Black
        Me.lblFormName.Location = New System.Drawing.Point(13, 10)
        Me.lblFormName.Name = "lblFormName"
        Me.lblFormName.Size = New System.Drawing.Size(641, 25)
        Me.lblFormName.TabIndex = 297
        Me.lblFormName.Text = "-------------------- Trial Registraction --------------------"
        '
        'Guna2CustomGradientPanel1
        '
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.btnClose)
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.lblFormName)
        Me.Guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Guna2CustomGradientPanel1.Location = New System.Drawing.Point(-1, -1)
        Me.Guna2CustomGradientPanel1.Name = "Guna2CustomGradientPanel1"
        Me.Guna2CustomGradientPanel1.Size = New System.Drawing.Size(686, 48)
        Me.Guna2CustomGradientPanel1.TabIndex = 314
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Transparent
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(656, 0)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(30, 40)
        Me.btnClose.TabIndex = 308
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(66, 272)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 18)
        Me.Label1.TabIndex = 313
        Me.Label1.Text = "Start Date"
        '
        'FrmTrialAndRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(685, 412)
        Me.Controls.Add(Me.Guna2CustomGradientPanel2)
        Me.Controls.Add(Me.Guna2CustomGradientPanel1)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmTrialAndRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Trial & Register"
        Me.CMS.ResumeLayout(False)
        Me.Guna2CustomGradientPanel2.ResumeLayout(False)
        Me.Guna2CustomGradientPanel2.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2CustomGradientPanel1.ResumeLayout(False)
        Me.Guna2CustomGradientPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dtpAddDays As DateTimePicker
    Friend WithEvents lblClientId As Label
    Friend WithEvents cmbSoftType As ComboBox
    Friend WithEvents CMS As ContextMenuStrip
    Friend WithEvents AddDaysToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label5 As Label
    Friend WithEvents Guna2CustomGradientPanel2 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents btnTrial As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpExipreDate As DateTimePicker
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents txtBusinessName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtMobileNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtClientName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblFormName As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Guna2CustomGradientPanel1 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnClose As Button
End Class
