<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCuttingMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCuttingMaster))
        Dim EditorButtonImageOptions7 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions8 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.PrintBarCodeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewBarCodeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.lblCuttingId = New System.Windows.Forms.Label()
        Me.gbInfo = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.txtItemDetail = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtTotalWage = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtExtraWage = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtWage = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtWastageQty = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtQty = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtLayer = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtGSM = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtPano = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbFabricId = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbPatternCode = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.dtpEntryDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.txtEntryNo = New System.Windows.Forms.TextBox()
        Me.cmbLedgerName = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.SearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lblType = New System.Windows.Forms.Label()
        Me.txtKG = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.gcSize = New DevExpress.XtraGrid.GridControl()
        Me.CMSDetail = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvSize = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.CuttingDetailId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.BarCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Size = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Qty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.txtF_Barcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.gbInfo.SuspendLayout()
        CType(Me.cmbFabricId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbPatternCode.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbLedgerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.gcSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSDetail.SuspendLayout()
        CType(Me.gvSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PrintBarCodeToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem, Me.ViewBarCodeToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 114)
        '
        'PrintBarCodeToolStripMenuItem
        '
        Me.PrintBarCodeToolStripMenuItem.Name = "PrintBarCodeToolStripMenuItem"
        Me.PrintBarCodeToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.PrintBarCodeToolStripMenuItem.Text = "Print BarCode"
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'ViewBarCodeToolStripMenuItem
        '
        Me.ViewBarCodeToolStripMenuItem.Name = "ViewBarCodeToolStripMenuItem"
        Me.ViewBarCodeToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ViewBarCodeToolStripMenuItem.Text = "View BarCode"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(941, 572)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(73, 31)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Re&fresh"
        '
        'lblCuttingId
        '
        Me.lblCuttingId.AutoSize = True
        Me.lblCuttingId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCuttingId.ForeColor = System.Drawing.Color.Black
        Me.lblCuttingId.Location = New System.Drawing.Point(412, 507)
        Me.lblCuttingId.Name = "lblCuttingId"
        Me.lblCuttingId.Size = New System.Drawing.Size(73, 13)
        Me.lblCuttingId.TabIndex = 60
        Me.lblCuttingId.Text = "lblCuttingId"
        Me.lblCuttingId.Visible = False
        '
        'gbInfo
        '
        Me.gbInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbInfo.BorderColor = System.Drawing.Color.Silver
        Me.gbInfo.BorderRadius = 4
        Me.gbInfo.Controls.Add(Me.txtItemDetail)
        Me.gbInfo.Controls.Add(Me.Label16)
        Me.gbInfo.Controls.Add(Me.ComboBox1)
        Me.gbInfo.Controls.Add(Me.txtRemark)
        Me.gbInfo.Controls.Add(Me.Label15)
        Me.gbInfo.Controls.Add(Me.txtTotalWage)
        Me.gbInfo.Controls.Add(Me.Label14)
        Me.gbInfo.Controls.Add(Me.txtExtraWage)
        Me.gbInfo.Controls.Add(Me.Label13)
        Me.gbInfo.Controls.Add(Me.txtWage)
        Me.gbInfo.Controls.Add(Me.Label12)
        Me.gbInfo.Controls.Add(Me.txtWastageQty)
        Me.gbInfo.Controls.Add(Me.Label11)
        Me.gbInfo.Controls.Add(Me.txtQty)
        Me.gbInfo.Controls.Add(Me.Label9)
        Me.gbInfo.Controls.Add(Me.txtLayer)
        Me.gbInfo.Controls.Add(Me.Label7)
        Me.gbInfo.Controls.Add(Me.txtGSM)
        Me.gbInfo.Controls.Add(Me.Label8)
        Me.gbInfo.Controls.Add(Me.txtPano)
        Me.gbInfo.Controls.Add(Me.Label6)
        Me.gbInfo.Controls.Add(Me.Label5)
        Me.gbInfo.Controls.Add(Me.cmbFabricId)
        Me.gbInfo.Controls.Add(Me.Label4)
        Me.gbInfo.Controls.Add(Me.cmbPatternCode)
        Me.gbInfo.Controls.Add(Me.Label10)
        Me.gbInfo.Controls.Add(Me.dtpEntryDate)
        Me.gbInfo.Controls.Add(Me.Label1)
        Me.gbInfo.Controls.Add(Me.Label50)
        Me.gbInfo.Controls.Add(Me.txtEntryNo)
        Me.gbInfo.Controls.Add(Me.cmbLedgerName)
        Me.gbInfo.Controls.Add(Me.lblType)
        Me.gbInfo.Controls.Add(Me.txtKG)
        Me.gbInfo.Controls.Add(Me.Label3)
        Me.gbInfo.Controls.Add(Me.GroupBox2)
        Me.gbInfo.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gbInfo.CustomBorderThickness = New System.Windows.Forms.Padding(0, 19, 0, 0)
        Me.gbInfo.Enabled = False
        Me.gbInfo.FillColor = System.Drawing.SystemColors.Control
        Me.gbInfo.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbInfo.Location = New System.Drawing.Point(7, 6)
        Me.gbInfo.Name = "gbInfo"
        Me.gbInfo.Size = New System.Drawing.Size(1007, 424)
        Me.gbInfo.TabIndex = 1
        Me.gbInfo.TabStop = False
        Me.gbInfo.Text = "Cutting Entry"
        Me.gbInfo.TextOffset = New System.Drawing.Point(0, -12)
        '
        'txtItemDetail
        '
        Me.txtItemDetail.BackColor = System.Drawing.SystemColors.Info
        Me.txtItemDetail.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemDetail.ForeColor = System.Drawing.Color.Blue
        Me.txtItemDetail.Location = New System.Drawing.Point(640, 58)
        Me.txtItemDetail.MaxLength = 50
        Me.txtItemDetail.Name = "txtItemDetail"
        Me.txtItemDetail.ReadOnly = True
        Me.txtItemDetail.Size = New System.Drawing.Size(197, 26)
        Me.txtItemDetail.TabIndex = 5
        Me.txtItemDetail.TabStop = False
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(586, 61)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(45, 18)
        Me.Label16.TabIndex = 285
        Me.Label16.Text = "Detail"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(118, 399)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 25)
        Me.ComboBox1.TabIndex = 259
        Me.ComboBox1.Visible = False
        '
        'txtRemark
        '
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtRemark.Location = New System.Drawing.Point(306, 58)
        Me.txtRemark.MaxLength = 50
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(229, 25)
        Me.txtRemark.TabIndex = 3
        Me.txtRemark.TabStop = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(246, 61)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(55, 18)
        Me.Label15.TabIndex = 281
        Me.Label15.Text = "Remark"
        '
        'txtTotalWage
        '
        Me.txtTotalWage.BackColor = System.Drawing.SystemColors.Info
        Me.txtTotalWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtTotalWage.Location = New System.Drawing.Point(907, 123)
        Me.txtTotalWage.MaxLength = 50
        Me.txtTotalWage.Name = "txtTotalWage"
        Me.txtTotalWage.ReadOnly = True
        Me.txtTotalWage.Size = New System.Drawing.Size(91, 25)
        Me.txtTotalWage.TabIndex = 279
        Me.txtTotalWage.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(907, 102)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(75, 18)
        Me.Label14.TabIndex = 280
        Me.Label14.Text = "Total Wage"
        '
        'txtExtraWage
        '
        Me.txtExtraWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtExtraWage.Location = New System.Drawing.Point(822, 123)
        Me.txtExtraWage.MaxLength = 50
        Me.txtExtraWage.Name = "txtExtraWage"
        Me.txtExtraWage.Size = New System.Drawing.Size(78, 25)
        Me.txtExtraWage.TabIndex = 14
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(822, 102)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(76, 18)
        Me.Label13.TabIndex = 278
        Me.Label13.Text = "Extra Wage"
        '
        'txtWage
        '
        Me.txtWage.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtWage.Location = New System.Drawing.Point(737, 123)
        Me.txtWage.MaxLength = 50
        Me.txtWage.Name = "txtWage"
        Me.txtWage.Size = New System.Drawing.Size(78, 25)
        Me.txtWage.TabIndex = 13
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(737, 102)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(42, 18)
        Me.Label12.TabIndex = 276
        Me.Label12.Text = "Wage"
        '
        'txtWastageQty
        '
        Me.txtWastageQty.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtWastageQty.Location = New System.Drawing.Point(568, 123)
        Me.txtWastageQty.MaxLength = 50
        Me.txtWastageQty.Name = "txtWastageQty"
        Me.txtWastageQty.Size = New System.Drawing.Size(78, 25)
        Me.txtWastageQty.TabIndex = 11
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(568, 102)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 18)
        Me.Label11.TabIndex = 274
        Me.Label11.Text = "West Mtr"
        '
        'txtQty
        '
        Me.txtQty.BackColor = System.Drawing.SystemColors.Info
        Me.txtQty.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtQty.Location = New System.Drawing.Point(652, 123)
        Me.txtQty.MaxLength = 50
        Me.txtQty.Name = "txtQty"
        Me.txtQty.ReadOnly = True
        Me.txtQty.Size = New System.Drawing.Size(78, 25)
        Me.txtQty.TabIndex = 12
        Me.txtQty.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(652, 102)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(31, 18)
        Me.Label9.TabIndex = 272
        Me.Label9.Text = "PCS"
        '
        'txtLayer
        '
        Me.txtLayer.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtLayer.Location = New System.Drawing.Point(482, 123)
        Me.txtLayer.MaxLength = 50
        Me.txtLayer.Name = "txtLayer"
        Me.txtLayer.Size = New System.Drawing.Size(78, 25)
        Me.txtLayer.TabIndex = 10
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(482, 102)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(41, 18)
        Me.Label7.TabIndex = 270
        Me.Label7.Text = "Layer"
        '
        'txtGSM
        '
        Me.txtGSM.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtGSM.Location = New System.Drawing.Point(395, 123)
        Me.txtGSM.MaxLength = 50
        Me.txtGSM.Name = "txtGSM"
        Me.txtGSM.Size = New System.Drawing.Size(78, 25)
        Me.txtGSM.TabIndex = 9
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(395, 102)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(36, 18)
        Me.Label8.TabIndex = 268
        Me.Label8.Text = "GSM"
        '
        'txtPano
        '
        Me.txtPano.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtPano.Location = New System.Drawing.Point(309, 123)
        Me.txtPano.MaxLength = 50
        Me.txtPano.Name = "txtPano"
        Me.txtPano.Size = New System.Drawing.Size(78, 25)
        Me.txtPano.TabIndex = 8
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(309, 102)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 18)
        Me.Label6.TabIndex = 266
        Me.Label6.Text = "Pano"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(11, 102)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(85, 18)
        Me.Label5.TabIndex = 264
        Me.Label5.Text = "Fabric Name"
        '
        'cmbFabricId
        '
        Me.cmbFabricId.Location = New System.Drawing.Point(11, 123)
        Me.cmbFabricId.Name = "cmbFabricId"
        Me.cmbFabricId.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbFabricId.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbFabricId.Properties.Appearance.Options.UseBackColor = True
        Me.cmbFabricId.Properties.Appearance.Options.UseFont = True
        Me.cmbFabricId.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbFabricId.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbFabricId.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions7), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions8, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbFabricId.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbFabricId.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbFabricId.Properties.NullText = ""
        Me.cmbFabricId.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbFabricId.Properties.View = Me.GridView2
        Me.cmbFabricId.Size = New System.Drawing.Size(205, 24)
        Me.cmbFabricId.TabIndex = 6
        '
        'GridView2
        '
        Me.GridView2.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView2.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView2.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView2.Appearance.Row.Options.UseFont = True
        Me.GridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView2.OptionsView.ShowGroupPanel = False
        Me.GridView2.RowHeight = 25
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(540, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 18)
        Me.Label4.TabIndex = 262
        Me.Label4.Text = "Pattern Name"
        '
        'cmbPatternCode
        '
        Me.cmbPatternCode.Location = New System.Drawing.Point(640, 29)
        Me.cmbPatternCode.Name = "cmbPatternCode"
        Me.cmbPatternCode.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbPatternCode.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbPatternCode.Properties.Appearance.Options.UseBackColor = True
        Me.cmbPatternCode.Properties.Appearance.Options.UseFont = True
        Me.cmbPatternCode.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbPatternCode.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbPatternCode.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbPatternCode.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbPatternCode.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbPatternCode.Properties.NullText = ""
        Me.cmbPatternCode.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbPatternCode.Properties.View = Me.GridView1
        Me.cmbPatternCode.Size = New System.Drawing.Size(197, 24)
        Me.cmbPatternCode.TabIndex = 4
        '
        'GridView1
        '
        Me.GridView1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView1.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.Row.Options.UseFont = True
        Me.GridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        Me.GridView1.RowHeight = 25
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(11, 61)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(61, 18)
        Me.Label10.TabIndex = 258
        Me.Label10.Text = "Entry No"
        '
        'dtpEntryDate
        '
        Me.dtpEntryDate.Cursor = System.Windows.Forms.Cursors.Default
        Me.dtpEntryDate.CustomFormat = "dd/MM/yyyy "
        Me.dtpEntryDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpEntryDate.Location = New System.Drawing.Point(89, 30)
        Me.dtpEntryDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpEntryDate.Name = "dtpEntryDate"
        Me.dtpEntryDate.Size = New System.Drawing.Size(112, 22)
        Me.dtpEntryDate.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(210, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 18)
        Me.Label1.TabIndex = 257
        Me.Label1.Text = "Master Name"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label50.ForeColor = System.Drawing.Color.Black
        Me.Label50.Location = New System.Drawing.Point(11, 32)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(72, 18)
        Me.Label50.TabIndex = 256
        Me.Label50.Text = "Entry Date"
        '
        'txtEntryNo
        '
        Me.txtEntryNo.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtEntryNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtEntryNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtEntryNo.Location = New System.Drawing.Point(89, 58)
        Me.txtEntryNo.MaxLength = 10
        Me.txtEntryNo.Name = "txtEntryNo"
        Me.txtEntryNo.Size = New System.Drawing.Size(112, 24)
        Me.txtEntryNo.TabIndex = 1
        Me.txtEntryNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'cmbLedgerName
        '
        Me.cmbLedgerName.Location = New System.Drawing.Point(306, 29)
        Me.cmbLedgerName.Name = "cmbLedgerName"
        Me.cmbLedgerName.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbLedgerName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbLedgerName.Properties.Appearance.Options.UseBackColor = True
        Me.cmbLedgerName.Properties.Appearance.Options.UseFont = True
        Me.cmbLedgerName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbLedgerName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbLedgerName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions3), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions4, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbLedgerName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbLedgerName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbLedgerName.Properties.NullText = ""
        Me.cmbLedgerName.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbLedgerName.Properties.View = Me.SearchLookUpEdit1View
        Me.cmbLedgerName.Size = New System.Drawing.Size(228, 24)
        Me.cmbLedgerName.TabIndex = 2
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
        'lblType
        '
        Me.lblType.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblType.AutoSize = True
        Me.lblType.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblType.Font = New System.Drawing.Font("Calibri", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblType.ForeColor = System.Drawing.Color.Black
        Me.lblType.Location = New System.Drawing.Point(875, 24)
        Me.lblType.Name = "lblType"
        Me.lblType.Size = New System.Drawing.Size(126, 23)
        Me.lblType.TabIndex = 33
        Me.lblType.Text = "CUTTING Entry"
        '
        'txtKG
        '
        Me.txtKG.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtKG.Location = New System.Drawing.Point(224, 123)
        Me.txtKG.MaxLength = 50
        Me.txtKG.Name = "txtKG"
        Me.txtKG.Size = New System.Drawing.Size(78, 25)
        Me.txtKG.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(224, 102)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(24, 18)
        Me.Label3.TabIndex = 32
        Me.Label3.Text = "KG"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.gcSize)
        Me.GroupBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Navy
        Me.GroupBox2.Location = New System.Drawing.Point(11, 155)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(989, 264)
        Me.GroupBox2.TabIndex = 284
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Size Wise PCS"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(121, 251)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 18)
        Me.Label2.TabIndex = 260
        Me.Label2.Text = "WorkType"
        Me.Label2.Visible = False
        '
        'gcSize
        '
        Me.gcSize.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcSize.ContextMenuStrip = Me.CMSDetail
        Me.gcSize.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcSize.Location = New System.Drawing.Point(6, 20)
        Me.gcSize.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcSize.MainView = Me.gvSize
        Me.gcSize.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcSize.Name = "gcSize"
        Me.gcSize.Size = New System.Drawing.Size(977, 239)
        Me.gcSize.TabIndex = 0
        Me.gcSize.TabStop = False
        Me.gcSize.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvSize})
        '
        'CMSDetail
        '
        Me.CMSDetail.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSDetail.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSDetail.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem2, Me.ToolStripMenuItem3})
        Me.CMSDetail.Name = "ContextMenuStrip1"
        Me.CMSDetail.Size = New System.Drawing.Size(179, 48)
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem2.Text = "Rename Column"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem3.Text = "Save Layout"
        '
        'gvSize
        '
        Me.gvSize.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvSize.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.gvSize.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvSize.Appearance.FocusedCell.Options.UseFont = True
        Me.gvSize.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvSize.Appearance.FooterPanel.Options.UseFont = True
        Me.gvSize.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSize.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvSize.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.gvSize.Appearance.Row.Options.UseFont = True
        Me.gvSize.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.CuttingDetailId, Me.ItemId, Me.BarCode, Me.Size, Me.Qty})
        Me.gvSize.GridControl = Me.gcSize
        Me.gvSize.Name = "gvSize"
        Me.gvSize.OptionsCustomization.AllowSort = False
        Me.gvSize.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvSize.OptionsView.EnableAppearanceEvenRow = True
        Me.gvSize.OptionsView.EnableAppearanceOddRow = True
        Me.gvSize.OptionsView.ShowFooter = True
        Me.gvSize.OptionsView.ShowGroupExpandCollapseButtons = False
        Me.gvSize.OptionsView.ShowGroupPanel = False
        Me.gvSize.RowHeight = 28
        '
        'CuttingDetailId
        '
        Me.CuttingDetailId.Caption = "CuttingDetailId"
        Me.CuttingDetailId.FieldName = "CuttingDetailId"
        Me.CuttingDetailId.Name = "CuttingDetailId"
        Me.CuttingDetailId.OptionsColumn.AllowEdit = False
        Me.CuttingDetailId.OptionsColumn.ReadOnly = True
        '
        'ItemId
        '
        Me.ItemId.Caption = "ItemId"
        Me.ItemId.FieldName = "ItemId"
        Me.ItemId.Name = "ItemId"
        Me.ItemId.OptionsColumn.AllowEdit = False
        Me.ItemId.OptionsColumn.ReadOnly = True
        '
        'BarCode
        '
        Me.BarCode.Caption = "BarCode"
        Me.BarCode.FieldName = "BarCode"
        Me.BarCode.Name = "BarCode"
        Me.BarCode.OptionsColumn.AllowEdit = False
        Me.BarCode.OptionsColumn.ReadOnly = True
        Me.BarCode.Visible = True
        Me.BarCode.VisibleIndex = 0
        Me.BarCode.Width = 357
        '
        'Size
        '
        Me.Size.AppearanceCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.Size.AppearanceCell.Options.UseFont = True
        Me.Size.AppearanceCell.Options.UseTextOptions = True
        Me.Size.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Size.AppearanceHeader.Options.UseTextOptions = True
        Me.Size.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Size.Caption = "Size"
        Me.Size.FieldName = "Size"
        Me.Size.Name = "Size"
        Me.Size.OptionsColumn.AllowEdit = False
        Me.Size.OptionsColumn.AllowFocus = False
        Me.Size.OptionsColumn.ReadOnly = True
        Me.Size.Visible = True
        Me.Size.VisibleIndex = 1
        Me.Size.Width = 88
        '
        'Qty
        '
        Me.Qty.AppearanceCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.Qty.AppearanceCell.ForeColor = System.Drawing.Color.Blue
        Me.Qty.AppearanceCell.Options.UseFont = True
        Me.Qty.AppearanceCell.Options.UseForeColor = True
        Me.Qty.AppearanceCell.Options.UseTextOptions = True
        Me.Qty.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Qty.AppearanceHeader.Options.UseTextOptions = True
        Me.Qty.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Qty.Caption = "Enter PCS"
        Me.Qty.FieldName = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Qty", "Total PCS = {0:0.##}")})
        Me.Qty.Visible = True
        Me.Qty.VisibleIndex = 2
        Me.Qty.Width = 357
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        Me.gvData.RowHeight = 30
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gcData.Location = New System.Drawing.Point(7, 436)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1007, 130)
        Me.gcData.TabIndex = 8
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(80, 572)
        Me.btnEdit.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(63, 31)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Edit"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Appearance.ForeColor = System.Drawing.Color.Green
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.Appearance.Options.UseForeColor = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(154, 572)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 31)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCancel.Location = New System.Drawing.Point(300, 572)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(63, 31)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.Text = "&Cansel"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.Appearance.Options.UseForeColor = True
        Me.btnDelete.ImageOptions.Image = Global.GarmentERP.My.Resources.Resources.trash_16x161
        Me.btnDelete.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(229, 572)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(63, 31)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "&Delete"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.Appearance.Options.UseForeColor = True
        Me.btnClose.ImageOptions.Image = CType(resources.GetObject("btnClose.ImageOptions.Image"), System.Drawing.Image)
        Me.btnClose.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(372, 572)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(63, 31)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "&Close"
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.Appearance.Options.UseForeColor = True
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnAdd.ImageOptions.Image = Global.GarmentERP.My.Resources.Resources.add_16x162
        Me.btnAdd.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnAdd.Location = New System.Drawing.Point(7, 572)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 31)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        '
        'txtF_Barcode
        '
        Me.txtF_Barcode.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_Barcode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_Barcode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_Barcode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_Barcode.BorderRadius = 3
        Me.txtF_Barcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_Barcode.DefaultText = ""
        Me.txtF_Barcode.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_Barcode.ForeColor = System.Drawing.Color.Black
        Me.txtF_Barcode.IconRight = CType(resources.GetObject("txtF_Barcode.IconRight"), System.Drawing.Image)
        Me.txtF_Barcode.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_Barcode.Location = New System.Drawing.Point(668, 576)
        Me.txtF_Barcode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_Barcode.MaxLength = 100
        Me.txtF_Barcode.Name = "txtF_Barcode"
        Me.txtF_Barcode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_Barcode.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_Barcode.PlaceholderText = "CUT-1001-M"
        Me.txtF_Barcode.SelectedText = ""
        Me.txtF_Barcode.Size = New System.Drawing.Size(147, 24)
        Me.txtF_Barcode.TabIndex = 62
        '
        'dtpToDate
        '
        Me.dtpToDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpToDate.Location = New System.Drawing.Point(564, 577)
        Me.dtpToDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(98, 22)
        Me.dtpToDate.TabIndex = 196
        Me.dtpToDate.TabStop = False
        '
        'Label25
        '
        Me.Label25.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label25.Location = New System.Drawing.Point(540, 579)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(22, 18)
        Me.Label25.TabIndex = 197
        Me.Label25.Text = "To"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFromDate.Location = New System.Drawing.Point(440, 577)
        Me.dtpFromDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(98, 22)
        Me.dtpFromDate.TabIndex = 195
        Me.dtpFromDate.TabStop = False
        '
        'FrmCuttingMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1023, 607)
        Me.Controls.Add(Me.dtpToDate)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.dtpFromDate)
        Me.Controls.Add(Me.txtF_Barcode)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lblCuttingId)
        Me.Controls.Add(Me.gbInfo)
        Me.Controls.Add(Me.gcData)
        Me.Name = "FrmCuttingMaster"
        Me.Text = "Cutting Master"
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.gbInfo.ResumeLayout(False)
        Me.gbInfo.PerformLayout()
        CType(Me.cmbFabricId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbPatternCode.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbLedgerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.gcSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSDetail.ResumeLayout(False)
        CType(Me.gvSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblCuttingId As Label
    Friend WithEvents gbInfo As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents txtKG As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents lblType As Label
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtTotalWage As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtExtraWage As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtWage As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtWastageQty As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtQty As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtLayer As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtGSM As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtPano As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbFabricId As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbPatternCode As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents dtpEntryDate As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Label50 As Label
    Friend WithEvents txtEntryNo As TextBox
    Friend WithEvents cmbLedgerName As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents SearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcSize As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvSize As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents CuttingDetailId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Size As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Qty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtItemDetail As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents CMSDetail As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents txtF_Barcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents Label25 As Label
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents PrintBarCodeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewBarCodeToolStripMenuItem As ToolStripMenuItem
End Class
