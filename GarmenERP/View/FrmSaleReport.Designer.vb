<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSaleReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaleReport))
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SummaryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SumToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CountToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RemoveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupTotalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SumToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.TotalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CountToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UngroupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSendEmail = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSendWhatsApp = New Guna.UI2.WinForms.Guna2Button()
        Me.txtF_ItemName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtF_BillNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtF_LedgerName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbRptType = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.dtpF_To = New System.Windows.Forms.DateTimePicker()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.dtpF_From = New System.Windows.Forms.DateTimePicker()
        Me.btnprint = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExport = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(9, 75)
        Me.gcData.LookAndFeel.SkinName = "VS2010"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1059, 453)
        Me.gcData.TabIndex = 193
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SummaryToolStripMenuItem, Me.GroupTotalToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 92)
        '
        'SummaryToolStripMenuItem
        '
        Me.SummaryToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SumToolStripMenuItem, Me.CountToolStripMenuItem, Me.RemoveToolStripMenuItem})
        Me.SummaryToolStripMenuItem.Name = "SummaryToolStripMenuItem"
        Me.SummaryToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SummaryToolStripMenuItem.Text = "Summary"
        '
        'SumToolStripMenuItem
        '
        Me.SumToolStripMenuItem.Name = "SumToolStripMenuItem"
        Me.SumToolStripMenuItem.Size = New System.Drawing.Size(127, 22)
        Me.SumToolStripMenuItem.Text = "Sum"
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
        'GroupTotalToolStripMenuItem
        '
        Me.GroupTotalToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SumToolStripMenuItem1, Me.TotalToolStripMenuItem, Me.CountToolStripMenuItem1, Me.GroupToolStripMenuItem, Me.UngroupToolStripMenuItem})
        Me.GroupTotalToolStripMenuItem.Name = "GroupTotalToolStripMenuItem"
        Me.GroupTotalToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.GroupTotalToolStripMenuItem.Text = "Groups"
        '
        'SumToolStripMenuItem1
        '
        Me.SumToolStripMenuItem1.Name = "SumToolStripMenuItem1"
        Me.SumToolStripMenuItem1.Size = New System.Drawing.Size(129, 22)
        Me.SumToolStripMenuItem1.Text = "Sum"
        '
        'TotalToolStripMenuItem
        '
        Me.TotalToolStripMenuItem.Name = "TotalToolStripMenuItem"
        Me.TotalToolStripMenuItem.Size = New System.Drawing.Size(129, 22)
        Me.TotalToolStripMenuItem.Text = "Total"
        '
        'CountToolStripMenuItem1
        '
        Me.CountToolStripMenuItem1.Name = "CountToolStripMenuItem1"
        Me.CountToolStripMenuItem1.Size = New System.Drawing.Size(129, 22)
        Me.CountToolStripMenuItem1.Text = "Remove"
        '
        'GroupToolStripMenuItem
        '
        Me.GroupToolStripMenuItem.Name = "GroupToolStripMenuItem"
        Me.GroupToolStripMenuItem.Size = New System.Drawing.Size(129, 22)
        Me.GroupToolStripMenuItem.Text = "Group"
        '
        'UngroupToolStripMenuItem
        '
        Me.UngroupToolStripMenuItem.Name = "UngroupToolStripMenuItem"
        Me.UngroupToolStripMenuItem.Size = New System.Drawing.Size(129, 22)
        Me.UngroupToolStripMenuItem.Text = "Ungroup"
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
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnSendEmail)
        Me.Panel1.Controls.Add(Me.btnSendWhatsApp)
        Me.Panel1.Controls.Add(Me.txtF_ItemName)
        Me.Panel1.Controls.Add(Me.txtF_BillNo)
        Me.Panel1.Controls.Add(Me.txtF_LedgerName)
        Me.Panel1.Controls.Add(Me.btnprint)
        Me.Panel1.Controls.Add(Me.btnExport)
        Me.Panel1.Controls.Add(Me.btnRefresh)
        Me.Panel1.Controls.Add(Me.cmbRptType)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.dtpF_To)
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.dtpF_From)
        Me.Panel1.Location = New System.Drawing.Point(9, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1059, 66)
        Me.Panel1.TabIndex = 0
        Me.Panel1.TabStop = True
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
        Me.btnSendEmail.Location = New System.Drawing.Point(663, 36)
        Me.btnSendEmail.Name = "btnSendEmail"
        Me.btnSendEmail.Size = New System.Drawing.Size(130, 25)
        Me.btnSendEmail.TabIndex = 10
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
        Me.btnSendWhatsApp.Location = New System.Drawing.Point(663, 4)
        Me.btnSendWhatsApp.Name = "btnSendWhatsApp"
        Me.btnSendWhatsApp.Size = New System.Drawing.Size(130, 26)
        Me.btnSendWhatsApp.TabIndex = 9
        Me.btnSendWhatsApp.Text = "Send &Whatsapp"
        '
        'txtF_ItemName
        '
        Me.txtF_ItemName.BorderColor = System.Drawing.Color.Gray
        Me.txtF_ItemName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_ItemName.DefaultText = ""
        Me.txtF_ItemName.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtF_ItemName.ForeColor = System.Drawing.Color.Black
        Me.txtF_ItemName.IconLeft = CType(resources.GetObject("txtF_ItemName.IconLeft"), System.Drawing.Image)
        Me.txtF_ItemName.Location = New System.Drawing.Point(498, 36)
        Me.txtF_ItemName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_ItemName.MaxLength = 50
        Me.txtF_ItemName.Name = "txtF_ItemName"
        Me.txtF_ItemName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_ItemName.PlaceholderText = "Item Name..."
        Me.txtF_ItemName.SelectedText = ""
        Me.txtF_ItemName.Size = New System.Drawing.Size(159, 24)
        Me.txtF_ItemName.TabIndex = 8
        Me.txtF_ItemName.TabStop = False
        '
        'txtF_BillNo
        '
        Me.txtF_BillNo.BorderColor = System.Drawing.Color.Gray
        Me.txtF_BillNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_BillNo.DefaultText = ""
        Me.txtF_BillNo.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtF_BillNo.ForeColor = System.Drawing.Color.Black
        Me.txtF_BillNo.IconLeft = CType(resources.GetObject("txtF_BillNo.IconLeft"), System.Drawing.Image)
        Me.txtF_BillNo.Location = New System.Drawing.Point(382, 36)
        Me.txtF_BillNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_BillNo.MaxLength = 50
        Me.txtF_BillNo.Name = "txtF_BillNo"
        Me.txtF_BillNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_BillNo.PlaceholderText = "Bill No..."
        Me.txtF_BillNo.SelectedText = ""
        Me.txtF_BillNo.Size = New System.Drawing.Size(110, 24)
        Me.txtF_BillNo.TabIndex = 7
        Me.txtF_BillNo.TabStop = False
        '
        'txtF_LedgerName
        '
        Me.txtF_LedgerName.BorderColor = System.Drawing.Color.Gray
        Me.txtF_LedgerName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_LedgerName.DefaultText = ""
        Me.txtF_LedgerName.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.txtF_LedgerName.IconLeft = CType(resources.GetObject("txtF_LedgerName.IconLeft"), System.Drawing.Image)
        Me.txtF_LedgerName.Location = New System.Drawing.Point(382, 6)
        Me.txtF_LedgerName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_LedgerName.MaxLength = 50
        Me.txtF_LedgerName.Name = "txtF_LedgerName"
        Me.txtF_LedgerName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_LedgerName.PlaceholderText = "Customer Name..."
        Me.txtF_LedgerName.SelectedText = ""
        Me.txtF_LedgerName.Size = New System.Drawing.Size(275, 24)
        Me.txtF_LedgerName.TabIndex = 6
        Me.txtF_LedgerName.TabStop = False
        '
        'cmbRptType
        '
        Me.cmbRptType.EnterMoveNextControl = True
        Me.cmbRptType.Location = New System.Drawing.Point(97, 6)
        Me.cmbRptType.Name = "cmbRptType"
        Me.cmbRptType.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 12.0!)
        Me.cmbRptType.Properties.Appearance.Options.UseFont = True
        Me.cmbRptType.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbRptType.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbRptType.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbRptType.Properties.DropDownRows = 12
        Me.cmbRptType.Properties.NullText = ""
        Me.cmbRptType.Size = New System.Drawing.Size(279, 24)
        Me.cmbRptType.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(6, 10)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 14)
        Me.Label3.TabIndex = 114
        Me.Label3.Text = "Report Name"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(225, 41)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(21, 14)
        Me.Label17.TabIndex = 110
        Me.Label17.Text = "To"
        '
        'dtpF_To
        '
        Me.dtpF_To.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_To.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpF_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_To.Location = New System.Drawing.Point(255, 36)
        Me.dtpF_To.Name = "dtpF_To"
        Me.dtpF_To.ShowCheckBox = True
        Me.dtpF_To.Size = New System.Drawing.Size(121, 24)
        Me.dtpF_To.TabIndex = 2
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(50, 41)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(38, 14)
        Me.Label16.TabIndex = 108
        Me.Label16.Text = "From"
        '
        'dtpF_From
        '
        Me.dtpF_From.CustomFormat = "dd/MM/yyyy"
        Me.dtpF_From.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpF_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpF_From.Location = New System.Drawing.Point(97, 36)
        Me.dtpF_From.Name = "dtpF_From"
        Me.dtpF_From.ShowCheckBox = True
        Me.dtpF_From.Size = New System.Drawing.Size(121, 24)
        Me.dtpF_From.TabIndex = 1
        '
        'btnprint
        '
        Me.btnprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnprint.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnprint.Appearance.Options.UseFont = True
        Me.btnprint.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnprint.ImageOptions.Image = CType(resources.GetObject("btnprint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnprint.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnprint.Location = New System.Drawing.Point(982, 30)
        Me.btnprint.Name = "btnprint"
        Me.btnprint.Size = New System.Drawing.Size(70, 30)
        Me.btnprint.TabIndex = 5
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
        Me.btnExport.Location = New System.Drawing.Point(901, 30)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(75, 30)
        Me.btnExport.TabIndex = 4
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
        Me.btnRefresh.Location = New System.Drawing.Point(814, 30)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(83, 30)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "Re&fresh"
        '
        'FrmSaleReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1076, 536)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.gcData)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSaleReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Report"
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cmbRptType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents SummaryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SumToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RemoveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupTotalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SumToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents TotalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CountToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents GroupToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UngroupToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtF_ItemName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtF_BillNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtF_LedgerName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbRptType As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents dtpF_To As DateTimePicker
    Friend WithEvents Label16 As Label
    Friend WithEvents dtpF_From As DateTimePicker
    Friend WithEvents btnSendEmail As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSendWhatsApp As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnprint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExport As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
End Class
