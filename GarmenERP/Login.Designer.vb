<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.Username = New System.Windows.Forms.Label()
        Me.txtdept = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.UpdateSoftwareToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateDatabaseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CMSFreeTrial = New System.Windows.Forms.ToolStripMenuItem()
        Me.CMSNewReg = New System.Windows.Forms.ToolStripMenuItem()
        Me.CMSAddNewPc = New System.Windows.Forms.ToolStripMenuItem()
        Me.RestoreDatabaseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtUserName = New System.Windows.Forms.TextBox()
        Me.txtpwd = New System.Windows.Forms.TextBox()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnLogin = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbdept = New DevExpress.XtraEditors.LookUpEdit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.cmbdept.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Username
        '
        Me.Username.AutoSize = True
        Me.Username.BackColor = System.Drawing.Color.Transparent
        Me.Username.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Username.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Username.Location = New System.Drawing.Point(29, 27)
        Me.Username.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Username.Name = "Username"
        Me.Username.Size = New System.Drawing.Size(87, 22)
        Me.Username.TabIndex = 0
        Me.Username.Text = "Username"
        '
        'txtdept
        '
        Me.txtdept.AutoSize = True
        Me.txtdept.BackColor = System.Drawing.Color.Transparent
        Me.txtdept.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold)
        Me.txtdept.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtdept.Location = New System.Drawing.Point(128, 312)
        Me.txtdept.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.txtdept.Name = "txtdept"
        Me.txtdept.Size = New System.Drawing.Size(63, 22)
        Me.txtdept.TabIndex = 7
        Me.txtdept.Text = "Branch"
        Me.txtdept.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UpdateSoftwareToolStripMenuItem, Me.UpdateDatabaseToolStripMenuItem, Me.UpdationToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(192, 76)
        '
        'UpdateSoftwareToolStripMenuItem
        '
        Me.UpdateSoftwareToolStripMenuItem.Name = "UpdateSoftwareToolStripMenuItem"
        Me.UpdateSoftwareToolStripMenuItem.Size = New System.Drawing.Size(191, 24)
        Me.UpdateSoftwareToolStripMenuItem.Text = "Update Software"
        '
        'UpdateDatabaseToolStripMenuItem
        '
        Me.UpdateDatabaseToolStripMenuItem.Name = "UpdateDatabaseToolStripMenuItem"
        Me.UpdateDatabaseToolStripMenuItem.Size = New System.Drawing.Size(191, 24)
        Me.UpdateDatabaseToolStripMenuItem.Text = "Update Database"
        '
        'UpdationToolStripMenuItem
        '
        Me.UpdationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CMSFreeTrial, Me.CMSNewReg, Me.CMSAddNewPc, Me.RestoreDatabaseToolStripMenuItem})
        Me.UpdationToolStripMenuItem.Name = "UpdationToolStripMenuItem"
        Me.UpdationToolStripMenuItem.Size = New System.Drawing.Size(191, 24)
        Me.UpdationToolStripMenuItem.Text = "Updation Version"
        '
        'CMSFreeTrial
        '
        Me.CMSFreeTrial.Name = "CMSFreeTrial"
        Me.CMSFreeTrial.Size = New System.Drawing.Size(221, 24)
        Me.CMSFreeTrial.Text = "7-Days Free Trial"
        '
        'CMSNewReg
        '
        Me.CMSNewReg.Name = "CMSNewReg"
        Me.CMSNewReg.Size = New System.Drawing.Size(221, 24)
        Me.CMSNewReg.Text = "New Registration"
        '
        'CMSAddNewPc
        '
        Me.CMSAddNewPc.Name = "CMSAddNewPc"
        Me.CMSAddNewPc.Size = New System.Drawing.Size(221, 24)
        Me.CMSAddNewPc.Text = "Add New-PC (Licence)"
        '
        'RestoreDatabaseToolStripMenuItem
        '
        Me.RestoreDatabaseToolStripMenuItem.Name = "RestoreDatabaseToolStripMenuItem"
        Me.RestoreDatabaseToolStripMenuItem.Size = New System.Drawing.Size(221, 24)
        Me.RestoreDatabaseToolStripMenuItem.Text = "Restore Database"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.BackColor = System.Drawing.Color.Transparent
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(757, -2)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(30, 30)
        Me.btnClose.TabIndex = 0
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Calibri", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label1.Location = New System.Drawing.Point(29, 91)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(90, 22)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Password  "
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel1.Controls.Add(Me.txtUserName)
        Me.Panel1.Controls.Add(Me.txtpwd)
        Me.Panel1.Controls.Add(Me.btnCancel)
        Me.Panel1.Controls.Add(Me.btnLogin)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Username)
        Me.Panel1.Location = New System.Drawing.Point(262, 163)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(266, 227)
        Me.Panel1.TabIndex = 0
        '
        'txtUserName
        '
        Me.txtUserName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUserName.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Location = New System.Drawing.Point(29, 53)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(192, 33)
        Me.txtUserName.TabIndex = 0
        '
        'txtpwd
        '
        Me.txtpwd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtpwd.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpwd.Location = New System.Drawing.Point(29, 117)
        Me.txtpwd.Name = "txtpwd"
        Me.txtpwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtpwd.Size = New System.Drawing.Size(192, 33)
        Me.txtpwd.TabIndex = 1
        Me.txtpwd.UseSystemPasswordChar = True
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCancel.Location = New System.Drawing.Point(136, 163)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(88, 40)
        Me.btnCancel.TabIndex = 3
        Me.btnCancel.TabStop = False
        Me.btnCancel.Text = "&Cancel"
        '
        'btnLogin
        '
        Me.btnLogin.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnLogin.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.Appearance.Options.UseFont = True
        Me.btnLogin.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnLogin.ImageOptions.Image = CType(resources.GetObject("btnLogin.ImageOptions.Image"), System.Drawing.Image)
        Me.btnLogin.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnLogin.Location = New System.Drawing.Point(29, 163)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(88, 40)
        Me.btnLogin.TabIndex = 2
        Me.btnLogin.Text = "&Login"
        '
        'cmbdept
        '
        Me.cmbdept.Cursor = System.Windows.Forms.Cursors.Default
        Me.cmbdept.EnterMoveNextControl = True
        Me.cmbdept.Location = New System.Drawing.Point(214, 310)
        Me.cmbdept.Name = "cmbdept"
        Me.cmbdept.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.cmbdept.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 14.0!, System.Drawing.FontStyle.Bold)
        Me.cmbdept.Properties.Appearance.Options.UseFont = True
        Me.cmbdept.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cmbdept.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbdept.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbdept.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbdept.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D
        SerializableAppearanceObject1.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SerializableAppearanceObject1.Options.UseFont = True
        SerializableAppearanceObject2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SerializableAppearanceObject2.Options.UseFont = True
        SerializableAppearanceObject3.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SerializableAppearanceObject3.Options.UseFont = True
        SerializableAppearanceObject4.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        SerializableAppearanceObject4.Options.UseFont = True
        Me.cmbdept.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, False, True, False, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing)})
        Me.cmbdept.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("BranchName", 5, "BranchName"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("BranchId", "BranchId", 20, DevExpress.Utils.FormatType.None, "", False, DevExpress.Utils.HorzAlignment.[Default]), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("IsOTP", "IsOTP", 20, DevExpress.Utils.FormatType.None, "", False, DevExpress.Utils.HorzAlignment.[Default])})
        Me.cmbdept.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbdept.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbdept.Properties.NullText = ""
        Me.cmbdept.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbdept.Size = New System.Drawing.Size(137, 32)
        Me.cmbdept.TabIndex = 3
        Me.cmbdept.TabStop = False
        Me.cmbdept.Visible = False
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(784, 467)
        Me.ContextMenuStrip = Me.ContextMenuStrip1
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.txtdept)
        Me.Controls.Add(Me.cmbdept)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cmbdept.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Username As Label
    Friend WithEvents txtdept As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents UpdationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CMSFreeTrial As ToolStripMenuItem
    Friend WithEvents CMSNewReg As ToolStripMenuItem
    Friend WithEvents CMSAddNewPc As ToolStripMenuItem
    Friend WithEvents btnClose As Button
    Friend WithEvents UpdateSoftwareToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateDatabaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RestoreDatabaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cmbdept As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnLogin As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtpwd As TextBox
End Class
