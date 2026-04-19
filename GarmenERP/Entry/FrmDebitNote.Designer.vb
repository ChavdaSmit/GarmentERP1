<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDebitNote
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDebitNote))
        Dim EditorButtonImageOptions8 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions9 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions3 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject5 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject6 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject7 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject8 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions4 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.gbMainDetail = New System.Windows.Forms.GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtInvoiceNo = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnPay = New DevExpress.XtraEditors.SimpleButton()
        Me.txtPayRemark = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtCreditAmt = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.cmbCrLedger = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.dtpPayment = New System.Windows.Forms.DateTimePicker()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.dtpBillDate = New System.Windows.Forms.DateTimePicker()
        Me.btnNewItem = New DevExpress.XtraEditors.SimpleButton()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblTaxtion = New System.Windows.Forms.Label()
        Me.txtRemark = New System.Windows.Forms.TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtFeright = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTaxableAmt = New System.Windows.Forms.TextBox()
        Me.cmbPurchaseType = New System.Windows.Forms.ComboBox()
        Me.cmbSeries = New DevExpress.XtraEditors.LookUpEdit()
        Me.txtDiscAmt = New System.Windows.Forms.TextBox()
        Me.txtAdjustAmt = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtDiscPer = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtItemTotal = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDueAmt = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtPaidAmt = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtBillAmt = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtIGSTPer = New System.Windows.Forms.TextBox()
        Me.txtIGSTAmt = New System.Windows.Forms.TextBox()
        Me.lblIGST = New System.Windows.Forms.Label()
        Me.txtSGSTPer = New System.Windows.Forms.TextBox()
        Me.txtSGSTAmt = New System.Windows.Forms.TextBox()
        Me.lblSGST = New System.Windows.Forms.Label()
        Me.txtCGSTPer = New System.Windows.Forms.TextBox()
        Me.txtCGSTAmt = New System.Windows.Forms.TextBox()
        Me.lblCGST = New System.Windows.Forms.Label()
        Me.gcPurchaseDetail = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvPurchaseDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PurchaseDetailId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PurchaseId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ItemId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repItemId = New DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.SrNo = New DevExpress.XtraGrid.Columns.GridColumn()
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
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtCreditDays = New System.Windows.Forms.TextBox()
        Me.dtpDueDate = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtRefeance = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtAdd = New System.Windows.Forms.TextBox()
        Me.lblMobileNo = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.txtBillNo = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.cmbLedgerName = New DevExpress.XtraEditors.SearchLookUpEdit()
        Me.SearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.RepositoryItemSearchLookUpEdit1View = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ViewInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PrintInvoiceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DownloadAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.txtF_Barcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtF_CustName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.lblPurchaseId = New System.Windows.Forms.Label()
        Me.gbMainDetail.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.cmbCrLedger.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbSeries.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcPurchaseDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        CType(Me.gvPurchaseDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repItemId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbLedgerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMainDetail.Controls.Add(Me.Label11)
        Me.gbMainDetail.Controls.Add(Me.txtInvoiceNo)
        Me.gbMainDetail.Controls.Add(Me.Label10)
        Me.gbMainDetail.Controls.Add(Me.Label2)
        Me.gbMainDetail.Controls.Add(Me.Label22)
        Me.gbMainDetail.Controls.Add(Me.Panel1)
        Me.gbMainDetail.Controls.Add(Me.dtpBillDate)
        Me.gbMainDetail.Controls.Add(Me.btnNewItem)
        Me.gbMainDetail.Controls.Add(Me.Label8)
        Me.gbMainDetail.Controls.Add(Me.lblTaxtion)
        Me.gbMainDetail.Controls.Add(Me.txtRemark)
        Me.gbMainDetail.Controls.Add(Me.Label27)
        Me.gbMainDetail.Controls.Add(Me.txtFeright)
        Me.gbMainDetail.Controls.Add(Me.Label3)
        Me.gbMainDetail.Controls.Add(Me.txtTaxableAmt)
        Me.gbMainDetail.Controls.Add(Me.cmbPurchaseType)
        Me.gbMainDetail.Controls.Add(Me.cmbSeries)
        Me.gbMainDetail.Controls.Add(Me.txtDiscAmt)
        Me.gbMainDetail.Controls.Add(Me.txtAdjustAmt)
        Me.gbMainDetail.Controls.Add(Me.Label13)
        Me.gbMainDetail.Controls.Add(Me.txtDiscPer)
        Me.gbMainDetail.Controls.Add(Me.Label23)
        Me.gbMainDetail.Controls.Add(Me.txtItemTotal)
        Me.gbMainDetail.Controls.Add(Me.Label9)
        Me.gbMainDetail.Controls.Add(Me.txtDueAmt)
        Me.gbMainDetail.Controls.Add(Me.Label17)
        Me.gbMainDetail.Controls.Add(Me.txtPaidAmt)
        Me.gbMainDetail.Controls.Add(Me.Label16)
        Me.gbMainDetail.Controls.Add(Me.txtBillAmt)
        Me.gbMainDetail.Controls.Add(Me.Label15)
        Me.gbMainDetail.Controls.Add(Me.txtIGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtIGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.lblIGST)
        Me.gbMainDetail.Controls.Add(Me.txtSGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtSGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.lblSGST)
        Me.gbMainDetail.Controls.Add(Me.txtCGSTPer)
        Me.gbMainDetail.Controls.Add(Me.txtCGSTAmt)
        Me.gbMainDetail.Controls.Add(Me.lblCGST)
        Me.gbMainDetail.Controls.Add(Me.gcPurchaseDetail)
        Me.gbMainDetail.Controls.Add(Me.lblGSTNo)
        Me.gbMainDetail.Controls.Add(Me.Label7)
        Me.gbMainDetail.Controls.Add(Me.txtCreditDays)
        Me.gbMainDetail.Controls.Add(Me.dtpDueDate)
        Me.gbMainDetail.Controls.Add(Me.Label6)
        Me.gbMainDetail.Controls.Add(Me.txtRefeance)
        Me.gbMainDetail.Controls.Add(Me.Label5)
        Me.gbMainDetail.Controls.Add(Me.Label4)
        Me.gbMainDetail.Controls.Add(Me.txtAdd)
        Me.gbMainDetail.Controls.Add(Me.lblMobileNo)
        Me.gbMainDetail.Controls.Add(Me.Label1)
        Me.gbMainDetail.Controls.Add(Me.Label50)
        Me.gbMainDetail.Controls.Add(Me.txtBillNo)
        Me.gbMainDetail.Controls.Add(Me.Label14)
        Me.gbMainDetail.Controls.Add(Me.cmbLedgerName)
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbMainDetail.Location = New System.Drawing.Point(3, 4)
        Me.gbMainDetail.Margin = New System.Windows.Forms.Padding(4)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Padding = New System.Windows.Forms.Padding(4)
        Me.gbMainDetail.Size = New System.Drawing.Size(1418, 570)
        Me.gbMainDetail.TabIndex = 0
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Purchase Ret Details"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(10, 131)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 23)
        Me.Label11.TabIndex = 254
        Me.Label11.Text = "Inv No"
        Me.Label11.Visible = False
        '
        'txtInvoiceNo
        '
        Me.txtInvoiceNo.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtInvoiceNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtInvoiceNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtInvoiceNo.Location = New System.Drawing.Point(94, 128)
        Me.txtInvoiceNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtInvoiceNo.MaxLength = 10
        Me.txtInvoiceNo.Name = "txtInvoiceNo"
        Me.txtInvoiceNo.Size = New System.Drawing.Size(135, 28)
        Me.txtInvoiceNo.TabIndex = 253
        Me.txtInvoiceNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtInvoiceNo.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(10, 98)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(58, 23)
        Me.Label10.TabIndex = 252
        Me.Label10.Text = "Bill No"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(10, 31)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 23)
        Me.Label2.TabIndex = 251
        Me.Label2.Text = "Bill Type"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.MistyRose
        Me.Label22.Font = New System.Drawing.Font("Calibri", 7.0!, System.Drawing.FontStyle.Bold)
        Me.Label22.ForeColor = System.Drawing.Color.Black
        Me.Label22.Location = New System.Drawing.Point(12, 517)
        Me.Label22.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(71, 14)
        Me.Label22.TabIndex = 250
        Me.Label22.Text = "Recipt Detail"
        Me.Label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LavenderBlush
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.btnPay)
        Me.Panel1.Controls.Add(Me.txtPayRemark)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.txtCreditAmt)
        Me.Panel1.Controls.Add(Me.Label20)
        Me.Panel1.Controls.Add(Me.cmbCrLedger)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.dtpPayment)
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Location = New System.Drawing.Point(8, 523)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1250, 41)
        Me.Panel1.TabIndex = 249
        '
        'btnPay
        '
        Me.btnPay.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPay.Appearance.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPay.Appearance.Options.UseFont = True
        Me.btnPay.ImageOptions.Image = CType(resources.GetObject("btnPay.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPay.Location = New System.Drawing.Point(1147, 5)
        Me.btnPay.LookAndFeel.SkinName = "Office 2016 Black"
        Me.btnPay.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnPay.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnPay.Margin = New System.Windows.Forms.Padding(4)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(94, 30)
        Me.btnPay.TabIndex = 4
        Me.btnPay.Text = "&Collect"
        '
        'txtPayRemark
        '
        Me.txtPayRemark.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtPayRemark.Location = New System.Drawing.Point(904, 6)
        Me.txtPayRemark.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPayRemark.MaxLength = 50
        Me.txtPayRemark.Name = "txtPayRemark"
        Me.txtPayRemark.Size = New System.Drawing.Size(231, 28)
        Me.txtPayRemark.TabIndex = 3
        Me.txtPayRemark.TabStop = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(824, 9)
        Me.Label21.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(71, 23)
        Me.Label21.TabIndex = 244
        Me.Label21.Text = "Remark"
        '
        'txtCreditAmt
        '
        Me.txtCreditAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtCreditAmt.Location = New System.Drawing.Point(683, 6)
        Me.txtCreditAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCreditAmt.MaxLength = 50
        Me.txtCreditAmt.Name = "txtCreditAmt"
        Me.txtCreditAmt.Size = New System.Drawing.Size(137, 28)
        Me.txtCreditAmt.TabIndex = 2
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(600, 9)
        Me.Label20.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(74, 23)
        Me.Label20.TabIndex = 242
        Me.Label20.Text = "Amount"
        '
        'cmbCrLedger
        '
        Me.cmbCrLedger.EnterMoveNextControl = True
        Me.cmbCrLedger.Location = New System.Drawing.Point(387, 7)
        Me.cmbCrLedger.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbCrLedger.Name = "cmbCrLedger"
        Me.cmbCrLedger.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbCrLedger.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCrLedger.Properties.Appearance.Options.UseBackColor = True
        Me.cmbCrLedger.Properties.Appearance.Options.UseFont = True
        Me.cmbCrLedger.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbCrLedger.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbCrLedger.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbCrLedger.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions8.Image = CType(resources.GetObject("EditorButtonImageOptions8.Image"), System.Drawing.Image)
        EditorButtonImageOptions9.Image = CType(resources.GetObject("EditorButtonImageOptions9.Image"), System.Drawing.Image)
        Me.cmbCrLedger.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions8), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions9, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbCrLedger.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbCrLedger.Properties.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.cmbCrLedger.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbCrLedger.Properties.NullText = ""
        Me.cmbCrLedger.Size = New System.Drawing.Size(197, 26)
        Me.cmbCrLedger.TabIndex = 1
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(260, 9)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(102, 23)
        Me.Label19.TabIndex = 241
        Me.Label19.Text = "Recipt Type"
        '
        'dtpPayment
        '
        Me.dtpPayment.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpPayment.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpPayment.Location = New System.Drawing.Point(95, 7)
        Me.dtpPayment.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpPayment.Name = "dtpPayment"
        Me.dtpPayment.Size = New System.Drawing.Size(145, 26)
        Me.dtpPayment.TabIndex = 0
        Me.dtpPayment.TabStop = False
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(13, 9)
        Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(48, 23)
        Me.Label18.TabIndex = 238
        Me.Label18.Text = "Date"
        '
        'dtpBillDate
        '
        Me.dtpBillDate.Cursor = System.Windows.Forms.Cursors.Default
        Me.dtpBillDate.CustomFormat = "dd/MM/yyyy "
        Me.dtpBillDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBillDate.Location = New System.Drawing.Point(841, 29)
        Me.dtpBillDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpBillDate.Name = "dtpBillDate"
        Me.dtpBillDate.Size = New System.Drawing.Size(143, 26)
        Me.dtpBillDate.TabIndex = 4
        '
        'btnNewItem
        '
        Me.btnNewItem.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNewItem.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewItem.Appearance.ForeColor = System.Drawing.Color.Green
        Me.btnNewItem.Appearance.Options.UseFont = True
        Me.btnNewItem.Appearance.Options.UseForeColor = True
        Me.btnNewItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnNewItem.ImageOptions.Image = CType(resources.GetObject("btnNewItem.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNewItem.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnNewItem.Location = New System.Drawing.Point(1221, 130)
        Me.btnNewItem.Margin = New System.Windows.Forms.Padding(4)
        Me.btnNewItem.Name = "btnNewItem"
        Me.btnNewItem.Size = New System.Drawing.Size(185, 34)
        Me.btnNewItem.TabIndex = 9
        Me.btnNewItem.Text = "Select Return Item"
        '
        'Label8
        '
        Me.Label8.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label8.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(1306, 25)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(100, 25)
        Me.Label8.TabIndex = 248
        Me.Label8.Text = "Debit Note"
        '
        'lblTaxtion
        '
        Me.lblTaxtion.AutoSize = True
        Me.lblTaxtion.Font = New System.Drawing.Font("Calibri", 9.0!)
        Me.lblTaxtion.Location = New System.Drawing.Point(582, 33)
        Me.lblTaxtion.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTaxtion.Name = "lblTaxtion"
        Me.lblTaxtion.Size = New System.Drawing.Size(68, 18)
        Me.lblTaxtion.TabIndex = 246
        Me.lblTaxtion.Text = "lblTaxtion"
        Me.lblTaxtion.Visible = False
        '
        'txtRemark
        '
        Me.txtRemark.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtRemark.Location = New System.Drawing.Point(841, 95)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRemark.MaxLength = 50
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Size = New System.Drawing.Size(271, 28)
        Me.txtRemark.TabIndex = 8
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label27.ForeColor = System.Drawing.Color.Black
        Me.Label27.Location = New System.Drawing.Point(766, 98)
        Me.Label27.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(69, 23)
        Me.Label27.TabIndex = 244
        Me.Label27.Text = "Remark"
        '
        'txtFeright
        '
        Me.txtFeright.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtFeright.Location = New System.Drawing.Point(683, 489)
        Me.txtFeright.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFeright.MaxLength = 50
        Me.txtFeright.Name = "txtFeright"
        Me.txtFeright.Size = New System.Drawing.Size(137, 28)
        Me.txtFeright.TabIndex = 22
        Me.txtFeright.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(611, 493)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 23)
        Me.Label3.TabIndex = 242
        Me.Label3.Text = "Feright"
        '
        'txtTaxableAmt
        '
        Me.txtTaxableAmt.BackColor = System.Drawing.Color.White
        Me.txtTaxableAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtTaxableAmt.Location = New System.Drawing.Point(105, 490)
        Me.txtTaxableAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTaxableAmt.MaxLength = 50
        Me.txtTaxableAmt.Name = "txtTaxableAmt"
        Me.txtTaxableAmt.ReadOnly = True
        Me.txtTaxableAmt.Size = New System.Drawing.Size(145, 28)
        Me.txtTaxableAmt.TabIndex = 14
        Me.txtTaxableAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbPurchaseType
        '
        Me.cmbPurchaseType.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPurchaseType.FormattingEnabled = True
        Me.cmbPurchaseType.Items.AddRange(New Object() {"Debit Note"})
        Me.cmbPurchaseType.Location = New System.Drawing.Point(94, 28)
        Me.cmbPurchaseType.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cmbPurchaseType.Name = "cmbPurchaseType"
        Me.cmbPurchaseType.Size = New System.Drawing.Size(135, 28)
        Me.cmbPurchaseType.TabIndex = 0
        Me.cmbPurchaseType.TabStop = False
        '
        'cmbSeries
        '
        Me.cmbSeries.EnterMoveNextControl = True
        Me.cmbSeries.Location = New System.Drawing.Point(94, 63)
        Me.cmbSeries.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbSeries.Name = "cmbSeries"
        Me.cmbSeries.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbSeries.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSeries.Properties.Appearance.Options.UseBackColor = True
        Me.cmbSeries.Properties.Appearance.Options.UseFont = True
        Me.cmbSeries.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbSeries.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbSeries.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbSeries.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.cmbSeries.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbSeries.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbSeries.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbSeries.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbSeries.Properties.NullText = ""
        Me.cmbSeries.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbSeries.Size = New System.Drawing.Size(135, 26)
        Me.cmbSeries.TabIndex = 1
        Me.cmbSeries.TabStop = False
        '
        'txtDiscAmt
        '
        Me.txtDiscAmt.BackColor = System.Drawing.Color.White
        Me.txtDiscAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtDiscAmt.Location = New System.Drawing.Point(171, 457)
        Me.txtDiscAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDiscAmt.MaxLength = 50
        Me.txtDiscAmt.Name = "txtDiscAmt"
        Me.txtDiscAmt.Size = New System.Drawing.Size(79, 28)
        Me.txtDiscAmt.TabIndex = 13
        Me.txtDiscAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtAdjustAmt
        '
        Me.txtAdjustAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtAdjustAmt.Location = New System.Drawing.Point(683, 457)
        Me.txtAdjustAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAdjustAmt.MaxLength = 50
        Me.txtAdjustAmt.Name = "txtAdjustAmt"
        Me.txtAdjustAmt.Size = New System.Drawing.Size(137, 28)
        Me.txtAdjustAmt.TabIndex = 21
        Me.txtAdjustAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(548, 461)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(122, 23)
        Me.Label13.TabIndex = 233
        Me.Label13.Text = "+ OR - Amount"
        '
        'txtDiscPer
        '
        Me.txtDiscPer.BackColor = System.Drawing.Color.White
        Me.txtDiscPer.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtDiscPer.Location = New System.Drawing.Point(105, 457)
        Me.txtDiscPer.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDiscPer.MaxLength = 50
        Me.txtDiscPer.Name = "txtDiscPer"
        Me.txtDiscPer.Size = New System.Drawing.Size(59, 28)
        Me.txtDiscPer.TabIndex = 12
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label23.ForeColor = System.Drawing.Color.Black
        Me.Label23.Location = New System.Drawing.Point(13, 455)
        Me.Label23.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(47, 23)
        Me.Label23.TabIndex = 231
        Me.Label23.Text = "Disc."
        '
        'txtItemTotal
        '
        Me.txtItemTotal.BackColor = System.Drawing.Color.MistyRose
        Me.txtItemTotal.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtItemTotal.Location = New System.Drawing.Point(105, 424)
        Me.txtItemTotal.Margin = New System.Windows.Forms.Padding(4)
        Me.txtItemTotal.MaxLength = 50
        Me.txtItemTotal.Name = "txtItemTotal"
        Me.txtItemTotal.ReadOnly = True
        Me.txtItemTotal.Size = New System.Drawing.Size(145, 28)
        Me.txtItemTotal.TabIndex = 11
        Me.txtItemTotal.TabStop = False
        Me.txtItemTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(12, 428)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 23)
        Me.Label9.TabIndex = 229
        Me.Label9.Text = "Item Total"
        '
        'txtDueAmt
        '
        Me.txtDueAmt.BackColor = System.Drawing.Color.MistyRose
        Me.txtDueAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtDueAmt.Location = New System.Drawing.Point(911, 490)
        Me.txtDueAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDueAmt.MaxLength = 50
        Me.txtDueAmt.Name = "txtDueAmt"
        Me.txtDueAmt.ReadOnly = True
        Me.txtDueAmt.Size = New System.Drawing.Size(120, 28)
        Me.txtDueAmt.TabIndex = 25
        Me.txtDueAmt.TabStop = False
        Me.txtDueAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(828, 493)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(77, 23)
        Me.Label17.TabIndex = 217
        Me.Label17.Text = "Due Amt"
        '
        'txtPaidAmt
        '
        Me.txtPaidAmt.BackColor = System.Drawing.Color.MistyRose
        Me.txtPaidAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtPaidAmt.Location = New System.Drawing.Point(911, 457)
        Me.txtPaidAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPaidAmt.MaxLength = 50
        Me.txtPaidAmt.Name = "txtPaidAmt"
        Me.txtPaidAmt.ReadOnly = True
        Me.txtPaidAmt.Size = New System.Drawing.Size(120, 28)
        Me.txtPaidAmt.TabIndex = 24
        Me.txtPaidAmt.TabStop = False
        Me.txtPaidAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(827, 461)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(82, 23)
        Me.Label16.TabIndex = 215
        Me.Label16.Text = "Recv Amt"
        '
        'txtBillAmt
        '
        Me.txtBillAmt.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBillAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtBillAmt.Location = New System.Drawing.Point(911, 424)
        Me.txtBillAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBillAmt.MaxLength = 50
        Me.txtBillAmt.Name = "txtBillAmt"
        Me.txtBillAmt.ReadOnly = True
        Me.txtBillAmt.Size = New System.Drawing.Size(120, 28)
        Me.txtBillAmt.TabIndex = 23
        Me.txtBillAmt.TabStop = False
        Me.txtBillAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(837, 428)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 23)
        Me.Label15.TabIndex = 213
        Me.Label15.Text = "Bill Amt"
        '
        'txtIGSTPer
        '
        Me.txtIGSTPer.BackColor = System.Drawing.Color.White
        Me.txtIGSTPer.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtIGSTPer.Location = New System.Drawing.Point(329, 490)
        Me.txtIGSTPer.Margin = New System.Windows.Forms.Padding(4)
        Me.txtIGSTPer.MaxLength = 50
        Me.txtIGSTPer.Name = "txtIGSTPer"
        Me.txtIGSTPer.Size = New System.Drawing.Size(63, 28)
        Me.txtIGSTPer.TabIndex = 19
        '
        'txtIGSTAmt
        '
        Me.txtIGSTAmt.BackColor = System.Drawing.Color.AntiqueWhite
        Me.txtIGSTAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtIGSTAmt.Location = New System.Drawing.Point(397, 490)
        Me.txtIGSTAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtIGSTAmt.MaxLength = 50
        Me.txtIGSTAmt.Name = "txtIGSTAmt"
        Me.txtIGSTAmt.ReadOnly = True
        Me.txtIGSTAmt.Size = New System.Drawing.Size(113, 28)
        Me.txtIGSTAmt.TabIndex = 20
        Me.txtIGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblIGST
        '
        Me.lblIGST.AutoSize = True
        Me.lblIGST.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblIGST.ForeColor = System.Drawing.Color.Black
        Me.lblIGST.Location = New System.Drawing.Point(275, 493)
        Me.lblIGST.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblIGST.Name = "lblIGST"
        Me.lblIGST.Size = New System.Drawing.Size(46, 23)
        Me.lblIGST.TabIndex = 208
        Me.lblIGST.Text = "IGST"
        '
        'txtSGSTPer
        '
        Me.txtSGSTPer.BackColor = System.Drawing.Color.White
        Me.txtSGSTPer.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtSGSTPer.Location = New System.Drawing.Point(329, 457)
        Me.txtSGSTPer.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSGSTPer.MaxLength = 50
        Me.txtSGSTPer.Name = "txtSGSTPer"
        Me.txtSGSTPer.Size = New System.Drawing.Size(63, 28)
        Me.txtSGSTPer.TabIndex = 17
        '
        'txtSGSTAmt
        '
        Me.txtSGSTAmt.BackColor = System.Drawing.Color.AntiqueWhite
        Me.txtSGSTAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtSGSTAmt.Location = New System.Drawing.Point(397, 457)
        Me.txtSGSTAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSGSTAmt.MaxLength = 50
        Me.txtSGSTAmt.Name = "txtSGSTAmt"
        Me.txtSGSTAmt.ReadOnly = True
        Me.txtSGSTAmt.Size = New System.Drawing.Size(113, 28)
        Me.txtSGSTAmt.TabIndex = 18
        Me.txtSGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblSGST
        '
        Me.lblSGST.AutoSize = True
        Me.lblSGST.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblSGST.ForeColor = System.Drawing.Color.Black
        Me.lblSGST.Location = New System.Drawing.Point(271, 461)
        Me.lblSGST.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSGST.Name = "lblSGST"
        Me.lblSGST.Size = New System.Drawing.Size(49, 23)
        Me.lblSGST.TabIndex = 205
        Me.lblSGST.Text = "SGST"
        '
        'txtCGSTPer
        '
        Me.txtCGSTPer.BackColor = System.Drawing.Color.White
        Me.txtCGSTPer.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtCGSTPer.Location = New System.Drawing.Point(329, 424)
        Me.txtCGSTPer.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCGSTPer.MaxLength = 50
        Me.txtCGSTPer.Name = "txtCGSTPer"
        Me.txtCGSTPer.Size = New System.Drawing.Size(63, 28)
        Me.txtCGSTPer.TabIndex = 15
        '
        'txtCGSTAmt
        '
        Me.txtCGSTAmt.BackColor = System.Drawing.Color.AntiqueWhite
        Me.txtCGSTAmt.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtCGSTAmt.Location = New System.Drawing.Point(397, 424)
        Me.txtCGSTAmt.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCGSTAmt.MaxLength = 50
        Me.txtCGSTAmt.Name = "txtCGSTAmt"
        Me.txtCGSTAmt.ReadOnly = True
        Me.txtCGSTAmt.Size = New System.Drawing.Size(113, 28)
        Me.txtCGSTAmt.TabIndex = 16
        Me.txtCGSTAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCGST
        '
        Me.lblCGST.AutoSize = True
        Me.lblCGST.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblCGST.ForeColor = System.Drawing.Color.Black
        Me.lblCGST.Location = New System.Drawing.Point(269, 428)
        Me.lblCGST.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCGST.Name = "lblCGST"
        Me.lblCGST.Size = New System.Drawing.Size(50, 23)
        Me.lblCGST.TabIndex = 202
        Me.lblCGST.Text = "CGST"
        '
        'gcPurchaseDetail
        '
        Me.gcPurchaseDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcPurchaseDetail.ContextMenuStrip = Me.ContextMenuStrip2
        Me.gcPurchaseDetail.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcPurchaseDetail.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gcPurchaseDetail.Location = New System.Drawing.Point(8, 172)
        Me.gcPurchaseDetail.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcPurchaseDetail.MainView = Me.gvPurchaseDetail
        Me.gcPurchaseDetail.Margin = New System.Windows.Forms.Padding(4)
        Me.gcPurchaseDetail.Name = "gcPurchaseDetail"
        Me.gcPurchaseDetail.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repItemId})
        Me.gcPurchaseDetail.Size = New System.Drawing.Size(1401, 244)
        Me.gcPurchaseDetail.TabIndex = 10
        Me.gcPurchaseDetail.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvPurchaseDetail})
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ContextMenuStrip2.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem, Me.ToolStripMenuItem1, Me.ToolStripMenuItem2, Me.ToolStripMenuItem3})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(219, 116)
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(218, 28)
        Me.ToolStripMenuItem1.Text = "Rename Column"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(218, 28)
        Me.ToolStripMenuItem2.Text = "Export To Excel"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(218, 28)
        Me.ToolStripMenuItem3.Text = "Save Layout"
        '
        'gvPurchaseDetail
        '
        Me.gvPurchaseDetail.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.gvPurchaseDetail.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvPurchaseDetail.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvPurchaseDetail.Appearance.FooterPanel.Options.UseFont = True
        Me.gvPurchaseDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold)
        Me.gvPurchaseDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvPurchaseDetail.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold)
        Me.gvPurchaseDetail.Appearance.Row.Options.UseFont = True
        Me.gvPurchaseDetail.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.PurchaseDetailId, Me.PurchaseId, Me.ItemId, Me.SrNo, Me.BarCode, Me.ItemCode, Me.ItemName, Me.Qty, Me.UOM, Me.ItemRate, Me.ItemTot, Me.Disc_Per, Me.Disc_Amt, Me.TaxableAmt, Me.TaxType, Me.TaxPer, Me.CGST_Per, Me.CGST_Amt, Me.SGST_Per, Me.SGST_Amt, Me.IGST_Per, Me.IGST_Amt, Me.FinalTotal, Me.Remark, Me.Remark1, Me.Remark2, Me.Remark3, Me.Remark4, Me.RefLedgerId})
        Me.gvPurchaseDetail.GridControl = Me.gcPurchaseDetail
        Me.gvPurchaseDetail.GroupPanelText = "All Department "
        Me.gvPurchaseDetail.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvPurchaseDetail.Name = "gvPurchaseDetail"
        Me.gvPurchaseDetail.OptionsBehavior.Editable = False
        Me.gvPurchaseDetail.OptionsBehavior.KeepGroupExpandedOnSorting = False
        Me.gvPurchaseDetail.OptionsBehavior.ReadOnly = True
        Me.gvPurchaseDetail.OptionsCustomization.AllowGroup = False
        Me.gvPurchaseDetail.OptionsCustomization.AllowSort = False
        Me.gvPurchaseDetail.OptionsLayout.Columns.StoreAllOptions = True
        Me.gvPurchaseDetail.OptionsMenu.EnableFooterMenu = False
        Me.gvPurchaseDetail.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvPurchaseDetail.OptionsView.ShowFooter = True
        Me.gvPurchaseDetail.OptionsView.ShowGroupPanel = False
        Me.gvPurchaseDetail.RowHeight = 20
        '
        'PurchaseDetailId
        '
        Me.PurchaseDetailId.Caption = "PurchaseDetailId"
        Me.PurchaseDetailId.FieldName = "PurchaseDetailId"
        Me.PurchaseDetailId.Name = "PurchaseDetailId"
        Me.PurchaseDetailId.OptionsColumn.AllowFocus = False
        Me.PurchaseDetailId.OptionsColumn.ReadOnly = True
        Me.PurchaseDetailId.Width = 196
        '
        'PurchaseId
        '
        Me.PurchaseId.Caption = "PurchaseId"
        Me.PurchaseId.FieldName = "PurchaseId"
        Me.PurchaseId.Name = "PurchaseId"
        Me.PurchaseId.OptionsColumn.AllowFocus = False
        Me.PurchaseId.OptionsColumn.ReadOnly = True
        Me.PurchaseId.Width = 162
        '
        'ItemId
        '
        Me.ItemId.Caption = "Item Name"
        Me.ItemId.ColumnEdit = Me.repItemId
        Me.ItemId.FieldName = "ItemId"
        Me.ItemId.Name = "ItemId"
        Me.ItemId.Visible = True
        Me.ItemId.VisibleIndex = 1
        Me.ItemId.Width = 128
        '
        'repItemId
        '
        Me.repItemId.AutoHeight = False
        SerializableAppearanceObject5.Font = New System.Drawing.Font("Calibri", 12.0!)
        SerializableAppearanceObject5.Options.UseFont = True
        SerializableAppearanceObject6.Font = New System.Drawing.Font("Calibri", 12.0!)
        SerializableAppearanceObject6.Options.UseFont = True
        SerializableAppearanceObject7.Font = New System.Drawing.Font("Calibri", 12.0!)
        SerializableAppearanceObject7.Options.UseFont = True
        SerializableAppearanceObject8.Font = New System.Drawing.Font("Calibri", 12.0!)
        SerializableAppearanceObject8.Options.UseFont = True
        Me.repItemId.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", -1, True, True, False, EditorButtonImageOptions3, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject5, SerializableAppearanceObject6, SerializableAppearanceObject7, SerializableAppearanceObject8, "", Nothing, Nothing)})
        Me.repItemId.Name = "repItemId"
        Me.repItemId.NullText = ""
        Me.repItemId.View = Me.GridView1
        '
        'GridView1
        '
        Me.GridView1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView1.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.GridView1.Appearance.Row.Options.UseFont = True
        Me.GridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'SrNo
        '
        Me.SrNo.AppearanceCell.BackColor = System.Drawing.Color.LightGray
        Me.SrNo.AppearanceCell.ForeColor = System.Drawing.Color.Blue
        Me.SrNo.AppearanceCell.Options.UseBackColor = True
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
        Me.SrNo.Width = 73
        '
        'BarCode
        '
        Me.BarCode.Caption = "BarCode"
        Me.BarCode.FieldName = "BarCode"
        Me.BarCode.Name = "BarCode"
        Me.BarCode.OptionsColumn.AllowFocus = False
        Me.BarCode.OptionsColumn.ReadOnly = True
        Me.BarCode.Visible = True
        Me.BarCode.VisibleIndex = 2
        Me.BarCode.Width = 110
        '
        'ItemCode
        '
        Me.ItemCode.Caption = "Item Code"
        Me.ItemCode.FieldName = "ItemCode"
        Me.ItemCode.Name = "ItemCode"
        Me.ItemCode.OptionsColumn.AllowFocus = False
        Me.ItemCode.OptionsColumn.ReadOnly = True
        Me.ItemCode.Visible = True
        Me.ItemCode.VisibleIndex = 3
        Me.ItemCode.Width = 132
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
        Me.Qty.VisibleIndex = 4
        Me.Qty.Width = 90
        '
        'UOM
        '
        Me.UOM.Caption = "UOM"
        Me.UOM.FieldName = "UOM"
        Me.UOM.Name = "UOM"
        Me.UOM.OptionsColumn.AllowFocus = False
        Me.UOM.OptionsColumn.ReadOnly = True
        Me.UOM.Visible = True
        Me.UOM.VisibleIndex = 5
        Me.UOM.Width = 90
        '
        'ItemRate
        '
        Me.ItemRate.Caption = "ItemRate"
        Me.ItemRate.FieldName = "ItemRate"
        Me.ItemRate.Name = "ItemRate"
        Me.ItemRate.OptionsColumn.AllowFocus = False
        Me.ItemRate.OptionsColumn.ReadOnly = True
        Me.ItemRate.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ItemRate", "{0}")})
        Me.ItemRate.Visible = True
        Me.ItemRate.VisibleIndex = 6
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
        Me.ItemTot.VisibleIndex = 7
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
        Me.Disc_Per.VisibleIndex = 8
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
        Me.Disc_Amt.VisibleIndex = 9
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
        Me.TaxableAmt.VisibleIndex = 10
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
        Me.CGST_Per.VisibleIndex = 11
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
        Me.CGST_Amt.VisibleIndex = 12
        Me.CGST_Amt.Width = 72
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
        Me.SGST_Per.VisibleIndex = 13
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
        Me.SGST_Amt.VisibleIndex = 14
        Me.SGST_Amt.Width = 87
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
        Me.IGST_Per.VisibleIndex = 15
        Me.IGST_Per.Width = 90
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
        Me.IGST_Amt.VisibleIndex = 16
        Me.IGST_Amt.Width = 102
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
        Me.FinalTotal.VisibleIndex = 17
        Me.FinalTotal.Width = 68
        '
        'Remark
        '
        Me.Remark.Caption = "Remark"
        Me.Remark.FieldName = "Remark"
        Me.Remark.Name = "Remark"
        Me.Remark.OptionsColumn.AllowFocus = False
        Me.Remark.OptionsColumn.ReadOnly = True
        Me.Remark.Visible = True
        Me.Remark.VisibleIndex = 18
        Me.Remark.Width = 93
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
        'lblGSTNo
        '
        Me.lblGSTNo.AutoSize = True
        Me.lblGSTNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblGSTNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblGSTNo.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGSTNo.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblGSTNo.Location = New System.Drawing.Point(519, 116)
        Me.lblGSTNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGSTNo.Name = "lblGSTNo"
        Me.lblGSTNo.Size = New System.Drawing.Size(77, 23)
        Me.lblGSTNo.TabIndex = 199
        Me.lblGSTNo.Text = "GST No :-"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(992, 31)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(55, 23)
        Me.Label7.TabIndex = 198
        Me.Label7.Text = "C.Day"
        '
        'txtCreditDays
        '
        Me.txtCreditDays.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtCreditDays.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCreditDays.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.txtCreditDays.Location = New System.Drawing.Point(1058, 29)
        Me.txtCreditDays.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCreditDays.MaxLength = 10
        Me.txtCreditDays.Name = "txtCreditDays"
        Me.txtCreditDays.Size = New System.Drawing.Size(54, 26)
        Me.txtCreditDays.TabIndex = 5
        Me.txtCreditDays.Text = "1"
        Me.txtCreditDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDueDate.Location = New System.Drawing.Point(1129, 61)
        Me.dtpDueDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(124, 26)
        Me.dtpDueDate.TabIndex = 6
        Me.dtpDueDate.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.Location = New System.Drawing.Point(1129, 31)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 23)
        Me.Label6.TabIndex = 195
        Me.Label6.Text = "Due Date"
        '
        'txtRefeance
        '
        Me.txtRefeance.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtRefeance.Location = New System.Drawing.Point(841, 62)
        Me.txtRefeance.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRefeance.MaxLength = 50
        Me.txtRefeance.Name = "txtRefeance"
        Me.txtRefeance.Size = New System.Drawing.Size(271, 28)
        Me.txtRefeance.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(748, 65)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(87, 23)
        Me.Label5.TabIndex = 193
        Me.Label5.Text = "Reference"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(242, 65)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 23)
        Me.Label4.TabIndex = 191
        Me.Label4.Text = "Address" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'txtAdd
        '
        Me.txtAdd.BackColor = System.Drawing.Color.MistyRose
        Me.txtAdd.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtAdd.Location = New System.Drawing.Point(349, 63)
        Me.txtAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAdd.MaxLength = 100
        Me.txtAdd.Multiline = True
        Me.txtAdd.Name = "txtAdd"
        Me.txtAdd.ReadOnly = True
        Me.txtAdd.Size = New System.Drawing.Size(391, 46)
        Me.txtAdd.TabIndex = 190
        Me.txtAdd.TabStop = False
        '
        'lblMobileNo
        '
        Me.lblMobileNo.AutoSize = True
        Me.lblMobileNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblMobileNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblMobileNo.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMobileNo.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblMobileNo.Location = New System.Drawing.Point(349, 116)
        Me.lblMobileNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMobileNo.Name = "lblMobileNo"
        Me.lblMobileNo.Size = New System.Drawing.Size(63, 23)
        Me.lblMobileNo.TabIndex = 189
        Me.lblMobileNo.Text = "Mob :- "
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(239, 31)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 23)
        Me.Label1.TabIndex = 188
        Me.Label1.Text = "Party Name"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label50.Location = New System.Drawing.Point(789, 31)
        Me.Label50.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(46, 23)
        Me.Label50.TabIndex = 154
        Me.Label50.Text = "Date"
        '
        'txtBillNo
        '
        Me.txtBillNo.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtBillNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBillNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtBillNo.Location = New System.Drawing.Point(94, 95)
        Me.txtBillNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBillNo.MaxLength = 10
        Me.txtBillNo.Name = "txtBillNo"
        Me.txtBillNo.Size = New System.Drawing.Size(135, 28)
        Me.txtBillNo.TabIndex = 2
        Me.txtBillNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(10, 65)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(56, 23)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Series"
        '
        'cmbLedgerName
        '
        Me.cmbLedgerName.Location = New System.Drawing.Point(349, 28)
        Me.cmbLedgerName.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbLedgerName.Name = "cmbLedgerName"
        Me.cmbLedgerName.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbLedgerName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLedgerName.Properties.Appearance.Options.UseBackColor = True
        Me.cmbLedgerName.Properties.Appearance.Options.UseFont = True
        Me.cmbLedgerName.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLedgerName.Properties.AppearanceDropDown.Options.UseFont = True
        EditorButtonImageOptions4.Image = CType(resources.GetObject("EditorButtonImageOptions4.Image"), System.Drawing.Image)
        EditorButtonImageOptions5.Image = CType(resources.GetObject("EditorButtonImageOptions5.Image"), System.Drawing.Image)
        Me.cmbLedgerName.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, False, False, False, EditorButtonImageOptions4), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, True, False, EditorButtonImageOptions5, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbLedgerName.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbLedgerName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbLedgerName.Properties.NullText = ""
        Me.cmbLedgerName.Properties.PopupFormSize = New System.Drawing.Size(0, 300)
        Me.cmbLedgerName.Properties.View = Me.SearchLookUpEdit1View
        Me.cmbLedgerName.Size = New System.Drawing.Size(391, 24)
        Me.cmbLedgerName.TabIndex = 3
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
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcData.Location = New System.Drawing.Point(8, 582)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1401, 101)
        Me.gcData.TabIndex = 186
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ViewInvoiceToolStripMenuItem, Me.PrintInvoiceToolStripMenuItem, Me.DownloadAllToolStripMenuItem, Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(219, 172)
        '
        'ViewInvoiceToolStripMenuItem
        '
        Me.ViewInvoiceToolStripMenuItem.Name = "ViewInvoiceToolStripMenuItem"
        Me.ViewInvoiceToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.ViewInvoiceToolStripMenuItem.Text = "View Invoice"
        '
        'PrintInvoiceToolStripMenuItem
        '
        Me.PrintInvoiceToolStripMenuItem.Name = "PrintInvoiceToolStripMenuItem"
        Me.PrintInvoiceToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.PrintInvoiceToolStripMenuItem.Text = "Print Invoice"
        '
        'DownloadAllToolStripMenuItem
        '
        Me.DownloadAllToolStripMenuItem.Name = "DownloadAllToolStripMenuItem"
        Me.DownloadAllToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.DownloadAllToolStripMenuItem.Text = "Download All"
        Me.DownloadAllToolStripMenuItem.Visible = False
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(218, 28)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'gvData
        '
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.GroupButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal
        Me.gvData.Appearance.GroupButton.Image = CType(resources.GetObject("gvData.Appearance.GroupButton.Image"), System.Drawing.Image)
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
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnEdit)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.btnCansel)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.btnClose)
        Me.Panel2.Controls.Add(Me.btnAdd)
        Me.Panel2.Controls.Add(Me.txtF_Barcode)
        Me.Panel2.Controls.Add(Me.txtF_CustName)
        Me.Panel2.Controls.Add(Me.dtpToDate)
        Me.Panel2.Controls.Add(Me.Label25)
        Me.Panel2.Controls.Add(Me.dtpFromDate)
        Me.Panel2.Controls.Add(Me.btnRefresh)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 687)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1422, 44)
        Me.Panel2.TabIndex = 0
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(105, 4)
        Me.btnEdit.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(84, 36)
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
        Me.btnSave.Location = New System.Drawing.Point(205, 4)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(84, 36)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        '
        'btnCansel
        '
        Me.btnCansel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCansel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCansel.Location = New System.Drawing.Point(399, 4)
        Me.btnCansel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(84, 36)
        Me.btnCansel.TabIndex = 5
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
        Me.btnDelete.Location = New System.Drawing.Point(304, 4)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(84, 36)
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
        Me.btnClose.Location = New System.Drawing.Point(495, 4)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(84, 36)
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
        Me.btnAdd.Location = New System.Drawing.Point(8, 4)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(85, 36)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Text = "&Add"
        '
        'txtF_Barcode
        '
        Me.txtF_Barcode.BorderColor = System.Drawing.Color.Gray
        Me.txtF_Barcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_Barcode.DefaultText = ""
        Me.txtF_Barcode.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_Barcode.ForeColor = System.Drawing.Color.Black
        Me.txtF_Barcode.IconLeft = CType(resources.GetObject("txtF_Barcode.IconLeft"), System.Drawing.Image)
        Me.txtF_Barcode.Location = New System.Drawing.Point(1153, 7)
        Me.txtF_Barcode.Margin = New System.Windows.Forms.Padding(5)
        Me.txtF_Barcode.MaxLength = 50
        Me.txtF_Barcode.Name = "txtF_Barcode"
        Me.txtF_Barcode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_Barcode.PlaceholderText = "BarCode..."
        Me.txtF_Barcode.SelectedText = ""
        Me.txtF_Barcode.Size = New System.Drawing.Size(152, 30)
        Me.txtF_Barcode.TabIndex = 195
        Me.txtF_Barcode.TabStop = False
        '
        'txtF_CustName
        '
        Me.txtF_CustName.BorderColor = System.Drawing.Color.Gray
        Me.txtF_CustName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_CustName.DefaultText = ""
        Me.txtF_CustName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_CustName.IconLeft = CType(resources.GetObject("txtF_CustName.IconLeft"), System.Drawing.Image)
        Me.txtF_CustName.Location = New System.Drawing.Point(925, 7)
        Me.txtF_CustName.Margin = New System.Windows.Forms.Padding(5)
        Me.txtF_CustName.MaxLength = 50
        Me.txtF_CustName.Name = "txtF_CustName"
        Me.txtF_CustName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_CustName.PlaceholderText = "Party Name..."
        Me.txtF_CustName.SelectedText = ""
        Me.txtF_CustName.Size = New System.Drawing.Size(218, 30)
        Me.txtF_CustName.TabIndex = 8
        Me.txtF_CustName.TabStop = False
        '
        'dtpToDate
        '
        Me.dtpToDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpToDate.Location = New System.Drawing.Point(781, 10)
        Me.dtpToDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(129, 26)
        Me.dtpToDate.TabIndex = 7
        Me.dtpToDate.TabStop = False
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label25.Location = New System.Drawing.Point(749, 12)
        Me.Label25.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(27, 23)
        Me.Label25.TabIndex = 194
        Me.Label25.Text = "To"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFromDate.Location = New System.Drawing.Point(616, 10)
        Me.dtpFromDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(129, 26)
        Me.dtpFromDate.TabIndex = 6
        Me.dtpFromDate.TabStop = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(1314, 4)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(95, 36)
        Me.btnRefresh.TabIndex = 9
        Me.btnRefresh.TabStop = False
        Me.btnRefresh.Text = "Re&fresh"
        '
        'lblPurchaseId
        '
        Me.lblPurchaseId.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblPurchaseId.AutoSize = True
        Me.lblPurchaseId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPurchaseId.ForeColor = System.Drawing.Color.Black
        Me.lblPurchaseId.Location = New System.Drawing.Point(587, 617)
        Me.lblPurchaseId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPurchaseId.Name = "lblPurchaseId"
        Me.lblPurchaseId.Size = New System.Drawing.Size(100, 17)
        Me.lblPurchaseId.TabIndex = 279
        Me.lblPurchaseId.Text = "lblPurchaseId"
        Me.lblPurchaseId.Visible = False
        '
        'FrmDebitNote
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1422, 731)
        Me.Controls.Add(Me.lblPurchaseId)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FrmDebitNote"
        Me.Text = "Debit Note"
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.cmbCrLedger.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbSeries.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcPurchaseDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        CType(Me.gvPurchaseDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repItemId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbLedgerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemSearchLookUpEdit1View, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbMainDetail As GroupBox
    Friend WithEvents lblTaxtion As Label
    Friend WithEvents txtRemark As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents txtFeright As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTaxableAmt As TextBox
    Friend WithEvents cmbPurchaseType As ComboBox
    Friend WithEvents cmbSeries As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents txtDiscAmt As TextBox
    Friend WithEvents txtAdjustAmt As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtDiscPer As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents txtItemTotal As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtDueAmt As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtPaidAmt As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtBillAmt As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtIGSTPer As TextBox
    Friend WithEvents txtIGSTAmt As TextBox
    Friend WithEvents lblIGST As Label
    Friend WithEvents txtSGSTPer As TextBox
    Friend WithEvents txtSGSTAmt As TextBox
    Friend WithEvents lblSGST As Label
    Friend WithEvents txtCGSTPer As TextBox
    Friend WithEvents txtCGSTAmt As TextBox
    Friend WithEvents lblCGST As Label
    Friend WithEvents gcPurchaseDetail As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvPurchaseDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PurchaseDetailId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents PurchaseId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents RepositoryItemSearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SrNo As DevExpress.XtraGrid.Columns.GridColumn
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
    Friend WithEvents lblGSTNo As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCreditDays As TextBox
    Friend WithEvents dtpDueDate As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents txtRefeance As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAdd As TextBox
    Friend WithEvents lblMobileNo As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label50 As Label
    Friend WithEvents txtBillNo As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents Label25 As Label
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblPurchaseId As Label
    Friend WithEvents ContextMenuStrip2 As ContextMenuStrip
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label8 As Label
    Friend WithEvents ItemId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repItemId As DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ViewInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DownloadAllToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtF_CustName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents PrintInvoiceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnNewItem As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents dtpBillDate As DateTimePicker
    Friend WithEvents Label22 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnPay As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtPayRemark As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtCreditAmt As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents cmbCrLedger As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label19 As Label
    Friend WithEvents dtpPayment As DateTimePicker
    Friend WithEvents Label18 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtInvoiceNo As TextBox
    Friend WithEvents cmbLedgerName As DevExpress.XtraEditors.SearchLookUpEdit
    Friend WithEvents SearchLookUpEdit1View As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents txtF_Barcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
End Class
