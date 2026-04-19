<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSales_Barcode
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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSales_Barcode))
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions6 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions7 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions8 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions9 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.SrNo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcSaleDetail = New DevExpress.XtraGrid.GridControl()
        Me.CMSSalesDetail = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvSaleDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.SaleDetailId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SaleId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.BarCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Qty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.UOM = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemRate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemTot = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Disc_Per = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Disc_Amt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TaxableAmt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TaxType = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.TaxPer = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CGST_Per = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CGST_Amt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SGST_Per = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.SGST_Amt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.IGST_Per = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.IGST_Amt = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.FinalTotal = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.Remark4 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.RefLedgerId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repItemId = New DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Clostk = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.CMSSalesData = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.PrintInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DownloadAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ShowDownloadInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SendWhatsappToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TextToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CanselInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RepositoryItemSearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.txtRefeance = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblPayment = New System.Windows.Forms.Label()
        Me.gcPayment = New DevExpress.XtraGrid.GridControl()
        Me.CMSPayment = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeletePayToolMenuStrip = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem9 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem10 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem11 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvPayment = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.lblorder = New System.Windows.Forms.Label()
        Me.gcOrder = New DevExpress.XtraGrid.GridControl()
        Me.CMSOrder = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem5 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem6 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem7 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvOrder = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnNewLine = New DevExpress.XtraEditors.SimpleButton()
        Me.txtFeright = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTaxableAmt = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtDiscAmt = New System.Windows.Forms.TextBox()
        Me.txtAdjustAmt = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtDiscPer = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.gbMainDetail = New System.Windows.Forms.GroupBox()
        Me.btnAddNewSalesMen = New DevExpress.XtraEditors.SimpleButton()
        Me.btnPreview = New DevExpress.XtraEditors.SimpleButton()
        Me.dtpBillDate = New DevExpress.XtraEditors.DateEdit()
        Me.lblMobileNo = New System.Windows.Forms.Label()
        Me.cmbSP = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblSMen = New System.Windows.Forms.Label()
        Me.lblLedgerId = New System.Windows.Forms.Label()
        Me.lblTaxtion = New System.Windows.Forms.Label()
        Me.txtLedgerName = New System.Windows.Forms.TextBox()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.lblRemark = New System.Windows.Forms.Label()
        Me.cmbSaleType = New System.Windows.Forms.ComboBox()
        Me.cmbSeries = New DevExpress.XtraEditors.LookUpEdit()
        Me.lblCreditDays = New System.Windows.Forms.Label()
        Me.txtCreditDays = New System.Windows.Forms.TextBox()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.lblDueDate = New System.Windows.Forms.Label()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAdd = New System.Windows.Forms.TextBox()
        Me.lblCustName = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.lblBillNo = New System.Windows.Forms.Label()
        Me.txtBillNo = New System.Windows.Forms.TextBox()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnNewItem = New DevExpress.XtraEditors.SimpleButton()
        Me.btnHold = New System.Windows.Forms.Button()
        Me.gcHold = New DevExpress.XtraGrid.GridControl()
        Me.CMSHold = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ToolStripMenuItem12 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem13 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem14 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem15 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvHold = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.pnButton = New System.Windows.Forms.Panel()
        Me.btnViewData = New DevExpress.XtraEditors.SimpleButton()
        Me.btnprint = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.lblBillAmt = New System.Windows.Forms.Label()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.TextBox13 = New System.Windows.Forms.TextBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.TextBox12 = New System.Windows.Forms.TextBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.TextBox11 = New System.Windows.Forms.TextBox()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.TextBox10 = New System.Windows.Forms.TextBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.txtItemTotal = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDueAmt = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtRecivedAmt = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtBillAmt = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtIGSTPer = New System.Windows.Forms.TextBox()
        Me.txtIGSTAmt = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtSGSTPer = New System.Windows.Forms.TextBox()
        Me.txtSGSTAmt = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtCGSTPer = New System.Windows.Forms.TextBox()
        Me.txtCGSTAmt = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel1 = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnPay = New System.Windows.Forms.Button()
        Me.txtPayRemark = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtDebitAmt = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.cmbDrLedger = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.dtpPayment = New System.Windows.Forms.DateTimePicker()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.pbScaner = New DevExpress.XtraEditors.PictureEdit()
        Me.pnviewdata = New System.Windows.Forms.Panel()
        Me.txtF_MobileNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.lblSaleId = New System.Windows.Forms.Label()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.txtF_CustName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.txtF_BillNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.CMSUiSetting = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ChangeLabelNameToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DefalutValueToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabStopToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabStopTrueToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabStopFalseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisibleToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisibleTrueToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.VisibleFalseToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReadonlyToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReadonlyTrueToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReadonlyFalseToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnableToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnableTrueToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EnableFalseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcSaleDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSSalesDetail.SuspendLayout()
        CType(Me.gvSaleDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repItemId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSSalesData.SuspendLayout()
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSPayment.SuspendLayout()
        CType(Me.gvPayment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcOrder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSOrder.SuspendLayout()
        CType(Me.gvOrder, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMainDetail.SuspendLayout()
        CType(Me.dtpBillDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpBillDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbSP.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbSeries.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcHold, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSHold.SuspendLayout()
        CType(Me.gvHold, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnButton.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.cmbDrLedger.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbScaner.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnviewdata.SuspendLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CMSUiSetting.SuspendLayout()
        Me.SuspendLayout()
        '
        'SrNo
        '
        Me.SrNo.AppearanceCell.BackColor = System.Drawing.Color.Gainsboro
        Me.SrNo.AppearanceCell.Font = New System.Drawing.Font("Calibri", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SrNo.AppearanceCell.ForeColor = System.Drawing.Color.Blue
        Me.SrNo.AppearanceCell.Options.UseBackColor = True
        Me.SrNo.AppearanceCell.Options.UseFont = True
        Me.SrNo.AppearanceCell.Options.UseForeColor = True
        Me.SrNo.AppearanceCell.Options.UseTextOptions = True
        Me.SrNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.SrNo.Caption = "Sr No."
        Me.SrNo.FieldName = "SrNo"
        Me.SrNo.Name = "SrNo"
        Me.SrNo.OptionsColumn.AllowFocus = False
        Me.SrNo.OptionsColumn.ReadOnly = True
        Me.SrNo.Visible = True
        Me.SrNo.VisibleIndex = 0
        Me.SrNo.Width = 69
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gcSaleDetail
        Me.GridView1.Name = "GridView1"
        '
        'gcSaleDetail
        '
        Me.gcSaleDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcSaleDetail.ContextMenuStrip = Me.CMSSalesDetail
        Me.gcSaleDetail.Font = New System.Drawing.Font("Calibri", 11.25!)
        GridLevelNode1.RelationName = "Level1"
        Me.gcSaleDetail.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcSaleDetail.Location = New System.Drawing.Point(6, 155)
        Me.gcSaleDetail.LookAndFeel.SkinName = "VS2010"
        Me.gcSaleDetail.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.gcSaleDetail.MainView = Me.gvSaleDetail
        Me.gcSaleDetail.Name = "gcSaleDetail"
        Me.gcSaleDetail.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repItemId})
        Me.gcSaleDetail.Size = New System.Drawing.Size(1245, 346)
        Me.gcSaleDetail.TabIndex = 9
        Me.gcSaleDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvSaleDetail, Me.GridView1})
        '
        'CMSSalesDetail
        '
        Me.CMSSalesDetail.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.CMSSalesDetail.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSSalesDetail.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem, Me.ToolStripMenuItem1, Me.ToolStripMenuItem2, Me.ToolStripMenuItem3})
        Me.CMSSalesDetail.Name = "ContextMenuStrip1"
        Me.CMSSalesDetail.Size = New System.Drawing.Size(185, 100)
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(184, 24)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem1.Text = "Rename Column"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem2.Text = "Export To Excel"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem3.Text = "Save Layout"
        '
        'gvSaleDetail
        '
        Me.gvSaleDetail.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.gvSaleDetail.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvSaleDetail.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvSaleDetail.Appearance.FocusedRow.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.gvSaleDetail.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black
        Me.gvSaleDetail.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvSaleDetail.Appearance.FocusedRow.Options.UseFont = True
        Me.gvSaleDetail.Appearance.FocusedRow.Options.UseForeColor = True
        Me.gvSaleDetail.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSaleDetail.Appearance.FooterPanel.Options.UseFont = True
        Me.gvSaleDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSaleDetail.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black
        Me.gvSaleDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvSaleDetail.Appearance.HeaderPanel.Options.UseForeColor = True
        Me.gvSaleDetail.Appearance.Row.Font = New System.Drawing.Font("Calibri", 13.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvSaleDetail.Appearance.Row.Options.UseFont = True
        Me.gvSaleDetail.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.SaleDetailId, Me.SaleId, Me.SrNo, Me.BarCode, Me.ItemCode, Me.ItemName, Me.Qty, Me.UOM, Me.ItemRate, Me.ItemTot, Me.Disc_Per, Me.Disc_Amt, Me.TaxableAmt, Me.TaxType, Me.TaxPer, Me.CGST_Per, Me.CGST_Amt, Me.SGST_Per, Me.SGST_Amt, Me.IGST_Per, Me.IGST_Amt, Me.FinalTotal, Me.Remark, Me.Remark1, Me.Remark2, Me.Remark3, Me.Remark4, Me.RefLedgerId, Me.ItemId, Me.Clostk})
        Me.gvSaleDetail.GridControl = Me.gcSaleDetail
        Me.gvSaleDetail.GroupPanelText = "All Department "
        Me.gvSaleDetail.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvSaleDetail.Name = "gvSaleDetail"
        Me.gvSaleDetail.OptionsBehavior.KeepGroupExpandedOnSorting = False
        Me.gvSaleDetail.OptionsCustomization.AllowGroup = False
        Me.gvSaleDetail.OptionsCustomization.AllowSort = False
        Me.gvSaleDetail.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvSaleDetail.OptionsMenu.EnableFooterMenu = False
        Me.gvSaleDetail.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvSaleDetail.OptionsView.ShowFooter = True
        Me.gvSaleDetail.OptionsView.ShowGroupPanel = False
        Me.gvSaleDetail.RowHeight = 35
        '
        'SaleDetailId
        '
        Me.SaleDetailId.Caption = "SaleDetailId"
        Me.SaleDetailId.FieldName = "SaleDetailId"
        Me.SaleDetailId.Name = "SaleDetailId"
        Me.SaleDetailId.OptionsColumn.AllowFocus = False
        Me.SaleDetailId.OptionsColumn.ReadOnly = True
        Me.SaleDetailId.Width = 196
        '
        'SaleId
        '
        Me.SaleId.Caption = "SaleId"
        Me.SaleId.FieldName = "SaleId"
        Me.SaleId.Name = "SaleId"
        Me.SaleId.OptionsColumn.AllowFocus = False
        Me.SaleId.OptionsColumn.ReadOnly = True
        Me.SaleId.Width = 162
        '
        'BarCode
        '
        Me.BarCode.Caption = "BarCode"
        Me.BarCode.FieldName = "BarCode"
        Me.BarCode.Name = "BarCode"
        Me.BarCode.Visible = True
        Me.BarCode.VisibleIndex = 1
        Me.BarCode.Width = 109
        '
        'ItemCode
        '
        Me.ItemCode.Caption = "Item Code"
        Me.ItemCode.FieldName = "ItemCode"
        Me.ItemCode.Name = "ItemCode"
        Me.ItemCode.OptionsColumn.AllowFocus = False
        Me.ItemCode.OptionsColumn.ReadOnly = True
        Me.ItemCode.Visible = True
        Me.ItemCode.VisibleIndex = 2
        Me.ItemCode.Width = 130
        '
        'ItemName
        '
        Me.ItemName.Caption = "ItemName"
        Me.ItemName.FieldName = "ItemName"
        Me.ItemName.Name = "ItemName"
        Me.ItemName.OptionsColumn.AllowFocus = False
        Me.ItemName.OptionsColumn.ReadOnly = True
        Me.ItemName.Width = 118
        '
        'Qty
        '
        Me.Qty.Caption = "Qty"
        Me.Qty.FieldName = "Qty"
        Me.Qty.Name = "Qty"
        Me.Qty.OptionsColumn.AllowFocus = False
        Me.Qty.OptionsColumn.ReadOnly = True
        Me.Qty.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Qty", "{0}")})
        Me.Qty.Visible = True
        Me.Qty.VisibleIndex = 3
        Me.Qty.Width = 89
        '
        'UOM
        '
        Me.UOM.Caption = "UOM"
        Me.UOM.FieldName = "UOM"
        Me.UOM.Name = "UOM"
        Me.UOM.OptionsColumn.AllowFocus = False
        Me.UOM.OptionsColumn.ReadOnly = True
        Me.UOM.Visible = True
        Me.UOM.VisibleIndex = 4
        Me.UOM.Width = 89
        '
        'ItemRate
        '
        Me.ItemRate.Caption = "ItemRate"
        Me.ItemRate.FieldName = "ItemRate"
        Me.ItemRate.Name = "ItemRate"
        Me.ItemRate.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ItemRate", "{0}")})
        Me.ItemRate.Visible = True
        Me.ItemRate.VisibleIndex = 5
        Me.ItemRate.Width = 47
        '
        'ItemTot
        '
        Me.ItemTot.Caption = "Item Tot"
        Me.ItemTot.FieldName = "ItemTot"
        Me.ItemTot.Name = "ItemTot"
        Me.ItemTot.OptionsColumn.AllowFocus = False
        Me.ItemTot.OptionsColumn.ReadOnly = True
        Me.ItemTot.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ItemTot", "{0}")})
        Me.ItemTot.Visible = True
        Me.ItemTot.VisibleIndex = 6
        Me.ItemTot.Width = 57
        '
        'Disc_Per
        '
        Me.Disc_Per.Caption = "Disc Per."
        Me.Disc_Per.FieldName = "Disc_Per"
        Me.Disc_Per.Name = "Disc_Per"
        Me.Disc_Per.OptionsColumn.AllowFocus = False
        Me.Disc_Per.OptionsColumn.ReadOnly = True
        Me.Disc_Per.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Disc_Per", "{0}")})
        Me.Disc_Per.Visible = True
        Me.Disc_Per.VisibleIndex = 7
        Me.Disc_Per.Width = 36
        '
        'Disc_Amt
        '
        Me.Disc_Amt.Caption = "Disc Amt"
        Me.Disc_Amt.FieldName = "Disc_Amt"
        Me.Disc_Amt.Name = "Disc_Amt"
        Me.Disc_Amt.OptionsColumn.AllowFocus = False
        Me.Disc_Amt.OptionsColumn.ReadOnly = True
        Me.Disc_Amt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Disc_Amt", "{0}")})
        Me.Disc_Amt.Visible = True
        Me.Disc_Amt.VisibleIndex = 8
        Me.Disc_Amt.Width = 54
        '
        'TaxableAmt
        '
        Me.TaxableAmt.Caption = "Taxable_Amt"
        Me.TaxableAmt.FieldName = "Taxable_Amt"
        Me.TaxableAmt.Name = "TaxableAmt"
        Me.TaxableAmt.OptionsColumn.AllowFocus = False
        Me.TaxableAmt.OptionsColumn.ReadOnly = True
        Me.TaxableAmt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Taxable_Amt", "{0}")})
        Me.TaxableAmt.Visible = True
        Me.TaxableAmt.VisibleIndex = 9
        Me.TaxableAmt.Width = 66
        '
        'TaxType
        '
        Me.TaxType.Caption = "TaxType"
        Me.TaxType.FieldName = "TaxType"
        Me.TaxType.Name = "TaxType"
        Me.TaxType.OptionsColumn.AllowFocus = False
        Me.TaxType.OptionsColumn.ReadOnly = True
        Me.TaxType.Width = 53
        '
        'TaxPer
        '
        Me.TaxPer.Caption = "TaxPer"
        Me.TaxPer.FieldName = "TaxPer"
        Me.TaxPer.Name = "TaxPer"
        Me.TaxPer.OptionsColumn.AllowFocus = False
        Me.TaxPer.OptionsColumn.ReadOnly = True
        Me.TaxPer.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "TaxPer", "{0}")})
        Me.TaxPer.Width = 44
        '
        'CGST_Per
        '
        Me.CGST_Per.Caption = "CGST Per"
        Me.CGST_Per.FieldName = "CGST_Per"
        Me.CGST_Per.Name = "CGST_Per"
        Me.CGST_Per.OptionsColumn.AllowFocus = False
        Me.CGST_Per.OptionsColumn.ReadOnly = True
        Me.CGST_Per.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "CGST_Per", "{0}")})
        Me.CGST_Per.Visible = True
        Me.CGST_Per.VisibleIndex = 10
        Me.CGST_Per.Width = 54
        '
        'CGST_Amt
        '
        Me.CGST_Amt.Caption = "CGST_Amt"
        Me.CGST_Amt.FieldName = "CGST_Amt"
        Me.CGST_Amt.Name = "CGST_Amt"
        Me.CGST_Amt.OptionsColumn.AllowFocus = False
        Me.CGST_Amt.OptionsColumn.ReadOnly = True
        Me.CGST_Amt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "CGST_Amt", "{0}")})
        Me.CGST_Amt.Visible = True
        Me.CGST_Amt.VisibleIndex = 11
        Me.CGST_Amt.Width = 71
        '
        'SGST_Per
        '
        Me.SGST_Per.Caption = "SGST Per"
        Me.SGST_Per.FieldName = "SGST_Per"
        Me.SGST_Per.Name = "SGST_Per"
        Me.SGST_Per.OptionsColumn.AllowFocus = False
        Me.SGST_Per.OptionsColumn.ReadOnly = True
        Me.SGST_Per.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SGST_Per", "{0}")})
        Me.SGST_Per.Visible = True
        Me.SGST_Per.VisibleIndex = 12
        Me.SGST_Per.Width = 63
        '
        'SGST_Amt
        '
        Me.SGST_Amt.Caption = "SGST_Amt"
        Me.SGST_Amt.FieldName = "SGST_Amt"
        Me.SGST_Amt.Name = "SGST_Amt"
        Me.SGST_Amt.OptionsColumn.AllowFocus = False
        Me.SGST_Amt.OptionsColumn.ReadOnly = True
        Me.SGST_Amt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SGST_Amt", "{0}")})
        Me.SGST_Amt.Visible = True
        Me.SGST_Amt.VisibleIndex = 13
        Me.SGST_Amt.Width = 86
        '
        'IGST_Per
        '
        Me.IGST_Per.Caption = "IGST_Per"
        Me.IGST_Per.FieldName = "IGST_Per"
        Me.IGST_Per.Name = "IGST_Per"
        Me.IGST_Per.OptionsColumn.AllowFocus = False
        Me.IGST_Per.OptionsColumn.ReadOnly = True
        Me.IGST_Per.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IGST_Per", "{0}")})
        Me.IGST_Per.Visible = True
        Me.IGST_Per.VisibleIndex = 14
        Me.IGST_Per.Width = 89
        '
        'IGST_Amt
        '
        Me.IGST_Amt.Caption = "IGST_Amt"
        Me.IGST_Amt.FieldName = "IGST_Amt"
        Me.IGST_Amt.Name = "IGST_Amt"
        Me.IGST_Amt.OptionsColumn.AllowFocus = False
        Me.IGST_Amt.OptionsColumn.ReadOnly = True
        Me.IGST_Amt.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "IGST_Amt", "{0}")})
        Me.IGST_Amt.Visible = True
        Me.IGST_Amt.VisibleIndex = 15
        Me.IGST_Amt.Width = 100
        '
        'FinalTotal
        '
        Me.FinalTotal.Caption = "Final Total"
        Me.FinalTotal.FieldName = "FinalTotal"
        Me.FinalTotal.Name = "FinalTotal"
        Me.FinalTotal.OptionsColumn.AllowFocus = False
        Me.FinalTotal.OptionsColumn.ReadOnly = True
        Me.FinalTotal.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "FinalTotal", "{0}")})
        Me.FinalTotal.Visible = True
        Me.FinalTotal.VisibleIndex = 16
        Me.FinalTotal.Width = 67
        '
        'Remark
        '
        Me.Remark.Caption = "Remark"
        Me.Remark.FieldName = "Remark"
        Me.Remark.Name = "Remark"
        Me.Remark.OptionsColumn.AllowFocus = False
        Me.Remark.OptionsColumn.ReadOnly = True
        Me.Remark.Visible = True
        Me.Remark.VisibleIndex = 17
        '
        'Remark1
        '
        Me.Remark1.Caption = "Remark1"
        Me.Remark1.FieldName = "Remark1"
        Me.Remark1.Name = "Remark1"
        Me.Remark1.OptionsColumn.AllowFocus = False
        Me.Remark1.OptionsColumn.ReadOnly = True
        Me.Remark1.Width = 112
        '
        'Remark2
        '
        Me.Remark2.Caption = "Remark2"
        Me.Remark2.FieldName = "Remark2"
        Me.Remark2.Name = "Remark2"
        Me.Remark2.OptionsColumn.AllowFocus = False
        Me.Remark2.OptionsColumn.ReadOnly = True
        Me.Remark2.Width = 20
        '
        'Remark3
        '
        Me.Remark3.Caption = "Remark3"
        Me.Remark3.FieldName = "Remark3"
        Me.Remark3.Name = "Remark3"
        Me.Remark3.OptionsColumn.AllowFocus = False
        Me.Remark3.OptionsColumn.ReadOnly = True
        Me.Remark3.Width = 20
        '
        'Remark4
        '
        Me.Remark4.Caption = "Remark4"
        Me.Remark4.FieldName = "Remark4"
        Me.Remark4.Name = "Remark4"
        Me.Remark4.OptionsColumn.AllowFocus = False
        Me.Remark4.OptionsColumn.ReadOnly = True
        Me.Remark4.Width = 125
        '
        'RefLedgerId
        '
        Me.RefLedgerId.Caption = "RefLedgerId"
        Me.RefLedgerId.FieldName = "RefLedgerId"
        Me.RefLedgerId.Name = "RefLedgerId"
        Me.RefLedgerId.OptionsColumn.AllowFocus = False
        Me.RefLedgerId.OptionsColumn.ReadOnly = True
        Me.RefLedgerId.Width = 105
        '
        'ItemId
        '
        Me.ItemId.Caption = "Item Name"
        Me.ItemId.ColumnEdit = Me.repItemId
        Me.ItemId.FieldName = "ItemId"
        Me.ItemId.Name = "ItemId"
        Me.ItemId.Visible = True
        Me.ItemId.VisibleIndex = 18
        '
        'repItemId
        '
        Me.repItemId.Appearance.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.repItemId.Appearance.Options.UseFont = True
        Me.repItemId.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.repItemId.AppearanceDropDown.Options.UseFont = True
        Me.repItemId.AutoHeight = False
        Me.repItemId.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repItemId.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.repItemId.Name = "repItemId"
        Me.repItemId.View = Me.GridView2
        '
        'GridView2
        '
        Me.GridView2.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 10.8!)
        Me.GridView2.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView2.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView2.Appearance.Row.Options.UseFont = True
        Me.GridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView2.OptionsView.ShowGroupPanel = False
        '
        'Clostk
        '
        Me.Clostk.AppearanceCell.ForeColor = System.Drawing.Color.ForestGreen
        Me.Clostk.AppearanceCell.Options.UseForeColor = True
        Me.Clostk.Caption = "Clostk"
        Me.Clostk.FieldName = "Clostk"
        Me.Clostk.Name = "Clostk"
        Me.Clostk.Visible = True
        Me.Clostk.VisibleIndex = 19
        '
        'CMSSalesData
        '
        Me.CMSSalesData.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSSalesData.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSSalesData.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PrintInvoiceToolStripMenuItem, Me.ViewInvoiceToolStripMenuItem, Me.DownloadAllToolStripMenuItem, Me.ShowDownloadInvoiceToolStripMenuItem, Me.SendWhatsappToolStripMenuItem, Me.CanselInvoiceToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.CMSSalesData.Name = "ContextMenuStrip1"
        Me.CMSSalesData.Size = New System.Drawing.Size(245, 220)
        '
        'PrintInvoiceToolStripMenuItem
        '
        Me.PrintInvoiceToolStripMenuItem.Name = "PrintInvoiceToolStripMenuItem"
        Me.PrintInvoiceToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.PrintInvoiceToolStripMenuItem.Text = "Print Invoice"
        '
        'ViewInvoiceToolStripMenuItem
        '
        Me.ViewInvoiceToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ViewInvoiceToolStripMenuItem.Name = "ViewInvoiceToolStripMenuItem"
        Me.ViewInvoiceToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.ViewInvoiceToolStripMenuItem.Text = "View Invoice"
        '
        'DownloadAllToolStripMenuItem
        '
        Me.DownloadAllToolStripMenuItem.Name = "DownloadAllToolStripMenuItem"
        Me.DownloadAllToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.DownloadAllToolStripMenuItem.Text = "Download All Invoice"
        '
        'ShowDownloadInvoiceToolStripMenuItem
        '
        Me.ShowDownloadInvoiceToolStripMenuItem.Name = "ShowDownloadInvoiceToolStripMenuItem"
        Me.ShowDownloadInvoiceToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.ShowDownloadInvoiceToolStripMenuItem.Text = "Show All Download Invoice"
        '
        'SendWhatsappToolStripMenuItem
        '
        Me.SendWhatsappToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TextToolStripMenuItem, Me.InvoiceToolStripMenuItem})
        Me.SendWhatsappToolStripMenuItem.Name = "SendWhatsappToolStripMenuItem"
        Me.SendWhatsappToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.SendWhatsappToolStripMenuItem.Text = "Send Whatsapp"
        '
        'TextToolStripMenuItem
        '
        Me.TextToolStripMenuItem.Name = "TextToolStripMenuItem"
        Me.TextToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.TextToolStripMenuItem.Text = "Text"
        '
        'InvoiceToolStripMenuItem
        '
        Me.InvoiceToolStripMenuItem.Name = "InvoiceToolStripMenuItem"
        Me.InvoiceToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.InvoiceToolStripMenuItem.Text = "Text + Invoice"
        '
        'CanselInvoiceToolStripMenuItem
        '
        Me.CanselInvoiceToolStripMenuItem.Name = "CanselInvoiceToolStripMenuItem"
        Me.CanselInvoiceToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.CanselInvoiceToolStripMenuItem.Text = "Cansel Invoice"
        Me.CanselInvoiceToolStripMenuItem.Visible = False
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(244, 24)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'RepositoryItemSearchLookUpEdit1View
        '
        Me.RepositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RepositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = True
        Me.RepositoryItemSearchLookUpEdit1View.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RepositoryItemSearchLookUpEdit1View.Appearance.Row.Options.UseFont = True
        Me.RepositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.RepositoryItemSearchLookUpEdit1View.Name = "RepositoryItemSearchLookUpEdit1View"
        Me.RepositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.RepositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = False
        '
        'txtRefeance
        '
        Me.txtRefeance.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtRefeance.Location = New System.Drawing.Point(1074, 88)
        Me.txtRefeance.MaxLength = 50
        Me.txtRefeance.Name = "txtRefeance"
        Me.txtRefeance.Size = New System.Drawing.Size(98, 24)
        Me.txtRefeance.TabIndex = 7
        Me.txtRefeance.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(1074, 90)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 18)
        Me.Label5.TabIndex = 193
        Me.Label5.Text = "Reference"
        Me.Label5.Visible = False
        '
        'lblPayment
        '
        Me.lblPayment.AutoSize = True
        Me.lblPayment.BackColor = System.Drawing.Color.PapayaWhip
        Me.lblPayment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblPayment.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPayment.ForeColor = System.Drawing.Color.Black
        Me.lblPayment.Location = New System.Drawing.Point(904, 7)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(92, 16)
        Me.lblPayment.TabIndex = 283
        Me.lblPayment.Text = "Payment History"
        '
        'gcPayment
        '
        Me.gcPayment.ContextMenuStrip = Me.CMSPayment
        Me.gcPayment.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcPayment.Location = New System.Drawing.Point(904, 27)
        Me.gcPayment.LookAndFeel.SkinName = "VS2010"
        Me.gcPayment.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcPayment.MainView = Me.gvPayment
        Me.gcPayment.Name = "gcPayment"
        Me.gcPayment.Size = New System.Drawing.Size(187, 107)
        Me.gcPayment.TabIndex = 282
        Me.gcPayment.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvPayment})
        '
        'CMSPayment
        '
        Me.CMSPayment.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.CMSPayment.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSPayment.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeletePayToolMenuStrip, Me.ToolStripMenuItem9, Me.ToolStripMenuItem10, Me.ToolStripMenuItem11})
        Me.CMSPayment.Name = "ContextMenuStrip1"
        Me.CMSPayment.Size = New System.Drawing.Size(185, 100)
        '
        'DeletePayToolMenuStrip
        '
        Me.DeletePayToolMenuStrip.Name = "DeletePayToolMenuStrip"
        Me.DeletePayToolMenuStrip.Size = New System.Drawing.Size(184, 24)
        Me.DeletePayToolMenuStrip.Text = "Delete"
        '
        'ToolStripMenuItem9
        '
        Me.ToolStripMenuItem9.Name = "ToolStripMenuItem9"
        Me.ToolStripMenuItem9.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem9.Text = "Rename Column"
        '
        'ToolStripMenuItem10
        '
        Me.ToolStripMenuItem10.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem10.Name = "ToolStripMenuItem10"
        Me.ToolStripMenuItem10.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem10.Text = "Export To Excel"
        '
        'ToolStripMenuItem11
        '
        Me.ToolStripMenuItem11.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem11.Name = "ToolStripMenuItem11"
        Me.ToolStripMenuItem11.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem11.Text = "Save Layout"
        '
        'gvPayment
        '
        Me.gvPayment.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvPayment.Appearance.FooterPanel.Options.UseFont = True
        Me.gvPayment.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvPayment.Appearance.GroupButton.Image = CType(resources.GetObject("gvPayment.Appearance.GroupButton.Image"), System.Drawing.Image)
        Me.gvPayment.Appearance.GroupButton.Options.UseImage = True
        Me.gvPayment.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvPayment.Appearance.GroupRow.Options.UseFont = True
        Me.gvPayment.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 8.0!, System.Drawing.FontStyle.Bold)
        Me.gvPayment.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvPayment.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.0!)
        Me.gvPayment.Appearance.Row.Options.UseFont = True
        Me.gvPayment.GridControl = Me.gcPayment
        Me.gvPayment.GroupPanelText = "All Department "
        Me.gvPayment.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", Nothing, "Amount : {0}")})
        Me.gvPayment.Name = "gvPayment"
        Me.gvPayment.OptionsBehavior.Editable = False
        Me.gvPayment.OptionsHint.ShowFooterHints = False
        Me.gvPayment.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvPayment.OptionsMenu.EnableFooterMenu = False
        Me.gvPayment.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvPayment.OptionsView.ShowGroupedColumns = True
        Me.gvPayment.OptionsView.ShowGroupPanel = False
        Me.gvPayment.RowHeight = 23
        '
        'lblorder
        '
        Me.lblorder.AutoSize = True
        Me.lblorder.BackColor = System.Drawing.Color.PapayaWhip
        Me.lblorder.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblorder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblorder.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblorder.ForeColor = System.Drawing.Color.Black
        Me.lblorder.Location = New System.Drawing.Point(811, 7)
        Me.lblorder.Name = "lblorder"
        Me.lblorder.Size = New System.Drawing.Size(90, 16)
        Me.lblorder.TabIndex = 281
        Me.lblorder.Text = "Previous History"
        '
        'gcOrder
        '
        Me.gcOrder.ContextMenuStrip = Me.CMSOrder
        Me.gcOrder.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcOrder.Location = New System.Drawing.Point(811, 27)
        Me.gcOrder.LookAndFeel.SkinName = "VS2010"
        Me.gcOrder.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcOrder.MainView = Me.gvOrder
        Me.gcOrder.Name = "gcOrder"
        Me.gcOrder.Size = New System.Drawing.Size(280, 107)
        Me.gcOrder.TabIndex = 280
        Me.gcOrder.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvOrder})
        '
        'CMSOrder
        '
        Me.CMSOrder.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.CMSOrder.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSOrder.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem5, Me.ToolStripMenuItem6, Me.ToolStripMenuItem7})
        Me.CMSOrder.Name = "ContextMenuStrip1"
        Me.CMSOrder.Size = New System.Drawing.Size(185, 76)
        '
        'ToolStripMenuItem5
        '
        Me.ToolStripMenuItem5.Name = "ToolStripMenuItem5"
        Me.ToolStripMenuItem5.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem5.Text = "Rename Column"
        '
        'ToolStripMenuItem6
        '
        Me.ToolStripMenuItem6.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem6.Name = "ToolStripMenuItem6"
        Me.ToolStripMenuItem6.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem6.Text = "Export To Excel"
        '
        'ToolStripMenuItem7
        '
        Me.ToolStripMenuItem7.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem7.Name = "ToolStripMenuItem7"
        Me.ToolStripMenuItem7.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem7.Text = "Save Layout"
        '
        'gvOrder
        '
        Me.gvOrder.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvOrder.Appearance.FooterPanel.Options.UseFont = True
        Me.gvOrder.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvOrder.Appearance.GroupButton.Image = CType(resources.GetObject("gvOrder.Appearance.GroupButton.Image"), System.Drawing.Image)
        Me.gvOrder.Appearance.GroupButton.Options.UseImage = True
        Me.gvOrder.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvOrder.Appearance.GroupRow.Options.UseFont = True
        Me.gvOrder.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 8.0!, System.Drawing.FontStyle.Bold)
        Me.gvOrder.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvOrder.Appearance.Row.Font = New System.Drawing.Font("Calibri", 10.0!)
        Me.gvOrder.Appearance.Row.Options.UseFont = True
        Me.gvOrder.GridControl = Me.gcOrder
        Me.gvOrder.GroupPanelText = "All Department "
        Me.gvOrder.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", Nothing, "Amount : {0}")})
        Me.gvOrder.Name = "gvOrder"
        Me.gvOrder.OptionsBehavior.Editable = False
        Me.gvOrder.OptionsHint.ShowFooterHints = False
        Me.gvOrder.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvOrder.OptionsMenu.EnableFooterMenu = False
        Me.gvOrder.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvOrder.OptionsView.ShowGroupedColumns = True
        Me.gvOrder.OptionsView.ShowGroupPanel = False
        Me.gvOrder.RowHeight = 20
        '
        'Label8
        '
        Me.Label8.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label8.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(1155, 24)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(90, 20)
        Me.Label8.TabIndex = 247
        Me.Label8.Text = "Sales Invoice"
        '
        'btnNewLine
        '
        Me.btnNewLine.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNewLine.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNewLine.Appearance.Options.UseFont = True
        Me.btnNewLine.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnNewLine.ImageOptions.Image = CType(resources.GetObject("btnNewLine.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNewLine.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnNewLine.Location = New System.Drawing.Point(1151, 162)
        Me.btnNewLine.Name = "btnNewLine"
        Me.btnNewLine.Size = New System.Drawing.Size(99, 28)
        Me.btnNewLine.TabIndex = 245
        Me.btnNewLine.Text = "Add &Item (F10)"
        '
        'txtFeright
        '
        Me.txtFeright.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtFeright.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFeright.Location = New System.Drawing.Point(971, 569)
        Me.txtFeright.MaxLength = 50
        Me.txtFeright.Name = "txtFeright"
        Me.txtFeright.Size = New System.Drawing.Size(91, 25)
        Me.txtFeright.TabIndex = 19
        Me.txtFeright.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(917, 572)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 18)
        Me.Label3.TabIndex = 242
        Me.Label3.Text = "Feright"
        '
        'txtTaxableAmt
        '
        Me.txtTaxableAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTaxableAmt.BackColor = System.Drawing.Color.MistyRose
        Me.txtTaxableAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTaxableAmt.Location = New System.Drawing.Point(592, 569)
        Me.txtTaxableAmt.MaxLength = 50
        Me.txtTaxableAmt.Name = "txtTaxableAmt"
        Me.txtTaxableAmt.ReadOnly = True
        Me.txtTaxableAmt.Size = New System.Drawing.Size(111, 25)
        Me.txtTaxableAmt.TabIndex = 11
        Me.txtTaxableAmt.TabStop = False
        Me.txtTaxableAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label22.Font = New System.Drawing.Font("Calibri", 8.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.ForeColor = System.Drawing.Color.DarkRed
        Me.Label22.Location = New System.Drawing.Point(2, -1)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(67, 13)
        Me.Label22.TabIndex = 236
        Me.Label22.Text = "Recipt Detail"
        Me.Label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtDiscAmt
        '
        Me.txtDiscAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDiscAmt.BackColor = System.Drawing.Color.White
        Me.txtDiscAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscAmt.Location = New System.Drawing.Point(642, 540)
        Me.txtDiscAmt.MaxLength = 50
        Me.txtDiscAmt.Name = "txtDiscAmt"
        Me.txtDiscAmt.Size = New System.Drawing.Size(62, 25)
        Me.txtDiscAmt.TabIndex = 10
        Me.txtDiscAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAdjustAmt
        '
        Me.txtAdjustAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAdjustAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdjustAmt.Location = New System.Drawing.Point(971, 540)
        Me.txtAdjustAmt.MaxLength = 50
        Me.txtAdjustAmt.Name = "txtAdjustAmt"
        Me.txtAdjustAmt.Size = New System.Drawing.Size(91, 25)
        Me.txtAdjustAmt.TabIndex = 18
        Me.txtAdjustAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(887, 543)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(87, 18)
        Me.Label13.TabIndex = 233
        Me.Label13.Text = "+ OR - Adjust"
        '
        'txtDiscPer
        '
        Me.txtDiscPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDiscPer.BackColor = System.Drawing.Color.White
        Me.txtDiscPer.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscPer.Location = New System.Drawing.Point(592, 540)
        Me.txtDiscPer.MaxLength = 50
        Me.txtDiscPer.Name = "txtDiscPer"
        Me.txtDiscPer.Size = New System.Drawing.Size(45, 25)
        Me.txtDiscPer.TabIndex = 9
        Me.txtDiscPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label23
        '
        Me.Label23.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Black
        Me.Label23.Location = New System.Drawing.Point(526, 543)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(62, 18)
        Me.Label23.TabIndex = 231
        Me.Label23.Text = "Discount"
        '
        'gbMainDetail
        '
        Me.gbMainDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMainDetail.Controls.Add(Me.btnAddNewSalesMen)
        Me.gbMainDetail.Controls.Add(Me.btnPreview)
        Me.gbMainDetail.Controls.Add(Me.dtpBillDate)
        Me.gbMainDetail.Controls.Add(Me.lblMobileNo)
        Me.gbMainDetail.Controls.Add(Me.cmbSP)
        Me.gbMainDetail.Controls.Add(Me.lblSMen)
        Me.gbMainDetail.Controls.Add(Me.lblLedgerId)
        Me.gbMainDetail.Controls.Add(Me.lblTaxtion)
        Me.gbMainDetail.Controls.Add(Me.txtLedgerName)
        Me.gbMainDetail.Controls.Add(Me.txtRemark)
        Me.gbMainDetail.Controls.Add(Me.lblRemark)
        Me.gbMainDetail.Controls.Add(Me.cmbSaleType)
        Me.gbMainDetail.Controls.Add(Me.cmbSeries)
        Me.gbMainDetail.Controls.Add(Me.lblCreditDays)
        Me.gbMainDetail.Controls.Add(Me.txtCreditDays)
        Me.gbMainDetail.Controls.Add(Me.dtpDueDate)
        Me.gbMainDetail.Controls.Add(Me.lblDueDate)
        Me.gbMainDetail.Controls.Add(Me.lblAddress)
        Me.gbMainDetail.Controls.Add(Me.txtAdd)
        Me.gbMainDetail.Controls.Add(Me.lblCustName)
        Me.gbMainDetail.Controls.Add(Me.lblDate)
        Me.gbMainDetail.Controls.Add(Me.lblBillNo)
        Me.gbMainDetail.Controls.Add(Me.txtBillNo)
        Me.gbMainDetail.Controls.Add(Me.btnClose)
        Me.gbMainDetail.Controls.Add(Me.Label8)
        Me.gbMainDetail.Controls.Add(Me.btnNewItem)
        Me.gbMainDetail.Controls.Add(Me.btnHold)
        Me.gbMainDetail.Controls.Add(Me.gcHold)
        Me.gbMainDetail.Controls.Add(Me.Label5)
        Me.gbMainDetail.Controls.Add(Me.pnButton)
        Me.gbMainDetail.Controls.Add(Me.lblBillAmt)
        Me.gbMainDetail.Controls.Add(Me.gcSaleDetail)
        Me.gbMainDetail.Controls.Add(Me.Label40)
        Me.gbMainDetail.Controls.Add(Me.TextBox13)
        Me.gbMainDetail.Controls.Add(Me.Label39)
        Me.gbMainDetail.Controls.Add(Me.TextBox12)
        Me.gbMainDetail.Controls.Add(Me.Label38)
        Me.gbMainDetail.Controls.Add(Me.TextBox11)
        Me.gbMainDetail.Controls.Add(Me.Label37)
        Me.gbMainDetail.Controls.Add(Me.TextBox10)
        Me.gbMainDetail.Controls.Add(Me.Label36)
        Me.gbMainDetail.Controls.Add(Me.TextBox8)
        Me.gbMainDetail.Controls.Add(Me.Label34)
        Me.gbMainDetail.Controls.Add(Me.TextBox9)
        Me.gbMainDetail.Controls.Add(Me.Label35)
        Me.gbMainDetail.Controls.Add(Me.TextBox7)
        Me.gbMainDetail.Controls.Add(Me.Label26)
        Me.gbMainDetail.Controls.Add(Me.TextBox5)
        Me.gbMainDetail.Controls.Add(Me.Label32)
        Me.gbMainDetail.Controls.Add(Me.TextBox6)
        Me.gbMainDetail.Controls.Add(Me.Label33)
        Me.gbMainDetail.Controls.Add(Me.TextBox4)
        Me.gbMainDetail.Controls.Add(Me.Label31)
        Me.gbMainDetail.Controls.Add(Me.TextBox3)
        Me.gbMainDetail.Controls.Add(Me.Label30)
        Me.gbMainDetail.Controls.Add(Me.TextBox2)
        Me.gbMainDetail.Controls.Add(Me.Label29)
        Me.gbMainDetail.Controls.Add(Me.TextBox1)
        Me.gbMainDetail.Controls.Add(Me.Label28)
        Me.gbMainDetail.Controls.Add(Me.lblPayment)
        Me.gbMainDetail.Controls.Add(Me.gcPayment)
        Me.gbMainDetail.Controls.Add(Me.lblorder)
        Me.gbMainDetail.Controls.Add(Me.gcOrder)
        Me.gbMainDetail.Controls.Add(Me.btnNewLine)
        Me.gbMainDetail.Controls.Add(Me.txtFeright)
        Me.gbMainDetail.Controls.Add(Me.Label3)
        Me.gbMainDetail.Controls.Add(Me.txtTaxableAmt)
        Me.gbMainDetail.Controls.Add(Me.txtDiscAmt)
        Me.gbMainDetail.Controls.Add(Me.txtAdjustAmt)
        Me.gbMainDetail.Controls.Add(Me.Label13)
        Me.gbMainDetail.Controls.Add(Me.txtDiscPer)
        Me.gbMainDetail.Controls.Add(Me.Label23)
        Me.gbMainDetail.Controls.Add(Me.txtItemTotal)
        Me.gbMainDetail.Controls.Add(Me.Label9)
        Me.gbMainDetail.Controls.Add(Me.txtDueAmt)
        Me.gbMainDetail.Controls.Add(Me.Label17)
        Me.gbMainDetail.Controls.Add(Me.txtRecivedAmt)
        Me.gbMainDetail.Controls.Add(Me.Label16)
        Me.gbMainDetail.Controls.Add(Me.txtBillAmt)
        Me.gbMainDetail.Controls.Add(Me.Label15)
        Me.gbMainDetail.Controls.Add(Me.txtIGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtIGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.Label12)
        Me.gbMainDetail.Controls.Add(Me.txtSGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtSGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.Label11)
        Me.gbMainDetail.Controls.Add(Me.txtCGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtCGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.Label10)
        Me.gbMainDetail.Controls.Add(Me.txtRefeance)
        Me.gbMainDetail.Controls.Add(Me.Panel1)
        Me.gbMainDetail.Controls.Add(Me.pbScaner)
        Me.gbMainDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gbMainDetail.Font = New System.Drawing.Font("Calibri", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbMainDetail.Location = New System.Drawing.Point(0, 0)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Size = New System.Drawing.Size(1257, 648)
        Me.gbMainDetail.TabIndex = 280
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Sale Details"
        '
        'btnAddNewSalesMen
        '
        Me.btnAddNewSalesMen.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewSalesMen.Appearance.Options.UseFont = True
        Me.btnAddNewSalesMen.ImageOptions.Image = CType(resources.GetObject("btnAddNewSalesMen.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAddNewSalesMen.Location = New System.Drawing.Point(606, 76)
        Me.btnAddNewSalesMen.LookAndFeel.SkinName = "Office 2016 Black"
        Me.btnAddNewSalesMen.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnAddNewSalesMen.Name = "btnAddNewSalesMen"
        Me.btnAddNewSalesMen.Size = New System.Drawing.Size(22, 23)
        Me.btnAddNewSalesMen.TabIndex = 350
        '
        'btnPreview
        '
        Me.btnPreview.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPreview.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnPreview.Appearance.Options.UseFont = True
        Me.btnPreview.ImageOptions.Image = CType(resources.GetObject("btnPreview.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPreview.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnPreview.Location = New System.Drawing.Point(733, 603)
        Me.btnPreview.Name = "btnPreview"
        Me.btnPreview.Size = New System.Drawing.Size(41, 39)
        Me.btnPreview.TabIndex = 2
        Me.btnPreview.TabStop = False
        Me.btnPreview.Text = "P&review"
        Me.btnPreview.Visible = False
        '
        'dtpBillDate
        '
        Me.dtpBillDate.EditValue = New Date(2025, 7, 27, 14, 54, 22, 0)
        Me.dtpBillDate.Location = New System.Drawing.Point(424, 16)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.dtpBillDate.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.dtpBillDate.Properties.Appearance.Options.UseBackColor = True
        Me.dtpBillDate.Properties.Appearance.Options.UseFont = True
        Me.dtpBillDate.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.dtpBillDate.Properties.AppearanceDropDown.Options.UseFont = True
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        EditorButtonImageOptions3.Image = CType(resources.GetObject("EditorButtonImageOptions3.Image"), System.Drawing.Image)
        Me.dtpBillDate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, True, False, EditorButtonImageOptions3, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.dtpBillDate.Properties.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.[True]
        Me.dtpBillDate.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpBillDate.Properties.CalendarView = DevExpress.XtraEditors.Repository.CalendarView.Classic
        Me.dtpBillDate.Properties.DisplayFormat.FormatString = "dd/MM/yyyy HH:MM"
        Me.dtpBillDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.dtpBillDate.Properties.EditFormat.FormatString = "dd/MM/yyyy HH:MM"
        Me.dtpBillDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.dtpBillDate.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.dtpBillDate.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.dtpBillDate.Properties.Mask.EditMask = "dd/MM/yyyy HH:MM"
        Me.dtpBillDate.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        Me.dtpBillDate.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[False]
        Me.dtpBillDate.Size = New System.Drawing.Size(205, 22)
        Me.dtpBillDate.TabIndex = 349
        '
        'lblMobileNo
        '
        Me.lblMobileNo.AutoSize = True
        Me.lblMobileNo.Location = New System.Drawing.Point(136, 85)
        Me.lblMobileNo.Name = "lblMobileNo"
        Me.lblMobileNo.Size = New System.Drawing.Size(66, 13)
        Me.lblMobileNo.TabIndex = 348
        Me.lblMobileNo.Text = "lblMobileNo"
        Me.lblMobileNo.Visible = False
        '
        'cmbSP
        '
        Me.cmbSP.EnterMoveNextControl = True
        Me.cmbSP.Location = New System.Drawing.Point(424, 76)
        Me.cmbSP.Name = "cmbSP"
        Me.cmbSP.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbSP.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbSP.Properties.Appearance.Options.UseBackColor = True
        Me.cmbSP.Properties.Appearance.Options.UseFont = True
        Me.cmbSP.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cmbSP.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbSP.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbSP.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions4.Image = CType(resources.GetObject("EditorButtonImageOptions4.Image"), System.Drawing.Image)
        EditorButtonImageOptions5.Image = CType(resources.GetObject("EditorButtonImageOptions5.Image"), System.Drawing.Image)
        Me.cmbSP.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions4), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions5, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbSP.Properties.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.cmbSP.Properties.DropDownRows = 6
        Me.cmbSP.Properties.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.cmbSP.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbSP.Properties.NullText = ""
        Me.cmbSP.Size = New System.Drawing.Size(179, 24)
        Me.cmbSP.TabIndex = 6
        '
        'lblSMen
        '
        Me.lblSMen.AutoSize = True
        Me.lblSMen.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblSMen.ForeColor = System.Drawing.Color.Black
        Me.lblSMen.Location = New System.Drawing.Point(353, 78)
        Me.lblSMen.Name = "lblSMen"
        Me.lblSMen.Size = New System.Drawing.Size(68, 18)
        Me.lblSMen.TabIndex = 347
        Me.lblSMen.Text = "SalesMen"
        '
        'lblLedgerId
        '
        Me.lblLedgerId.AutoSize = True
        Me.lblLedgerId.Font = New System.Drawing.Font("Calibri", 9.0!)
        Me.lblLedgerId.Location = New System.Drawing.Point(183, 50)
        Me.lblLedgerId.Name = "lblLedgerId"
        Me.lblLedgerId.Size = New System.Drawing.Size(69, 14)
        Me.lblLedgerId.TabIndex = 346
        Me.lblLedgerId.Text = "lblLedgerId"
        Me.lblLedgerId.Visible = False
        '
        'lblTaxtion
        '
        Me.lblTaxtion.AutoSize = True
        Me.lblTaxtion.Font = New System.Drawing.Font("Calibri", 9.0!)
        Me.lblTaxtion.Location = New System.Drawing.Point(259, 50)
        Me.lblTaxtion.Name = "lblTaxtion"
        Me.lblTaxtion.Size = New System.Drawing.Size(60, 14)
        Me.lblTaxtion.TabIndex = 345
        Me.lblTaxtion.Text = "lblTaxtion"
        Me.lblTaxtion.Visible = False
        '
        'txtLedgerName
        '
        Me.txtLedgerName.BackColor = System.Drawing.Color.Linen
        Me.txtLedgerName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtLedgerName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtLedgerName.Location = New System.Drawing.Point(95, 46)
        Me.txtLedgerName.MaxLength = 50
        Me.txtLedgerName.Name = "txtLedgerName"
        Me.txtLedgerName.ReadOnly = True
        Me.txtLedgerName.Size = New System.Drawing.Size(248, 24)
        Me.txtLedgerName.TabIndex = 0
        '
        'txtRemark
        '
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtRemark.Location = New System.Drawing.Point(94, 117)
        Me.txtRemark.MaxLength = 50
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(249, 24)
        Me.txtRemark.TabIndex = 7
        '
        'lblRemark
        '
        Me.lblRemark.AutoSize = True
        Me.lblRemark.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblRemark.ForeColor = System.Drawing.Color.Black
        Me.lblRemark.Location = New System.Drawing.Point(7, 119)
        Me.lblRemark.Name = "lblRemark"
        Me.lblRemark.Size = New System.Drawing.Size(55, 18)
        Me.lblRemark.TabIndex = 344
        Me.lblRemark.Text = "Remark"
        '
        'cmbSaleType
        '
        Me.cmbSaleType.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSaleType.FormattingEnabled = True
        Me.cmbSaleType.Items.AddRange(New Object() {"Tax Invoice", "Retail Invoice", "Other"})
        Me.cmbSaleType.Location = New System.Drawing.Point(247, 17)
        Me.cmbSaleType.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbSaleType.Name = "cmbSaleType"
        Me.cmbSaleType.Size = New System.Drawing.Size(97, 24)
        Me.cmbSaleType.TabIndex = 2
        '
        'cmbSeries
        '
        Me.cmbSeries.EnterMoveNextControl = True
        Me.cmbSeries.Location = New System.Drawing.Point(95, 18)
        Me.cmbSeries.Name = "cmbSeries"
        Me.cmbSeries.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbSeries.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSeries.Properties.Appearance.Options.UseBackColor = True
        Me.cmbSeries.Properties.Appearance.Options.UseFont = True
        Me.cmbSeries.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbSeries.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbSeries.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbSeries.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions6.Image = CType(resources.GetObject("EditorButtonImageOptions6.Image"), System.Drawing.Image)
        EditorButtonImageOptions7.Image = CType(resources.GetObject("EditorButtonImageOptions7.Image"), System.Drawing.Image)
        Me.cmbSeries.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions6), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions7, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbSeries.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbSeries.Properties.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.cmbSeries.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbSeries.Properties.NullText = ""
        Me.cmbSeries.Size = New System.Drawing.Size(59, 22)
        Me.cmbSeries.TabIndex = 0
        '
        'lblCreditDays
        '
        Me.lblCreditDays.AutoSize = True
        Me.lblCreditDays.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblCreditDays.ForeColor = System.Drawing.Color.Black
        Me.lblCreditDays.Location = New System.Drawing.Point(363, 48)
        Me.lblCreditDays.Name = "lblCreditDays"
        Me.lblCreditDays.Size = New System.Drawing.Size(56, 18)
        Me.lblCreditDays.TabIndex = 343
        Me.lblCreditDays.Text = "Cre.Day"
        '
        'txtCreditDays
        '
        Me.txtCreditDays.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtCreditDays.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCreditDays.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtCreditDays.Location = New System.Drawing.Point(424, 46)
        Me.txtCreditDays.MaxLength = 10
        Me.txtCreditDays.Name = "txtCreditDays"
        Me.txtCreditDays.Size = New System.Drawing.Size(42, 22)
        Me.txtCreditDays.TabIndex = 4
        Me.txtCreditDays.Text = "1"
        Me.txtCreditDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDueDate.Location = New System.Drawing.Point(532, 46)
        Me.dtpDueDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(98, 22)
        Me.dtpDueDate.TabIndex = 5
        '
        'lblDueDate
        '
        Me.lblDueDate.AutoSize = True
        Me.lblDueDate.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblDueDate.Location = New System.Drawing.Point(466, 48)
        Me.lblDueDate.Name = "lblDueDate"
        Me.lblDueDate.Size = New System.Drawing.Size(65, 18)
        Me.lblDueDate.TabIndex = 4
        Me.lblDueDate.Text = "Due Date"
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblAddress.ForeColor = System.Drawing.Color.Black
        Me.lblAddress.Location = New System.Drawing.Point(7, 80)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(58, 18)
        Me.lblAddress.TabIndex = 341
        Me.lblAddress.Text = "Address" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'txtAdd
        '
        Me.txtAdd.BackColor = System.Drawing.Color.MistyRose
        Me.txtAdd.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdd.Location = New System.Drawing.Point(95, 74)
        Me.txtAdd.MaxLength = 50
        Me.txtAdd.Multiline = True
        Me.txtAdd.Name = "txtAdd"
        Me.txtAdd.ReadOnly = True
        Me.txtAdd.Size = New System.Drawing.Size(248, 38)
        Me.txtAdd.TabIndex = 340
        Me.txtAdd.TabStop = False
        '
        'lblCustName
        '
        Me.lblCustName.AutoSize = True
        Me.lblCustName.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblCustName.ForeColor = System.Drawing.Color.Black
        Me.lblCustName.Location = New System.Drawing.Point(7, 48)
        Me.lblCustName.Name = "lblCustName"
        Me.lblCustName.Size = New System.Drawing.Size(79, 18)
        Me.lblCustName.TabIndex = 339
        Me.lblCustName.Text = "Cust. Name"
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblDate.Location = New System.Drawing.Point(361, 19)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(60, 18)
        Me.lblDate.TabIndex = 338
        Me.lblDate.Text = "Bill Date"
        '
        'lblBillNo
        '
        Me.lblBillNo.AutoSize = True
        Me.lblBillNo.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblBillNo.ForeColor = System.Drawing.Color.Black
        Me.lblBillNo.Location = New System.Drawing.Point(7, 20)
        Me.lblBillNo.Name = "lblBillNo"
        Me.lblBillNo.Size = New System.Drawing.Size(90, 18)
        Me.lblBillNo.TabIndex = 337
        Me.lblBillNo.Text = "Bill No / Type"
        '
        'txtBillNo
        '
        Me.txtBillNo.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtBillNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBillNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtBillNo.Location = New System.Drawing.Point(160, 17)
        Me.txtBillNo.MaxLength = 10
        Me.txtBillNo.Name = "txtBillNo"
        Me.txtBillNo.Size = New System.Drawing.Size(81, 24)
        Me.txtBillNo.TabIndex = 1
        Me.txtBillNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Appearance.BorderColor = System.Drawing.Color.Red
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Appearance.Options.UseBorderColor = True
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.btnClose.ImageOptions.Image = CType(resources.GetObject("btnClose.ImageOptions.Image"), System.Drawing.Image)
        Me.btnClose.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(1230, 2)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(22, 20)
        Me.btnClose.TabIndex = 327
        Me.btnClose.TabStop = False
        '
        'btnNewItem
        '
        Me.btnNewItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNewItem.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnNewItem.Appearance.Options.UseFont = True
        Me.btnNewItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnNewItem.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnNewItem.ImageOptions.Image = CType(resources.GetObject("btnNewItem.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNewItem.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnNewItem.Location = New System.Drawing.Point(1144, 124)
        Me.btnNewItem.Name = "btnNewItem"
        Me.btnNewItem.Size = New System.Drawing.Size(106, 28)
        Me.btnNewItem.TabIndex = 324
        Me.btnNewItem.Text = "Add/New &Item"
        '
        'btnHold
        '
        Me.btnHold.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnHold.BackColor = System.Drawing.Color.White
        Me.btnHold.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHold.ForeColor = System.Drawing.Color.Red
        Me.btnHold.Location = New System.Drawing.Point(236, 505)
        Me.btnHold.Margin = New System.Windows.Forms.Padding(2)
        Me.btnHold.Name = "btnHold"
        Me.btnHold.Size = New System.Drawing.Size(56, 24)
        Me.btnHold.TabIndex = 323
        Me.btnHold.Text = "&Hold"
        Me.btnHold.UseVisualStyleBackColor = False
        '
        'gcHold
        '
        Me.gcHold.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.gcHold.ContextMenuStrip = Me.CMSHold
        Me.gcHold.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcHold.Location = New System.Drawing.Point(236, 532)
        Me.gcHold.LookAndFeel.SkinName = "VS2010"
        Me.gcHold.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcHold.MainView = Me.gvHold
        Me.gcHold.Name = "gcHold"
        Me.gcHold.Size = New System.Drawing.Size(202, 114)
        Me.gcHold.TabIndex = 322
        Me.gcHold.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvHold})
        '
        'CMSHold
        '
        Me.CMSHold.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.CMSHold.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSHold.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripMenuItem12, Me.ToolStripMenuItem13, Me.ToolStripMenuItem14, Me.ToolStripMenuItem15})
        Me.CMSHold.Name = "ContextMenuStrip1"
        Me.CMSHold.Size = New System.Drawing.Size(185, 100)
        '
        'ToolStripMenuItem12
        '
        Me.ToolStripMenuItem12.Name = "ToolStripMenuItem12"
        Me.ToolStripMenuItem12.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem12.Text = "Delete"
        '
        'ToolStripMenuItem13
        '
        Me.ToolStripMenuItem13.Name = "ToolStripMenuItem13"
        Me.ToolStripMenuItem13.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem13.Text = "Rename Column"
        '
        'ToolStripMenuItem14
        '
        Me.ToolStripMenuItem14.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem14.Name = "ToolStripMenuItem14"
        Me.ToolStripMenuItem14.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem14.Text = "Export To Excel"
        '
        'ToolStripMenuItem15
        '
        Me.ToolStripMenuItem15.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem15.Name = "ToolStripMenuItem15"
        Me.ToolStripMenuItem15.Size = New System.Drawing.Size(184, 24)
        Me.ToolStripMenuItem15.Text = "Save Layout"
        '
        'gvHold
        '
        Me.gvHold.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvHold.Appearance.FooterPanel.Options.UseFont = True
        Me.gvHold.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvHold.Appearance.GroupButton.Image = CType(resources.GetObject("gvHold.Appearance.GroupButton.Image"), System.Drawing.Image)
        Me.gvHold.Appearance.GroupButton.Options.UseImage = True
        Me.gvHold.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvHold.Appearance.GroupRow.Options.UseFont = True
        Me.gvHold.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 8.0!, System.Drawing.FontStyle.Bold)
        Me.gvHold.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvHold.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.gvHold.Appearance.Row.Options.UseFont = True
        Me.gvHold.GridControl = Me.gcHold
        Me.gvHold.GroupPanelText = "All Department "
        Me.gvHold.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Amount", Nothing, "Amount : {0}")})
        Me.gvHold.Name = "gvHold"
        Me.gvHold.OptionsBehavior.Editable = False
        Me.gvHold.OptionsHint.ShowFooterHints = False
        Me.gvHold.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvHold.OptionsMenu.EnableFooterMenu = False
        Me.gvHold.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvHold.OptionsView.ShowGroupedColumns = True
        Me.gvHold.OptionsView.ShowGroupPanel = False
        Me.gvHold.RowHeight = 23
        '
        'pnButton
        '
        Me.pnButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnButton.BackColor = System.Drawing.Color.Gainsboro
        Me.pnButton.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnButton.Controls.Add(Me.btnViewData)
        Me.pnButton.Controls.Add(Me.btnprint)
        Me.pnButton.Controls.Add(Me.btnSave)
        Me.pnButton.Controls.Add(Me.btnCansel)
        Me.pnButton.Location = New System.Drawing.Point(804, 600)
        Me.pnButton.Margin = New System.Windows.Forms.Padding(2)
        Me.pnButton.Name = "pnButton"
        Me.pnButton.Size = New System.Drawing.Size(446, 41)
        Me.pnButton.TabIndex = 319
        '
        'btnViewData
        '
        Me.btnViewData.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnViewData.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnViewData.Appearance.Options.UseFont = True
        Me.btnViewData.ImageOptions.Image = CType(resources.GetObject("btnViewData.ImageOptions.Image"), System.Drawing.Image)
        Me.btnViewData.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnViewData.Location = New System.Drawing.Point(346, 2)
        Me.btnViewData.Name = "btnViewData"
        Me.btnViewData.Size = New System.Drawing.Size(93, 33)
        Me.btnViewData.TabIndex = 5
        Me.btnViewData.TabStop = False
        Me.btnViewData.Text = "&View Entry"
        '
        'btnprint
        '
        Me.btnprint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnprint.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnprint.Appearance.ForeColor = System.Drawing.Color.Green
        Me.btnprint.Appearance.Options.UseFont = True
        Me.btnprint.Appearance.Options.UseForeColor = True
        Me.btnprint.ImageOptions.Image = CType(resources.GetObject("btnprint.ImageOptions.Image"), System.Drawing.Image)
        Me.btnprint.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnprint.Location = New System.Drawing.Point(104, 0)
        Me.btnprint.Name = "btnprint"
        Me.btnprint.Size = New System.Drawing.Size(167, 36)
        Me.btnprint.TabIndex = 21
        Me.btnprint.TabStop = False
        Me.btnprint.Text = "F10 Save_Print"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.Appearance.ForeColor = System.Drawing.Color.Green
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.Appearance.Options.UseForeColor = True
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(-3, 0)
        Me.btnSave.LookAndFeel.SkinName = "DevExpress Dark Style"
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(102, 36)
        Me.btnSave.TabIndex = 20
        Me.btnSave.TabStop = False
        Me.btnSave.Text = " F9 Save"
        '
        'btnCansel
        '
        Me.btnCansel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCansel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCansel.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.Appearance.Options.UseForeColor = True
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCansel.Location = New System.Drawing.Point(273, 2)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(69, 33)
        Me.btnCansel.TabIndex = 3
        Me.btnCansel.TabStop = False
        Me.btnCansel.Text = "&Clear"
        '
        'lblBillAmt
        '
        Me.lblBillAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblBillAmt.AutoSize = True
        Me.lblBillAmt.BackColor = System.Drawing.Color.Black
        Me.lblBillAmt.Font = New System.Drawing.Font("Calibri", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillAmt.ForeColor = System.Drawing.Color.Yellow
        Me.lblBillAmt.Location = New System.Drawing.Point(1154, 505)
        Me.lblBillAmt.Name = "lblBillAmt"
        Me.lblBillAmt.Size = New System.Drawing.Size(55, 29)
        Me.lblBillAmt.TabIndex = 245
        Me.lblBillAmt.Text = "0.00"
        '
        'Label40
        '
        Me.Label40.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label40.AutoSize = True
        Me.Label40.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label40.ForeColor = System.Drawing.Color.Black
        Me.Label40.Location = New System.Drawing.Point(508, 572)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(84, 18)
        Me.Label40.TabIndex = 314
        Me.Label40.Text = "Taxable Amt"
        '
        'TextBox13
        '
        Me.TextBox13.BackColor = System.Drawing.Color.White
        Me.TextBox13.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox13.Location = New System.Drawing.Point(961, 167)
        Me.TextBox13.MaxLength = 50
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.ReadOnly = True
        Me.TextBox13.Size = New System.Drawing.Size(73, 24)
        Me.TextBox13.TabIndex = 312
        Me.TextBox13.TabStop = False
        Me.TextBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.ForeColor = System.Drawing.Color.Black
        Me.Label39.Location = New System.Drawing.Point(961, 148)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(60, 17)
        Me.Label39.TabIndex = 313
        Me.Label39.Text = "TotalAmt"
        Me.Label39.Visible = False
        '
        'TextBox12
        '
        Me.TextBox12.BackColor = System.Drawing.Color.White
        Me.TextBox12.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox12.Location = New System.Drawing.Point(598, 167)
        Me.TextBox12.MaxLength = 50
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.ReadOnly = True
        Me.TextBox12.Size = New System.Drawing.Size(49, 24)
        Me.TextBox12.TabIndex = 310
        Me.TextBox12.TabStop = False
        Me.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.ForeColor = System.Drawing.Color.Black
        Me.Label38.Location = New System.Drawing.Point(598, 148)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(50, 17)
        Me.Label38.TabIndex = 311
        Me.Label38.Text = "Tax.per"
        Me.Label38.Visible = False
        '
        'TextBox11
        '
        Me.TextBox11.BackColor = System.Drawing.Color.White
        Me.TextBox11.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox11.Location = New System.Drawing.Point(884, 167)
        Me.TextBox11.MaxLength = 50
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.ReadOnly = True
        Me.TextBox11.Size = New System.Drawing.Size(73, 24)
        Me.TextBox11.TabIndex = 308
        Me.TextBox11.TabStop = False
        Me.TextBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.ForeColor = System.Drawing.Color.Black
        Me.Label37.Location = New System.Drawing.Point(884, 148)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(34, 17)
        Me.Label37.TabIndex = 309
        Me.Label37.Text = "IGST"
        Me.Label37.Visible = False
        '
        'TextBox10
        '
        Me.TextBox10.BackColor = System.Drawing.Color.White
        Me.TextBox10.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox10.Location = New System.Drawing.Point(807, 167)
        Me.TextBox10.MaxLength = 50
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.ReadOnly = True
        Me.TextBox10.Size = New System.Drawing.Size(73, 24)
        Me.TextBox10.TabIndex = 306
        Me.TextBox10.TabStop = False
        Me.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.ForeColor = System.Drawing.Color.Black
        Me.Label36.Location = New System.Drawing.Point(807, 148)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(36, 17)
        Me.Label36.TabIndex = 307
        Me.Label36.Text = "SGST"
        Me.Label36.Visible = False
        '
        'TextBox8
        '
        Me.TextBox8.BackColor = System.Drawing.Color.White
        Me.TextBox8.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox8.Location = New System.Drawing.Point(729, 167)
        Me.TextBox8.MaxLength = 50
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.ReadOnly = True
        Me.TextBox8.Size = New System.Drawing.Size(73, 24)
        Me.TextBox8.TabIndex = 304
        Me.TextBox8.TabStop = False
        Me.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.ForeColor = System.Drawing.Color.Black
        Me.Label34.Location = New System.Drawing.Point(729, 148)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(37, 17)
        Me.Label34.TabIndex = 305
        Me.Label34.Text = "CGST"
        Me.Label34.Visible = False
        '
        'TextBox9
        '
        Me.TextBox9.BackColor = System.Drawing.Color.White
        Me.TextBox9.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox9.Location = New System.Drawing.Point(652, 167)
        Me.TextBox9.MaxLength = 50
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.ReadOnly = True
        Me.TextBox9.Size = New System.Drawing.Size(73, 24)
        Me.TextBox9.TabIndex = 302
        Me.TextBox9.TabStop = False
        Me.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.ForeColor = System.Drawing.Color.Black
        Me.Label35.Location = New System.Drawing.Point(652, 148)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(75, 17)
        Me.Label35.TabIndex = 303
        Me.Label35.Text = "TaxableAmt"
        Me.Label35.Visible = False
        '
        'TextBox7
        '
        Me.TextBox7.BackColor = System.Drawing.Color.White
        Me.TextBox7.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.Location = New System.Drawing.Point(520, 167)
        Me.TextBox7.MaxLength = 50
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.ReadOnly = True
        Me.TextBox7.Size = New System.Drawing.Size(73, 24)
        Me.TextBox7.TabIndex = 300
        Me.TextBox7.TabStop = False
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(520, 148)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(58, 17)
        Me.Label26.TabIndex = 301
        Me.Label26.Text = "Disc Amt"
        Me.Label26.Visible = False
        '
        'TextBox5
        '
        Me.TextBox5.BackColor = System.Drawing.Color.White
        Me.TextBox5.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.Location = New System.Drawing.Point(442, 167)
        Me.TextBox5.MaxLength = 50
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.ReadOnly = True
        Me.TextBox5.Size = New System.Drawing.Size(73, 24)
        Me.TextBox5.TabIndex = 298
        Me.TextBox5.TabStop = False
        Me.TextBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.ForeColor = System.Drawing.Color.Black
        Me.Label32.Location = New System.Drawing.Point(442, 148)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(58, 17)
        Me.Label32.TabIndex = 299
        Me.Label32.Text = "Disc Amt"
        Me.Label32.Visible = False
        '
        'TextBox6
        '
        Me.TextBox6.BackColor = System.Drawing.Color.White
        Me.TextBox6.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.Location = New System.Drawing.Point(385, 167)
        Me.TextBox6.MaxLength = 50
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.ReadOnly = True
        Me.TextBox6.Size = New System.Drawing.Size(53, 24)
        Me.TextBox6.TabIndex = 296
        Me.TextBox6.TabStop = False
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.ForeColor = System.Drawing.Color.Black
        Me.Label33.Location = New System.Drawing.Point(385, 148)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(56, 17)
        Me.Label33.TabIndex = 297
        Me.Label33.Text = "Disc Per."
        Me.Label33.Visible = False
        '
        'TextBox4
        '
        Me.TextBox4.BackColor = System.Drawing.Color.White
        Me.TextBox4.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox4.Location = New System.Drawing.Point(301, 167)
        Me.TextBox4.MaxLength = 50
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.ReadOnly = True
        Me.TextBox4.Size = New System.Drawing.Size(80, 24)
        Me.TextBox4.TabIndex = 294
        Me.TextBox4.TabStop = False
        Me.TextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.ForeColor = System.Drawing.Color.Black
        Me.Label31.Location = New System.Drawing.Point(301, 148)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(35, 17)
        Me.Label31.TabIndex = 295
        Me.Label31.Text = "Rate"
        Me.Label31.Visible = False
        '
        'TextBox3
        '
        Me.TextBox3.BackColor = System.Drawing.Color.White
        Me.TextBox3.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox3.Location = New System.Drawing.Point(260, 167)
        Me.TextBox3.MaxLength = 50
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.ReadOnly = True
        Me.TextBox3.Size = New System.Drawing.Size(36, 24)
        Me.TextBox3.TabIndex = 292
        Me.TextBox3.TabStop = False
        Me.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.ForeColor = System.Drawing.Color.Black
        Me.Label30.Location = New System.Drawing.Point(264, 148)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(28, 17)
        Me.Label30.TabIndex = 293
        Me.Label30.Text = "Qty"
        Me.Label30.Visible = False
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.Color.MistyRose
        Me.TextBox2.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(97, 167)
        Me.TextBox2.MaxLength = 50
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(156, 24)
        Me.TextBox2.TabIndex = 290
        Me.TextBox2.TabStop = False
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.ForeColor = System.Drawing.Color.Black
        Me.Label29.Location = New System.Drawing.Point(97, 148)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(72, 17)
        Me.Label29.TabIndex = 291
        Me.Label29.Text = "Item Name"
        Me.Label29.Visible = False
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.White
        Me.TextBox1.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(9, 167)
        Me.TextBox1.MaxLength = 50
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(80, 24)
        Me.TextBox1.TabIndex = 288
        Me.TextBox1.TabStop = False
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.ForeColor = System.Drawing.Color.Black
        Me.Label28.Location = New System.Drawing.Point(9, 150)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(56, 17)
        Me.Label28.TabIndex = 289
        Me.Label28.Text = "BarCode"
        Me.Label28.Visible = False
        '
        'txtItemTotal
        '
        Me.txtItemTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtItemTotal.BackColor = System.Drawing.Color.MistyRose
        Me.txtItemTotal.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtItemTotal.Location = New System.Drawing.Point(592, 510)
        Me.txtItemTotal.MaxLength = 50
        Me.txtItemTotal.Name = "txtItemTotal"
        Me.txtItemTotal.ReadOnly = True
        Me.txtItemTotal.Size = New System.Drawing.Size(111, 25)
        Me.txtItemTotal.TabIndex = 8
        Me.txtItemTotal.TabStop = False
        Me.txtItemTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(520, 513)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(70, 18)
        Me.Label9.TabIndex = 229
        Me.Label9.Text = "Item Total"
        '
        'txtDueAmt
        '
        Me.txtDueAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDueAmt.BackColor = System.Drawing.Color.MistyRose
        Me.txtDueAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDueAmt.Location = New System.Drawing.Point(1154, 569)
        Me.txtDueAmt.MaxLength = 50
        Me.txtDueAmt.Name = "txtDueAmt"
        Me.txtDueAmt.ReadOnly = True
        Me.txtDueAmt.Size = New System.Drawing.Size(96, 25)
        Me.txtDueAmt.TabIndex = 22
        Me.txtDueAmt.TabStop = False
        Me.txtDueAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(1090, 571)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(62, 18)
        Me.Label17.TabIndex = 217
        Me.Label17.Text = "Due Amt"
        '
        'txtRecivedAmt
        '
        Me.txtRecivedAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtRecivedAmt.BackColor = System.Drawing.Color.MistyRose
        Me.txtRecivedAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRecivedAmt.Location = New System.Drawing.Point(1154, 540)
        Me.txtRecivedAmt.MaxLength = 50
        Me.txtRecivedAmt.Name = "txtRecivedAmt"
        Me.txtRecivedAmt.ReadOnly = True
        Me.txtRecivedAmt.Size = New System.Drawing.Size(96, 25)
        Me.txtRecivedAmt.TabIndex = 21
        Me.txtRecivedAmt.TabStop = False
        Me.txtRecivedAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(1069, 542)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(86, 18)
        Me.Label16.TabIndex = 215
        Me.Label16.Text = "Recived Amt"
        '
        'txtBillAmt
        '
        Me.txtBillAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBillAmt.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBillAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBillAmt.Location = New System.Drawing.Point(1154, 510)
        Me.txtBillAmt.MaxLength = 50
        Me.txtBillAmt.Name = "txtBillAmt"
        Me.txtBillAmt.ReadOnly = True
        Me.txtBillAmt.Size = New System.Drawing.Size(96, 25)
        Me.txtBillAmt.TabIndex = 20
        Me.txtBillAmt.TabStop = False
        Me.txtBillAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtBillAmt.Visible = False
        '
        'Label15
        '
        Me.Label15.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(1097, 512)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(57, 18)
        Me.Label15.TabIndex = 213
        Me.Label15.Text = "Bill Amt"
        Me.Label15.Visible = False
        '
        'txtIGSTPer
        '
        Me.txtIGSTPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtIGSTPer.BackColor = System.Drawing.Color.White
        Me.txtIGSTPer.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIGSTPer.Location = New System.Drawing.Point(754, 569)
        Me.txtIGSTPer.MaxLength = 50
        Me.txtIGSTPer.Name = "txtIGSTPer"
        Me.txtIGSTPer.Size = New System.Drawing.Size(48, 25)
        Me.txtIGSTPer.TabIndex = 16
        Me.txtIGSTPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtIGSTAmt
        '
        Me.txtIGSTAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtIGSTAmt.BackColor = System.Drawing.Color.Linen
        Me.txtIGSTAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIGSTAmt.Location = New System.Drawing.Point(804, 569)
        Me.txtIGSTAmt.MaxLength = 50
        Me.txtIGSTAmt.Name = "txtIGSTAmt"
        Me.txtIGSTAmt.ReadOnly = True
        Me.txtIGSTAmt.Size = New System.Drawing.Size(75, 25)
        Me.txtIGSTAmt.TabIndex = 17
        Me.txtIGSTAmt.TabStop = False
        Me.txtIGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label12
        '
        Me.Label12.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(717, 572)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(35, 18)
        Me.Label12.TabIndex = 208
        Me.Label12.Text = "IGST"
        '
        'txtSGSTPer
        '
        Me.txtSGSTPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSGSTPer.BackColor = System.Drawing.Color.White
        Me.txtSGSTPer.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSGSTPer.Location = New System.Drawing.Point(754, 540)
        Me.txtSGSTPer.MaxLength = 50
        Me.txtSGSTPer.Name = "txtSGSTPer"
        Me.txtSGSTPer.Size = New System.Drawing.Size(48, 25)
        Me.txtSGSTPer.TabIndex = 14
        Me.txtSGSTPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSGSTAmt
        '
        Me.txtSGSTAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSGSTAmt.BackColor = System.Drawing.Color.Linen
        Me.txtSGSTAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSGSTAmt.Location = New System.Drawing.Point(804, 540)
        Me.txtSGSTAmt.MaxLength = 50
        Me.txtSGSTAmt.Name = "txtSGSTAmt"
        Me.txtSGSTAmt.ReadOnly = True
        Me.txtSGSTAmt.Size = New System.Drawing.Size(75, 25)
        Me.txtSGSTAmt.TabIndex = 15
        Me.txtSGSTAmt.TabStop = False
        Me.txtSGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(714, 543)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(38, 18)
        Me.Label11.TabIndex = 205
        Me.Label11.Text = "SGST"
        '
        'txtCGSTPer
        '
        Me.txtCGSTPer.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCGSTPer.BackColor = System.Drawing.Color.White
        Me.txtCGSTPer.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCGSTPer.Location = New System.Drawing.Point(754, 510)
        Me.txtCGSTPer.MaxLength = 50
        Me.txtCGSTPer.Name = "txtCGSTPer"
        Me.txtCGSTPer.Size = New System.Drawing.Size(48, 25)
        Me.txtCGSTPer.TabIndex = 12
        Me.txtCGSTPer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtCGSTAmt
        '
        Me.txtCGSTAmt.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCGSTAmt.BackColor = System.Drawing.Color.Linen
        Me.txtCGSTAmt.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCGSTAmt.Location = New System.Drawing.Point(804, 510)
        Me.txtCGSTAmt.MaxLength = 50
        Me.txtCGSTAmt.Name = "txtCGSTAmt"
        Me.txtCGSTAmt.ReadOnly = True
        Me.txtCGSTAmt.Size = New System.Drawing.Size(75, 25)
        Me.txtCGSTAmt.TabIndex = 13
        Me.txtCGSTAmt.TabStop = False
        Me.txtCGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(712, 513)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(39, 18)
        Me.Label10.TabIndex = 202
        Me.Label10.Text = "CGST"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.SeaShell
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnPay)
        Me.Panel1.Controls.Add(Me.Label22)
        Me.Panel1.Controls.Add(Me.txtPayRemark)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.txtDebitAmt)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.cmbDrLedger)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.dtpPayment)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.FillColor = System.Drawing.Color.Gainsboro
        Me.Panel1.Location = New System.Drawing.Point(6, 505)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.ShadowColor = System.Drawing.Color.RosyBrown
        Me.Panel1.ShadowShift = 2
        Me.Panel1.Size = New System.Drawing.Size(226, 141)
        Me.Panel1.TabIndex = 228
        '
        'btnPay
        '
        Me.btnPay.BackColor = System.Drawing.Color.Violet
        Me.btnPay.ForeColor = System.Drawing.Color.Black
        Me.btnPay.Location = New System.Drawing.Point(67, 113)
        Me.btnPay.Margin = New System.Windows.Forms.Padding(2)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(56, 24)
        Me.btnPay.TabIndex = 3
        Me.btnPay.Text = "&Collect"
        Me.btnPay.UseVisualStyleBackColor = False
        '
        'txtPayRemark
        '
        Me.txtPayRemark.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtPayRemark.Location = New System.Drawing.Point(68, 89)
        Me.txtPayRemark.MaxLength = 50
        Me.txtPayRemark.Multiline = True
        Me.txtPayRemark.Name = "txtPayRemark"
        Me.txtPayRemark.Size = New System.Drawing.Size(149, 24)
        Me.txtPayRemark.TabIndex = 2
        Me.txtPayRemark.TabStop = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label21.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(8, 95)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(53, 17)
        Me.Label21.TabIndex = 244
        Me.Label21.Text = "Remark"
        '
        'txtDebitAmt
        '
        Me.txtDebitAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtDebitAmt.Location = New System.Drawing.Point(68, 63)
        Me.txtDebitAmt.MaxLength = 50
        Me.txtDebitAmt.Name = "txtDebitAmt"
        Me.txtDebitAmt.Size = New System.Drawing.Size(149, 24)
        Me.txtDebitAmt.TabIndex = 1
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label20.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(8, 67)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(56, 17)
        Me.Label20.TabIndex = 242
        Me.Label20.Text = "Amount"
        '
        'cmbDrLedger
        '
        Me.cmbDrLedger.EnterMoveNextControl = True
        Me.cmbDrLedger.Location = New System.Drawing.Point(68, 39)
        Me.cmbDrLedger.Name = "cmbDrLedger"
        Me.cmbDrLedger.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbDrLedger.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDrLedger.Properties.Appearance.Options.UseBackColor = True
        Me.cmbDrLedger.Properties.Appearance.Options.UseFont = True
        Me.cmbDrLedger.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbDrLedger.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbDrLedger.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbDrLedger.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbDrLedger.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions8), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions9, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbDrLedger.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbDrLedger.Properties.DropDownRows = 4
        Me.cmbDrLedger.Properties.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.cmbDrLedger.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbDrLedger.Properties.NullText = ""
        Me.cmbDrLedger.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete
        Me.cmbDrLedger.Size = New System.Drawing.Size(149, 22)
        Me.cmbDrLedger.TabIndex = 0
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label19.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(8, 41)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(45, 17)
        Me.Label19.TabIndex = 241
        Me.Label19.Text = "Recipt"
        '
        'dtpPayment
        '
        Me.dtpPayment.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpPayment.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpPayment.Location = New System.Drawing.Point(68, 15)
        Me.dtpPayment.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpPayment.Name = "dtpPayment"
        Me.dtpPayment.Size = New System.Drawing.Size(149, 22)
        Me.dtpPayment.TabIndex = 0
        Me.dtpPayment.TabStop = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label18.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(8, 18)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(36, 17)
        Me.Label18.TabIndex = 238
        Me.Label18.Text = "Date"
        '
        'pbScaner
        '
        Me.pbScaner.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pbScaner.Cursor = System.Windows.Forms.Cursors.Default
        Me.pbScaner.Location = New System.Drawing.Point(650, 607)
        Me.pbScaner.Name = "pbScaner"
        Me.pbScaner.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.pbScaner.Properties.ZoomAccelerationFactor = 1.0R
        Me.pbScaner.Size = New System.Drawing.Size(49, 36)
        Me.pbScaner.TabIndex = 285
        Me.pbScaner.Visible = False
        '
        'pnviewdata
        '
        Me.pnviewdata.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.pnviewdata.Controls.Add(Me.txtF_MobileNo)
        Me.pnviewdata.Controls.Add(Me.btnEdit)
        Me.pnviewdata.Controls.Add(Me.btnDelete)
        Me.pnviewdata.Controls.Add(Me.lblSaleId)
        Me.pnviewdata.Controls.Add(Me.btnAdd)
        Me.pnviewdata.Controls.Add(Me.Label25)
        Me.pnviewdata.Controls.Add(Me.gcData)
        Me.pnviewdata.Controls.Add(Me.btnRefresh)
        Me.pnviewdata.Controls.Add(Me.dtpToDate)
        Me.pnviewdata.Controls.Add(Me.txtF_CustName)
        Me.pnviewdata.Controls.Add(Me.Label42)
        Me.pnviewdata.Controls.Add(Me.txtF_BillNo)
        Me.pnviewdata.Controls.Add(Me.dtpFromDate)
        Me.pnviewdata.Font = New System.Drawing.Font("Verdana", 4.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnviewdata.Location = New System.Drawing.Point(0, 252)
        Me.pnviewdata.Name = "pnviewdata"
        Me.pnviewdata.Padding = New System.Windows.Forms.Padding(3)
        Me.pnviewdata.Size = New System.Drawing.Size(1172, 137)
        Me.pnviewdata.TabIndex = 0
        Me.pnviewdata.Text = "Sales Detail"
        '
        'txtF_MobileNo
        '
        Me.txtF_MobileNo.BorderColor = System.Drawing.Color.Gray
        Me.txtF_MobileNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_MobileNo.DefaultText = ""
        Me.txtF_MobileNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_MobileNo.ForeColor = System.Drawing.Color.Black
        Me.txtF_MobileNo.IconLeft = CType(resources.GetObject("txtF_MobileNo.IconLeft"), System.Drawing.Image)
        Me.txtF_MobileNo.Location = New System.Drawing.Point(583, 7)
        Me.txtF_MobileNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtF_MobileNo.MaxLength = 50
        Me.txtF_MobileNo.Name = "txtF_MobileNo"
        Me.txtF_MobileNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_MobileNo.PlaceholderText = "Mobile No..."
        Me.txtF_MobileNo.SelectedText = ""
        Me.txtF_MobileNo.Size = New System.Drawing.Size(171, 24)
        Me.txtF_MobileNo.TabIndex = 8
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(1005, 4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(65, 28)
        Me.btnEdit.TabIndex = 1
        Me.btnEdit.TabStop = False
        Me.btnEdit.Text = "&Edit"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ImageOptions.Image = Global.GarmentERP.My.Resources.Resources.trash_16x16
        Me.btnDelete.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(1075, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(65, 28)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.TabStop = False
        Me.btnDelete.Text = "&Delete"
        '
        'lblSaleId
        '
        Me.lblSaleId.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblSaleId.AutoSize = True
        Me.lblSaleId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSaleId.ForeColor = System.Drawing.Color.Black
        Me.lblSaleId.Location = New System.Drawing.Point(561, 290)
        Me.lblSaleId.Name = "lblSaleId"
        Me.lblSaleId.Size = New System.Drawing.Size(57, 13)
        Me.lblSaleId.TabIndex = 319
        Me.lblSaleId.Text = "lblSaleId"
        Me.lblSaleId.Visible = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnAdd.ImageOptions.Image = Global.GarmentERP.My.Resources.Resources.add_16x161
        Me.btnAdd.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnAdd.Location = New System.Drawing.Point(936, 4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(63, 28)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        Me.btnAdd.ToolTipTitle = "Add Sales Entry"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label25.Location = New System.Drawing.Point(10, 11)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(60, 18)
        Me.Label25.TabIndex = 317
        Me.Label25.Text = "Bill Date"
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.CMSSalesData
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcData.Location = New System.Drawing.Point(4, 39)
        Me.gcData.LookAndFeel.SkinName = "VS2010"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1162, 92)
        Me.gcData.TabIndex = 316
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvData.Appearance.GroupButton.Options.UseImage = True
        Me.gvData.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gvData.Appearance.GroupRow.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.btnRefresh.Location = New System.Drawing.Point(1143, 5)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(22, 26)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.TabStop = False
        '
        'dtpToDate
        '
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpToDate.Location = New System.Drawing.Point(202, 10)
        Me.dtpToDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(98, 22)
        Me.dtpToDate.TabIndex = 5
        Me.dtpToDate.TabStop = False
        '
        'txtF_CustName
        '
        Me.txtF_CustName.BorderColor = System.Drawing.Color.Gray
        Me.txtF_CustName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_CustName.DefaultText = ""
        Me.txtF_CustName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_CustName.IconLeft = CType(resources.GetObject("txtF_CustName.IconLeft"), System.Drawing.Image)
        Me.txtF_CustName.Location = New System.Drawing.Point(404, 7)
        Me.txtF_CustName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtF_CustName.MaxLength = 50
        Me.txtF_CustName.Name = "txtF_CustName"
        Me.txtF_CustName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_CustName.PlaceholderText = "Customer Name..."
        Me.txtF_CustName.SelectedText = ""
        Me.txtF_CustName.Size = New System.Drawing.Size(171, 24)
        Me.txtF_CustName.TabIndex = 7
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label42.Location = New System.Drawing.Point(177, 11)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(22, 18)
        Me.Label42.TabIndex = 194
        Me.Label42.Text = "To"
        '
        'txtF_BillNo
        '
        Me.txtF_BillNo.BorderColor = System.Drawing.Color.Gray
        Me.txtF_BillNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_BillNo.DefaultText = ""
        Me.txtF_BillNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_BillNo.IconLeft = CType(resources.GetObject("txtF_BillNo.IconLeft"), System.Drawing.Image)
        Me.txtF_BillNo.Location = New System.Drawing.Point(305, 7)
        Me.txtF_BillNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtF_BillNo.MaxLength = 50
        Me.txtF_BillNo.Name = "txtF_BillNo"
        Me.txtF_BillNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_BillNo.PlaceholderText = "Bill No..."
        Me.txtF_BillNo.SelectedText = ""
        Me.txtF_BillNo.Size = New System.Drawing.Size(92, 24)
        Me.txtF_BillNo.TabIndex = 6
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFromDate.Location = New System.Drawing.Point(74, 10)
        Me.dtpFromDate.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(98, 22)
        Me.dtpFromDate.TabIndex = 4
        Me.dtpFromDate.TabStop = False
        '
        'CMSUiSetting
        '
        Me.CMSUiSetting.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.CMSUiSetting.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.CMSUiSetting.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChangeLabelNameToolStripMenuItem, Me.DefalutValueToolStripMenuItem, Me.TabStopToolStripMenuItem, Me.VisibleToolStripMenuItem, Me.ReadonlyToolStripMenuItem, Me.EnableToolStripMenuItem})
        Me.CMSUiSetting.Name = "ContextMenuStrip1"
        Me.CMSUiSetting.Size = New System.Drawing.Size(199, 148)
        '
        'ChangeLabelNameToolStripMenuItem
        '
        Me.ChangeLabelNameToolStripMenuItem.Name = "ChangeLabelNameToolStripMenuItem"
        Me.ChangeLabelNameToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.ChangeLabelNameToolStripMenuItem.Text = "Change Label Name"
        '
        'DefalutValueToolStripMenuItem
        '
        Me.DefalutValueToolStripMenuItem.Name = "DefalutValueToolStripMenuItem"
        Me.DefalutValueToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.DefalutValueToolStripMenuItem.Text = "Default Value"
        '
        'TabStopToolStripMenuItem
        '
        Me.TabStopToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TabStopTrueToolStripMenuItem, Me.TabStopFalseToolStripMenuItem})
        Me.TabStopToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabStopToolStripMenuItem.Name = "TabStopToolStripMenuItem"
        Me.TabStopToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.TabStopToolStripMenuItem.Text = "Tab Stop"
        '
        'TabStopTrueToolStripMenuItem
        '
        Me.TabStopTrueToolStripMenuItem.Name = "TabStopTrueToolStripMenuItem"
        Me.TabStopTrueToolStripMenuItem.Size = New System.Drawing.Size(112, 24)
        Me.TabStopTrueToolStripMenuItem.Text = "True"
        '
        'TabStopFalseToolStripMenuItem
        '
        Me.TabStopFalseToolStripMenuItem.Name = "TabStopFalseToolStripMenuItem"
        Me.TabStopFalseToolStripMenuItem.Size = New System.Drawing.Size(112, 24)
        Me.TabStopFalseToolStripMenuItem.Text = "False"
        '
        'VisibleToolStripMenuItem
        '
        Me.VisibleToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VisibleTrueToolStripMenuItem1, Me.VisibleFalseToolStripMenuItem1})
        Me.VisibleToolStripMenuItem.Name = "VisibleToolStripMenuItem"
        Me.VisibleToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.VisibleToolStripMenuItem.Text = "Visible"
        '
        'VisibleTrueToolStripMenuItem1
        '
        Me.VisibleTrueToolStripMenuItem1.Name = "VisibleTrueToolStripMenuItem1"
        Me.VisibleTrueToolStripMenuItem1.Size = New System.Drawing.Size(108, 22)
        Me.VisibleTrueToolStripMenuItem1.Text = "True"
        '
        'VisibleFalseToolStripMenuItem1
        '
        Me.VisibleFalseToolStripMenuItem1.Name = "VisibleFalseToolStripMenuItem1"
        Me.VisibleFalseToolStripMenuItem1.Size = New System.Drawing.Size(108, 22)
        Me.VisibleFalseToolStripMenuItem1.Text = "False"
        '
        'ReadonlyToolStripMenuItem
        '
        Me.ReadonlyToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ReadonlyTrueToolStripMenuItem2, Me.ReadonlyFalseToolStripMenuItem2})
        Me.ReadonlyToolStripMenuItem.Name = "ReadonlyToolStripMenuItem"
        Me.ReadonlyToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.ReadonlyToolStripMenuItem.Text = "Readonly"
        '
        'ReadonlyTrueToolStripMenuItem2
        '
        Me.ReadonlyTrueToolStripMenuItem2.Name = "ReadonlyTrueToolStripMenuItem2"
        Me.ReadonlyTrueToolStripMenuItem2.Size = New System.Drawing.Size(108, 22)
        Me.ReadonlyTrueToolStripMenuItem2.Text = "True"
        '
        'ReadonlyFalseToolStripMenuItem2
        '
        Me.ReadonlyFalseToolStripMenuItem2.Name = "ReadonlyFalseToolStripMenuItem2"
        Me.ReadonlyFalseToolStripMenuItem2.Size = New System.Drawing.Size(108, 22)
        Me.ReadonlyFalseToolStripMenuItem2.Text = "False"
        '
        'EnableToolStripMenuItem
        '
        Me.EnableToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EnableTrueToolStripMenuItem, Me.EnableFalseToolStripMenuItem})
        Me.EnableToolStripMenuItem.Name = "EnableToolStripMenuItem"
        Me.EnableToolStripMenuItem.Size = New System.Drawing.Size(198, 24)
        Me.EnableToolStripMenuItem.Text = "Enable"
        '
        'EnableTrueToolStripMenuItem
        '
        Me.EnableTrueToolStripMenuItem.Name = "EnableTrueToolStripMenuItem"
        Me.EnableTrueToolStripMenuItem.Size = New System.Drawing.Size(108, 22)
        Me.EnableTrueToolStripMenuItem.Text = "True"
        '
        'EnableFalseToolStripMenuItem
        '
        Me.EnableFalseToolStripMenuItem.Name = "EnableFalseToolStripMenuItem"
        Me.EnableFalseToolStripMenuItem.Size = New System.Drawing.Size(108, 22)
        Me.EnableFalseToolStripMenuItem.Text = "False"
        '
        'FrmSales_Barcode
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1257, 648)
        Me.Controls.Add(Me.pnviewdata)
        Me.Controls.Add(Me.gbMainDetail)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmSales_Barcode"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sales Bill"
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcSaleDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSSalesDetail.ResumeLayout(False)
        CType(Me.gvSaleDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repItemId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSSalesData.ResumeLayout(False)
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcPayment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSPayment.ResumeLayout(False)
        CType(Me.gvPayment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcOrder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSOrder.ResumeLayout(False)
        CType(Me.gvOrder, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        CType(Me.dtpBillDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpBillDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbSP.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbSeries.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcHold, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSHold.ResumeLayout(False)
        CType(Me.gvHold, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnButton.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cmbDrLedger.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbScaner.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnviewdata.ResumeLayout(False)
        Me.pnviewdata.PerformLayout()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CMSUiSetting.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SrNo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcSaleDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents CMSSalesDetail As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents gvSaleDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SaleDetailId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SaleId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Qty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents UOM As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemRate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemTot As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Disc_Per As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Disc_Amt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TaxableAmt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TaxType As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents TaxPer As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CGST_Per As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CGST_Amt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SGST_Per As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents SGST_Amt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents IGST_Per As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents IGST_Amt As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents FinalTotal As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents Remark4 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents RefLedgerId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ItemId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repItemId As DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents CMSSalesData As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DownloadAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RepositoryItemSearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents txtRefeance As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lblPayment As Label
    Friend WithEvents gcPayment As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvPayment As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lblorder As Label
    Friend WithEvents gcOrder As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvOrder As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label8 As Label
    Friend WithEvents btnNewLine As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtFeright As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTaxableAmt As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents txtDiscAmt As TextBox
    Friend WithEvents txtAdjustAmt As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtDiscPer As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents gbMainDetail As GroupBox
    Friend WithEvents txtItemTotal As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel1 As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents txtPayRemark As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtDebitAmt As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents cmbDrLedger As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label19 As Label
    Friend WithEvents dtpPayment As DateTimePicker
    Friend WithEvents Label18 As Label
    Friend WithEvents txtDueAmt As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtRecivedAmt As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtBillAmt As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtIGSTPer As TextBox
    Friend WithEvents txtIGSTAmt As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtSGSTPer As TextBox
    Friend WithEvents txtSGSTAmt As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtCGSTPer As TextBox
    Friend WithEvents txtCGSTAmt As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label32 As Label
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label33 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents Label38 As Label
    Friend WithEvents TextBox11 As TextBox
    Friend WithEvents Label37 As Label
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Label36 As Label
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents Label34 As Label
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents TextBox13 As TextBox
    Friend WithEvents Label39 As Label
    Friend WithEvents Label40 As Label
    Friend WithEvents lblBillAmt As Label
    Friend WithEvents pnButton As Panel
    Friend WithEvents btnViewData As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnPreview As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnprint As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pnviewdata As Panel
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblSaleId As Label
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label25 As Label
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents txtF_CustName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label42 As Label
    Friend WithEvents txtF_BillNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents PrintInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ShowDownloadInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnHold As Button
    Friend WithEvents gcHold As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvHold As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnPay As Button
    Friend WithEvents CMSOrder As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem5 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem6 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem7 As ToolStripMenuItem
    Friend WithEvents CMSPayment As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem9 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem10 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem11 As ToolStripMenuItem
    Friend WithEvents CMSHold As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem12 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem13 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem14 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem15 As ToolStripMenuItem
    Friend WithEvents DeletePayToolMenuStrip As ToolStripMenuItem
    Friend WithEvents btnNewItem As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CMSUiSetting As ContextMenuStrip
    Friend WithEvents TabStopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TabStopTrueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TabStopFalseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisibleToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisibleTrueToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents VisibleFalseToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ReadonlyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReadonlyTrueToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ReadonlyFalseToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents DefalutValueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeLabelNameToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnableToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnableTrueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EnableFalseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SendWhatsappToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtF_MobileNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Clostk As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents CanselInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblMobileNo As Label
    Friend WithEvents cmbSP As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lblSMen As Label
    Friend WithEvents lblLedgerId As Label
    Friend WithEvents lblTaxtion As Label
    Friend WithEvents txtLedgerName As TextBox
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents lblRemark As Label
    Friend WithEvents cmbSaleType As ComboBox
    Friend WithEvents cmbSeries As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lblCreditDays As Label
    Friend WithEvents txtCreditDays As TextBox
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents lblDueDate As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAdd As TextBox
    Friend WithEvents lblCustName As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblBillNo As Label
    Friend WithEvents txtBillNo As TextBox
    Friend WithEvents pbScaner As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents dtpBillDate As DevExpress.XtraEditors.DateEdit
    Friend WithEvents btnAddNewSalesMen As DevExpress.XtraEditors.SimpleButton
End Class
