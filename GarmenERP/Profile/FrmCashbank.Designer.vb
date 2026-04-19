<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCashbank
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCashbank))
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Me.lblLedgerId = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PaymentDetailToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtBankCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label50 = New System.Windows.Forms.Label()
        Me.txtIFSCCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.txtBankAcNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label53 = New System.Windows.Forms.Label()
        Me.Label57 = New System.Windows.Forms.Label()
        Me.Label55 = New System.Windows.Forms.Label()
        Me.txtAcContactPerson = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtAcContactNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label58 = New System.Windows.Forms.Label()
        Me.txtAcEmailId = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtOpBal = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbActype = New DevExpress.XtraEditors.LookUpEdit()
        Me.gbMainDetail = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.lblOPBalLedgerId = New System.Windows.Forms.Label()
        Me.chkIsActive = New System.Windows.Forms.CheckBox()
        Me.CmbUnder = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbDrCr = New System.Windows.Forms.ComboBox()
        Me.Branch = New System.Windows.Forms.Label()
        Me.txtBankAddress = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtBankName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtF_BankName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbActype.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMainDetail.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblLedgerId
        '
        Me.lblLedgerId.AutoSize = True
        Me.lblLedgerId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerId.Location = New System.Drawing.Point(409, 302)
        Me.lblLedgerId.Name = "lblLedgerId"
        Me.lblLedgerId.Size = New System.Drawing.Size(82, 13)
        Me.lblLedgerId.TabIndex = 9
        Me.lblLedgerId.Text = "lblLedgerId"
        Me.lblLedgerId.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.PaymentDetailToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 92)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'PaymentDetailToolStripMenuItem
        '
        Me.PaymentDetailToolStripMenuItem.Name = "PaymentDetailToolStripMenuItem"
        Me.PaymentDetailToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.PaymentDetailToolStripMenuItem.Text = "Payment Detail"
        Me.PaymentDetailToolStripMenuItem.Visible = False
        '
        'ExportToExcelToolStripMenuItem
        '
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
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
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(781, 392)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(74, 31)
        Me.btnRefresh.TabIndex = 8
        Me.btnRefresh.Text = "Re&fresh"
        '
        'gvData
        '
        Me.gvData.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FocusedRow.Options.UseFont = True
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.GridControl = Me.gcData
        Me.gvData.GroupPanelText = "All Department "
        Me.gvData.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsBehavior.Editable = False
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
        Me.gcData.Location = New System.Drawing.Point(9, 220)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(846, 165)
        Me.gcData.TabIndex = 0
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(11, 26)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(40, 18)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Code"
        '
        'txtBankCode
        '
        Me.txtBankCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBankCode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtBankCode.BorderRadius = 3
        Me.txtBankCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBankCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBankCode.DefaultText = ""
        Me.txtBankCode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankCode.ForeColor = System.Drawing.Color.Black
        Me.txtBankCode.Location = New System.Drawing.Point(90, 23)
        Me.txtBankCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBankCode.MaxLength = 10
        Me.txtBankCode.Name = "txtBankCode"
        Me.txtBankCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBankCode.PlaceholderText = ""
        Me.txtBankCode.ReadOnly = True
        Me.txtBankCode.SelectedText = ""
        Me.txtBankCode.Size = New System.Drawing.Size(140, 24)
        Me.txtBankCode.TabIndex = 0
        Me.txtBankCode.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(10, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 18)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "Name"
        '
        'Label50
        '
        Me.Label50.AutoSize = True
        Me.Label50.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label50.ForeColor = System.Drawing.Color.Black
        Me.Label50.Location = New System.Drawing.Point(11, 84)
        Me.Label50.Name = "Label50"
        Me.Label50.Size = New System.Drawing.Size(61, 18)
        Me.Label50.TabIndex = 154
        Me.Label50.Text = "A/c Type"
        '
        'txtIFSCCode
        '
        Me.txtIFSCCode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtIFSCCode.BorderRadius = 3
        Me.txtIFSCCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtIFSCCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtIFSCCode.DefaultText = ""
        Me.txtIFSCCode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIFSCCode.ForeColor = System.Drawing.Color.Black
        Me.txtIFSCCode.Location = New System.Drawing.Point(90, 140)
        Me.txtIFSCCode.Margin = New System.Windows.Forms.Padding(4)
        Me.txtIFSCCode.MaxLength = 30
        Me.txtIFSCCode.Name = "txtIFSCCode"
        Me.txtIFSCCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtIFSCCode.PlaceholderText = ""
        Me.txtIFSCCode.SelectedText = ""
        Me.txtIFSCCode.Size = New System.Drawing.Size(309, 24)
        Me.txtIFSCCode.TabIndex = 5
        Me.txtIFSCCode.Tag = ""
        '
        'Label51
        '
        Me.Label51.AutoSize = True
        Me.Label51.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label51.ForeColor = System.Drawing.Color.Black
        Me.Label51.Location = New System.Drawing.Point(11, 143)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(34, 18)
        Me.Label51.TabIndex = 155
        Me.Label51.Text = "IFSC"
        '
        'txtBankAcNo
        '
        Me.txtBankAcNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtBankAcNo.BorderRadius = 3
        Me.txtBankAcNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBankAcNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBankAcNo.DefaultText = ""
        Me.txtBankAcNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtBankAcNo.ForeColor = System.Drawing.Color.Black
        Me.txtBankAcNo.Location = New System.Drawing.Point(90, 111)
        Me.txtBankAcNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBankAcNo.MaxLength = 30
        Me.txtBankAcNo.Name = "txtBankAcNo"
        Me.txtBankAcNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBankAcNo.PlaceholderText = ""
        Me.txtBankAcNo.SelectedText = ""
        Me.txtBankAcNo.Size = New System.Drawing.Size(309, 24)
        Me.txtBankAcNo.TabIndex = 4
        Me.txtBankAcNo.Tag = ""
        '
        'Label53
        '
        Me.Label53.AutoSize = True
        Me.Label53.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label53.ForeColor = System.Drawing.Color.Black
        Me.Label53.Location = New System.Drawing.Point(11, 114)
        Me.Label53.Name = "Label53"
        Me.Label53.Size = New System.Drawing.Size(54, 18)
        Me.Label53.TabIndex = 157
        Me.Label53.Text = "A/c No."
        '
        'Label57
        '
        Me.Label57.AutoSize = True
        Me.Label57.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label57.ForeColor = System.Drawing.Color.Black
        Me.Label57.Location = New System.Drawing.Point(427, 115)
        Me.Label57.Name = "Label57"
        Me.Label57.Size = New System.Drawing.Size(75, 18)
        Me.Label57.TabIndex = 158
        Me.Label57.Text = "A/c Person"
        '
        'Label55
        '
        Me.Label55.AutoSize = True
        Me.Label55.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label55.ForeColor = System.Drawing.Color.Black
        Me.Label55.Location = New System.Drawing.Point(432, 54)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(70, 18)
        Me.Label55.TabIndex = 162
        Me.Label55.Text = "Bank Add."
        '
        'txtAcContactPerson
        '
        Me.txtAcContactPerson.BorderColor = System.Drawing.Color.DarkGray
        Me.txtAcContactPerson.BorderRadius = 3
        Me.txtAcContactPerson.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAcContactPerson.DefaultText = ""
        Me.txtAcContactPerson.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAcContactPerson.ForeColor = System.Drawing.Color.Black
        Me.txtAcContactPerson.Location = New System.Drawing.Point(509, 112)
        Me.txtAcContactPerson.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAcContactPerson.MaxLength = 50
        Me.txtAcContactPerson.Name = "txtAcContactPerson"
        Me.txtAcContactPerson.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAcContactPerson.PlaceholderText = ""
        Me.txtAcContactPerson.SelectedText = ""
        Me.txtAcContactPerson.Size = New System.Drawing.Size(328, 24)
        Me.txtAcContactPerson.TabIndex = 9
        Me.txtAcContactPerson.Tag = ""
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(423, 144)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(79, 18)
        Me.Label19.TabIndex = 166
        Me.Label19.Text = "A/c Contact"
        '
        'txtAcContactNo
        '
        Me.txtAcContactNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtAcContactNo.BorderRadius = 3
        Me.txtAcContactNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAcContactNo.DefaultText = ""
        Me.txtAcContactNo.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAcContactNo.ForeColor = System.Drawing.Color.Black
        Me.txtAcContactNo.Location = New System.Drawing.Point(509, 141)
        Me.txtAcContactNo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAcContactNo.MaxLength = 10
        Me.txtAcContactNo.Name = "txtAcContactNo"
        Me.txtAcContactNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAcContactNo.PlaceholderText = ""
        Me.txtAcContactNo.SelectedText = ""
        Me.txtAcContactNo.Size = New System.Drawing.Size(328, 24)
        Me.txtAcContactNo.TabIndex = 10
        Me.txtAcContactNo.Tag = ""
        '
        'Label58
        '
        Me.Label58.AutoSize = True
        Me.Label58.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label58.ForeColor = System.Drawing.Color.Black
        Me.Label58.Location = New System.Drawing.Point(413, 174)
        Me.Label58.Name = "Label58"
        Me.Label58.Size = New System.Drawing.Size(89, 18)
        Me.Label58.TabIndex = 167
        Me.Label58.Text = "UPI\Ac-Email"
        '
        'txtAcEmailId
        '
        Me.txtAcEmailId.BorderColor = System.Drawing.Color.DarkGray
        Me.txtAcEmailId.BorderRadius = 3
        Me.txtAcEmailId.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAcEmailId.DefaultText = ""
        Me.txtAcEmailId.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAcEmailId.ForeColor = System.Drawing.Color.Black
        Me.txtAcEmailId.Location = New System.Drawing.Point(509, 172)
        Me.txtAcEmailId.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAcEmailId.MaxLength = 50
        Me.txtAcEmailId.Name = "txtAcEmailId"
        Me.txtAcEmailId.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtAcEmailId.PlaceholderText = ""
        Me.txtAcEmailId.SelectedText = ""
        Me.txtAcEmailId.Size = New System.Drawing.Size(328, 24)
        Me.txtAcEmailId.TabIndex = 11
        Me.txtAcEmailId.Tag = ""
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(633, 26)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(81, 18)
        Me.Label26.TabIndex = 184
        Me.Label26.Text = "Op. Balance"
        '
        'txtOpBal
        '
        Me.txtOpBal.BorderColor = System.Drawing.Color.DarkGray
        Me.txtOpBal.BorderRadius = 3
        Me.txtOpBal.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtOpBal.DefaultText = ""
        Me.txtOpBal.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpBal.ForeColor = System.Drawing.Color.Black
        Me.txtOpBal.Location = New System.Drawing.Point(717, 23)
        Me.txtOpBal.Margin = New System.Windows.Forms.Padding(4)
        Me.txtOpBal.MaxLength = 15
        Me.txtOpBal.Name = "txtOpBal"
        Me.txtOpBal.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtOpBal.PlaceholderText = ""
        Me.txtOpBal.SelectedText = ""
        Me.txtOpBal.Size = New System.Drawing.Size(120, 24)
        Me.txtOpBal.TabIndex = 7
        Me.txtOpBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'cmbActype
        '
        Me.cmbActype.EnterMoveNextControl = True
        Me.cmbActype.Location = New System.Drawing.Point(90, 81)
        Me.cmbActype.Name = "cmbActype"
        Me.cmbActype.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.cmbActype.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbActype.Properties.Appearance.Options.UseBackColor = True
        Me.cmbActype.Properties.Appearance.Options.UseFont = True
        Me.cmbActype.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.cmbActype.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbActype.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmbActype.Properties.AppearanceDropDownHeader.Options.UseFont = True
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        EditorButtonImageOptions2.Image = CType(resources.GetObject("EditorButtonImageOptions2.Image"), System.Drawing.Image)
        Me.cmbActype.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, False, False, False, EditorButtonImageOptions1), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo), New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, True, False, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2))})
        Me.cmbActype.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("GroupName", "City")})
        Me.cmbActype.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbActype.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbActype.Properties.NullText = ""
        Me.cmbActype.Size = New System.Drawing.Size(139, 22)
        Me.cmbActype.TabIndex = 2
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.BackColor = System.Drawing.Color.Transparent
        Me.gbMainDetail.BorderColor = System.Drawing.Color.Silver
        Me.gbMainDetail.BorderRadius = 4
        Me.gbMainDetail.Controls.Add(Me.lblOPBalLedgerId)
        Me.gbMainDetail.Controls.Add(Me.chkIsActive)
        Me.gbMainDetail.Controls.Add(Me.CmbUnder)
        Me.gbMainDetail.Controls.Add(Me.Label1)
        Me.gbMainDetail.Controls.Add(Me.CmbDrCr)
        Me.gbMainDetail.Controls.Add(Me.Branch)
        Me.gbMainDetail.Controls.Add(Me.cmbActype)
        Me.gbMainDetail.Controls.Add(Me.txtOpBal)
        Me.gbMainDetail.Controls.Add(Me.Label26)
        Me.gbMainDetail.Controls.Add(Me.txtAcEmailId)
        Me.gbMainDetail.Controls.Add(Me.Label58)
        Me.gbMainDetail.Controls.Add(Me.txtAcContactNo)
        Me.gbMainDetail.Controls.Add(Me.Label19)
        Me.gbMainDetail.Controls.Add(Me.txtAcContactPerson)
        Me.gbMainDetail.Controls.Add(Me.txtBankAddress)
        Me.gbMainDetail.Controls.Add(Me.Label55)
        Me.gbMainDetail.Controls.Add(Me.Label57)
        Me.gbMainDetail.Controls.Add(Me.Label53)
        Me.gbMainDetail.Controls.Add(Me.txtBankAcNo)
        Me.gbMainDetail.Controls.Add(Me.Label51)
        Me.gbMainDetail.Controls.Add(Me.txtIFSCCode)
        Me.gbMainDetail.Controls.Add(Me.Label50)
        Me.gbMainDetail.Controls.Add(Me.txtBankName)
        Me.gbMainDetail.Controls.Add(Me.Label2)
        Me.gbMainDetail.Controls.Add(Me.txtBankCode)
        Me.gbMainDetail.Controls.Add(Me.Label14)
        Me.gbMainDetail.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gbMainDetail.CustomBorderThickness = New System.Windows.Forms.Padding(0, 16, 0, 0)
        Me.gbMainDetail.FillColor = System.Drawing.SystemColors.Control
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gbMainDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbMainDetail.Location = New System.Drawing.Point(9, 6)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Padding = New System.Windows.Forms.Padding(3)
        Me.gbMainDetail.Size = New System.Drawing.Size(846, 209)
        Me.gbMainDetail.TabIndex = 1
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Cash / Bank Information"
        Me.gbMainDetail.TextOffset = New System.Drawing.Point(0, -12)
        '
        'lblOPBalLedgerId
        '
        Me.lblOPBalLedgerId.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblOPBalLedgerId.AutoSize = True
        Me.lblOPBalLedgerId.Font = New System.Drawing.Font("Verdana", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOPBalLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblOPBalLedgerId.Location = New System.Drawing.Point(744, 32)
        Me.lblOPBalLedgerId.Name = "lblOPBalLedgerId"
        Me.lblOPBalLedgerId.Size = New System.Drawing.Size(72, 10)
        Me.lblOPBalLedgerId.TabIndex = 279
        Me.lblOPBalLedgerId.Text = "lblOPBalLedgerId"
        Me.lblOPBalLedgerId.Visible = False
        '
        'chkIsActive
        '
        Me.chkIsActive.AutoSize = True
        Me.chkIsActive.Checked = True
        Me.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkIsActive.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkIsActive.ForeColor = System.Drawing.Color.Black
        Me.chkIsActive.Location = New System.Drawing.Point(319, 27)
        Me.chkIsActive.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkIsActive.Name = "chkIsActive"
        Me.chkIsActive.Size = New System.Drawing.Size(84, 17)
        Me.chkIsActive.TabIndex = 189
        Me.chkIsActive.TabStop = False
        Me.chkIsActive.Text = "Is Active"
        Me.chkIsActive.UseVisualStyleBackColor = True
        '
        'CmbUnder
        '
        Me.CmbUnder.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbUnder.FormattingEnabled = True
        Me.CmbUnder.Items.AddRange(New Object() {"Cash", "Bank", "UPI"})
        Me.CmbUnder.Location = New System.Drawing.Point(281, 81)
        Me.CmbUnder.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.CmbUnder.Name = "CmbUnder"
        Me.CmbUnder.Size = New System.Drawing.Size(118, 24)
        Me.CmbUnder.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(239, 84)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 18)
        Me.Label1.TabIndex = 188
        Me.Label1.Text = "Type"
        '
        'CmbDrCr
        '
        Me.CmbDrCr.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbDrCr.FormattingEnabled = True
        Me.CmbDrCr.Items.AddRange(New Object() {"Dr", "Cr"})
        Me.CmbDrCr.Location = New System.Drawing.Point(509, 23)
        Me.CmbDrCr.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.CmbDrCr.Name = "CmbDrCr"
        Me.CmbDrCr.Size = New System.Drawing.Size(65, 24)
        Me.CmbDrCr.TabIndex = 6
        '
        'Branch
        '
        Me.Branch.AutoSize = True
        Me.Branch.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Branch.ForeColor = System.Drawing.Color.Black
        Me.Branch.Location = New System.Drawing.Point(459, 26)
        Me.Branch.Name = "Branch"
        Me.Branch.Size = New System.Drawing.Size(43, 18)
        Me.Branch.TabIndex = 186
        Me.Branch.Text = "Dr/Cr."
        '
        'txtBankAddress
        '
        Me.txtBankAddress.BorderColor = System.Drawing.Color.DarkGray
        Me.txtBankAddress.BorderRadius = 3
        Me.txtBankAddress.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBankAddress.DefaultText = ""
        Me.txtBankAddress.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankAddress.ForeColor = System.Drawing.Color.Black
        Me.txtBankAddress.Location = New System.Drawing.Point(509, 51)
        Me.txtBankAddress.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBankAddress.MaxLength = 250
        Me.txtBankAddress.Multiline = True
        Me.txtBankAddress.Name = "txtBankAddress"
        Me.txtBankAddress.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBankAddress.PlaceholderText = ""
        Me.txtBankAddress.SelectedText = ""
        Me.txtBankAddress.Size = New System.Drawing.Size(328, 51)
        Me.txtBankAddress.TabIndex = 8
        Me.txtBankAddress.Tag = ""
        '
        'txtBankName
        '
        Me.txtBankName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtBankName.BorderRadius = 3
        Me.txtBankName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtBankName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBankName.DefaultText = ""
        Me.txtBankName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBankName.ForeColor = System.Drawing.Color.Black
        Me.txtBankName.Location = New System.Drawing.Point(90, 51)
        Me.txtBankName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBankName.MaxLength = 50
        Me.txtBankName.Name = "txtBankName"
        Me.txtBankName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBankName.PlaceholderText = ""
        Me.txtBankName.SelectedText = ""
        Me.txtBankName.Size = New System.Drawing.Size(309, 24)
        Me.txtBankName.TabIndex = 1
        '
        'txtF_BankName
        '
        Me.txtF_BankName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_BankName.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_BankName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_BankName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_BankName.BorderRadius = 3
        Me.txtF_BankName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_BankName.DefaultText = ""
        Me.txtF_BankName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_BankName.ForeColor = System.Drawing.Color.Black
        Me.txtF_BankName.IconRight = CType(resources.GetObject("txtF_BankName.IconRight"), System.Drawing.Image)
        Me.txtF_BankName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_BankName.Location = New System.Drawing.Point(443, 393)
        Me.txtF_BankName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_BankName.MaxLength = 100
        Me.txtF_BankName.Name = "txtF_BankName"
        Me.txtF_BankName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_BankName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_BankName.PlaceholderText = "Bank Name..."
        Me.txtF_BankName.SelectedText = ""
        Me.txtF_BankName.Size = New System.Drawing.Size(145, 29)
        Me.txtF_BankName.TabIndex = 7
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(82, 392)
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
        Me.btnSave.Location = New System.Drawing.Point(158, 392)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 31)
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
        Me.btnCansel.Location = New System.Drawing.Point(303, 392)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(63, 31)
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
        Me.btnDelete.Location = New System.Drawing.Point(232, 392)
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
        Me.btnClose.Location = New System.Drawing.Point(375, 392)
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
        Me.btnAdd.Location = New System.Drawing.Point(10, 392)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 31)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        '
        'FrmCashbank
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(864, 428)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCansel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.txtF_BankName)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lblLedgerId)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 1, 2, 1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(804, 463)
        Me.Name = "FrmCashbank"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cash & bank"
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbActype.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblLedgerId As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents Label14 As Label
    Friend WithEvents txtBankCode As New Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label50 As Label
    Friend WithEvents txtIFSCCode As New Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label51 As Label
    Friend WithEvents txtBankAcNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label53 As Label
    Friend WithEvents Label57 As Label
    Friend WithEvents Label55 As Label
    Friend WithEvents txtAcContactPerson As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtAcContactNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label58 As Label
    Friend WithEvents txtAcEmailId As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents txtOpBal As New Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbActype As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents gbMainDetail As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents txtBankAddress As New Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtBankName As New Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Branch As Label
    Friend WithEvents CmbDrCr As ComboBox
    Friend WithEvents CmbUnder As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents chkIsActive As CheckBox
    Friend WithEvents PaymentDetailToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblOPBalLedgerId As Label
    Friend WithEvents txtF_BankName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
End Class
