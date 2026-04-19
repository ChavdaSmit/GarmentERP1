<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmHelpLedgerMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmHelpLedgerMaster))
        Dim EditorButtonImageOptions5 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions6 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblLedgerTId = New System.Windows.Forms.Label()
        Me.txtPinCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtFax = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbTaxation = New System.Windows.Forms.ComboBox()
        Me.btnVerifyGST = New Guna.UI2.WinForms.Guna2Button()
        Me.btnRefresh = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnOk = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAdd = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtAdd1 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.dtpBirthDate = New System.Windows.Forms.DateTimePicker()
        Me.txtGSTNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbstate = New DevExpress.XtraEditors.LookUpEdit()
        Me.txtAdd2 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbcity = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtMobileno = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblMobileno = New System.Windows.Forms.Label()
        Me.txtLedgerName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblledgername = New System.Windows.Forms.Label()
        Me.txtLedgercode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Guna2TabControl1 = New Guna.UI2.WinForms.Guna2TabControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.GroupBox1.SuspendLayout()
        CType(Me.cmbstate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbcity.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.Guna2TabControl1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.lblLedgerTId)
        Me.GroupBox1.Controls.Add(Me.txtPinCode)
        Me.GroupBox1.Controls.Add(Me.txtFax)
        Me.GroupBox1.Controls.Add(Me.cmbTaxation)
        Me.GroupBox1.Controls.Add(Me.btnVerifyGST)
        Me.GroupBox1.Controls.Add(Me.btnRefresh)
        Me.GroupBox1.Controls.Add(Me.btnOk)
        Me.GroupBox1.Controls.Add(Me.btnAdd)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtAdd1)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.dtpBirthDate)
        Me.GroupBox1.Controls.Add(Me.txtGSTNo)
        Me.GroupBox1.Controls.Add(Me.lblGSTNo)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.cmbstate)
        Me.GroupBox1.Controls.Add(Me.txtAdd2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cmbcity)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtMobileno)
        Me.GroupBox1.Controls.Add(Me.lblMobileno)
        Me.GroupBox1.Controls.Add(Me.txtLedgerName)
        Me.GroupBox1.Controls.Add(Me.lblledgername)
        Me.GroupBox1.Controls.Add(Me.txtLedgercode)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 13)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(947, 112)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'lblLedgerTId
        '
        Me.lblLedgerTId.AutoSize = True
        Me.lblLedgerTId.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblLedgerTId.Font = New System.Drawing.Font("Calibri", 8.0!)
        Me.lblLedgerTId.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerTId.Location = New System.Drawing.Point(409, 47)
        Me.lblLedgerTId.Name = "lblLedgerTId"
        Me.lblLedgerTId.Size = New System.Drawing.Size(53, 13)
        Me.lblLedgerTId.TabIndex = 313
        Me.lblLedgerTId.Text = "LedgerTId"
        Me.lblLedgerTId.Visible = False
        '
        'txtPinCode
        '
        Me.txtPinCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtPinCode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtPinCode.BorderRadius = 3
        Me.txtPinCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPinCode.DefaultText = ""
        Me.txtPinCode.Font = New System.Drawing.Font("Verdana", 7.0!)
        Me.txtPinCode.ForeColor = System.Drawing.Color.Black
        Me.txtPinCode.Location = New System.Drawing.Point(296, 50)
        Me.txtPinCode.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPinCode.MaxLength = 100
        Me.txtPinCode.Name = "txtPinCode"
        Me.txtPinCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtPinCode.PlaceholderText = "pincode"
        Me.txtPinCode.SelectedText = ""
        Me.txtPinCode.Size = New System.Drawing.Size(52, 16)
        Me.txtPinCode.TabIndex = 5
        Me.txtPinCode.Visible = False
        '
        'txtFax
        '
        Me.txtFax.BorderColor = System.Drawing.Color.DarkGray
        Me.txtFax.BorderRadius = 3
        Me.txtFax.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFax.DefaultText = ""
        Me.txtFax.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFax.ForeColor = System.Drawing.Color.Black
        Me.txtFax.IconRight = CType(resources.GetObject("txtFax.IconRight"), System.Drawing.Image)
        Me.txtFax.Location = New System.Drawing.Point(470, 74)
        Me.txtFax.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.txtFax.MaxLength = 30
        Me.txtFax.Name = "txtFax"
        Me.txtFax.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtFax.PlaceholderText = ""
        Me.txtFax.ReadOnly = True
        Me.txtFax.SelectedText = ""
        Me.txtFax.Size = New System.Drawing.Size(64, 24)
        Me.txtFax.TabIndex = 312
        Me.txtFax.TabStop = False
        '
        'cmbTaxation
        '
        Me.cmbTaxation.Enabled = False
        Me.cmbTaxation.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.cmbTaxation.ForeColor = System.Drawing.Color.Black
        Me.cmbTaxation.FormattingEnabled = True
        Me.cmbTaxation.Items.AddRange(New Object() {"-", "SGST+CGST", "IGST"})
        Me.cmbTaxation.Location = New System.Drawing.Point(86, 76)
        Me.cmbTaxation.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbTaxation.Name = "cmbTaxation"
        Me.cmbTaxation.Size = New System.Drawing.Size(55, 22)
        Me.cmbTaxation.TabIndex = 210
        Me.cmbTaxation.Visible = False
        '
        'btnVerifyGST
        '
        Me.btnVerifyGST.BorderRadius = 2
        Me.btnVerifyGST.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnVerifyGST.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnVerifyGST.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnVerifyGST.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnVerifyGST.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnVerifyGST.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnVerifyGST.ForeColor = System.Drawing.Color.White
        Me.btnVerifyGST.Image = CType(resources.GetObject("btnVerifyGST.Image"), System.Drawing.Image)
        Me.btnVerifyGST.Location = New System.Drawing.Point(440, 74)
        Me.btnVerifyGST.Name = "btnVerifyGST"
        Me.btnVerifyGST.Size = New System.Drawing.Size(25, 24)
        Me.btnVerifyGST.TabIndex = 9
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnRefresh.BorderRadius = 4
        Me.btnRefresh.BorderThickness = 1
        Me.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRefresh.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRefresh.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRefresh.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnRefresh.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefresh.ForeColor = System.Drawing.Color.Black
        Me.btnRefresh.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnRefresh.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnRefresh.Image = CType(resources.GetObject("btnRefresh.Image"), System.Drawing.Image)
        Me.btnRefresh.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnRefresh.Location = New System.Drawing.Point(898, 60)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(43, 29)
        Me.btnRefresh.TabIndex = 12
        Me.btnRefresh.Text = "&"
        '
        'btnOk
        '
        Me.btnOk.BackColor = System.Drawing.Color.Transparent
        Me.btnOk.BorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnOk.BorderRadius = 4
        Me.btnOk.BorderThickness = 1
        Me.btnOk.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnOk.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnOk.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnOk.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnOk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnOk.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnOk.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnOk.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnOk.ForeColor = System.Drawing.Color.Black
        Me.btnOk.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnOk.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnOk.Image = CType(resources.GetObject("btnOk.Image"), System.Drawing.Image)
        Me.btnOk.Location = New System.Drawing.Point(814, 60)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(71, 29)
        Me.btnOk.TabIndex = 11
        Me.btnOk.Text = "&Ok"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.Transparent
        Me.btnAdd.BorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnAdd.BorderRadius = 4
        Me.btnAdd.BorderThickness = 1
        Me.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAdd.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAdd.FillColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnAdd.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnAdd.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.Black
        Me.btnAdd.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnAdd.HoverState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.Location = New System.Drawing.Point(814, 22)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(129, 29)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "&New Ledger"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(209, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 18)
        Me.Label3.TabIndex = 307
        Me.Label3.Text = "Address1"
        '
        'txtAdd1
        '
        Me.txtAdd1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtAdd1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtAdd1.BorderColor = System.Drawing.Color.DarkGray
        Me.txtAdd1.BorderRadius = 3
        Me.txtAdd1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAdd1.DefaultText = ""
        Me.txtAdd1.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtAdd1.ForeColor = System.Drawing.Color.Black
        Me.txtAdd1.Location = New System.Drawing.Point(277, 42)
        Me.txtAdd1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAdd1.MaxLength = 100
        Me.txtAdd1.Name = "txtAdd1"
        Me.txtAdd1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAdd1.PlaceholderText = ""
        Me.txtAdd1.SelectedText = ""
        Me.txtAdd1.Size = New System.Drawing.Size(258, 25)
        Me.txtAdd1.TabIndex = 5
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(540, 77)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(70, 18)
        Me.Label15.TabIndex = 305
        Me.Label15.Text = "Birth Date"
        '
        'dtpBirthDate
        '
        Me.dtpBirthDate.Checked = False
        Me.dtpBirthDate.CustomFormat = "dd/MM/yyyy"
        Me.dtpBirthDate.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpBirthDate.Location = New System.Drawing.Point(611, 76)
        Me.dtpBirthDate.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.dtpBirthDate.Name = "dtpBirthDate"
        Me.dtpBirthDate.ShowCheckBox = True
        Me.dtpBirthDate.Size = New System.Drawing.Size(179, 22)
        Me.dtpBirthDate.TabIndex = 10
        '
        'txtGSTNo
        '
        Me.txtGSTNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtGSTNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtGSTNo.BorderRadius = 3
        Me.txtGSTNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtGSTNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtGSTNo.DefaultText = ""
        Me.txtGSTNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtGSTNo.ForeColor = System.Drawing.Color.Black
        Me.txtGSTNo.Location = New System.Drawing.Point(277, 74)
        Me.txtGSTNo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtGSTNo.MaxLength = 15
        Me.txtGSTNo.Name = "txtGSTNo"
        Me.txtGSTNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtGSTNo.PlaceholderText = ""
        Me.txtGSTNo.SelectedText = ""
        Me.txtGSTNo.Size = New System.Drawing.Size(160, 25)
        Me.txtGSTNo.TabIndex = 8
        '
        'lblGSTNo
        '
        Me.lblGSTNo.AutoSize = True
        Me.lblGSTNo.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblGSTNo.ForeColor = System.Drawing.Color.Black
        Me.lblGSTNo.Location = New System.Drawing.Point(218, 77)
        Me.lblGSTNo.Name = "lblGSTNo"
        Me.lblGSTNo.Size = New System.Drawing.Size(56, 18)
        Me.lblGSTNo.TabIndex = 304
        Me.lblGSTNo.Text = "GST No."
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(8, 46)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(32, 18)
        Me.Label5.TabIndex = 299
        Me.Label5.Text = "City"
        '
        'cmbstate
        '
        Me.cmbstate.EnterMoveNextControl = True
        Me.cmbstate.Location = New System.Drawing.Point(52, 75)
        Me.cmbstate.Name = "cmbstate"
        Me.cmbstate.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbstate.Properties.Appearance.Options.UseFont = True
        Me.cmbstate.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbstate.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbstate.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbstate.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbstate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions5), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions6, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbstate.Properties.LookAndFeel.SkinName = "Office 2013 Light Gray"
        Me.cmbstate.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.cmbstate.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbstate.Properties.NullText = ""
        Me.cmbstate.Size = New System.Drawing.Size(124, 24)
        Me.cmbstate.TabIndex = 7
        '
        'txtAdd2
        '
        Me.txtAdd2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtAdd2.BorderColor = System.Drawing.Color.DarkGray
        Me.txtAdd2.BorderRadius = 3
        Me.txtAdd2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAdd2.DefaultText = ""
        Me.txtAdd2.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtAdd2.ForeColor = System.Drawing.Color.Black
        Me.txtAdd2.Location = New System.Drawing.Point(611, 42)
        Me.txtAdd2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAdd2.MaxLength = 100
        Me.txtAdd2.Name = "txtAdd2"
        Me.txtAdd2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAdd2.PlaceholderText = ""
        Me.txtAdd2.SelectedText = ""
        Me.txtAdd2.Size = New System.Drawing.Size(179, 25)
        Me.txtAdd2.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(543, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 18)
        Me.Label1.TabIndex = 199
        Me.Label1.Text = "Address2"
        '
        'cmbcity
        '
        Me.cmbcity.EnterMoveNextControl = True
        Me.cmbcity.Location = New System.Drawing.Point(52, 43)
        Me.cmbcity.Name = "cmbcity"
        Me.cmbcity.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbcity.Properties.Appearance.Options.UseFont = True
        Me.cmbcity.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbcity.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbcity.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbcity.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbcity.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbcity.Properties.LookAndFeel.SkinName = "Office 2013 Light Gray"
        Me.cmbcity.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.cmbcity.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbcity.Properties.NullText = ""
        Me.cmbcity.Size = New System.Drawing.Size(124, 24)
        Me.cmbcity.TabIndex = 4
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(8, 77)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 18)
        Me.Label6.TabIndex = 300
        Me.Label6.Text = "State"
        '
        'txtMobileno
        '
        Me.txtMobileno.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtMobileno.BorderColor = System.Drawing.Color.DarkGray
        Me.txtMobileno.BorderRadius = 3
        Me.txtMobileno.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtMobileno.DefaultText = ""
        Me.txtMobileno.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMobileno.ForeColor = System.Drawing.Color.Black
        Me.txtMobileno.IconRight = CType(resources.GetObject("txtMobileno.IconRight"), System.Drawing.Image)
        Me.txtMobileno.Location = New System.Drawing.Point(611, 11)
        Me.txtMobileno.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtMobileno.MaxLength = 10
        Me.txtMobileno.Name = "txtMobileno"
        Me.txtMobileno.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtMobileno.PlaceholderText = ""
        Me.txtMobileno.SelectedText = ""
        Me.txtMobileno.Size = New System.Drawing.Size(179, 24)
        Me.txtMobileno.TabIndex = 2
        '
        'lblMobileno
        '
        Me.lblMobileno.AutoSize = True
        Me.lblMobileno.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblMobileno.ForeColor = System.Drawing.Color.Black
        Me.lblMobileno.Location = New System.Drawing.Point(544, 14)
        Me.lblMobileno.Name = "lblMobileno"
        Me.lblMobileno.Size = New System.Drawing.Size(65, 18)
        Me.lblMobileno.TabIndex = 296
        Me.lblMobileno.Text = "Mob. No."
        '
        'txtLedgerName
        '
        Me.txtLedgerName.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtLedgerName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtLedgerName.BorderRadius = 3
        Me.txtLedgerName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtLedgerName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLedgerName.DefaultText = ""
        Me.txtLedgerName.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtLedgerName.ForeColor = System.Drawing.Color.Black
        Me.txtLedgerName.Location = New System.Drawing.Point(277, 11)
        Me.txtLedgerName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtLedgerName.MaxLength = 50
        Me.txtLedgerName.Name = "txtLedgerName"
        Me.txtLedgerName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLedgerName.PlaceholderText = ""
        Me.txtLedgerName.SelectedText = ""
        Me.txtLedgerName.Size = New System.Drawing.Size(258, 25)
        Me.txtLedgerName.TabIndex = 1
        '
        'lblledgername
        '
        Me.lblledgername.AutoSize = True
        Me.lblledgername.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.lblledgername.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblledgername.ForeColor = System.Drawing.Color.Black
        Me.lblledgername.Location = New System.Drawing.Point(188, 14)
        Me.lblledgername.Name = "lblledgername"
        Me.lblledgername.Size = New System.Drawing.Size(90, 18)
        Me.lblledgername.TabIndex = 294
        Me.lblledgername.Text = "Ledger Name"
        '
        'txtLedgercode
        '
        Me.txtLedgercode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtLedgercode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtLedgercode.BorderRadius = 3
        Me.txtLedgercode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtLedgercode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtLedgercode.DefaultText = ""
        Me.txtLedgercode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLedgercode.ForeColor = System.Drawing.Color.Black
        Me.txtLedgercode.Location = New System.Drawing.Point(52, 11)
        Me.txtLedgercode.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtLedgercode.MaxLength = 10
        Me.txtLedgercode.Name = "txtLedgercode"
        Me.txtLedgercode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtLedgercode.PlaceholderText = ""
        Me.txtLedgercode.SelectedText = ""
        Me.txtLedgercode.Size = New System.Drawing.Size(124, 24)
        Me.txtLedgercode.TabIndex = 0
        Me.txtLedgercode.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(8, 14)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(40, 18)
        Me.Label14.TabIndex = 293
        Me.Label14.Text = "Code"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(185, 52)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(184, 24)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(184, 24)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'TabPage1
        '
        Me.TabPage1.Location = New System.Drawing.Point(4, 5)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(2)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(2)
        Me.TabPage1.Size = New System.Drawing.Size(957, 559)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Ledger Master"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'Guna2TabControl1
        '
        Me.Guna2TabControl1.Controls.Add(Me.TabPage1)
        Me.Guna2TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Guna2TabControl1.ItemSize = New System.Drawing.Size(180, 0)
        Me.Guna2TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2TabControl1.Margin = New System.Windows.Forms.Padding(2)
        Me.Guna2TabControl1.Name = "Guna2TabControl1"
        Me.Guna2TabControl1.SelectedIndex = 0
        Me.Guna2TabControl1.Size = New System.Drawing.Size(965, 568)
        Me.Guna2TabControl1.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.Guna2TabControl1.TabButtonHoverState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonHoverState.ForeColor = System.Drawing.Color.White
        Me.Guna2TabControl1.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(156, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(167, Byte), Integer))
        Me.Guna2TabControl1.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty
        Me.Guna2TabControl1.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(29, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSelectedState.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!)
        Me.Guna2TabControl1.TabButtonSelectedState.ForeColor = System.Drawing.Color.White
        Me.Guna2TabControl1.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(132, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2TabControl1.TabButtonSize = New System.Drawing.Size(180, 0)
        Me.Guna2TabControl1.TabButtonTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.Guna2TabControl1.TabIndex = 0
        Me.Guna2TabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        Me.Guna2TabControl1.TabMenuVisible = False
        '
        'gvData
        '
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
        Me.gvData.OptionsCustomization.AllowGroup = False
        Me.gvData.OptionsMenu.EnableFooterMenu = False
        Me.gvData.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        Me.gvData.RowHeight = 25
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(9, 130)
        Me.gcData.LookAndFeel.SkinName = "Office 2016 Colorful"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(948, 426)
        Me.gcData.TabIndex = 13
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'FrmHelpLedgerMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(965, 568)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Guna2TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmHelpLedgerMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ledger Information"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.cmbstate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbcity.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.Guna2TabControl1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Guna2TabControl1 As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents txtLedgerName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblledgername As Label
    Friend WithEvents txtLedgercode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtMobileno As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblMobileno As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbstate As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents cmbcity As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtAdd2 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents dtpBirthDate As DateTimePicker
    Friend WithEvents txtGSTNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblGSTNo As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtAdd1 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnRefresh As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnOk As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAdd As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnVerifyGST As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cmbTaxation As ComboBox
    Friend WithEvents txtFax As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPinCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents lblLedgerTId As Label
End Class
