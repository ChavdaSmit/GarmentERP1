<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPatternMaster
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
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPatternMaster))
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions6 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions7 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions8 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions9 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions10 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtremark = New System.Windows.Forms.TextBox()
        Me.cmbcolor = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtOPStock = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtAlterPrice = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.txtsalesprice = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.chksales = New System.Windows.Forms.CheckBox()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.chkpurchase = New System.Windows.Forms.CheckBox()
        Me.txtHSNCode = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblItemId = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SelectAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UnSelectAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PrintBarCodeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewBarCodeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SummaryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SumToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CountToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RemoveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbMfgName = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.txtMRP = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPurchasePrice = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnremove = New DevExpress.XtraEditors.SimpleButton()
        Me.txtImgPath1 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.pbImg1 = New System.Windows.Forms.PictureBox()
        Me.chkActive = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtCode = New System.Windows.Forms.TextBox()
        Me.gbMainDetail = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.btnSaveAllSizeMaterial = New DevExpress.XtraEditors.SimpleButton()
        Me.cmbProcess = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.btnSaveMaterial = New DevExpress.XtraEditors.SimpleButton()
        Me.btnMaterial = New DevExpress.XtraEditors.SimpleButton()
        Me.gcBOM = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvBOM = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.BomId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.IssueId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.MatCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Qty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Rate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Total = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcSize = New DevExpress.XtraGrid.GridControl()
        Me.CMSSize = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem9 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem11 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvSize = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ItemId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.BarCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Size = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SKUId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.OPStock = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ReorderLeavel = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PurchasePrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SalesPrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SalesPrice1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.txtCatelogId = New System.Windows.Forms.TextBox()
        Me.CatelogId = New System.Windows.Forms.Label()
        Me.lblBrowse = New System.Windows.Forms.LinkLabel()
        Me.txtItemName = New System.Windows.Forms.TextBox()
        Me.cmbUnit = New DevExpress.XtraEditors.LookUpEdit()
        Me.cmbcategory = New DevExpress.XtraEditors.LookUpEdit()
        Me.cmbTaxType = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtTaxPer = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtdescription = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbItemSize = New DevExpress.XtraEditors.CheckedComboBoxEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnApply = New DevExpress.XtraEditors.SimpleButton()
        Me.txtF_BarCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtF_ItemName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnPrint = New DevExpress.XtraEditors.SimpleButton()
        Me.txtCopy = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.cmbcolor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbMfgName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbImg1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMainDetail.SuspendLayout()
        CType(Me.cmbProcess.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcBOM, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        CType(Me.gvBOM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSSize.SuspendLayout()
        CType(Me.gvSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbUnit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbcategory.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.cmbItemSize.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(18, 529)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(55, 18)
        Me.Label13.TabIndex = 299
        Me.Label13.Text = "Remark"
        Me.Label13.Visible = False
        '
        'txtremark
        '
        Me.txtremark.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtremark.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtremark.Location = New System.Drawing.Point(98, 526)
        Me.txtremark.MaxLength = 30
        Me.txtremark.Name = "txtremark"
        Me.txtremark.Size = New System.Drawing.Size(290, 24)
        Me.txtremark.TabIndex = 12
        Me.txtremark.Tag = ""
        Me.txtremark.Visible = False
        '
        'cmbcolor
        '
        Me.cmbcolor.EditValue = "-"
        Me.cmbcolor.EnterMoveNextControl = True
        Me.cmbcolor.Location = New System.Drawing.Point(268, 171)
        Me.cmbcolor.Name = "cmbcolor"
        Me.cmbcolor.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbcolor.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbcolor.Properties.Appearance.Options.UseBackColor = True
        Me.cmbcolor.Properties.Appearance.Options.UseFont = True
        Me.cmbcolor.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbcolor.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbcolor.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbcolor.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.cmbcolor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbcolor.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbcolor.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbcolor.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbcolor.Properties.NullText = ""
        Me.cmbcolor.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbcolor.Size = New System.Drawing.Size(112, 22)
        Me.cmbcolor.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label12.Location = New System.Drawing.Point(221, 173)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(41, 18)
        Me.Label12.TabIndex = 297
        Me.Label12.Text = "Color"
        '
        'txtOPStock
        '
        Me.txtOPStock.BackColor = System.Drawing.SystemColors.Window
        Me.txtOPStock.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOPStock.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOPStock.Location = New System.Drawing.Point(80, 566)
        Me.txtOPStock.MaxLength = 10
        Me.txtOPStock.Name = "txtOPStock"
        Me.txtOPStock.Size = New System.Drawing.Size(117, 24)
        Me.txtOPStock.TabIndex = 9
        Me.txtOPStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtOPStock.Visible = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(18, 569)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 18)
        Me.Label11.TabIndex = 295
        Me.Label11.Text = "OP.Stock"
        Me.Label11.Visible = False
        '
        'txtAlterPrice
        '
        Me.txtAlterPrice.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAlterPrice.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtAlterPrice.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlterPrice.Location = New System.Drawing.Point(232, 274)
        Me.txtAlterPrice.MaxLength = 10
        Me.txtAlterPrice.Name = "txtAlterPrice"
        Me.txtAlterPrice.ReadOnly = True
        Me.txtAlterPrice.Size = New System.Drawing.Size(102, 26)
        Me.txtAlterPrice.TabIndex = 15
        Me.txtAlterPrice.TabStop = False
        Me.txtAlterPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(232, 253)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 18)
        Me.Label9.TabIndex = 291
        Me.Label9.Text = "Profit"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1250, 634)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(70, 32)
        Me.btnRefresh.TabIndex = 13
        Me.btnRefresh.Text = "Re&fresh"
        '
        'txtsalesprice
        '
        Me.txtsalesprice.BackColor = System.Drawing.SystemColors.Window
        Me.txtsalesprice.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtsalesprice.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsalesprice.Location = New System.Drawing.Point(115, 274)
        Me.txtsalesprice.MaxLength = 10
        Me.txtsalesprice.Name = "txtsalesprice"
        Me.txtsalesprice.Size = New System.Drawing.Size(102, 26)
        Me.txtsalesprice.TabIndex = 1
        Me.txtsalesprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(115, 253)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(68, 18)
        Me.Label10.TabIndex = 289
        Me.Label10.Text = "Sale Price"
        '
        'chksales
        '
        Me.chksales.AutoSize = True
        Me.chksales.Checked = True
        Me.chksales.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chksales.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chksales.ForeColor = System.Drawing.Color.Black
        Me.chksales.Location = New System.Drawing.Point(186, 27)
        Me.chksales.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chksales.Name = "chksales"
        Me.chksales.Size = New System.Drawing.Size(71, 17)
        Me.chksales.TabIndex = 18
        Me.chksales.TabStop = False
        Me.chksales.Text = "Is Sale"
        Me.chksales.UseVisualStyleBackColor = True
        Me.chksales.Visible = False
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'chkpurchase
        '
        Me.chkpurchase.AutoSize = True
        Me.chkpurchase.Checked = True
        Me.chkpurchase.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkpurchase.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkpurchase.ForeColor = System.Drawing.Color.Black
        Me.chkpurchase.Location = New System.Drawing.Point(277, 27)
        Me.chkpurchase.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkpurchase.Name = "chkpurchase"
        Me.chkpurchase.Size = New System.Drawing.Size(103, 17)
        Me.chkpurchase.TabIndex = 19
        Me.chkpurchase.TabStop = False
        Me.chkpurchase.Text = "Is Purchase"
        Me.chkpurchase.UseVisualStyleBackColor = True
        Me.chkpurchase.Visible = False
        '
        'txtHSNCode
        '
        Me.txtHSNCode.BackColor = System.Drawing.SystemColors.Window
        Me.txtHSNCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtHSNCode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHSNCode.Location = New System.Drawing.Point(90, 201)
        Me.txtHSNCode.MaxLength = 10
        Me.txtHSNCode.Name = "txtHSNCode"
        Me.txtHSNCode.Size = New System.Drawing.Size(112, 24)
        Me.txtHSNCode.TabIndex = 7
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(10, 204)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(69, 18)
        Me.Label8.TabIndex = 285
        Me.Label8.Text = "HSN Code"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label6.Location = New System.Drawing.Point(10, 117)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 18)
        Me.Label6.TabIndex = 283
        Me.Label6.Text = "Description"
        '
        'lblItemId
        '
        Me.lblItemId.AutoSize = True
        Me.lblItemId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblItemId.ForeColor = System.Drawing.Color.Black
        Me.lblItemId.Location = New System.Drawing.Point(457, 447)
        Me.lblItemId.Name = "lblItemId"
        Me.lblItemId.Size = New System.Drawing.Size(68, 13)
        Me.lblItemId.TabIndex = 41
        Me.lblItemId.Text = "lblItemId"
        Me.lblItemId.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SelectAllToolStripMenuItem, Me.UnSelectAllToolStripMenuItem, Me.PrintBarCodeToolStripMenuItem, Me.ViewBarCodeToolStripMenuItem, Me.SummaryToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 180)
        '
        'SelectAllToolStripMenuItem
        '
        Me.SelectAllToolStripMenuItem.Name = "SelectAllToolStripMenuItem"
        Me.SelectAllToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SelectAllToolStripMenuItem.Text = "Select All"
        Me.SelectAllToolStripMenuItem.Visible = False
        '
        'UnSelectAllToolStripMenuItem
        '
        Me.UnSelectAllToolStripMenuItem.Name = "UnSelectAllToolStripMenuItem"
        Me.UnSelectAllToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.UnSelectAllToolStripMenuItem.Text = "UnSelect All"
        Me.UnSelectAllToolStripMenuItem.Visible = False
        '
        'PrintBarCodeToolStripMenuItem
        '
        Me.PrintBarCodeToolStripMenuItem.Name = "PrintBarCodeToolStripMenuItem"
        Me.PrintBarCodeToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.PrintBarCodeToolStripMenuItem.Text = "Print BarCode"
        Me.PrintBarCodeToolStripMenuItem.Visible = False
        '
        'ViewBarCodeToolStripMenuItem
        '
        Me.ViewBarCodeToolStripMenuItem.Name = "ViewBarCodeToolStripMenuItem"
        Me.ViewBarCodeToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ViewBarCodeToolStripMenuItem.Text = "View BarCode"
        Me.ViewBarCodeToolStripMenuItem.Visible = False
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
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsCustomization.AllowGroup = False
        Me.gvData.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        Me.gvData.RowHeight = 28
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(8, 344)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1311, 284)
        Me.gcData.TabIndex = 3
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(10, 173)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(34, 18)
        Me.Label7.TabIndex = 281
        Me.Label7.Text = "Unit"
        '
        'cmbMfgName
        '
        Me.cmbMfgName.EditValue = "-"
        Me.cmbMfgName.EnterMoveNextControl = True
        Me.cmbMfgName.Location = New System.Drawing.Point(90, 261)
        Me.cmbMfgName.Name = "cmbMfgName"
        Me.cmbMfgName.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbMfgName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbMfgName.Properties.Appearance.Options.UseBackColor = True
        Me.cmbMfgName.Properties.Appearance.Options.UseFont = True
        Me.cmbMfgName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbMfgName.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbMfgName.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbMfgName.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions3.Image = CType(resources.GetObject("EditorButtonImageOptions3.Image"), System.Drawing.Image)
        EditorButtonImageOptions4.Image = CType(resources.GetObject("EditorButtonImageOptions4.Image"), System.Drawing.Image)
        Me.cmbMfgName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions3), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions4, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbMfgName.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbMfgName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbMfgName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbMfgName.Properties.NullText = ""
        Me.cmbMfgName.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbMfgName.Size = New System.Drawing.Size(290, 22)
        Me.cmbMfgName.TabIndex = 11
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label51.ForeColor = System.Drawing.Color.Black
        Me.Label51.Location = New System.Drawing.Point(10, 263)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(54, 18)
        Me.Label51.TabIndex = 276
        Me.Label51.Text = "Mfg. By"
        '
        'txtMRP
        '
        Me.txtMRP.BackColor = System.Drawing.SystemColors.Window
        Me.txtMRP.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtMRP.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMRP.Location = New System.Drawing.Point(268, 231)
        Me.txtMRP.MaxLength = 10
        Me.txtMRP.Name = "txtMRP"
        Me.txtMRP.Size = New System.Drawing.Size(112, 24)
        Me.txtMRP.TabIndex = 10
        Me.txtMRP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(226, 234)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(36, 18)
        Me.Label4.TabIndex = 272
        Me.Label4.Text = "MRP"
        '
        'txtPurchasePrice
        '
        Me.txtPurchasePrice.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPurchasePrice.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtPurchasePrice.Font = New System.Drawing.Font("Verdana", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurchasePrice.Location = New System.Drawing.Point(6, 274)
        Me.txtPurchasePrice.MaxLength = 10
        Me.txtPurchasePrice.Name = "txtPurchasePrice"
        Me.txtPurchasePrice.ReadOnly = True
        Me.txtPurchasePrice.Size = New System.Drawing.Size(102, 26)
        Me.txtPurchasePrice.TabIndex = 0
        Me.txtPurchasePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(6, 253)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 18)
        Me.Label5.TabIndex = 270
        Me.Label5.Text = "COST"
        '
        'btnremove
        '
        Me.btnremove.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnremove.Appearance.Font = New System.Drawing.Font("Calibri", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnremove.Appearance.Options.UseFont = True
        Me.btnremove.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnremove.ImageOptions.Image = CType(resources.GetObject("btnremove.ImageOptions.Image"), System.Drawing.Image)
        Me.btnremove.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnremove.Location = New System.Drawing.Point(1237, 62)
        Me.btnremove.Name = "btnremove"
        Me.btnremove.Size = New System.Drawing.Size(65, 25)
        Me.btnremove.TabIndex = 22
        Me.btnremove.TabStop = False
        Me.btnremove.Text = "&Remove"
        '
        'txtImgPath1
        '
        Me.txtImgPath1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtImgPath1.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.txtImgPath1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtImgPath1.DefaultText = ""
        Me.txtImgPath1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtImgPath1.Location = New System.Drawing.Point(1161, 58)
        Me.txtImgPath1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtImgPath1.MaxLength = 500
        Me.txtImgPath1.Name = "txtImgPath1"
        Me.txtImgPath1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtImgPath1.PlaceholderText = "Browse Image.."
        Me.txtImgPath1.ReadOnly = True
        Me.txtImgPath1.SelectedText = ""
        Me.txtImgPath1.Size = New System.Drawing.Size(120, 24)
        Me.txtImgPath1.TabIndex = 15
        Me.txtImgPath1.Visible = False
        '
        'pbImg1
        '
        Me.pbImg1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbImg1.BackColor = System.Drawing.Color.White
        Me.pbImg1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbImg1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.pbImg1.Location = New System.Drawing.Point(1164, 90)
        Me.pbImg1.Name = "pbImg1"
        Me.pbImg1.Size = New System.Drawing.Size(139, 154)
        Me.pbImg1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbImg1.TabIndex = 265
        Me.pbImg1.TabStop = False
        '
        'chkActive
        '
        Me.chkActive.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkActive.AutoSize = True
        Me.chkActive.Checked = True
        Me.chkActive.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkActive.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkActive.ForeColor = System.Drawing.Color.Black
        Me.chkActive.Location = New System.Drawing.Point(1214, 29)
        Me.chkActive.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkActive.Name = "chkActive"
        Me.chkActive.Size = New System.Drawing.Size(84, 17)
        Me.chkActive.TabIndex = 20
        Me.chkActive.TabStop = False
        Me.chkActive.Text = "Is Active"
        Me.chkActive.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(10, 145)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 18)
        Me.Label1.TabIndex = 188
        Me.Label1.Text = "Category"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(10, 88)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 18)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(10, 27)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(76, 18)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Patte Code"
        '
        'txtCode
        '
        Me.txtCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCode.Font = New System.Drawing.Font("Verdana", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCode.Location = New System.Drawing.Point(90, 24)
        Me.txtCode.MaxLength = 10
        Me.txtCode.Name = "txtCode"
        Me.txtCode.ReadOnly = True
        Me.txtCode.Size = New System.Drawing.Size(117, 23)
        Me.txtCode.TabIndex = 0
        Me.txtCode.TabStop = False
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMainDetail.BorderRadius = 4
        Me.gbMainDetail.Controls.Add(Me.btnSaveAllSizeMaterial)
        Me.gbMainDetail.Controls.Add(Me.cmbProcess)
        Me.gbMainDetail.Controls.Add(Me.Label18)
        Me.gbMainDetail.Controls.Add(Me.btnSaveMaterial)
        Me.gbMainDetail.Controls.Add(Me.btnMaterial)
        Me.gbMainDetail.Controls.Add(Me.gcBOM)
        Me.gbMainDetail.Controls.Add(Me.gcSize)
        Me.gbMainDetail.Controls.Add(Me.txtCatelogId)
        Me.gbMainDetail.Controls.Add(Me.chksales)
        Me.gbMainDetail.Controls.Add(Me.txtMRP)
        Me.gbMainDetail.Controls.Add(Me.chkpurchase)
        Me.gbMainDetail.Controls.Add(Me.chkActive)
        Me.gbMainDetail.Controls.Add(Me.Label4)
        Me.gbMainDetail.Controls.Add(Me.CatelogId)
        Me.gbMainDetail.Controls.Add(Me.lblBrowse)
        Me.gbMainDetail.Controls.Add(Me.txtItemName)
        Me.gbMainDetail.Controls.Add(Me.cmbUnit)
        Me.gbMainDetail.Controls.Add(Me.cmbcategory)
        Me.gbMainDetail.Controls.Add(Me.cmbTaxType)
        Me.gbMainDetail.Controls.Add(Me.Label15)
        Me.gbMainDetail.Controls.Add(Me.txtTaxPer)
        Me.gbMainDetail.Controls.Add(Me.Label16)
        Me.gbMainDetail.Controls.Add(Me.cmbcolor)
        Me.gbMainDetail.Controls.Add(Me.Label12)
        Me.gbMainDetail.Controls.Add(Me.txtHSNCode)
        Me.gbMainDetail.Controls.Add(Me.Label8)
        Me.gbMainDetail.Controls.Add(Me.Label6)
        Me.gbMainDetail.Controls.Add(Me.txtdescription)
        Me.gbMainDetail.Controls.Add(Me.Label7)
        Me.gbMainDetail.Controls.Add(Me.cmbMfgName)
        Me.gbMainDetail.Controls.Add(Me.Label51)
        Me.gbMainDetail.Controls.Add(Me.btnremove)
        Me.gbMainDetail.Controls.Add(Me.txtImgPath1)
        Me.gbMainDetail.Controls.Add(Me.pbImg1)
        Me.gbMainDetail.Controls.Add(Me.Label1)
        Me.gbMainDetail.Controls.Add(Me.Label2)
        Me.gbMainDetail.Controls.Add(Me.txtCode)
        Me.gbMainDetail.Controls.Add(Me.Label14)
        Me.gbMainDetail.Controls.Add(Me.GroupBox1)
        Me.gbMainDetail.Controls.Add(Me.GroupBox2)
        Me.gbMainDetail.CustomBorderThickness = New System.Windows.Forms.Padding(0, 17, 0, 0)
        Me.gbMainDetail.FillColor = System.Drawing.SystemColors.Control
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gbMainDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbMainDetail.Location = New System.Drawing.Point(8, 6)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Size = New System.Drawing.Size(1308, 332)
        Me.gbMainDetail.TabIndex = 2
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Pattern Detail"
        Me.gbMainDetail.TextOffset = New System.Drawing.Point(0, -12)
        '
        'btnSaveAllSizeMaterial
        '
        Me.btnSaveAllSizeMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSaveAllSizeMaterial.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSaveAllSizeMaterial.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.btnSaveAllSizeMaterial.Appearance.Options.UseFont = True
        Me.btnSaveAllSizeMaterial.Appearance.Options.UseForeColor = True
        Me.btnSaveAllSizeMaterial.ImageOptions.Image = CType(resources.GetObject("btnSaveAllSizeMaterial.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSaveAllSizeMaterial.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSaveAllSizeMaterial.Location = New System.Drawing.Point(1164, 294)
        Me.btnSaveAllSizeMaterial.Name = "btnSaveAllSizeMaterial"
        Me.btnSaveAllSizeMaterial.Size = New System.Drawing.Size(133, 33)
        Me.btnSaveAllSizeMaterial.TabIndex = 313
        Me.btnSaveAllSizeMaterial.Text = "Save All Size BOM"
        Me.btnSaveAllSizeMaterial.Visible = False
        '
        'cmbProcess
        '
        Me.cmbProcess.EditValue = "-"
        Me.cmbProcess.EnterMoveNextControl = True
        Me.cmbProcess.Location = New System.Drawing.Point(90, 289)
        Me.cmbProcess.Name = "cmbProcess"
        Me.cmbProcess.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbProcess.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbProcess.Properties.Appearance.Options.UseBackColor = True
        Me.cmbProcess.Properties.Appearance.Options.UseFont = True
        Me.cmbProcess.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbProcess.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbProcess.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbProcess.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions5.Image = CType(resources.GetObject("EditorButtonImageOptions5.Image"), System.Drawing.Image)
        EditorButtonImageOptions6.Image = CType(resources.GetObject("EditorButtonImageOptions6.Image"), System.Drawing.Image)
        Me.cmbProcess.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions5), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions6, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbProcess.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbProcess.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbProcess.Properties.NullText = ""
        Me.cmbProcess.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbProcess.Size = New System.Drawing.Size(290, 22)
        Me.cmbProcess.TabIndex = 12
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(10, 291)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(66, 18)
        Me.Label18.TabIndex = 312
        Me.Label18.Text = "Last Proc."
        '
        'btnSaveMaterial
        '
        Me.btnSaveMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSaveMaterial.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSaveMaterial.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.btnSaveMaterial.Appearance.Options.UseFont = True
        Me.btnSaveMaterial.Appearance.Options.UseForeColor = True
        Me.btnSaveMaterial.ImageOptions.Image = CType(resources.GetObject("btnSaveMaterial.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSaveMaterial.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSaveMaterial.Location = New System.Drawing.Point(1166, 255)
        Me.btnSaveMaterial.Name = "btnSaveMaterial"
        Me.btnSaveMaterial.Size = New System.Drawing.Size(133, 33)
        Me.btnSaveMaterial.TabIndex = 292
        Me.btnSaveMaterial.Text = "(&F4) Save BOM"
        Me.btnSaveMaterial.Visible = False
        '
        'btnMaterial
        '
        Me.btnMaterial.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMaterial.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnMaterial.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.btnMaterial.Appearance.Options.UseFont = True
        Me.btnMaterial.Appearance.Options.UseForeColor = True
        Me.btnMaterial.ImageOptions.Image = CType(resources.GetObject("btnMaterial.ImageOptions.Image"), System.Drawing.Image)
        Me.btnMaterial.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnMaterial.Location = New System.Drawing.Point(1016, 20)
        Me.btnMaterial.Name = "btnMaterial"
        Me.btnMaterial.Size = New System.Drawing.Size(138, 27)
        Me.btnMaterial.TabIndex = 300
        Me.btnMaterial.Text = " (&F2) Add Material"
        '
        'gcBOM
        '
        Me.gcBOM.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcBOM.ContextMenuStrip = Me.ContextMenuStrip2
        Me.gcBOM.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcBOM.Location = New System.Drawing.Point(812, 50)
        Me.gcBOM.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcBOM.MainView = Me.gvBOM
        Me.gcBOM.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcBOM.Name = "gcBOM"
        Me.gcBOM.Size = New System.Drawing.Size(342, 223)
        Me.gcBOM.TabIndex = 14
        Me.gcBOM.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvBOM})
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem1, Me.ToolStripMenuItem1, Me.ToolStripMenuItem2})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(179, 70)
        '
        'DeleteToolStripMenuItem1
        '
        Me.DeleteToolStripMenuItem1.Name = "DeleteToolStripMenuItem1"
        Me.DeleteToolStripMenuItem1.Size = New System.Drawing.Size(178, 22)
        Me.DeleteToolStripMenuItem1.Text = "Delete"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem1.Text = "Rename Column"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem2.Text = "Save Layout"
        '
        'gvBOM
        '
        Me.gvBOM.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvBOM.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.gvBOM.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvBOM.Appearance.FocusedCell.Options.UseFont = True
        Me.gvBOM.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvBOM.Appearance.FooterPanel.Options.UseFont = True
        Me.gvBOM.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvBOM.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvBOM.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.gvBOM.Appearance.Row.Options.UseFont = True
        Me.gvBOM.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.BomId, Me.IssueId, Me.MatCode, Me.ItemName, Me.Qty, Me.Rate, Me.Total, Me.Remark})
        Me.gvBOM.GridControl = Me.gcBOM
        Me.gvBOM.Name = "gvBOM"
        Me.gvBOM.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvBOM.OptionsView.ShowGroupPanel = False
        Me.gvBOM.RowHeight = 27
        '
        'BomId
        '
        Me.BomId.Caption = "BomId"
        Me.BomId.FieldName = "BomId"
        Me.BomId.Name = "BomId"
        Me.BomId.OptionsColumn.AllowEdit = False
        Me.BomId.OptionsColumn.AllowFocus = False
        Me.BomId.OptionsColumn.ReadOnly = True
        Me.BomId.Visible = True
        Me.BomId.VisibleIndex = 0
        '
        'IssueId
        '
        Me.IssueId.Caption = "IssueId (ItemId)"
        Me.IssueId.FieldName = "IssueId"
        Me.IssueId.Name = "IssueId"
        Me.IssueId.Visible = True
        Me.IssueId.VisibleIndex = 7
        '
        'MatCode
        '
        Me.MatCode.Caption = "MatCode"
        Me.MatCode.FieldName = "MatCode"
        Me.MatCode.Name = "MatCode"
        Me.MatCode.OptionsColumn.AllowEdit = False
        Me.MatCode.OptionsColumn.AllowFocus = False
        Me.MatCode.OptionsColumn.ReadOnly = True
        Me.MatCode.Visible = True
        Me.MatCode.VisibleIndex = 1
        '
        'ItemName
        '
        Me.ItemName.Caption = "ItemName"
        Me.ItemName.FieldName = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.OptionsColumn.AllowEdit = False
        Me.ItemName.OptionsColumn.AllowFocus = False
        Me.ItemName.OptionsColumn.ReadOnly = True
        Me.ItemName.Visible = True
        Me.ItemName.VisibleIndex = 6
        '
        'Qty
        '
        Me.Qty.AppearanceCell.Options.UseTextOptions = True
        Me.Qty.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.Qty.Caption = "Qty"
        Me.Qty.FieldName = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.Visible = True
        Me.Qty.VisibleIndex = 2
        '
        'Rate
        '
        Me.Rate.Caption = "Rate"
        Me.Rate.FieldName = "Rate"
        Me.Rate.Name = "Rate"
        Me.Rate.Visible = True
        Me.Rate.VisibleIndex = 3
        '
        'Total
        '
        Me.Total.Caption = "Total"
        Me.Total.FieldName = "Total"
        Me.Total.Name = "Total"
        Me.Total.OptionsColumn.AllowEdit = False
        Me.Total.OptionsColumn.ReadOnly = True
        Me.Total.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Total", "{0:0.##}")})
        Me.Total.Visible = True
        Me.Total.VisibleIndex = 4
        '
        'Remark
        '
        Me.Remark.Caption = "Remark"
        Me.Remark.FieldName = "Remark"
        Me.Remark.Name = "Remark"
        Me.Remark.Visible = True
        Me.Remark.VisibleIndex = 5
        '
        'gcSize
        '
        Me.gcSize.ContextMenuStrip = Me.CMSSize
        Me.gcSize.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcSize.Location = New System.Drawing.Point(392, 69)
        Me.gcSize.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcSize.MainView = Me.gvSize
        Me.gcSize.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.gcSize.Name = "gcSize"
        Me.gcSize.Size = New System.Drawing.Size(398, 257)
        Me.gcSize.TabIndex = 3
        Me.gcSize.TabStop = False
        Me.gcSize.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvSize})
        '
        'CMSSize
        '
        Me.CMSSize.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSSize.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSSize.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem, Me.ToolStripMenuItem9, Me.ToolStripMenuItem11})
        Me.CMSSize.Name = "ContextMenuStrip1"
        Me.CMSSize.Size = New System.Drawing.Size(179, 70)
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'ToolStripMenuItem9
        '
        Me.ToolStripMenuItem9.Name = "ToolStripMenuItem9"
        Me.ToolStripMenuItem9.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem9.Text = "Rename Column"
        '
        'ToolStripMenuItem11
        '
        Me.ToolStripMenuItem11.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem11.Name = "ToolStripMenuItem11"
        Me.ToolStripMenuItem11.Size = New System.Drawing.Size(178, 22)
        Me.ToolStripMenuItem11.Text = "Save Layout"
        '
        'gvSize
        '
        Me.gvSize.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvSize.Appearance.FocusedCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.gvSize.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvSize.Appearance.FocusedCell.Options.UseFont = True
        Me.gvSize.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvSize.Appearance.FooterPanel.Options.UseFont = True
        Me.gvSize.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.gvSize.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvSize.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.gvSize.Appearance.Row.Options.UseFont = True
        Me.gvSize.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.ItemId, Me.BarCode, Me.Size, Me.SKUId, Me.OPStock, Me.ReorderLeavel, Me.PurchasePrice, Me.SalesPrice, Me.SalesPrice1})
        Me.gvSize.GridControl = Me.gcSize
        Me.gvSize.Name = "gvSize"
        Me.gvSize.OptionsCustomization.AllowSort = False
        Me.gvSize.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvSize.OptionsView.ShowFooter = True
        Me.gvSize.OptionsView.ShowGroupExpandCollapseButtons = False
        Me.gvSize.OptionsView.ShowGroupPanel = False
        Me.gvSize.RowHeight = 25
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
        'SKUId
        '
        Me.SKUId.Caption = "SKUId"
        Me.SKUId.FieldName = "SKUId"
        Me.SKUId.Name = "SKUId"
        Me.SKUId.OptionsColumn.AllowEdit = False
        Me.SKUId.OptionsColumn.AllowFocus = False
        Me.SKUId.OptionsColumn.ReadOnly = True
        Me.SKUId.Visible = True
        Me.SKUId.VisibleIndex = 4
        Me.SKUId.Width = 357
        '
        'OPStock
        '
        Me.OPStock.AppearanceCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.OPStock.AppearanceCell.ForeColor = System.Drawing.Color.Blue
        Me.OPStock.AppearanceCell.Options.UseFont = True
        Me.OPStock.AppearanceCell.Options.UseForeColor = True
        Me.OPStock.AppearanceCell.Options.UseTextOptions = True
        Me.OPStock.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.OPStock.AppearanceHeader.Options.UseTextOptions = True
        Me.OPStock.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.OPStock.Caption = "OPStock"
        Me.OPStock.FieldName = "OPStock"
        Me.OPStock.Name = "OPStock"
        Me.OPStock.Visible = True
        Me.OPStock.VisibleIndex = 2
        Me.OPStock.Width = 357
        '
        'ReorderLeavel
        '
        Me.ReorderLeavel.AppearanceCell.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold)
        Me.ReorderLeavel.AppearanceCell.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.ReorderLeavel.AppearanceCell.Options.UseFont = True
        Me.ReorderLeavel.AppearanceCell.Options.UseForeColor = True
        Me.ReorderLeavel.AppearanceCell.Options.UseTextOptions = True
        Me.ReorderLeavel.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.ReorderLeavel.AppearanceHeader.Options.UseTextOptions = True
        Me.ReorderLeavel.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.ReorderLeavel.Caption = "Reorder Leavel"
        Me.ReorderLeavel.FieldName = "ReorderLeavel"
        Me.ReorderLeavel.Name = "ReorderLeavel"
        Me.ReorderLeavel.Visible = True
        Me.ReorderLeavel.VisibleIndex = 3
        Me.ReorderLeavel.Width = 363
        '
        'PurchasePrice
        '
        Me.PurchasePrice.Caption = "PurchasePrice"
        Me.PurchasePrice.FieldName = "PurchasePrice"
        Me.PurchasePrice.Name = "PurchasePrice"
        Me.PurchasePrice.OptionsColumn.AllowEdit = False
        Me.PurchasePrice.OptionsColumn.ReadOnly = True
        Me.PurchasePrice.Visible = True
        Me.PurchasePrice.VisibleIndex = 5
        '
        'SalesPrice
        '
        Me.SalesPrice.Caption = "SalesPrice"
        Me.SalesPrice.FieldName = "SalesPrice"
        Me.SalesPrice.Name = "SalesPrice"
        Me.SalesPrice.OptionsColumn.AllowEdit = False
        Me.SalesPrice.OptionsColumn.ReadOnly = True
        Me.SalesPrice.Visible = True
        Me.SalesPrice.VisibleIndex = 6
        '
        'SalesPrice1
        '
        Me.SalesPrice1.Caption = "SalesPrice1"
        Me.SalesPrice1.FieldName = "SalesPrice1"
        Me.SalesPrice1.Name = "SalesPrice1"
        Me.SalesPrice1.OptionsColumn.AllowEdit = False
        Me.SalesPrice1.OptionsColumn.ReadOnly = True
        Me.SalesPrice1.Visible = True
        Me.SalesPrice1.VisibleIndex = 7
        '
        'txtCatelogId
        '
        Me.txtCatelogId.BackColor = System.Drawing.SystemColors.Window
        Me.txtCatelogId.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCatelogId.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCatelogId.Location = New System.Drawing.Point(90, 55)
        Me.txtCatelogId.MaxLength = 30
        Me.txtCatelogId.Name = "txtCatelogId"
        Me.txtCatelogId.Size = New System.Drawing.Size(290, 24)
        Me.txtCatelogId.TabIndex = 1
        '
        'CatelogId
        '
        Me.CatelogId.AutoSize = True
        Me.CatelogId.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CatelogId.ForeColor = System.Drawing.Color.Black
        Me.CatelogId.Location = New System.Drawing.Point(10, 58)
        Me.CatelogId.Name = "CatelogId"
        Me.CatelogId.Size = New System.Drawing.Size(67, 18)
        Me.CatelogId.TabIndex = 306
        Me.CatelogId.Text = "CatelogId"
        '
        'lblBrowse
        '
        Me.lblBrowse.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblBrowse.AutoSize = True
        Me.lblBrowse.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrowse.Location = New System.Drawing.Point(1165, 65)
        Me.lblBrowse.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBrowse.Name = "lblBrowse"
        Me.lblBrowse.Size = New System.Drawing.Size(67, 17)
        Me.lblBrowse.TabIndex = 304
        Me.lblBrowse.TabStop = True
        Me.lblBrowse.Text = "Browse"
        '
        'txtItemName
        '
        Me.txtItemName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtItemName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemName.Location = New System.Drawing.Point(90, 85)
        Me.txtItemName.MaxLength = 90
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.Size = New System.Drawing.Size(290, 24)
        Me.txtItemName.TabIndex = 2
        Me.txtItemName.Tag = ""
        '
        'cmbUnit
        '
        Me.cmbUnit.EditValue = "-"
        Me.cmbUnit.EnterMoveNextControl = True
        Me.cmbUnit.Location = New System.Drawing.Point(90, 171)
        Me.cmbUnit.Name = "cmbUnit"
        Me.cmbUnit.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbUnit.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbUnit.Properties.Appearance.Options.UseBackColor = True
        Me.cmbUnit.Properties.Appearance.Options.UseFont = True
        Me.cmbUnit.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbUnit.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbUnit.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbUnit.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions7.Image = CType(resources.GetObject("EditorButtonImageOptions7.Image"), System.Drawing.Image)
        EditorButtonImageOptions8.Image = CType(resources.GetObject("EditorButtonImageOptions8.Image"), System.Drawing.Image)
        Me.cmbUnit.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions7), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions8, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbUnit.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbUnit.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbUnit.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbUnit.Properties.NullText = ""
        Me.cmbUnit.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbUnit.Size = New System.Drawing.Size(112, 22)
        Me.cmbUnit.TabIndex = 5
        '
        'cmbcategory
        '
        Me.cmbcategory.EditValue = "-"
        Me.cmbcategory.EnterMoveNextControl = True
        Me.cmbcategory.Location = New System.Drawing.Point(90, 143)
        Me.cmbcategory.Name = "cmbcategory"
        Me.cmbcategory.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbcategory.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbcategory.Properties.Appearance.Options.UseBackColor = True
        Me.cmbcategory.Properties.Appearance.Options.UseFont = True
        Me.cmbcategory.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbcategory.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbcategory.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbcategory.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions9.Image = CType(resources.GetObject("EditorButtonImageOptions9.Image"), System.Drawing.Image)
        EditorButtonImageOptions10.Image = CType(resources.GetObject("EditorButtonImageOptions10.Image"), System.Drawing.Image)
        Me.cmbcategory.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions9), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions10, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbcategory.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbcategory.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbcategory.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbcategory.Properties.NullText = ""
        Me.cmbcategory.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbcategory.Size = New System.Drawing.Size(290, 22)
        Me.cmbcategory.TabIndex = 4
        '
        'cmbTaxType
        '
        Me.cmbTaxType.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbTaxType.FormattingEnabled = True
        Me.cmbTaxType.Items.AddRange(New Object() {"Inclusive", "Exclusive" & Global.Microsoft.VisualBasic.ChrW(9)})
        Me.cmbTaxType.Location = New System.Drawing.Point(90, 231)
        Me.cmbTaxType.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbTaxType.Name = "cmbTaxType"
        Me.cmbTaxType.Size = New System.Drawing.Size(112, 24)
        Me.cmbTaxType.TabIndex = 9
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(10, 234)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(60, 18)
        Me.Label15.TabIndex = 303
        Me.Label15.Text = "Tax Type"
        '
        'txtTaxPer
        '
        Me.txtTaxPer.BackColor = System.Drawing.SystemColors.Window
        Me.txtTaxPer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtTaxPer.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxPer.Location = New System.Drawing.Point(268, 201)
        Me.txtTaxPer.MaxLength = 10
        Me.txtTaxPer.Name = "txtTaxPer"
        Me.txtTaxPer.Size = New System.Drawing.Size(112, 24)
        Me.txtTaxPer.TabIndex = 8
        Me.txtTaxPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(210, 204)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(52, 18)
        Me.Label16.TabIndex = 302
        Me.Label16.Text = "Tax Per"
        '
        'txtdescription
        '
        Me.txtdescription.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdescription.Location = New System.Drawing.Point(90, 114)
        Me.txtdescription.MaxLength = 30
        Me.txtdescription.Name = "txtdescription"
        Me.txtdescription.Size = New System.Drawing.Size(290, 24)
        Me.txtdescription.TabIndex = 3
        Me.txtdescription.Tag = ""
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtPurchasePrice)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtAlterPrice)
        Me.GroupBox1.Controls.Add(Me.txtsalesprice)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Navy
        Me.GroupBox1.Location = New System.Drawing.Point(807, 24)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(353, 306)
        Me.GroupBox1.TabIndex = 310
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "BOM"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmbItemSize)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.btnApply)
        Me.GroupBox2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Navy
        Me.GroupBox2.Location = New System.Drawing.Point(386, 24)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(410, 306)
        Me.GroupBox2.TabIndex = 13
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Size Chart"
        '
        'cmbItemSize
        '
        Me.cmbItemSize.Location = New System.Drawing.Point(88, 15)
        Me.cmbItemSize.Name = "cmbItemSize"
        Me.cmbItemSize.Properties.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cmbItemSize.Properties.Appearance.Options.UseFont = True
        Me.cmbItemSize.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbItemSize.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbItemSize.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbItemSize.Properties.DropDownRows = 9
        Me.cmbItemSize.Size = New System.Drawing.Size(144, 26)
        Me.cmbItemSize.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(8, 21)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 18)
        Me.Label3.TabIndex = 299
        Me.Label3.Text = "Select Size"
        '
        'btnApply
        '
        Me.btnApply.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnApply.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnApply.Appearance.ForeColor = System.Drawing.Color.Navy
        Me.btnApply.Appearance.Options.UseFont = True
        Me.btnApply.Appearance.Options.UseForeColor = True
        Me.btnApply.ImageOptions.Image = CType(resources.GetObject("btnApply.ImageOptions.Image"), System.Drawing.Image)
        Me.btnApply.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnApply.Location = New System.Drawing.Point(245, 14)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(94, 26)
        Me.btnApply.TabIndex = 2
        Me.btnApply.Text = "(&F1) Apply"
        '
        'txtF_BarCode
        '
        Me.txtF_BarCode.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_BarCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_BarCode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_BarCode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_BarCode.BorderRadius = 3
        Me.txtF_BarCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_BarCode.DefaultText = ""
        Me.txtF_BarCode.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_BarCode.ForeColor = System.Drawing.Color.Black
        Me.txtF_BarCode.IconRight = CType(resources.GetObject("txtF_BarCode.IconRight"), System.Drawing.Image)
        Me.txtF_BarCode.Location = New System.Drawing.Point(611, 636)
        Me.txtF_BarCode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_BarCode.MaxLength = 100
        Me.txtF_BarCode.Name = "txtF_BarCode"
        Me.txtF_BarCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_BarCode.PlaceholderText = "Barcode..."
        Me.txtF_BarCode.SelectedText = ""
        Me.txtF_BarCode.Size = New System.Drawing.Size(122, 27)
        Me.txtF_BarCode.TabIndex = 10
        '
        'txtF_ItemName
        '
        Me.txtF_ItemName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_ItemName.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_ItemName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_ItemName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_ItemName.BorderRadius = 3
        Me.txtF_ItemName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_ItemName.DefaultText = ""
        Me.txtF_ItemName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_ItemName.ForeColor = System.Drawing.Color.Black
        Me.txtF_ItemName.IconRight = CType(resources.GetObject("txtF_ItemName.IconRight"), System.Drawing.Image)
        Me.txtF_ItemName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_ItemName.Location = New System.Drawing.Point(460, 636)
        Me.txtF_ItemName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_ItemName.MaxLength = 100
        Me.txtF_ItemName.Name = "txtF_ItemName"
        Me.txtF_ItemName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_ItemName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_ItemName.PlaceholderText = "Pattern Name..."
        Me.txtF_ItemName.SelectedText = ""
        Me.txtF_ItemName.Size = New System.Drawing.Size(145, 27)
        Me.txtF_ItemName.TabIndex = 9
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Appearance.Image = CType(resources.GetObject("btnPrint.Appearance.Image"), System.Drawing.Image)
        Me.btnPrint.Appearance.Options.UseFont = True
        Me.btnPrint.Appearance.Options.UseImage = True
        Me.btnPrint.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnPrint.ImageOptions.Image = CType(resources.GetObject("btnPrint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPrint.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnPrint.Location = New System.Drawing.Point(1175, 634)
        Me.btnPrint.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(70, 32)
        Me.btnPrint.TabIndex = 12
        Me.btnPrint.Text = "&Print"
        Me.btnPrint.Visible = False
        '
        'txtCopy
        '
        Me.txtCopy.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCopy.BackColor = System.Drawing.SystemColors.Window
        Me.txtCopy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCopy.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold)
        Me.txtCopy.Location = New System.Drawing.Point(1125, 637)
        Me.txtCopy.MaxLength = 10
        Me.txtCopy.Name = "txtCopy"
        Me.txtCopy.Size = New System.Drawing.Size(45, 24)
        Me.txtCopy.TabIndex = 11
        Me.txtCopy.Text = "1"
        Me.txtCopy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCopy.Visible = False
        '
        'Label17
        '
        Me.Label17.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Calibri", 10.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(1090, 641)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(35, 17)
        Me.Label17.TabIndex = 292
        Me.Label17.Text = "Copy"
        Me.Label17.Visible = False
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(80, 634)
        Me.btnEdit.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(63, 31)
        Me.btnEdit.TabIndex = 4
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
        Me.btnSave.Location = New System.Drawing.Point(155, 634)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 31)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "&Save"
        '
        'btnCansel
        '
        Me.btnCansel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCansel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCansel.Location = New System.Drawing.Point(301, 634)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(63, 31)
        Me.btnCansel.TabIndex = 7
        Me.btnCansel.Text = "&Cansel"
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
        Me.btnDelete.Location = New System.Drawing.Point(230, 634)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(63, 31)
        Me.btnDelete.TabIndex = 6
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
        Me.btnClose.Location = New System.Drawing.Point(373, 634)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(63, 31)
        Me.btnClose.TabIndex = 8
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
        Me.btnAdd.Location = New System.Drawing.Point(8, 634)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 31)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        '
        'FrmPatternMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1328, 670)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtremark)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCansel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txtCopy)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.txtF_BarCode)
        Me.Controls.Add(Me.txtOPStock)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtF_ItemName)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lblItemId)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(830, 397)
        Me.Name = "FrmPatternMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pattern Master"
        CType(Me.cmbcolor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbMfgName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbImg1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        CType(Me.cmbProcess.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcBOM, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        CType(Me.gvBOM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSSize.ResumeLayout(False)
        CType(Me.gvSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbUnit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbcategory.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.cmbItemSize.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label13 As Label
    Friend WithEvents txtremark As TextBox
    Friend WithEvents cmbcolor As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label12 As Label
    Friend WithEvents txtOPStock As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtAlterPrice As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtsalesprice As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents chksales As CheckBox
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents chkpurchase As CheckBox
    Friend WithEvents txtHSNCode As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblItemId As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbMfgName As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label51 As Label
    Friend WithEvents txtMRP As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPurchasePrice As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnremove As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtImgPath1 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents pbImg1 As PictureBox
    Friend WithEvents chkActive As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents gbMainDetail As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents cmbTaxType As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtTaxPer As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtF_BarCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtF_ItemName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents PrintBarCodeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewBarCodeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SummaryToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SumToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CountToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnPrint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RemoveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtCopy As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents SelectAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtItemName As TextBox
    Friend WithEvents cmbUnit As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents cmbcategory As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents txtdescription As TextBox
    Friend WithEvents UnSelectAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblBrowse As LinkLabel
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtCatelogId As TextBox
    Friend WithEvents CatelogId As Label
    Friend WithEvents btnApply As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gcBOM As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvBOM As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CMSSize As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem9 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem11 As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents gcSize As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvSize As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ItemId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Size As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SKUId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents OPStock As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ReorderLeavel As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents cmbItemSize As DevExpress.XtraEditors.CheckedComboBoxEdit
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BomId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents MatCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Qty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Rate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Total As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnMaterial As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSaveMaterial As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DeleteToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents IssueId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents cmbProcess As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label18 As Label
    Friend WithEvents btnSaveAllSizeMaterial As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PurchasePrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SalesPrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SalesPrice1 As DevExpress.XtraGrid.Columns.GridColumn
End Class
