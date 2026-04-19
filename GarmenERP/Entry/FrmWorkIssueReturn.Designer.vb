<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmWorkIssueReturn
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmWorkIssueReturn))
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions6 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.TabWorkReturm = New System.Windows.Forms.TabPage()
        Me.TabWorkIssue = New System.Windows.Forms.TabPage()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.dtpIssueTo = New System.Windows.Forms.DateTimePicker()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtIssueExtraWage = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtpIssueFrom = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtIssueF_Barcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtIssueWage = New System.Windows.Forms.TextBox()
        Me.btnIssueRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbIssueLedgerName = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.SearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcWorkIssue = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvWorkIssue = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnWorkIssue = New DevExpress.XtraEditors.SimpleButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbIssueProcessName = New DevExpress.XtraEditors.LookUpEdit()
        Me.txtIssuePCS = New System.Windows.Forms.TextBox()
        Me.txtSize = New System.Windows.Forms.TextBox()
        Me.txtPCS = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpIssueDate = New System.Windows.Forms.DateTimePicker()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtIssueBarcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblItemId = New System.Windows.Forms.Label()
        Me.lblCuttingDetailId = New System.Windows.Forms.Label()
        Me.txtIssueTotalWage = New System.Windows.Forms.TextBox()
        Me.gbInfo = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.TbIR = New System.Windows.Forms.TabControl()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabWorkIssue.SuspendLayout()
        CType(Me.cmbIssueLedgerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcWorkIssue, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvWorkIssue, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbIssueProcessName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.TbIR.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabWorkReturm
        '
        Me.TabWorkReturm.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.TabWorkReturm.Location = New System.Drawing.Point(4, 27)
        Me.TabWorkReturm.Name = "TabWorkReturm"
        Me.TabWorkReturm.Padding = New System.Windows.Forms.Padding(3)
        Me.TabWorkReturm.Size = New System.Drawing.Size(1332, 677)
        Me.TabWorkReturm.TabIndex = 1
        Me.TabWorkReturm.Text = "Work Return"
        Me.TabWorkReturm.ToolTipText = "Worker Return Entry"
        '
        'TabWorkIssue
        '
        Me.TabWorkIssue.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.TabWorkIssue.Controls.Add(Me.Label6)
        Me.TabWorkIssue.Controls.Add(Me.Label9)
        Me.TabWorkIssue.Controls.Add(Me.dtpIssueTo)
        Me.TabWorkIssue.Controls.Add(Me.Label25)
        Me.TabWorkIssue.Controls.Add(Me.txtIssueExtraWage)
        Me.TabWorkIssue.Controls.Add(Me.Label8)
        Me.TabWorkIssue.Controls.Add(Me.dtpIssueFrom)
        Me.TabWorkIssue.Controls.Add(Me.Label4)
        Me.TabWorkIssue.Controls.Add(Me.txtIssueF_Barcode)
        Me.TabWorkIssue.Controls.Add(Me.txtIssueWage)
        Me.TabWorkIssue.Controls.Add(Me.btnIssueRefresh)
        Me.TabWorkIssue.Controls.Add(Me.cmbIssueLedgerName)
        Me.TabWorkIssue.Controls.Add(Me.gcWorkIssue)
        Me.TabWorkIssue.Controls.Add(Me.Label7)
        Me.TabWorkIssue.Controls.Add(Me.btnWorkIssue)
        Me.TabWorkIssue.Controls.Add(Me.Label5)
        Me.TabWorkIssue.Controls.Add(Me.cmbIssueProcessName)
        Me.TabWorkIssue.Controls.Add(Me.txtIssuePCS)
        Me.TabWorkIssue.Controls.Add(Me.txtSize)
        Me.TabWorkIssue.Controls.Add(Me.txtPCS)
        Me.TabWorkIssue.Controls.Add(Me.Label3)
        Me.TabWorkIssue.Controls.Add(Me.Label2)
        Me.TabWorkIssue.Controls.Add(Me.Label1)
        Me.TabWorkIssue.Controls.Add(Me.dtpIssueDate)
        Me.TabWorkIssue.Controls.Add(Me.Label50)
        Me.TabWorkIssue.Controls.Add(Me.Label11)
        Me.TabWorkIssue.Controls.Add(Me.txtIssueBarcode)
        Me.TabWorkIssue.Controls.Add(Me.GroupBox2)
        Me.TabWorkIssue.Controls.Add(Me.txtIssueTotalWage)
        Me.TabWorkIssue.Controls.Add(Me.gbInfo)
        Me.TabWorkIssue.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.TabWorkIssue.Location = New System.Drawing.Point(4, 27)
        Me.TabWorkIssue.Name = "TabWorkIssue"
        Me.TabWorkIssue.Padding = New System.Windows.Forms.Padding(3)
        Me.TabWorkIssue.Size = New System.Drawing.Size(1332, 677)
        Me.TabWorkIssue.TabIndex = 0
        Me.TabWorkIssue.Text = " Work Issue"
        Me.TabWorkIssue.ToolTipText = "Worker Issue Entry"
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.Location = New System.Drawing.Point(789, 104)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 18)
        Me.Label6.TabIndex = 305
        Me.Label6.Text = "From"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(1015, 26)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(38, 18)
        Me.Label9.TabIndex = 310
        Me.Label9.Text = "Total"
        '
        'dtpIssueTo
        '
        Me.dtpIssueTo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpIssueTo.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpIssueTo.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIssueTo.Location = New System.Drawing.Point(957, 102)
        Me.dtpIssueTo.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpIssueTo.Name = "dtpIssueTo"
        Me.dtpIssueTo.Size = New System.Drawing.Size(98, 22)
        Me.dtpIssueTo.TabIndex = 13
        Me.dtpIssueTo.TabStop = False
        '
        'Label25
        '
        Me.Label25.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label25.Location = New System.Drawing.Point(933, 104)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(22, 18)
        Me.Label25.TabIndex = 304
        Me.Label25.Text = "To"
        '
        'txtIssueExtraWage
        '
        Me.txtIssueExtraWage.BackColor = System.Drawing.Color.White
        Me.txtIssueExtraWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtIssueExtraWage.Location = New System.Drawing.Point(936, 48)
        Me.txtIssueExtraWage.MaxLength = 50
        Me.txtIssueExtraWage.Name = "txtIssueExtraWage"
        Me.txtIssueExtraWage.Size = New System.Drawing.Size(73, 25)
        Me.txtIssueExtraWage.TabIndex = 9
        Me.txtIssueExtraWage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(933, 26)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 18)
        Me.Label8.TabIndex = 310
        Me.Label8.Text = "Extra Wage"
        '
        'dtpIssueFrom
        '
        Me.dtpIssueFrom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpIssueFrom.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpIssueFrom.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIssueFrom.Location = New System.Drawing.Point(833, 102)
        Me.dtpIssueFrom.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpIssueFrom.Name = "dtpIssueFrom"
        Me.dtpIssueFrom.Size = New System.Drawing.Size(98, 22)
        Me.dtpIssueFrom.TabIndex = 12
        Me.dtpIssueFrom.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(655, 26)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(93, 18)
        Me.Label4.TabIndex = 295
        Me.Label4.Text = "Worker Name"
        '
        'txtIssueF_Barcode
        '
        Me.txtIssueF_Barcode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtIssueF_Barcode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtIssueF_Barcode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtIssueF_Barcode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtIssueF_Barcode.BorderRadius = 3
        Me.txtIssueF_Barcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtIssueF_Barcode.DefaultText = ""
        Me.txtIssueF_Barcode.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtIssueF_Barcode.ForeColor = System.Drawing.Color.Black
        Me.txtIssueF_Barcode.IconRight = CType(resources.GetObject("txtIssueF_Barcode.IconRight"), System.Drawing.Image)
        Me.txtIssueF_Barcode.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtIssueF_Barcode.Location = New System.Drawing.Point(1061, 101)
        Me.txtIssueF_Barcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtIssueF_Barcode.MaxLength = 100
        Me.txtIssueF_Barcode.Name = "txtIssueF_Barcode"
        Me.txtIssueF_Barcode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtIssueF_Barcode.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtIssueF_Barcode.PlaceholderText = "Search Barcode..."
        Me.txtIssueF_Barcode.SelectedText = ""
        Me.txtIssueF_Barcode.Size = New System.Drawing.Size(167, 24)
        Me.txtIssueF_Barcode.TabIndex = 14
        '
        'txtIssueWage
        '
        Me.txtIssueWage.BackColor = System.Drawing.SystemColors.Info
        Me.txtIssueWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtIssueWage.Location = New System.Drawing.Point(855, 48)
        Me.txtIssueWage.MaxLength = 50
        Me.txtIssueWage.Name = "txtIssueWage"
        Me.txtIssueWage.ReadOnly = True
        Me.txtIssueWage.Size = New System.Drawing.Size(73, 25)
        Me.txtIssueWage.TabIndex = 8
        Me.txtIssueWage.TabStop = False
        Me.txtIssueWage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnIssueRefresh
        '
        Me.btnIssueRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnIssueRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnIssueRefresh.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnIssueRefresh.Appearance.Options.UseFont = True
        Me.btnIssueRefresh.Appearance.Options.UseForeColor = True
        Me.btnIssueRefresh.ImageOptions.Image = CType(resources.GetObject("btnIssueRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnIssueRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnIssueRefresh.Location = New System.Drawing.Point(1239, 98)
        Me.btnIssueRefresh.Name = "btnIssueRefresh"
        Me.btnIssueRefresh.Size = New System.Drawing.Size(84, 31)
        Me.btnIssueRefresh.TabIndex = 15
        Me.btnIssueRefresh.Text = "&Refresh"
        '
        'cmbIssueLedgerName
        '
        Me.cmbIssueLedgerName.EditValue = ""
        Me.cmbIssueLedgerName.EnterMoveNextControl = True
        Me.cmbIssueLedgerName.Location = New System.Drawing.Point(655, 48)
        Me.cmbIssueLedgerName.Name = "cmbIssueLedgerName"
        Me.cmbIssueLedgerName.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbIssueLedgerName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbIssueLedgerName.Properties.Appearance.Options.UseBackColor = True
        Me.cmbIssueLedgerName.Properties.Appearance.Options.UseFont = True
        Me.cmbIssueLedgerName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbIssueLedgerName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbIssueLedgerName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions3), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions4, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbIssueLedgerName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbIssueLedgerName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbIssueLedgerName.Properties.NullText = ""
        Me.cmbIssueLedgerName.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbIssueLedgerName.Properties.View = Me.SearchLookUpEdit1View
        Me.cmbIssueLedgerName.Size = New System.Drawing.Size(189, 24)
        Me.cmbIssueLedgerName.TabIndex = 7
        '
        'SearchLookUpEdit1View
        '
        Me.SearchLookUpEdit1View.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = True
        Me.SearchLookUpEdit1View.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SearchLookUpEdit1View.Appearance.Row.Options.UseFont = True
        Me.SearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.SearchLookUpEdit1View.Name = "SearchLookUpEdit1View"
        Me.SearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.SearchLookUpEdit1View.OptionsView.ShowGroupPanel = False
        Me.SearchLookUpEdit1View.RowHeight = 25
        '
        'gcWorkIssue
        '
        Me.gcWorkIssue.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcWorkIssue.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcWorkIssue.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gcWorkIssue.Location = New System.Drawing.Point(6, 133)
        Me.gcWorkIssue.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcWorkIssue.MainView = Me.gvWorkIssue
        Me.gcWorkIssue.Name = "gcWorkIssue"
        Me.gcWorkIssue.Size = New System.Drawing.Size(1317, 530)
        Me.gcWorkIssue.TabIndex = 16
        Me.gcWorkIssue.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvWorkIssue, Me.GridView1})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 92)
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gvWorkIssue
        '
        Me.gvWorkIssue.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvWorkIssue.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvWorkIssue.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvWorkIssue.Appearance.Row.Options.UseFont = True
        Me.gvWorkIssue.GridControl = Me.gcWorkIssue
        Me.gvWorkIssue.GroupPanelText = "All Department "
        Me.gvWorkIssue.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvWorkIssue.Name = "gvWorkIssue"
        Me.gvWorkIssue.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvWorkIssue.OptionsBehavior.Editable = False
        Me.gvWorkIssue.OptionsMenu.EnableFooterMenu = False
        Me.gvWorkIssue.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvWorkIssue.OptionsView.EnableAppearanceEvenRow = True
        Me.gvWorkIssue.OptionsView.EnableAppearanceOddRow = True
        Me.gvWorkIssue.OptionsView.ShowAutoFilterRow = True
        Me.gvWorkIssue.OptionsView.ShowFooter = True
        Me.gvWorkIssue.OptionsView.ShowGroupPanel = False
        Me.gvWorkIssue.RowHeight = 30
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gcWorkIssue
        Me.GridView1.Name = "GridView1"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(852, 26)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(42, 18)
        Me.Label7.TabIndex = 308
        Me.Label7.Text = "Wage"
        '
        'btnWorkIssue
        '
        Me.btnWorkIssue.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnWorkIssue.Appearance.ForeColor = System.Drawing.Color.Green
        Me.btnWorkIssue.Appearance.Options.UseFont = True
        Me.btnWorkIssue.Appearance.Options.UseForeColor = True
        Me.btnWorkIssue.ImageOptions.Image = CType(resources.GetObject("btnWorkIssue.ImageOptions.Image"), System.Drawing.Image)
        Me.btnWorkIssue.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnWorkIssue.Location = New System.Drawing.Point(1098, 37)
        Me.btnWorkIssue.Name = "btnWorkIssue"
        Me.btnWorkIssue.Size = New System.Drawing.Size(143, 35)
        Me.btnWorkIssue.TabIndex = 11
        Me.btnWorkIssue.Text = "Assign Worker"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(521, 26)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 18)
        Me.Label5.TabIndex = 296
        Me.Label5.Text = "Process Name"
        '
        'cmbIssueProcessName
        '
        Me.cmbIssueProcessName.EditValue = "-"
        Me.cmbIssueProcessName.EnterMoveNextControl = True
        Me.cmbIssueProcessName.Location = New System.Drawing.Point(524, 49)
        Me.cmbIssueProcessName.Name = "cmbIssueProcessName"
        Me.cmbIssueProcessName.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbIssueProcessName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbIssueProcessName.Properties.Appearance.Options.UseBackColor = True
        Me.cmbIssueProcessName.Properties.Appearance.Options.UseFont = True
        Me.cmbIssueProcessName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbIssueProcessName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbIssueProcessName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbIssueProcessName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions5.Image = CType(resources.GetObject("EditorButtonImageOptions5.Image"), System.Drawing.Image)
        EditorButtonImageOptions6.Image = CType(resources.GetObject("EditorButtonImageOptions6.Image"), System.Drawing.Image)
        Me.cmbIssueProcessName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions5), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions6, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbIssueProcessName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbIssueProcessName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbIssueProcessName.Properties.NullText = ""
        Me.cmbIssueProcessName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbIssueProcessName.Size = New System.Drawing.Size(125, 22)
        Me.cmbIssueProcessName.TabIndex = 6
        '
        'txtIssuePCS
        '
        Me.txtIssuePCS.BackColor = System.Drawing.SystemColors.Info
        Me.txtIssuePCS.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIssuePCS.Location = New System.Drawing.Point(450, 47)
        Me.txtIssuePCS.MaxLength = 50
        Me.txtIssuePCS.Name = "txtIssuePCS"
        Me.txtIssuePCS.ReadOnly = True
        Me.txtIssuePCS.Size = New System.Drawing.Size(68, 26)
        Me.txtIssuePCS.TabIndex = 5
        Me.txtIssuePCS.TabStop = False
        Me.txtIssuePCS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSize
        '
        Me.txtSize.BackColor = System.Drawing.SystemColors.Info
        Me.txtSize.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtSize.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtSize.Location = New System.Drawing.Point(302, 47)
        Me.txtSize.MaxLength = 50
        Me.txtSize.Name = "txtSize"
        Me.txtSize.ReadOnly = True
        Me.txtSize.Size = New System.Drawing.Size(68, 25)
        Me.txtSize.TabIndex = 3
        Me.txtSize.TabStop = False
        Me.txtSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtPCS
        '
        Me.txtPCS.BackColor = System.Drawing.SystemColors.Info
        Me.txtPCS.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtPCS.Location = New System.Drawing.Point(376, 47)
        Me.txtPCS.MaxLength = 50
        Me.txtPCS.Name = "txtPCS"
        Me.txtPCS.ReadOnly = True
        Me.txtPCS.Size = New System.Drawing.Size(68, 25)
        Me.txtPCS.TabIndex = 4
        Me.txtPCS.TabStop = False
        Me.txtPCS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(447, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 18)
        Me.Label3.TabIndex = 292
        Me.Label3.Text = "Issue PCS"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(146, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(89, 18)
        Me.Label2.TabIndex = 290
        Me.Label2.Text = "Scan Barcode"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(302, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(33, 18)
        Me.Label1.TabIndex = 288
        Me.Label1.Text = "Size"
        '
        'dtpIssueDate
        '
        Me.dtpIssueDate.Cursor = System.Windows.Forms.Cursors.Default
        Me.dtpIssueDate.CustomFormat = "dd/MM/yyyy "
        Me.dtpIssueDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpIssueDate.Location = New System.Drawing.Point(14, 48)
        Me.dtpIssueDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpIssueDate.Name = "dtpIssueDate"
        Me.dtpIssueDate.Size = New System.Drawing.Size(130, 22)
        Me.dtpIssueDate.TabIndex = 1
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label50.ForeColor = System.Drawing.Color.Black
        Me.Label50.Location = New System.Drawing.Point(16, 26)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(72, 18)
        Me.Label50.TabIndex = 286
        Me.Label50.Text = "Issue Date"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(383, 26)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(31, 18)
        Me.Label11.TabIndex = 278
        Me.Label11.Text = "PCS"
        '
        'txtIssueBarcode
        '
        Me.txtIssueBarcode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtIssueBarcode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtIssueBarcode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtIssueBarcode.BorderRadius = 3
        Me.txtIssueBarcode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtIssueBarcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtIssueBarcode.DefaultText = ""
        Me.txtIssueBarcode.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtIssueBarcode.ForeColor = System.Drawing.Color.Black
        Me.txtIssueBarcode.IconRight = CType(resources.GetObject("txtIssueBarcode.IconRight"), System.Drawing.Image)
        Me.txtIssueBarcode.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtIssueBarcode.Location = New System.Drawing.Point(149, 48)
        Me.txtIssueBarcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtIssueBarcode.MaxLength = 100
        Me.txtIssueBarcode.Name = "txtIssueBarcode"
        Me.txtIssueBarcode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtIssueBarcode.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtIssueBarcode.PlaceholderText = "CUT-1001-M"
        Me.txtIssueBarcode.SelectedText = ""
        Me.txtIssueBarcode.Size = New System.Drawing.Size(147, 24)
        Me.txtIssueBarcode.TabIndex = 2
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.lblItemId)
        Me.GroupBox2.Controls.Add(Me.lblCuttingDetailId)
        Me.GroupBox2.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Navy
        Me.GroupBox2.Location = New System.Drawing.Point(3, 84)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1321, 585)
        Me.GroupBox2.TabIndex = 306
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "View WorkIssue Data"
        '
        'lblItemId
        '
        Me.lblItemId.AutoSize = True
        Me.lblItemId.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemId.ForeColor = System.Drawing.Color.Black
        Me.lblItemId.Location = New System.Drawing.Point(541, 22)
        Me.lblItemId.Name = "lblItemId"
        Me.lblItemId.Size = New System.Drawing.Size(65, 18)
        Me.lblItemId.TabIndex = 308
        Me.lblItemId.Text = "lblItemId"
        Me.lblItemId.Visible = False
        '
        'lblCuttingDetailId
        '
        Me.lblCuttingDetailId.AutoSize = True
        Me.lblCuttingDetailId.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCuttingDetailId.ForeColor = System.Drawing.Color.Black
        Me.lblCuttingDetailId.Location = New System.Drawing.Point(227, 14)
        Me.lblCuttingDetailId.Name = "lblCuttingDetailId"
        Me.lblCuttingDetailId.Size = New System.Drawing.Size(117, 18)
        Me.lblCuttingDetailId.TabIndex = 307
        Me.lblCuttingDetailId.Text = "lblCuttingDetailId"
        Me.lblCuttingDetailId.Visible = False
        '
        'txtIssueTotalWage
        '
        Me.txtIssueTotalWage.BackColor = System.Drawing.SystemColors.Info
        Me.txtIssueTotalWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtIssueTotalWage.Location = New System.Drawing.Point(1015, 48)
        Me.txtIssueTotalWage.MaxLength = 50
        Me.txtIssueTotalWage.Name = "txtIssueTotalWage"
        Me.txtIssueTotalWage.ReadOnly = True
        Me.txtIssueTotalWage.Size = New System.Drawing.Size(73, 25)
        Me.txtIssueTotalWage.TabIndex = 10
        Me.txtIssueTotalWage.TabStop = False
        Me.txtIssueTotalWage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'gbInfo
        '
        Me.gbInfo.BorderColor = System.Drawing.Color.Silver
        Me.gbInfo.BorderRadius = 4
        Me.gbInfo.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gbInfo.CustomBorderThickness = New System.Windows.Forms.Padding(0, 19, 0, 0)
        Me.gbInfo.Dock = System.Windows.Forms.DockStyle.Top
        Me.gbInfo.FillColor = System.Drawing.SystemColors.Control
        Me.gbInfo.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbInfo.Location = New System.Drawing.Point(3, 3)
        Me.gbInfo.Name = "gbInfo"
        Me.gbInfo.Size = New System.Drawing.Size(1326, 75)
        Me.gbInfo.TabIndex = 0
        Me.gbInfo.TabStop = False
        Me.gbInfo.Text = "WorkIssue Entry"
        Me.gbInfo.TextOffset = New System.Drawing.Point(0, -12)
        '
        'TbIR
        '
        Me.TbIR.Controls.Add(Me.TabWorkIssue)
        Me.TbIR.Controls.Add(Me.TabWorkReturm)
        Me.TbIR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.TbIR.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TbIR.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TbIR.Location = New System.Drawing.Point(0, 0)
        Me.TbIR.Name = "TbIR"
        Me.TbIR.SelectedIndex = 0
        Me.TbIR.Size = New System.Drawing.Size(1340, 708)
        Me.TbIR.TabIndex = 0
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'FrmWorkIssueReturn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1340, 708)
        Me.Controls.Add(Me.TbIR)
        Me.Name = "FrmWorkIssueReturn"
        Me.Text = "WorkIssue / Return"
        Me.TabWorkIssue.ResumeLayout(False)
        Me.TabWorkIssue.PerformLayout()
        CType(Me.cmbIssueLedgerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcWorkIssue, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvWorkIssue, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbIssueProcessName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.TbIR.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabWorkReturm As TabPage
    Friend WithEvents TabWorkIssue As TabPage
    Friend WithEvents gcWorkIssue As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvWorkIssue As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnWorkIssue As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbIssueProcessName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents cmbIssueLedgerName As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents SearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents txtIssuePCS As TextBox
    Friend WithEvents txtSize As TextBox
    Friend WithEvents txtPCS As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtpIssueDate As DateTimePicker
    Friend WithEvents Label50 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtIssueBarcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents TbIR As TabControl
    Friend WithEvents Label6 As Label
    Friend WithEvents dtpIssueTo As DateTimePicker
    Friend WithEvents Label25 As Label
    Friend WithEvents dtpIssueFrom As DateTimePicker
    Friend WithEvents txtIssueF_Barcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnIssueRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents gbInfo As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblCuttingDetailId As Label
    Friend WithEvents txtIssueWage As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtIssueTotalWage As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtIssueExtraWage As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents lblItemId As Label
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
End Class
