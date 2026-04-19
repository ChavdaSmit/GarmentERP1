<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCustomerRecipt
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCustomerRecipt))
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.txtF_SrNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.gcDetail = New DevExpress.XtraGrid.GridControl()
        Me.CMSBillDetail = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SelectAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UnSelectAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.CMSMain = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabDetail = New System.Windows.Forms.TabControl()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.cmbDrLedger = New DevExpress.XtraEditors.LookUpEdit()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtOutstanding = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.dtpEntryDate = New System.Windows.Forms.DateTimePicker()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSrNo = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtF_LedgerName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.gbMainDetail = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbCrLedger = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.cmbDrLedgerView = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lblVId = New System.Windows.Forms.Label()
        Me.txtF_BillNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TabPage1.SuspendLayout()
        CType(Me.gcDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSBillDetail.SuspendLayout()
        CType(Me.gvDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSMain.SuspendLayout()
        Me.TabDetail.SuspendLayout()
        CType(Me.cmbDrLedger.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMainDetail.SuspendLayout()
        CType(Me.cmbCrLedger.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbDrLedgerView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label42
        '
        Me.Label42.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label42.Location = New System.Drawing.Point(720, 688)
        Me.Label42.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(27, 23)
        Me.Label42.TabIndex = 335
        Me.Label42.Text = "To"
        '
        'txtF_SrNo
        '
        Me.txtF_SrNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_SrNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_SrNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_SrNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_SrNo.BorderRadius = 3
        Me.txtF_SrNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_SrNo.DefaultText = ""
        Me.txtF_SrNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_SrNo.ForeColor = System.Drawing.Color.Black
        Me.txtF_SrNo.IconRight = CType(resources.GetObject("txtF_SrNo.IconRight"), System.Drawing.Image)
        Me.txtF_SrNo.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_SrNo.Location = New System.Drawing.Point(885, 682)
        Me.txtF_SrNo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtF_SrNo.MaxLength = 100
        Me.txtF_SrNo.Name = "txtF_SrNo"
        Me.txtF_SrNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_SrNo.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_SrNo.PlaceholderText = "Sr No..."
        Me.txtF_SrNo.SelectedText = ""
        Me.txtF_SrNo.Size = New System.Drawing.Size(111, 36)
        Me.txtF_SrNo.TabIndex = 10
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.gcDetail)
        Me.TabPage1.Location = New System.Drawing.Point(4, 25)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Size = New System.Drawing.Size(1468, 226)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Bill Details"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'gcDetail
        '
        Me.gcDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcDetail.ContextMenuStrip = Me.CMSBillDetail
        Me.gcDetail.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcDetail.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcDetail.Location = New System.Drawing.Point(4, 5)
        Me.gcDetail.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.gcDetail.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcDetail.MainView = Me.gvDetail
        Me.gcDetail.Margin = New System.Windows.Forms.Padding(4)
        Me.gcDetail.Name = "gcDetail"
        Me.gcDetail.Size = New System.Drawing.Size(1462, 212)
        Me.gcDetail.TabIndex = 337
        Me.gcDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvDetail})
        '
        'CMSBillDetail
        '
        Me.CMSBillDetail.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSBillDetail.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSBillDetail.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SelectAllToolStripMenuItem, Me.UnSelectAllToolStripMenuItem, Me.ToolStripMenuItem1, Me.ToolStripMenuItem2, Me.ToolStripMenuItem3})
        Me.CMSBillDetail.Name = "ContextMenuStrip1"
        Me.CMSBillDetail.Size = New System.Drawing.Size(206, 144)
        '
        'SelectAllToolStripMenuItem
        '
        Me.SelectAllToolStripMenuItem.Name = "SelectAllToolStripMenuItem"
        Me.SelectAllToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.SelectAllToolStripMenuItem.Text = "Select All"
        '
        'UnSelectAllToolStripMenuItem
        '
        Me.UnSelectAllToolStripMenuItem.Name = "UnSelectAllToolStripMenuItem"
        Me.UnSelectAllToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.UnSelectAllToolStripMenuItem.Text = "UnSelect All"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(205, 28)
        Me.ToolStripMenuItem1.Text = "Rename Column"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(205, 28)
        Me.ToolStripMenuItem2.Text = "Export To Excel"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(205, 28)
        Me.ToolStripMenuItem3.Text = "Save Layout"
        '
        'gvDetail
        '
        Me.gvDetail.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvDetail.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvDetail.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvDetail.Appearance.FooterPanel.Options.UseFont = True
        Me.gvDetail.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvDetail.Appearance.GroupButton.Options.UseImage = True
        Me.gvDetail.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvDetail.Appearance.GroupRow.Options.UseFont = True
        Me.gvDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvDetail.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvDetail.Appearance.Row.Options.UseFont = True
        Me.gvDetail.GridControl = Me.gcDetail
        Me.gvDetail.GroupPanelText = "All Department "
        Me.gvDetail.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", Nothing, "Amount : {0}")})
        Me.gvDetail.Name = "gvDetail"
        Me.gvDetail.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvDetail.OptionsMenu.EnableFooterMenu = False
        Me.gvDetail.OptionsMenu.ShowAddNewSummaryItem = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvDetail.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvDetail.OptionsView.ShowFooter = True
        Me.gvDetail.OptionsView.ShowGroupedColumns = True
        Me.gvDetail.OptionsView.ShowGroupPanel = False
        Me.gvDetail.RowHeight = 30
        '
        'CMSMain
        '
        Me.CMSMain.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSMain.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.CMSMain.Name = "ContextMenuStrip1"
        Me.CMSMain.Size = New System.Drawing.Size(206, 88)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(205, 28)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'TabDetail
        '
        Me.TabDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabDetail.Controls.Add(Me.TabPage1)
        Me.TabDetail.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.TabDetail.Location = New System.Drawing.Point(9, 185)
        Me.TabDetail.Margin = New System.Windows.Forms.Padding(4)
        Me.TabDetail.Name = "TabDetail"
        Me.TabDetail.SelectedIndex = 0
        Me.TabDetail.Size = New System.Drawing.Size(1476, 255)
        Me.TabDetail.TabIndex = 332
        '
        'dtpToDate
        '
        Me.dtpToDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpToDate.Location = New System.Drawing.Point(749, 686)
        Me.dtpToDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(129, 28)
        Me.dtpToDate.TabIndex = 8
        Me.dtpToDate.TabStop = False
        '
        'cmbDrLedger
        '
        Me.cmbDrLedger.EditValue = "-"
        Me.cmbDrLedger.EnterMoveNextControl = True
        Me.cmbDrLedger.Location = New System.Drawing.Point(117, 103)
        Me.cmbDrLedger.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbDrLedger.Name = "cmbDrLedger"
        Me.cmbDrLedger.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbDrLedger.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.cmbDrLedger.Properties.Appearance.Options.UseBackColor = True
        Me.cmbDrLedger.Properties.Appearance.Options.UseFont = True
        Me.cmbDrLedger.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbDrLedger.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbDrLedger.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbDrLedger.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.cmbDrLedger.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbDrLedger.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbDrLedger.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbDrLedger.Properties.NullText = ""
        Me.cmbDrLedger.Size = New System.Drawing.Size(316, 26)
        Me.cmbDrLedger.TabIndex = 3
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFromDate.Location = New System.Drawing.Point(587, 686)
        Me.dtpFromDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(129, 28)
        Me.dtpFromDate.TabIndex = 7
        Me.dtpFromDate.TabStop = False
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.SystemColors.Window
        Me.txtAmount.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAmount.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtAmount.Location = New System.Drawing.Point(571, 66)
        Me.txtAmount.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAmount.MaxLength = 10
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(132, 28)
        Me.txtAmount.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(484, 70)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 23)
        Me.Label4.TabIndex = 343
        Me.Label4.Text = "Amount"
        '
        'txtOutstanding
        '
        Me.txtOutstanding.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtOutstanding.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOutstanding.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtOutstanding.Location = New System.Drawing.Point(571, 30)
        Me.txtOutstanding.Margin = New System.Windows.Forms.Padding(4)
        Me.txtOutstanding.MaxLength = 10
        Me.txtOutstanding.Name = "txtOutstanding"
        Me.txtOutstanding.ReadOnly = True
        Me.txtOutstanding.Size = New System.Drawing.Size(132, 28)
        Me.txtOutstanding.TabIndex = 4
        Me.txtOutstanding.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(451, 33)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(105, 23)
        Me.Label5.TabIndex = 341
        Me.Label5.Text = "Outstanding"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnDelete.ImageOptions.Image = CType(resources.GetObject("btnDelete.ImageOptions.Image"), System.Drawing.Image)
        Me.btnDelete.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(304, 679)
        Me.btnDelete.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(85, 38)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "&Delete"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(261, 33)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(57, 23)
        Me.Label14.TabIndex = 332
        Me.Label14.Text = "Sr No."
        '
        'dtpEntryDate
        '
        Me.dtpEntryDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpEntryDate.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEntryDate.Location = New System.Drawing.Point(117, 30)
        Me.dtpEntryDate.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpEntryDate.Name = "dtpEntryDate"
        Me.dtpEntryDate.Size = New System.Drawing.Size(135, 28)
        Me.dtpEntryDate.TabIndex = 0
        '
        'btnCansel
        '
        Me.btnCansel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCansel.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCansel.Location = New System.Drawing.Point(397, 679)
        Me.btnCansel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnCansel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(85, 38)
        Me.btnCansel.TabIndex = 5
        Me.btnCansel.Text = "&Cansel"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnClose.ImageOptions.Image = CType(resources.GetObject("btnClose.ImageOptions.Image"), System.Drawing.Image)
        Me.btnClose.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(493, 679)
        Me.btnClose.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnClose.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(85, 38)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "&Close"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label6.Location = New System.Drawing.Point(9, 105)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(97, 23)
        Me.Label6.TabIndex = 336
        Me.Label6.Text = "TransMode"
        '
        'txtSrNo
        '
        Me.txtSrNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtSrNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtSrNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtSrNo.Location = New System.Drawing.Point(320, 30)
        Me.txtSrNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSrNo.MaxLength = 10
        Me.txtSrNo.Name = "txtSrNo"
        Me.txtSrNo.ReadOnly = True
        Me.txtSrNo.Size = New System.Drawing.Size(113, 28)
        Me.txtSrNo.TabIndex = 1
        Me.txtSrNo.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(9, 33)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 23)
        Me.Label3.TabIndex = 330
        Me.Label3.Text = "Entry Date"
        '
        'txtF_LedgerName
        '
        Me.txtF_LedgerName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_LedgerName.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_LedgerName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_LedgerName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_LedgerName.BorderRadius = 3
        Me.txtF_LedgerName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_LedgerName.DefaultText = ""
        Me.txtF_LedgerName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_LedgerName.ForeColor = System.Drawing.Color.Black
        Me.txtF_LedgerName.IconRight = CType(resources.GetObject("txtF_LedgerName.IconRight"), System.Drawing.Image)
        Me.txtF_LedgerName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_LedgerName.Location = New System.Drawing.Point(1004, 682)
        Me.txtF_LedgerName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtF_LedgerName.MaxLength = 100
        Me.txtF_LedgerName.Name = "txtF_LedgerName"
        Me.txtF_LedgerName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_LedgerName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_LedgerName.PlaceholderText = "Customer Name..."
        Me.txtF_LedgerName.SelectedText = ""
        Me.txtF_LedgerName.Size = New System.Drawing.Size(208, 36)
        Me.txtF_LedgerName.TabIndex = 9
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(204, 679)
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(85, 38)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1382, 682)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(99, 36)
        Me.btnRefresh.TabIndex = 11
        Me.btnRefresh.Text = "Re&fresh"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(107, 679)
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(85, 38)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Update"
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMainDetail.BorderRadius = 4
        Me.gbMainDetail.Controls.Add(Me.txtRemark)
        Me.gbMainDetail.Controls.Add(Me.Label7)
        Me.gbMainDetail.Controls.Add(Me.cmbCrLedger)
        Me.gbMainDetail.Controls.Add(Me.Label1)
        Me.gbMainDetail.Controls.Add(Me.cmbDrLedger)
        Me.gbMainDetail.Controls.Add(Me.txtAmount)
        Me.gbMainDetail.Controls.Add(Me.Label4)
        Me.gbMainDetail.Controls.Add(Me.txtOutstanding)
        Me.gbMainDetail.Controls.Add(Me.Label5)
        Me.gbMainDetail.Controls.Add(Me.Label6)
        Me.gbMainDetail.Controls.Add(Me.txtSrNo)
        Me.gbMainDetail.Controls.Add(Me.Label14)
        Me.gbMainDetail.Controls.Add(Me.dtpEntryDate)
        Me.gbMainDetail.Controls.Add(Me.Label3)
        Me.gbMainDetail.CustomBorderThickness = New System.Windows.Forms.Padding(0, 19, 0, 0)
        Me.gbMainDetail.FillColor = System.Drawing.SystemColors.Control
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gbMainDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbMainDetail.Location = New System.Drawing.Point(5, 7)
        Me.gbMainDetail.Margin = New System.Windows.Forms.Padding(4)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Size = New System.Drawing.Size(1478, 436)
        Me.gbMainDetail.TabIndex = 1
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Customer Recipt"
        Me.gbMainDetail.TextOffset = New System.Drawing.Point(0, -10)
        '
        'txtRemark
        '
        Me.txtRemark.BackColor = System.Drawing.SystemColors.Window
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtRemark.Location = New System.Drawing.Point(117, 138)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRemark.MaxLength = 100
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(316, 28)
        Me.txtRemark.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(9, 142)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 23)
        Me.Label7.TabIndex = 354
        Me.Label7.Text = "Remark"
        '
        'cmbCrLedger
        '
        Me.cmbCrLedger.EditValue = "-"
        Me.cmbCrLedger.EnterMoveNextControl = True
        Me.cmbCrLedger.Location = New System.Drawing.Point(117, 68)
        Me.cmbCrLedger.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbCrLedger.Name = "cmbCrLedger"
        Me.cmbCrLedger.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbCrLedger.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.cmbCrLedger.Properties.Appearance.Options.UseBackColor = True
        Me.cmbCrLedger.Properties.Appearance.Options.UseFont = True
        Me.cmbCrLedger.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbCrLedger.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbCrLedger.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions3), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions4, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbCrLedger.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbCrLedger.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbCrLedger.Properties.NullText = ""
        Me.cmbCrLedger.Properties.View = Me.cmbDrLedgerView
        Me.cmbCrLedger.Properties.ViewType = DevExpress.XtraEditors.Repository.GridLookUpViewType.GridView
        Me.cmbCrLedger.Size = New System.Drawing.Size(316, 26)
        Me.cmbCrLedger.TabIndex = 2
        '
        'cmbDrLedgerView
        '
        Me.cmbDrLedgerView.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDrLedgerView.Appearance.HeaderPanel.Options.UseFont = True
        Me.cmbDrLedgerView.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDrLedgerView.Appearance.Row.Options.UseFont = True
        Me.cmbDrLedgerView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.cmbDrLedgerView.Name = "cmbDrLedgerView"
        Me.cmbDrLedgerView.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.cmbDrLedgerView.OptionsView.ShowGroupPanel = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label1.Location = New System.Drawing.Point(9, 70)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 23)
        Me.Label1.TabIndex = 352
        Me.Label1.Text = "Cust. Name"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnAdd.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.[False]
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnAdd.Location = New System.Drawing.Point(9, 679)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(85, 39)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.CMSMain
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcData.Location = New System.Drawing.Point(5, 451)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1479, 220)
        Me.gcData.TabIndex = 12
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvData.Appearance.GroupButton.Options.UseImage = True
        Me.gvData.Appearance.GroupRow.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.GroupRow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gvData.Appearance.GroupRow.Options.UseFont = True
        Me.gvData.Appearance.GroupRow.Options.UseForeColor = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", Nothing, "Amount : {0}")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupedColumns = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        Me.gvData.RowHeight = 25
        '
        'lblVId
        '
        Me.lblVId.AutoSize = True
        Me.lblVId.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVId.ForeColor = System.Drawing.Color.Black
        Me.lblVId.Location = New System.Drawing.Point(636, 548)
        Me.lblVId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVId.Name = "lblVId"
        Me.lblVId.Size = New System.Drawing.Size(56, 23)
        Me.lblVId.TabIndex = 355
        Me.lblVId.Text = "lblVId"
        Me.lblVId.Visible = False
        '
        'txtF_BillNo
        '
        Me.txtF_BillNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_BillNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_BillNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_BillNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_BillNo.BorderRadius = 3
        Me.txtF_BillNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_BillNo.DefaultText = ""
        Me.txtF_BillNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_BillNo.ForeColor = System.Drawing.Color.Black
        Me.txtF_BillNo.IconRight = CType(resources.GetObject("txtF_BillNo.IconRight"), System.Drawing.Image)
        Me.txtF_BillNo.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_BillNo.Location = New System.Drawing.Point(1224, 682)
        Me.txtF_BillNo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtF_BillNo.MaxLength = 100
        Me.txtF_BillNo.Name = "txtF_BillNo"
        Me.txtF_BillNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_BillNo.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_BillNo.PlaceholderText = "Bill No..."
        Me.txtF_BillNo.SelectedText = ""
        Me.txtF_BillNo.Size = New System.Drawing.Size(111, 36)
        Me.txtF_BillNo.TabIndex = 356
        '
        'FrmCustomerRecipt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1495, 724)
        Me.Controls.Add(Me.txtF_BillNo)
        Me.Controls.Add(Me.lblVId)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.Label42)
        Me.Controls.Add(Me.txtF_SrNo)
        Me.Controls.Add(Me.TabDetail)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnCansel)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.txtF_LedgerName)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.gbMainDetail)
        Me.Controls.Add(Me.btnAdd)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmCustomerRecipt"
        Me.Text = "Customer Recipt"
        Me.TabPage1.ResumeLayout(False)
        CType(Me.gcDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSBillDetail.ResumeLayout(False)
        CType(Me.gvDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSMain.ResumeLayout(False)
        Me.TabDetail.ResumeLayout(False)
        CType(Me.cmbDrLedger.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        CType(Me.cmbCrLedger.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbDrLedgerView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label42 As Label
    Friend WithEvents txtF_SrNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabDetail As TabControl
    Friend WithEvents CMSBillDetail As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents cmbDrLedger As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CMSMain As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtOutstanding As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label14 As Label
    Friend WithEvents dtpEntryDate As DateTimePicker
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSrNo As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtF_LedgerName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gbMainDetail As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents cmbCrLedger As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents Label1 As Label
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SelectAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UnSelectAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents cmbDrLedgerView As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lblVId As Label
    Friend WithEvents txtF_BillNo As Guna.UI2.WinForms.Guna2TextBox
End Class
