<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGSTReport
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGSTReport))
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SummaryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SumToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CountToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RemoveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSendEmail = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSendWhatsApp = New Guna.UI2.WinForms.Guna2Button()
        Me.btnExport = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TbGST3B = New System.Windows.Forms.TabPage()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.TbGSTR1 = New System.Windows.Forms.TabPage()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.TbB2B = New System.Windows.Forms.TabPage()
        Me.gcB2B = New DevExpress.XtraGrid.GridControl()
        Me.gvB2B = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TbB2CS = New System.Windows.Forms.TabPage()
        Me.gcB2CS = New DevExpress.XtraGrid.GridControl()
        Me.gvB2CS = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TbB2CL = New System.Windows.Forms.TabPage()
        Me.gcB2CL = New DevExpress.XtraGrid.GridControl()
        Me.gvB2CL = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TbCDN = New System.Windows.Forms.TabPage()
        Me.gcCDN = New DevExpress.XtraGrid.GridControl()
        Me.gvCDN = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TbHSN = New System.Windows.Forms.TabPage()
        Me.gcHSN = New DevExpress.XtraGrid.GridControl()
        Me.gvHSN = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.TbDOCS = New System.Windows.Forms.TabPage()
        Me.gcDOCS = New DevExpress.XtraGrid.GridControl()
        Me.gvDOCS = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Guna2TabControl1 = New Guna.UI2.WinForms.Guna2TabControl()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.TbGST3B.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TbGSTR1.SuspendLayout()
        Me.TabControl2.SuspendLayout()
        Me.TbB2B.SuspendLayout()
        CType(Me.gcB2B, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvB2B, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbB2CS.SuspendLayout()
        CType(Me.gcB2CS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvB2CS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbB2CL.SuspendLayout()
        CType(Me.gcB2CL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvB2CL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbCDN.SuspendLayout()
        CType(Me.gcCDN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvCDN, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbHSN.SuspendLayout()
        CType(Me.gcHSN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvHSN, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TbDOCS.SuspendLayout()
        CType(Me.gcDOCS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvDOCS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2TabControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SummaryToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(206, 88)
        '
        'SummaryToolStripMenuItem
        '
        Me.SummaryToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SumToolStripMenuItem, Me.CountToolStripMenuItem, Me.RemoveToolStripMenuItem})
        Me.SummaryToolStripMenuItem.Name = "SummaryToolStripMenuItem"
        Me.SummaryToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.SummaryToolStripMenuItem.Text = "Summary"
        '
        'SumToolStripMenuItem
        '
        Me.SumToolStripMenuItem.Name = "SumToolStripMenuItem"
        Me.SumToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.SumToolStripMenuItem.Text = "Sum"
        '
        'CountToolStripMenuItem
        '
        Me.CountToolStripMenuItem.Name = "CountToolStripMenuItem"
        Me.CountToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.CountToolStripMenuItem.Text = "Count"
        '
        'RemoveToolStripMenuItem
        '
        Me.RemoveToolStripMenuItem.Name = "RemoveToolStripMenuItem"
        Me.RemoveToolStripMenuItem.Size = New System.Drawing.Size(156, 28)
        Me.RemoveToolStripMenuItem.Text = "Remove"
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnSendEmail)
        Me.Panel1.Controls.Add(Me.btnSendWhatsApp)
        Me.Panel1.Controls.Add(Me.btnExport)
        Me.Panel1.Controls.Add(Me.btnRefresh)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.dtpF_To)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.dtpF_From)
        Me.Panel1.Location = New System.Drawing.Point(12, 5)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1336, 54)
        Me.Panel1.TabIndex = 195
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
        Me.btnSendEmail.Location = New System.Drawing.Point(869, 10)
        Me.btnSendEmail.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSendEmail.Name = "btnSendEmail"
        Me.btnSendEmail.Size = New System.Drawing.Size(173, 31)
        Me.btnSendEmail.TabIndex = 159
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
        Me.btnSendWhatsApp.Location = New System.Drawing.Point(688, 9)
        Me.btnSendWhatsApp.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSendWhatsApp.Name = "btnSendWhatsApp"
        Me.btnSendWhatsApp.Size = New System.Drawing.Size(173, 32)
        Me.btnSendWhatsApp.TabIndex = 158
        Me.btnSendWhatsApp.Text = "Send &Whatsapp"
        '
        'btnExport
        '
        Me.btnExport.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.Appearance.Options.UseFont = True
        Me.btnExport.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnExport.ImageOptions.Image = CType(resources.GetObject("btnExport.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExport.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnExport.Location = New System.Drawing.Point(580, 7)
        Me.btnExport.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(100, 36)
        Me.btnExport.TabIndex = 147
        Me.btnExport.Text = "E&xport"
        '
        'btnRefresh
        '
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(464, 7)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(111, 36)
        Me.btnRefresh.TabIndex = 146
        Me.btnRefresh.Text = "Re&fresh"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(244, 19)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(25, 18)
        Me.Label17.TabIndex = 110
        Me.Label17.Text = "To"
        '
        'dtpF_To
        '
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(284, 13)
        Me.dtpF_To.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.Size = New System.Drawing.Size(160, 28)
        Me.dtpF_To.TabIndex = 2
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(11, 19)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(48, 18)
        Me.Label16.TabIndex = 108
        Me.Label16.Text = "From"
        '
        'dtpF_From
        '
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(73, 13)
        Me.dtpF_From.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.Size = New System.Drawing.Size(160, 28)
        Me.dtpF_From.TabIndex = 1
        '
        'TabPage4
        '
        Me.TabPage4.Location = New System.Drawing.Point(4, 25)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(192, 71)
        Me.TabPage4.TabIndex = 1
        Me.TabPage4.Text = "TabPage4"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'TabPage3
        '
        Me.TabPage3.Location = New System.Drawing.Point(4, 25)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(1389, 472)
        Me.TabPage3.TabIndex = 0
        Me.TabPage3.Text = "TabPage3"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'TbGST3B
        '
        Me.TbGST3B.Controls.Add(Me.TabControl1)
        Me.TbGST3B.Location = New System.Drawing.Point(4, 4)
        Me.TbGST3B.Name = "TbGST3B"
        Me.TbGST3B.Padding = New System.Windows.Forms.Padding(3)
        Me.TbGST3B.Size = New System.Drawing.Size(1328, 566)
        Me.TbGST3B.TabIndex = 1
        Me.TbGST3B.Text = "GST3B"
        Me.TbGST3B.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(3, 3)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1322, 560)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(1314, 531)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "TabPage1"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'TbGSTR1
        '
        Me.TbGSTR1.Controls.Add(Me.TabControl2)
        Me.TbGSTR1.Location = New System.Drawing.Point(4, 4)
        Me.TbGSTR1.Name = "TbGSTR1"
        Me.TbGSTR1.Padding = New System.Windows.Forms.Padding(3)
        Me.TbGSTR1.Size = New System.Drawing.Size(1328, 566)
        Me.TbGSTR1.TabIndex = 0
        Me.TbGSTR1.Text = "GSTR1"
        Me.TbGSTR1.UseVisualStyleBackColor = True
        '
        'TabControl2
        '
        Me.TabControl2.Appearance = System.Windows.Forms.TabAppearance.Buttons
        Me.TabControl2.Controls.Add(Me.TbB2B)
        Me.TabControl2.Controls.Add(Me.TbB2CS)
        Me.TabControl2.Controls.Add(Me.TbB2CL)
        Me.TabControl2.Controls.Add(Me.TbCDN)
        Me.TabControl2.Controls.Add(Me.TbHSN)
        Me.TabControl2.Controls.Add(Me.TbDOCS)
        Me.TabControl2.Cursor = System.Windows.Forms.Cursors.Default
        Me.TabControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl2.HotTrack = True
        Me.TabControl2.Location = New System.Drawing.Point(3, 3)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(1322, 560)
        Me.TabControl2.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.TabControl2.TabIndex = 0
        '
        'TbB2B
        '
        Me.TbB2B.Controls.Add(Me.gcB2B)
        Me.TbB2B.Location = New System.Drawing.Point(4, 28)
        Me.TbB2B.Name = "TbB2B"
        Me.TbB2B.Padding = New System.Windows.Forms.Padding(3)
        Me.TbB2B.Size = New System.Drawing.Size(1314, 528)
        Me.TbB2B.TabIndex = 2
        Me.TbB2B.Text = "B2B"
        Me.TbB2B.UseVisualStyleBackColor = True
        '
        'gcB2B
        '
        Me.gcB2B.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcB2B.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcB2B.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2B.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcB2B.Location = New System.Drawing.Point(7, 7)
        Me.gcB2B.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcB2B.MainView = Me.gvB2B
        Me.gcB2B.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2B.Name = "gcB2B"
        Me.gcB2B.Size = New System.Drawing.Size(1300, 514)
        Me.gcB2B.TabIndex = 1
        Me.gcB2B.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvB2B})
        '
        'gvB2B
        '
        Me.gvB2B.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2B.Appearance.FocusedRow.Options.UseFont = True
        Me.gvB2B.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2B.Appearance.FooterPanel.Options.UseFont = True
        Me.gvB2B.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvB2B.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvB2B.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2B.Appearance.Row.Options.UseFont = True
        Me.gvB2B.GridControl = Me.gcB2B
        Me.gvB2B.GroupPanelText = "All Department "
        Me.gvB2B.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvB2B.Name = "gvB2B"
        Me.gvB2B.OptionsBehavior.Editable = False
        Me.gvB2B.OptionsCustomization.AllowGroup = False
        Me.gvB2B.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvB2B.OptionsMenu.EnableFooterMenu = False
        Me.gvB2B.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvB2B.OptionsView.EnableAppearanceEvenRow = True
        Me.gvB2B.OptionsView.EnableAppearanceOddRow = True
        Me.gvB2B.OptionsView.ShowAutoFilterRow = True
        Me.gvB2B.OptionsView.ShowFooter = True
        Me.gvB2B.OptionsView.ShowGroupPanel = False
        Me.gvB2B.RowHeight = 30
        '
        'TbB2CS
        '
        Me.TbB2CS.Controls.Add(Me.gcB2CS)
        Me.TbB2CS.Location = New System.Drawing.Point(4, 28)
        Me.TbB2CS.Name = "TbB2CS"
        Me.TbB2CS.Size = New System.Drawing.Size(1314, 528)
        Me.TbB2CS.TabIndex = 3
        Me.TbB2CS.Text = "B2C[Small]"
        Me.TbB2CS.UseVisualStyleBackColor = True
        '
        'gcB2CS
        '
        Me.gcB2CS.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcB2CS.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcB2CS.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2CS.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcB2CS.Location = New System.Drawing.Point(4, 4)
        Me.gcB2CS.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcB2CS.MainView = Me.gvB2CS
        Me.gcB2CS.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2CS.Name = "gcB2CS"
        Me.gcB2CS.Size = New System.Drawing.Size(1305, 520)
        Me.gcB2CS.TabIndex = 1
        Me.gcB2CS.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvB2CS})
        '
        'gvB2CS
        '
        Me.gvB2CS.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2CS.Appearance.FocusedRow.Options.UseFont = True
        Me.gvB2CS.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2CS.Appearance.FooterPanel.Options.UseFont = True
        Me.gvB2CS.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvB2CS.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvB2CS.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.gvB2CS.Appearance.Row.Options.UseFont = True
        Me.gvB2CS.GridControl = Me.gcB2CS
        Me.gvB2CS.GroupPanelText = "All Department "
        Me.gvB2CS.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvB2CS.Name = "gvB2CS"
        Me.gvB2CS.OptionsBehavior.Editable = False
        Me.gvB2CS.OptionsCustomization.AllowGroup = False
        Me.gvB2CS.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvB2CS.OptionsMenu.EnableFooterMenu = False
        Me.gvB2CS.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvB2CS.OptionsView.EnableAppearanceEvenRow = True
        Me.gvB2CS.OptionsView.EnableAppearanceOddRow = True
        Me.gvB2CS.OptionsView.ShowAutoFilterRow = True
        Me.gvB2CS.OptionsView.ShowFooter = True
        Me.gvB2CS.OptionsView.ShowGroupPanel = False
        Me.gvB2CS.RowHeight = 30
        '
        'TbB2CL
        '
        Me.TbB2CL.Controls.Add(Me.gcB2CL)
        Me.TbB2CL.Location = New System.Drawing.Point(4, 28)
        Me.TbB2CL.Name = "TbB2CL"
        Me.TbB2CL.Size = New System.Drawing.Size(1314, 528)
        Me.TbB2CL.TabIndex = 4
        Me.TbB2CL.Text = "B2C[Large]"
        Me.TbB2CL.UseVisualStyleBackColor = True
        '
        'gcB2CL
        '
        Me.gcB2CL.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcB2CL.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcB2CL.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2CL.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcB2CL.Location = New System.Drawing.Point(4, 4)
        Me.gcB2CL.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcB2CL.MainView = Me.gvB2CL
        Me.gcB2CL.Margin = New System.Windows.Forms.Padding(4)
        Me.gcB2CL.Name = "gcB2CL"
        Me.gcB2CL.Size = New System.Drawing.Size(1305, 520)
        Me.gcB2CL.TabIndex = 1
        Me.gcB2CL.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvB2CL})
        '
        'gvB2CL
        '
        Me.gvB2CL.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2CL.Appearance.FocusedRow.Options.UseFont = True
        Me.gvB2CL.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvB2CL.Appearance.FooterPanel.Options.UseFont = True
        Me.gvB2CL.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvB2CL.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvB2CL.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.gvB2CL.Appearance.Row.Options.UseFont = True
        Me.gvB2CL.GridControl = Me.gcB2CL
        Me.gvB2CL.GroupPanelText = "All Department "
        Me.gvB2CL.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvB2CL.Name = "gvB2CL"
        Me.gvB2CL.OptionsBehavior.Editable = False
        Me.gvB2CL.OptionsCustomization.AllowGroup = False
        Me.gvB2CL.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvB2CL.OptionsMenu.EnableFooterMenu = False
        Me.gvB2CL.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvB2CL.OptionsView.EnableAppearanceEvenRow = True
        Me.gvB2CL.OptionsView.EnableAppearanceOddRow = True
        Me.gvB2CL.OptionsView.ShowAutoFilterRow = True
        Me.gvB2CL.OptionsView.ShowFooter = True
        Me.gvB2CL.OptionsView.ShowGroupPanel = False
        Me.gvB2CL.RowHeight = 30
        '
        'TbCDN
        '
        Me.TbCDN.Controls.Add(Me.gcCDN)
        Me.TbCDN.Location = New System.Drawing.Point(4, 28)
        Me.TbCDN.Name = "TbCDN"
        Me.TbCDN.Size = New System.Drawing.Size(1314, 528)
        Me.TbCDN.TabIndex = 5
        Me.TbCDN.Text = "CDN"
        Me.TbCDN.UseVisualStyleBackColor = True
        '
        'gcCDN
        '
        Me.gcCDN.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcCDN.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcCDN.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcCDN.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcCDN.Location = New System.Drawing.Point(4, 4)
        Me.gcCDN.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcCDN.MainView = Me.gvCDN
        Me.gcCDN.Margin = New System.Windows.Forms.Padding(4)
        Me.gcCDN.Name = "gcCDN"
        Me.gcCDN.Size = New System.Drawing.Size(1305, 520)
        Me.gcCDN.TabIndex = 1
        Me.gcCDN.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvCDN})
        '
        'gvCDN
        '
        Me.gvCDN.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvCDN.Appearance.FocusedRow.Options.UseFont = True
        Me.gvCDN.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvCDN.Appearance.FooterPanel.Options.UseFont = True
        Me.gvCDN.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvCDN.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvCDN.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.gvCDN.Appearance.Row.Options.UseFont = True
        Me.gvCDN.GridControl = Me.gcCDN
        Me.gvCDN.GroupPanelText = "All Department "
        Me.gvCDN.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvCDN.Name = "gvCDN"
        Me.gvCDN.OptionsBehavior.Editable = False
        Me.gvCDN.OptionsCustomization.AllowGroup = False
        Me.gvCDN.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvCDN.OptionsMenu.EnableFooterMenu = False
        Me.gvCDN.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvCDN.OptionsView.EnableAppearanceEvenRow = True
        Me.gvCDN.OptionsView.EnableAppearanceOddRow = True
        Me.gvCDN.OptionsView.ShowAutoFilterRow = True
        Me.gvCDN.OptionsView.ShowFooter = True
        Me.gvCDN.OptionsView.ShowGroupPanel = False
        Me.gvCDN.RowHeight = 30
        '
        'TbHSN
        '
        Me.TbHSN.Controls.Add(Me.gcHSN)
        Me.TbHSN.Location = New System.Drawing.Point(4, 28)
        Me.TbHSN.Name = "TbHSN"
        Me.TbHSN.Size = New System.Drawing.Size(1314, 528)
        Me.TbHSN.TabIndex = 8
        Me.TbHSN.Text = "HSN"
        Me.TbHSN.UseVisualStyleBackColor = True
        '
        'gcHSN
        '
        Me.gcHSN.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcHSN.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcHSN.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcHSN.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcHSN.Location = New System.Drawing.Point(4, 4)
        Me.gcHSN.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcHSN.MainView = Me.gvHSN
        Me.gcHSN.Margin = New System.Windows.Forms.Padding(4)
        Me.gcHSN.Name = "gcHSN"
        Me.gcHSN.Size = New System.Drawing.Size(1305, 520)
        Me.gcHSN.TabIndex = 1
        Me.gcHSN.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvHSN})
        '
        'gvHSN
        '
        Me.gvHSN.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvHSN.Appearance.FocusedRow.Options.UseFont = True
        Me.gvHSN.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvHSN.Appearance.FooterPanel.Options.UseFont = True
        Me.gvHSN.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvHSN.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvHSN.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.gvHSN.Appearance.Row.Options.UseFont = True
        Me.gvHSN.GridControl = Me.gcHSN
        Me.gvHSN.GroupPanelText = "All Department "
        Me.gvHSN.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvHSN.Name = "gvHSN"
        Me.gvHSN.OptionsBehavior.Editable = False
        Me.gvHSN.OptionsCustomization.AllowGroup = False
        Me.gvHSN.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvHSN.OptionsMenu.EnableFooterMenu = False
        Me.gvHSN.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvHSN.OptionsView.EnableAppearanceEvenRow = True
        Me.gvHSN.OptionsView.EnableAppearanceOddRow = True
        Me.gvHSN.OptionsView.ShowAutoFilterRow = True
        Me.gvHSN.OptionsView.ShowFooter = True
        Me.gvHSN.OptionsView.ShowGroupPanel = False
        Me.gvHSN.RowHeight = 30
        '
        'TbDOCS
        '
        Me.TbDOCS.Controls.Add(Me.gcDOCS)
        Me.TbDOCS.Location = New System.Drawing.Point(4, 28)
        Me.TbDOCS.Name = "TbDOCS"
        Me.TbDOCS.Size = New System.Drawing.Size(1314, 528)
        Me.TbDOCS.TabIndex = 9
        Me.TbDOCS.Text = "DOCS"
        Me.TbDOCS.UseVisualStyleBackColor = True
        '
        'gcDOCS
        '
        Me.gcDOCS.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcDOCS.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcDOCS.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcDOCS.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcDOCS.Location = New System.Drawing.Point(4, 4)
        Me.gcDOCS.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcDOCS.MainView = Me.gvDOCS
        Me.gcDOCS.Margin = New System.Windows.Forms.Padding(4)
        Me.gcDOCS.Name = "gcDOCS"
        Me.gcDOCS.Size = New System.Drawing.Size(1305, 520)
        Me.gcDOCS.TabIndex = 1
        Me.gcDOCS.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDOCS})
        '
        'gvDOCS
        '
        Me.gvDOCS.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvDOCS.Appearance.FocusedRow.Options.UseFont = True
        Me.gvDOCS.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvDOCS.Appearance.FooterPanel.Options.UseFont = True
        Me.gvDOCS.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvDOCS.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvDOCS.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.gvDOCS.Appearance.Row.Options.UseFont = True
        Me.gvDOCS.GridControl = Me.gcDOCS
        Me.gvDOCS.GroupPanelText = "All Department "
        Me.gvDOCS.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvDOCS.Name = "gvDOCS"
        Me.gvDOCS.OptionsBehavior.Editable = False
        Me.gvDOCS.OptionsCustomization.AllowGroup = False
        Me.gvDOCS.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvDOCS.OptionsMenu.EnableFooterMenu = False
        Me.gvDOCS.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvDOCS.OptionsView.EnableAppearanceEvenRow = True
        Me.gvDOCS.OptionsView.EnableAppearanceOddRow = True
        Me.gvDOCS.OptionsView.ShowAutoFilterRow = True
        Me.gvDOCS.OptionsView.ShowFooter = True
        Me.gvDOCS.OptionsView.ShowGroupPanel = False
        Me.gvDOCS.RowHeight = 30
        '
        'Guna2TabControl1
        '
        Me.Guna2TabControl1.Alignment = System.Windows.Forms.TabAlignment.Bottom
        Me.Guna2TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2TabControl1.Controls.Add(Me.TbGSTR1)
        Me.Guna2TabControl1.Controls.Add(Me.TbGST3B)
        Me.Guna2TabControl1.ItemSize = New System.Drawing.Size(180, 30)
        Me.Guna2TabControl1.Location = New System.Drawing.Point(12, 67)
        Me.Guna2TabControl1.Name = "Guna2TabControl1"
        Me.Guna2TabControl1.Padding = New System.Drawing.Point(1, 3)
        Me.Guna2TabControl1.SelectedIndex = 0
        Me.Guna2TabControl1.Size = New System.Drawing.Size(1336, 604)
        Me.Guna2TabControl1.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.Guna2TabControl1.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonHoverState.ForeColor = System.Drawing.Color.Maroon
        Me.Guna2TabControl1.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonSelectedState.FillColor = System.Drawing.Color.Silver
        Me.Guna2TabControl1.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonSelectedState.ForeColor = System.Drawing.Color.Black
        Me.Guna2TabControl1.TabButtonSelectedState.InnerColor = System.Drawing.Color.MistyRose
        Me.Guna2TabControl1.TabButtonSize = New System.Drawing.Size(180, 30)
        Me.Guna2TabControl1.TabButtonTextOffset = New System.Drawing.Point(-10, 3)
        Me.Guna2TabControl1.TabButtonTextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit
        Me.Guna2TabControl1.TabIndex = 196
        Me.Guna2TabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalBottom
        '
        'FrmGSTReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1360, 686)
        Me.Controls.Add(Me.Guna2TabControl1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGSTReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "GST Report"
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.TbGST3B.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.TbGSTR1.ResumeLayout(False)
        Me.TabControl2.ResumeLayout(False)
        Me.TbB2B.ResumeLayout(False)
        CType(Me.gcB2B, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvB2B, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbB2CS.ResumeLayout(False)
        CType(Me.gcB2CS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvB2CS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbB2CL.ResumeLayout(False)
        CType(Me.gcB2CL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvB2CL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbCDN.ResumeLayout(False)
        CType(Me.gcCDN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvCDN, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbHSN.ResumeLayout(False)
        CType(Me.gcHSN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvHSN, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TbDOCS.ResumeLayout(False)
        CType(Me.gcDOCS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvDOCS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2TabControl1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SummaryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SumToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RemoveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSendEmail As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSendWhatsApp As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExport As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label17 As Label
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents Label16 As Label
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TbGST3B As TabPage
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TbGSTR1 As TabPage
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TbB2B As TabPage
    Friend WithEvents Guna2TabControl1 As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TbB2CS As TabPage
    Friend WithEvents TbB2CL As TabPage
    Friend WithEvents TbCDN As TabPage
    Friend WithEvents TbHSN As TabPage
    Friend WithEvents TbDOCS As TabPage
    Friend WithEvents gcB2B As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvB2B As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcB2CS As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvB2CS As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcB2CL As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvB2CL As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcCDN As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvCDN As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcHSN As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvHSN As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcDOCS As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDOCS As DevExpress.XtraGrid.Views.Grid.GridView
End Class
