<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmStockStatement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmStockStatement))
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.SUMToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CountToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RemoveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtBarCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtItemCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtItemName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtHSNCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpStkConsider = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnSendEmail = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSendWhatsApp = New Guna.UI2.WinForms.Guna2Button()
        Me.btnprint = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExport = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem1, Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 70)
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SUMToolStripMenuItem, Me.CountToolStripMenuItem, Me.RemoveToolStripMenuItem})
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem1.Text = "Summary"
        '
        'SUMToolStripMenuItem
        '
        Me.SUMToolStripMenuItem.Name = "SUMToolStripMenuItem"
        Me.SUMToolStripMenuItem.Size = New System.Drawing.Size(127, 22)
        Me.SUMToolStripMenuItem.Text = "Sum"
        '
        'CountToolStripMenuItem
        '
        Me.CountToolStripMenuItem.Name = "CountToolStripMenuItem"
        Me.CountToolStripMenuItem.Size = New System.Drawing.Size(127, 22)
        Me.CountToolStripMenuItem.Text = "Count"
        '
        'RemoveToolStripMenuItem
        '
        Me.RemoveToolStripMenuItem.Name = "RemoveToolStripMenuItem"
        Me.RemoveToolStripMenuItem.Size = New System.Drawing.Size(127, 22)
        Me.RemoveToolStripMenuItem.Text = "Remove"
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(7, 77)
        Me.gcData.LookAndFeel.SkinName = "VS2010"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1100, 405)
        Me.gcData.TabIndex = 10
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.GroupPanel.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.GroupPanel.Options.UseFont = True
        Me.gvData.Appearance.GroupRow.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.GroupRow.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsBehavior.ReadOnly = True
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        '
        'dtpF_To
        '
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(56, 41)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.Size = New System.Drawing.Size(121, 23)
        Me.dtpF_To.TabIndex = 1
        '
        'dtpF_From
        '
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(56, 10)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.Size = New System.Drawing.Size(121, 23)
        Me.dtpF_From.TabIndex = 0
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(14, 44)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(21, 14)
        Me.Label17.TabIndex = 201
        Me.Label17.Text = "To"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(11, 13)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(38, 14)
        Me.Label16.TabIndex = 200
        Me.Label16.Text = "From"
        '
        'txtBarCode
        '
        Me.txtBarCode.BorderColor = System.Drawing.Color.Gray
        Me.txtBarCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBarCode.DefaultText = ""
        Me.txtBarCode.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtBarCode.ForeColor = System.Drawing.Color.Black
        Me.txtBarCode.IconLeft = CType(resources.GetObject("txtBarCode.IconLeft"), System.Drawing.Image)
        Me.txtBarCode.Location = New System.Drawing.Point(546, 40)
        Me.txtBarCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtBarCode.MaxLength = 50
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBarCode.PlaceholderText = "BarCode..."
        Me.txtBarCode.SelectedText = ""
        Me.txtBarCode.Size = New System.Drawing.Size(108, 24)
        Me.txtBarCode.TabIndex = 6
        Me.txtBarCode.TabStop = False
        '
        'txtItemCode
        '
        Me.txtItemCode.BorderColor = System.Drawing.Color.Gray
        Me.txtItemCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtItemCode.DefaultText = ""
        Me.txtItemCode.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtItemCode.ForeColor = System.Drawing.Color.Black
        Me.txtItemCode.IconLeft = CType(resources.GetObject("txtItemCode.IconLeft"), System.Drawing.Image)
        Me.txtItemCode.Location = New System.Drawing.Point(314, 40)
        Me.txtItemCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtItemCode.MaxLength = 50
        Me.txtItemCode.Name = "txtItemCode"
        Me.txtItemCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtItemCode.PlaceholderText = "Item Code..."
        Me.txtItemCode.SelectedText = ""
        Me.txtItemCode.Size = New System.Drawing.Size(109, 24)
        Me.txtItemCode.TabIndex = 4
        Me.txtItemCode.TabStop = False
        '
        'txtItemName
        '
        Me.txtItemName.BorderColor = System.Drawing.Color.Gray
        Me.txtItemName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtItemName.DefaultText = ""
        Me.txtItemName.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtItemName.ForeColor = System.Drawing.Color.Black
        Me.txtItemName.IconLeft = CType(resources.GetObject("txtItemName.IconLeft"), System.Drawing.Image)
        Me.txtItemName.Location = New System.Drawing.Point(314, 8)
        Me.txtItemName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtItemName.MaxLength = 50
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtItemName.PlaceholderText = "Item Name..."
        Me.txtItemName.SelectedText = ""
        Me.txtItemName.Size = New System.Drawing.Size(340, 25)
        Me.txtItemName.TabIndex = 3
        Me.txtItemName.TabStop = False
        '
        'txtHSNCode
        '
        Me.txtHSNCode.BorderColor = System.Drawing.Color.Gray
        Me.txtHSNCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtHSNCode.DefaultText = ""
        Me.txtHSNCode.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtHSNCode.ForeColor = System.Drawing.Color.Black
        Me.txtHSNCode.IconLeft = CType(resources.GetObject("txtHSNCode.IconLeft"), System.Drawing.Image)
        Me.txtHSNCode.Location = New System.Drawing.Point(429, 40)
        Me.txtHSNCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtHSNCode.MaxLength = 50
        Me.txtHSNCode.Name = "txtHSNCode"
        Me.txtHSNCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtHSNCode.PlaceholderText = "HSN Code..."
        Me.txtHSNCode.SelectedText = ""
        Me.txtHSNCode.Size = New System.Drawing.Size(109, 24)
        Me.txtHSNCode.TabIndex = 5
        Me.txtHSNCode.TabStop = False
        '
        'dtpStkConsider
        '
        Me.dtpStkConsider.CustomFormat = "dd/MM/yyyy"
        Me.dtpStkConsider.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpStkConsider.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpStkConsider.Location = New System.Drawing.Point(188, 41)
        Me.dtpStkConsider.Name = "dtpStkConsider"
        Me.dtpStkConsider.ShowCheckBox = True
        Me.dtpStkConsider.Size = New System.Drawing.Size(121, 23)
        Me.dtpStkConsider.TabIndex = 2
        Me.dtpStkConsider.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(188, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 14)
        Me.Label1.TabIndex = 207
        Me.Label1.Text = "Consider"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.btnSendEmail)
        Me.GroupBox1.Controls.Add(Me.btnSendWhatsApp)
        Me.GroupBox1.Controls.Add(Me.btnprint)
        Me.GroupBox1.Controls.Add(Me.btnExport)
        Me.GroupBox1.Controls.Add(Me.btnRefresh)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 0)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(1103, 72)
        Me.GroupBox1.TabIndex = 211
        Me.GroupBox1.TabStop = False
        '
        'btnSendEmail
        '
        Me.btnSendEmail.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSendEmail.BorderRadius = 2
        Me.btnSendEmail.BorderThickness = 1
        Me.btnSendEmail.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSendEmail.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSendEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSendEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSendEmail.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnSendEmail.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btnSendEmail.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSendEmail.ForeColor = System.Drawing.Color.Black
        Me.btnSendEmail.Image = CType(resources.GetObject("btnSendEmail.Image"), System.Drawing.Image)
        Me.btnSendEmail.Location = New System.Drawing.Point(656, 40)
        Me.btnSendEmail.Name = "btnSendEmail"
        Me.btnSendEmail.Size = New System.Drawing.Size(129, 24)
        Me.btnSendEmail.TabIndex = 157
        Me.btnSendEmail.Text = "Send &Email"
        '
        'btnSendWhatsApp
        '
        Me.btnSendWhatsApp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSendWhatsApp.BorderRadius = 2
        Me.btnSendWhatsApp.BorderThickness = 1
        Me.btnSendWhatsApp.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSendWhatsApp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSendWhatsApp.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSendWhatsApp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSendWhatsApp.FillColor = System.Drawing.Color.PowderBlue
        Me.btnSendWhatsApp.FocusedColor = System.Drawing.Color.SteelBlue
        Me.btnSendWhatsApp.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSendWhatsApp.ForeColor = System.Drawing.Color.Black
        Me.btnSendWhatsApp.Image = CType(resources.GetObject("btnSendWhatsApp.Image"), System.Drawing.Image)
        Me.btnSendWhatsApp.Location = New System.Drawing.Point(656, 8)
        Me.btnSendWhatsApp.Name = "btnSendWhatsApp"
        Me.btnSendWhatsApp.Size = New System.Drawing.Size(129, 25)
        Me.btnSendWhatsApp.TabIndex = 153
        Me.btnSendWhatsApp.Text = "Send &Whatsapp"
        '
        'btnprint
        '
        Me.btnprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnprint.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnprint.Appearance.Options.UseFont = True
        Me.btnprint.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnprint.ImageOptions.Image = CType(resources.GetObject("btnprint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnprint.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnprint.Location = New System.Drawing.Point(1024, 34)
        Me.btnprint.Name = "btnprint"
        Me.btnprint.Size = New System.Drawing.Size(70, 31)
        Me.btnprint.TabIndex = 156
        Me.btnprint.Text = "&Print"
        '
        'btnExport
        '
        Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExport.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.Appearance.Options.UseFont = True
        Me.btnExport.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnExport.ImageOptions.Image = CType(resources.GetObject("btnExport.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExport.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnExport.Location = New System.Drawing.Point(943, 34)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(75, 31)
        Me.btnExport.TabIndex = 155
        Me.btnExport.Text = "E&xport"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(851, 34)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(83, 31)
        Me.btnRefresh.TabIndex = 154
        Me.btnRefresh.Text = "Re&fresh"
        '
        'FrmStockStatement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1112, 493)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpStkConsider)
        Me.Controls.Add(Me.txtHSNCode)
        Me.Controls.Add(Me.txtItemName)
        Me.Controls.Add(Me.txtBarCode)
        Me.Controls.Add(Me.txtItemCode)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.dtpF_To)
        Me.Controls.Add(Me.dtpF_From)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.gcData)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "FrmStockStatement"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Stock Statement"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents SUMToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RemoveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtBarCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtItemCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtItemName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtHSNCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dtpStkConsider As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents CountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnSendEmail As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSendWhatsApp As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnprint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExport As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
End Class
