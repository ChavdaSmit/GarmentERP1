<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUserMaster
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUserMaster))
        Me.lblUserId = New System.Windows.Forms.Label()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportToExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.cmbCompany = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtUserName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbBranch = New DevExpress.XtraEditors.LookUpEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.gbMaindetail = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.chkCmbBranchRights = New DevExpress.XtraEditors.CheckedComboBoxEdit()
        Me.txtUserType = New System.Windows.Forms.TextBox()
        Me.ChkIsOTP = New System.Windows.Forms.CheckBox()
        Me.ChkActive = New System.Windows.Forms.CheckBox()
        Me.txtUserpwd = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.cmbCompany.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbBranch.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMaindetail.SuspendLayout()
        CType(Me.chkCmbBranchRights.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblUserId
        '
        Me.lblUserId.AutoSize = True
        Me.lblUserId.Font = New System.Drawing.Font("Calibri", 10.0!)
        Me.lblUserId.ForeColor = System.Drawing.Color.Black
        Me.lblUserId.Location = New System.Drawing.Point(399, 211)
        Me.lblUserId.Name = "lblUserId"
        Me.lblUserId.Size = New System.Drawing.Size(58, 17)
        Me.lblUserId.TabIndex = 154
        Me.lblUserId.Text = "lblUserId"
        Me.lblUserId.Visible = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.Location = New System.Drawing.Point(742, 405)
        Me.btnRefresh.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.btnRefresh.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.btnRefresh.LookAndFeel.UseDefaultLookAndFeel = False
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(79, 31)
        Me.btnRefresh.TabIndex = 3
        Me.btnRefresh.Text = "Re&fresh"
        '
        'gvData
        '
        Me.gvData.Appearance.FocusedRow.Font = New System.Drawing.Font("Verdana", 9.0!)
        Me.gvData.Appearance.FocusedRow.Options.UseFont = True
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold)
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
        Me.gvData.RowHeight = 28
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!)
        Me.gcData.Location = New System.Drawing.Point(9, 98)
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(812, 301)
        Me.gcData.TabIndex = 0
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
        Me.ExportToExcelToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.ExportToExcelToolStripMenuItem.Name = "ExportToExcelToolStripMenuItem"
        Me.ExportToExcelToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.ExportToExcelToolStripMenuItem.Text = "Export To Excel"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(178, 22)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'cmbCompany
        '
        Me.cmbCompany.EnterMoveNextControl = True
        Me.cmbCompany.Location = New System.Drawing.Point(561, 20)
        Me.cmbCompany.Name = "cmbCompany"
        Me.cmbCompany.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbCompany.Properties.Appearance.Options.UseFont = True
        Me.cmbCompany.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cmbCompany.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbCompany.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCompany.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbCompany.Properties.AutoSearchColumnIndex = 2
        Me.cmbCompany.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbCompany.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbCompany.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbCompany.Properties.NullText = ""
        Me.cmbCompany.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains
        Me.cmbCompany.Properties.ReadOnly = True
        Me.cmbCompany.Size = New System.Drawing.Size(189, 24)
        Me.cmbCompany.TabIndex = 3
        Me.cmbCompany.TabStop = False
        Me.cmbCompany.Tag = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(491, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(66, 18)
        Me.Label2.TabIndex = 149
        Me.Label2.Text = "Company"
        '
        'txtUserName
        '
        Me.txtUserName.BackColor = System.Drawing.Color.White
        Me.txtUserName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUserName.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtUserName.Location = New System.Drawing.Point(77, 20)
        Me.txtUserName.MaxLength = 50
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(136, 25)
        Me.txtUserName.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(5, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(73, 18)
        Me.Label1.TabIndex = 139
        Me.Label1.Text = "UserName"
        '
        'cmbBranch
        '
        Me.cmbBranch.EnterMoveNextControl = True
        Me.cmbBranch.Location = New System.Drawing.Point(289, 20)
        Me.cmbBranch.Name = "cmbBranch"
        Me.cmbBranch.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.cmbBranch.Properties.Appearance.Options.UseFont = True
        Me.cmbBranch.Properties.AppearanceDropDown.Font = New System.Drawing.Font("Calibri", 12.0!)
        Me.cmbBranch.Properties.AppearanceDropDown.Options.UseFont = True
        Me.cmbBranch.Properties.AppearanceDropDownHeader.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbBranch.Properties.AppearanceDropDownHeader.Options.UseFont = True
        Me.cmbBranch.Properties.AutoSearchColumnIndex = 2
        Me.cmbBranch.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbBranch.Properties.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.cmbBranch.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbBranch.Properties.NullText = ""
        Me.cmbBranch.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains
        Me.cmbBranch.Size = New System.Drawing.Size(189, 24)
        Me.cmbBranch.TabIndex = 2
        Me.cmbBranch.Tag = ""
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(219, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 18)
        Me.Label3.TabIndex = 131
        Me.Label3.Text = "Branch"
        '
        'gbMaindetail
        '
        Me.gbMaindetail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gbMaindetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.gbMaindetail.Controls.Add(Me.Label5)
        Me.gbMaindetail.Controls.Add(Me.chkCmbBranchRights)
        Me.gbMaindetail.Controls.Add(Me.txtUserType)
        Me.gbMaindetail.Controls.Add(Me.ChkIsOTP)
        Me.gbMaindetail.Controls.Add(Me.ChkActive)
        Me.gbMaindetail.Controls.Add(Me.txtUserpwd)
        Me.gbMaindetail.Controls.Add(Me.Label4)
        Me.gbMaindetail.Controls.Add(Me.cmbCompany)
        Me.gbMaindetail.Controls.Add(Me.Label2)
        Me.gbMaindetail.Controls.Add(Me.txtUserName)
        Me.gbMaindetail.Controls.Add(Me.Label1)
        Me.gbMaindetail.Controls.Add(Me.cmbBranch)
        Me.gbMaindetail.Controls.Add(Me.Label3)
        Me.gbMaindetail.CustomBorderThickness = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.gbMaindetail.FillColor = System.Drawing.SystemColors.Control
        Me.gbMaindetail.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold)
        Me.gbMaindetail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.gbMaindetail.Location = New System.Drawing.Point(9, 6)
        Me.gbMaindetail.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.gbMaindetail.Name = "gbMaindetail"
        Me.gbMaindetail.Size = New System.Drawing.Size(812, 86)
        Me.gbMaindetail.TabIndex = 151
        Me.gbMaindetail.TabStop = False
        Me.gbMaindetail.Text = "User Detail"
        Me.gbMaindetail.TextOffset = New System.Drawing.Point(0, -12)
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(223, 54)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 18)
        Me.Label5.TabIndex = 196
        Me.Label5.Text = "Rights"
        '
        'chkCmbBranchRights
        '
        Me.chkCmbBranchRights.Location = New System.Drawing.Point(289, 51)
        Me.chkCmbBranchRights.Name = "chkCmbBranchRights"
        Me.chkCmbBranchRights.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.chkCmbBranchRights.Properties.Appearance.Options.UseFont = True
        Me.chkCmbBranchRights.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.chkCmbBranchRights.Size = New System.Drawing.Size(189, 24)
        Me.chkCmbBranchRights.TabIndex = 3
        '
        'txtUserType
        '
        Me.txtUserType.BackColor = System.Drawing.Color.White
        Me.txtUserType.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUserType.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtUserType.Location = New System.Drawing.Point(753, 53)
        Me.txtUserType.MaxLength = 50
        Me.txtUserType.Name = "txtUserType"
        Me.txtUserType.Size = New System.Drawing.Size(53, 25)
        Me.txtUserType.TabIndex = 155
        Me.txtUserType.Visible = False
        '
        'ChkIsOTP
        '
        Me.ChkIsOTP.AutoSize = True
        Me.ChkIsOTP.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.ChkIsOTP.ForeColor = System.Drawing.Color.Black
        Me.ChkIsOTP.Location = New System.Drawing.Point(673, 55)
        Me.ChkIsOTP.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ChkIsOTP.Name = "ChkIsOTP"
        Me.ChkIsOTP.Size = New System.Drawing.Size(68, 17)
        Me.ChkIsOTP.TabIndex = 154
        Me.ChkIsOTP.Text = "Is OTP"
        Me.ChkIsOTP.UseVisualStyleBackColor = True
        '
        'ChkActive
        '
        Me.ChkActive.AutoSize = True
        Me.ChkActive.Checked = True
        Me.ChkActive.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkActive.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.ChkActive.ForeColor = System.Drawing.Color.Black
        Me.ChkActive.Location = New System.Drawing.Point(561, 55)
        Me.ChkActive.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.ChkActive.Name = "ChkActive"
        Me.ChkActive.Size = New System.Drawing.Size(84, 17)
        Me.ChkActive.TabIndex = 4
        Me.ChkActive.Text = "Is Active"
        Me.ChkActive.UseVisualStyleBackColor = True
        '
        'txtUserpwd
        '
        Me.txtUserpwd.BackColor = System.Drawing.Color.White
        Me.txtUserpwd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtUserpwd.Font = New System.Drawing.Font("Verdana", 11.0!)
        Me.txtUserpwd.Location = New System.Drawing.Point(77, 51)
        Me.txtUserpwd.MaxLength = 50
        Me.txtUserpwd.Name = "txtUserpwd"
        Me.txtUserpwd.Size = New System.Drawing.Size(136, 25)
        Me.txtUserpwd.TabIndex = 1
        Me.txtUserpwd.UseSystemPasswordChar = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(5, 53)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 18)
        Me.Label4.TabIndex = 153
        Me.Label4.Text = "Userpwd"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(82, 405)
        Me.btnEdit.LookAndFeel.SkinName = "Office 2010 Blue"
        Me.btnEdit.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(63, 31)
        Me.btnEdit.TabIndex = 369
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
        Me.btnSave.Location = New System.Drawing.Point(157, 405)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(63, 31)
        Me.btnSave.TabIndex = 370
        Me.btnSave.Text = "&Save"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCancel.Location = New System.Drawing.Point(302, 405)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(63, 31)
        Me.btnCancel.TabIndex = 372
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
        Me.btnDelete.Location = New System.Drawing.Point(231, 405)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(63, 31)
        Me.btnDelete.TabIndex = 371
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
        Me.btnClose.Location = New System.Drawing.Point(374, 405)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(63, 31)
        Me.btnClose.TabIndex = 373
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
        Me.btnAdd.Location = New System.Drawing.Point(9, 405)
        Me.btnAdd.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(64, 31)
        Me.btnAdd.TabIndex = 368
        Me.btnAdd.Text = "&Add"
        '
        'FrmUserMaster
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 441)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.lblUserId)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gbMaindetail)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUserMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User Details"
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.cmbCompany.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbBranch.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMaindetail.ResumeLayout(False)
        Me.gbMaindetail.PerformLayout()
        CType(Me.chkCmbBranchRights.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblUserId As Label
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportToExcelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents cmbCompany As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbBranch As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents gbMaindetail As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents ChkActive As CheckBox
    Friend WithEvents txtUserpwd As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ChkIsOTP As CheckBox
    Friend WithEvents txtUserType As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents chkCmbBranchRights As DevExpress.XtraEditors.CheckedComboBoxEdit
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
End Class
