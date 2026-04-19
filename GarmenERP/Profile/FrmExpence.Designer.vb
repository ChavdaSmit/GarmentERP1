<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmExpence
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmExpence))
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtdescription = New System.Windows.Forms.TextBox()
        Me.gbMainDetail = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.lblCode = New System.Windows.Forms.Label()
        Me.lblOPBalLedgerId = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.cmbDrCr = New System.Windows.Forms.ComboBox()
        Me.txtOpBal = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.chkActive = New System.Windows.Forms.CheckBox()
        Me.txtExpenceName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtLedgerCode = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.lblLedgerId = New System.Windows.Forms.Label()
        Me.txtF_ExpenceName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMainDetail.SuspendLayout()
        Me.SuspendLayout()
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(10, 130)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(832, 312)
        Me.gcData.TabIndex = 50
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.ExportToExcelToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(179, 70)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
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
        'gvData
        '
        Me.gvData.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FocusedRow.Options.UseFont = True
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 12.0!)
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
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label6.Location = New System.Drawing.Point(10, 86)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 18)
        Me.Label6.TabIndex = 283
        Me.Label6.Text = "Description"
        '
        'txtdescription
        '
        Me.txtdescription.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdescription.Location = New System.Drawing.Point(90, 83)
        Me.txtdescription.MaxLength = 30
        Me.txtdescription.Name = "txtdescription"
        Me.txtdescription.Size = New System.Drawing.Size(306, 24)
        Me.txtdescription.TabIndex = 3
        Me.txtdescription.Tag = ""
        '
        'gbMainDetail
        '
        Me.gbMainDetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMainDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMainDetail.BorderRadius = 4
        Me.gbMainDetail.Controls.Add(Me.lblCode)
        Me.gbMainDetail.Controls.Add(Me.lblOPBalLedgerId)
        Me.gbMainDetail.Controls.Add(Me.Label30)
        Me.gbMainDetail.Controls.Add(Me.cmbDrCr)
        Me.gbMainDetail.Controls.Add(Me.txtOpBal)
        Me.gbMainDetail.Controls.Add(Me.Label26)
        Me.gbMainDetail.Controls.Add(Me.Label6)
        Me.gbMainDetail.Controls.Add(Me.txtdescription)
        Me.gbMainDetail.Controls.Add(Me.chkActive)
        Me.gbMainDetail.Controls.Add(Me.txtExpenceName)
        Me.gbMainDetail.Controls.Add(Me.Label2)
        Me.gbMainDetail.Controls.Add(Me.txtLedgerCode)
        Me.gbMainDetail.Controls.Add(Me.Label14)
        Me.gbMainDetail.CustomBorderThickness = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.gbMainDetail.FillColor = System.Drawing.SystemColors.Control
        Me.gbMainDetail.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gbMainDetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbMainDetail.Location = New System.Drawing.Point(10, 6)
        Me.gbMainDetail.Name = "gbMainDetail"
        Me.gbMainDetail.Size = New System.Drawing.Size(835, 118)
        Me.gbMainDetail.TabIndex = 43
        Me.gbMainDetail.TabStop = False
        Me.gbMainDetail.Text = "Expence Detail"
        Me.gbMainDetail.TextOffset = New System.Drawing.Point(0, -12)
        '
        'lblCode
        '
        Me.lblCode.AutoSize = True
        Me.lblCode.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCode.ForeColor = System.Drawing.Color.Black
        Me.lblCode.Location = New System.Drawing.Point(128, 30)
        Me.lblCode.Name = "lblCode"
        Me.lblCode.Size = New System.Drawing.Size(55, 13)
        Me.lblCode.TabIndex = 53
        Me.lblCode.Text = "lblCode"
        Me.lblCode.Visible = False
        '
        'lblOPBalLedgerId
        '
        Me.lblOPBalLedgerId.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblOPBalLedgerId.AutoSize = True
        Me.lblOPBalLedgerId.Font = New System.Drawing.Font("Verdana", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOPBalLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblOPBalLedgerId.Location = New System.Drawing.Point(318, 32)
        Me.lblOPBalLedgerId.Name = "lblOPBalLedgerId"
        Me.lblOPBalLedgerId.Size = New System.Drawing.Size(72, 10)
        Me.lblOPBalLedgerId.TabIndex = 1
        Me.lblOPBalLedgerId.Text = "lblOPBalLedgerId"
        Me.lblOPBalLedgerId.Visible = False
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label30.Location = New System.Drawing.Point(402, 57)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(35, 18)
        Me.Label30.TabIndex = 297
        Me.Label30.Text = "DrCr"
        Me.Label30.Visible = False
        '
        'cmbDrCr
        '
        Me.cmbDrCr.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.cmbDrCr.ForeColor = System.Drawing.Color.Black
        Me.cmbDrCr.FormattingEnabled = True
        Me.cmbDrCr.Items.AddRange(New Object() {"Dr", "Cr"})
        Me.cmbDrCr.Location = New System.Drawing.Point(443, 55)
        Me.cmbDrCr.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmbDrCr.Name = "cmbDrCr"
        Me.cmbDrCr.Size = New System.Drawing.Size(66, 22)
        Me.cmbDrCr.TabIndex = 293
        Me.cmbDrCr.TabStop = False
        Me.cmbDrCr.Text = "Dr"
        Me.cmbDrCr.Visible = False
        '
        'txtOpBal
        '
        Me.txtOpBal.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtOpBal.BorderColor = System.Drawing.Color.DarkGray
        Me.txtOpBal.BorderRadius = 3
        Me.txtOpBal.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtOpBal.DefaultText = ""
        Me.txtOpBal.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOpBal.ForeColor = System.Drawing.Color.Black
        Me.txtOpBal.Location = New System.Drawing.Point(307, 24)
        Me.txtOpBal.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtOpBal.MaxLength = 14
        Me.txtOpBal.Name = "txtOpBal"
        Me.txtOpBal.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtOpBal.PlaceholderText = ""
        Me.txtOpBal.SelectedText = ""
        Me.txtOpBal.Size = New System.Drawing.Size(89, 24)
        Me.txtOpBal.TabIndex = 294
        Me.txtOpBal.TabStop = False
        Me.txtOpBal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(253, 27)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(52, 18)
        Me.Label26.TabIndex = 295
        Me.Label26.Text = "Op. Bal"
        '
        'chkActive
        '
        Me.chkActive.AutoSize = True
        Me.chkActive.Checked = True
        Me.chkActive.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkActive.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkActive.ForeColor = System.Drawing.Color.Black
        Me.chkActive.Location = New System.Drawing.Point(405, 28)
        Me.chkActive.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chkActive.Name = "chkActive"
        Me.chkActive.Size = New System.Drawing.Size(84, 17)
        Me.chkActive.TabIndex = 4
        Me.chkActive.TabStop = False
        Me.chkActive.Text = "Is Active"
        Me.chkActive.UseVisualStyleBackColor = True
        '
        'txtExpenceName
        '
        Me.txtExpenceName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtExpenceName.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtExpenceName.Location = New System.Drawing.Point(90, 54)
        Me.txtExpenceName.MaxLength = 50
        Me.txtExpenceName.Name = "txtExpenceName"
        Me.txtExpenceName.Size = New System.Drawing.Size(306, 24)
        Me.txtExpenceName.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(10, 57)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 18)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "Name"
        '
        'txtLedgerCode
        '
        Me.txtLedgerCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtLedgerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtLedgerCode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLedgerCode.Location = New System.Drawing.Point(90, 24)
        Me.txtLedgerCode.MaxLength = 10
        Me.txtLedgerCode.Name = "txtLedgerCode"
        Me.txtLedgerCode.Size = New System.Drawing.Size(117, 24)
        Me.txtLedgerCode.TabIndex = 0
        Me.txtLedgerCode.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(10, 27)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(40, 18)
        Me.Label14.TabIndex = 28
        Me.Label14.Text = "Code"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(772, 449)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(69, 31)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Re&fresh"
        '
        'lblLedgerId
        '
        Me.lblLedgerId.AutoSize = True
        Me.lblLedgerId.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerId.Location = New System.Drawing.Point(437, 238)
        Me.lblLedgerId.Name = "lblLedgerId"
        Me.lblLedgerId.Size = New System.Drawing.Size(82, 13)
        Me.lblLedgerId.TabIndex = 51
        Me.lblLedgerId.Text = "lblLedgerId"
        Me.lblLedgerId.Visible = False
        '
        'txtF_ExpenceName
        '
        Me.txtF_ExpenceName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtF_ExpenceName.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtF_ExpenceName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.txtF_ExpenceName.BorderColor = System.Drawing.Color.DarkGray
        Me.txtF_ExpenceName.BorderRadius = 3
        Me.txtF_ExpenceName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtF_ExpenceName.DefaultText = ""
        Me.txtF_ExpenceName.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtF_ExpenceName.ForeColor = System.Drawing.Color.Black
        Me.txtF_ExpenceName.IconRight = CType(resources.GetObject("txtF_ExpenceName.IconRight"), System.Drawing.Image)
        Me.txtF_ExpenceName.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.txtF_ExpenceName.Location = New System.Drawing.Point(442, 453)
        Me.txtF_ExpenceName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtF_ExpenceName.MaxLength = 100
        Me.txtF_ExpenceName.Name = "txtF_ExpenceName"
        Me.txtF_ExpenceName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtF_ExpenceName.PlaceholderForeColor = System.Drawing.Color.Silver
        Me.txtF_ExpenceName.PlaceholderText = "Expence Name..."
        Me.txtF_ExpenceName.SelectedText = ""
        Me.txtF_ExpenceName.Size = New System.Drawing.Size(175, 27)
        Me.txtF_ExpenceName.TabIndex = 6
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(83, 449)
        Me.btnEdit.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(63, 31)
        Me.btnEdit.TabIndex = 357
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
        Me.btnSave.Location = New System.Drawing.Point(158, 449)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 31)
        Me.btnSave.TabIndex = 358
        Me.btnSave.Text = "&Save"
        '
        'btnCansel
        '
        Me.btnCansel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCansel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCansel.Location = New System.Drawing.Point(304, 449)
        Me.btnCansel.Name = "btnCansel"
        Me.btnCansel.Size = New System.Drawing.Size(63, 31)
        Me.btnCansel.TabIndex = 360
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
        Me.btnDelete.Location = New System.Drawing.Point(232, 449)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(63, 31)
        Me.btnDelete.TabIndex = 359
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
        Me.btnClose.Location = New System.Drawing.Point(376, 449)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(63, 31)
        Me.btnClose.TabIndex = 361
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
        Me.btnAdd.Location = New System.Drawing.Point(10, 449)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 31)
        Me.btnAdd.TabIndex = 356
        Me.btnAdd.Text = "&Add"
        '
        'FrmExpence
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 485)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCansel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.lblLedgerId)
        Me.Controls.Add(Me.txtF_ExpenceName)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMainDetail)
        Me.Controls.Add(Me.btnRefresh)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmExpence"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expence"
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMainDetail.ResumeLayout(False)
        Me.gbMainDetail.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Label6 As Label
    Friend WithEvents txtdescription As TextBox
    Friend WithEvents gbMainDetail As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents chkActive As CheckBox
    Friend WithEvents txtExpenceName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtLedgerCode As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblLedgerId As Label
    Friend WithEvents lblOPBalLedgerId As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents cmbDrCr As ComboBox
    Friend WithEvents txtOpBal As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents txtF_ExpenceName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCode As Label
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
End Class
