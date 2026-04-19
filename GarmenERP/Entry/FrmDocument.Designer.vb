<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDocument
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDocument))
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RenameColumnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveLayoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnEdit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.lblDocId = New System.Windows.Forms.Label()
        Me.pnl1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.cmbDocType = New DevExpress.XtraEditors.LookUpEdit()
        Me.txtFileName = New DevExpress.XtraEditors.TextEdit()
        Me.txtFileType = New DevExpress.XtraEditors.TextEdit()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblBrowse = New System.Windows.Forms.LinkLabel()
        Me.txtcode = New DevExpress.XtraEditors.TextEdit()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblLedgerId = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        Me.txtLedgerName = New DevExpress.XtraEditors.TextEdit()
        Me.txtFilePath = New DevExpress.XtraEditors.TextEdit()
        Me.txtRemark = New DevExpress.XtraEditors.TextEdit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.pnl1.SuspendLayout()
        CType(Me.cmbDocType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFileName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFileType.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtcode.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLedgerName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFilePath.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemark.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gvData
        '
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.gcData.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcData.Location = New System.Drawing.Point(12, 166)
        Me.gcData.LookAndFeel.SkinName = "VS2010"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Margin = New System.Windows.Forms.Padding(4)
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(1132, 299)
        Me.gcData.TabIndex = 532
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RenameColumnToolStripMenuItem, Me.SaveLayoutToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(205, 60)
        '
        'RenameColumnToolStripMenuItem
        '
        Me.RenameColumnToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.RenameColumnToolStripMenuItem.Name = "RenameColumnToolStripMenuItem"
        Me.RenameColumnToolStripMenuItem.Size = New System.Drawing.Size(204, 28)
        Me.RenameColumnToolStripMenuItem.Text = "Rename Column"
        '
        'SaveLayoutToolStripMenuItem
        '
        Me.SaveLayoutToolStripMenuItem.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.SaveLayoutToolStripMenuItem.Name = "SaveLayoutToolStripMenuItem"
        Me.SaveLayoutToolStripMenuItem.Size = New System.Drawing.Size(204, 28)
        Me.SaveLayoutToolStripMenuItem.Text = "Save Layout"
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnRefresh.ImageOptions.Image = CType(resources.GetObject("btnRefresh.ImageOptions.Image"), System.Drawing.Image)
        Me.btnRefresh.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnRefresh.Location = New System.Drawing.Point(1049, 472)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(93, 37)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Re&fresh"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(189, 472)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 37)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "&Save"
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnEdit.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Appearance.Options.UseFont = True
        Me.btnEdit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnEdit.ImageOptions.Image = CType(resources.GetObject("btnEdit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnEdit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnEdit.Location = New System.Drawing.Point(101, 472)
        Me.btnEdit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(80, 37)
        Me.btnEdit.TabIndex = 2
        Me.btnEdit.Text = "&Edit" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnEdit.Visible = False
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnAdd.ImageOptions.Image = CType(resources.GetObject("btnAdd.ImageOptions.Image"), System.Drawing.Image)
        Me.btnAdd.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnAdd.Location = New System.Drawing.Point(15, 472)
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(80, 37)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "&Add"
        '
        'lblDocId
        '
        Me.lblDocId.AutoSize = True
        Me.lblDocId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDocId.Location = New System.Drawing.Point(537, 313)
        Me.lblDocId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDocId.Name = "lblDocId"
        Me.lblDocId.Size = New System.Drawing.Size(49, 17)
        Me.lblDocId.TabIndex = 533
        Me.lblDocId.Text = "DocId"
        Me.lblDocId.Visible = False
        '
        'pnl1
        '
        Me.pnl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnl1.BackColor = System.Drawing.Color.Transparent
        Me.pnl1.BorderColor = System.Drawing.Color.Silver
        Me.pnl1.BorderRadius = 4
        Me.pnl1.Controls.Add(Me.txtRemark)
        Me.pnl1.Controls.Add(Me.cmbDocType)
        Me.pnl1.Controls.Add(Me.txtFileName)
        Me.pnl1.Controls.Add(Me.txtFileType)
        Me.pnl1.Controls.Add(Me.txtFilePath)
        Me.pnl1.Controls.Add(Me.Label17)
        Me.pnl1.Controls.Add(Me.Label6)
        Me.pnl1.Controls.Add(Me.Label5)
        Me.pnl1.Controls.Add(Me.Label2)
        Me.pnl1.Controls.Add(Me.Label1)
        Me.pnl1.Controls.Add(Me.lblBrowse)
        Me.pnl1.Controls.Add(Me.txtcode)
        Me.pnl1.Controls.Add(Me.Label7)
        Me.pnl1.Controls.Add(Me.lblLedgerId)
        Me.pnl1.Controls.Add(Me.txtLedgerName)
        Me.pnl1.Controls.Add(Me.Label4)
        Me.pnl1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pnl1.CustomBorderThickness = New System.Windows.Forms.Padding(0, 20, 0, 0)
        Me.pnl1.FillColor = System.Drawing.SystemColors.Control
        Me.pnl1.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Bold)
        Me.pnl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.pnl1.Location = New System.Drawing.Point(12, 6)
        Me.pnl1.Margin = New System.Windows.Forms.Padding(4)
        Me.pnl1.Name = "pnl1"
        Me.pnl1.Padding = New System.Windows.Forms.Padding(4)
        Me.pnl1.Size = New System.Drawing.Size(1132, 152)
        Me.pnl1.TabIndex = 1
        Me.pnl1.TabStop = False
        Me.pnl1.Text = "Upload Document/Photo"
        Me.pnl1.TextOffset = New System.Drawing.Point(0, -10)
        '
        'cmbDocType
        '
        Me.cmbDocType.Location = New System.Drawing.Point(658, 109)
        Me.cmbDocType.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbDocType.Name = "cmbDocType"
        Me.cmbDocType.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDocType.Properties.Appearance.Options.UseFont = True
        Me.cmbDocType.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cmbDocType.Properties.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.cmbDocType.Properties.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
        Me.cmbDocType.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.cmbDocType.Properties.NullText = ""
        Me.cmbDocType.Properties.PopupSizeable = False
        Me.cmbDocType.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.cmbDocType.Size = New System.Drawing.Size(379, 26)
        Me.cmbDocType.TabIndex = 6
        Me.cmbDocType.Tag = ""
        '
        'txtFileName
        '
        Me.txtFileName.EditValue = ""
        Me.txtFileName.Location = New System.Drawing.Point(847, 69)
        Me.txtFileName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFileName.Name = "txtFileName"
        Me.txtFileName.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell
        Me.txtFileName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFileName.Properties.Appearance.Options.UseBackColor = True
        Me.txtFileName.Properties.Appearance.Options.UseFont = True
        Me.txtFileName.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtFileName.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtFileName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtFileName.Properties.MaxLength = 100
        Me.txtFileName.Properties.ReadOnly = True
        Me.txtFileName.Size = New System.Drawing.Size(190, 28)
        Me.txtFileName.TabIndex = 4
        Me.txtFileName.TabStop = False
        '
        'txtFileType
        '
        Me.txtFileType.EditValue = ""
        Me.txtFileType.Location = New System.Drawing.Point(658, 69)
        Me.txtFileType.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFileType.Name = "txtFileType"
        Me.txtFileType.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell
        Me.txtFileType.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFileType.Properties.Appearance.Options.UseBackColor = True
        Me.txtFileType.Properties.Appearance.Options.UseFont = True
        Me.txtFileType.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtFileType.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtFileType.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtFileType.Properties.MaxLength = 100
        Me.txtFileType.Properties.ReadOnly = True
        Me.txtFileType.Size = New System.Drawing.Size(107, 28)
        Me.txtFileType.TabIndex = 3
        Me.txtFileType.TabStop = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(21, 112)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(75, 20)
        Me.Label17.TabIndex = 547
        Me.Label17.Text = "Remark"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(591, 112)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 20)
        Me.Label6.TabIndex = 546
        Me.Label6.Text = "Type"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(775, 73)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(59, 20)
        Me.Label5.TabIndex = 545
        Me.Label5.Text = "Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(561, 73)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 20)
        Me.Label2.TabIndex = 544
        Me.Label2.Text = "File Type"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(552, 36)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 20)
        Me.Label1.TabIndex = 543
        Me.Label1.Text = "File Name"
        '
        'lblBrowse
        '
        Me.lblBrowse.AutoSize = True
        Me.lblBrowse.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrowse.Location = New System.Drawing.Point(417, 36)
        Me.lblBrowse.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblBrowse.Name = "lblBrowse"
        Me.lblBrowse.Size = New System.Drawing.Size(120, 20)
        Me.lblBrowse.TabIndex = 1
        Me.lblBrowse.TabStop = True
        Me.lblBrowse.Text = "Browse File"
        '
        'txtcode
        '
        Me.txtcode.EditValue = ""
        Me.txtcode.Location = New System.Drawing.Point(158, 32)
        Me.txtcode.Margin = New System.Windows.Forms.Padding(4)
        Me.txtcode.Name = "txtcode"
        Me.txtcode.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell
        Me.txtcode.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcode.Properties.Appearance.Options.UseBackColor = True
        Me.txtcode.Properties.Appearance.Options.UseFont = True
        Me.txtcode.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtcode.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtcode.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtcode.Properties.MaxLength = 100
        Me.txtcode.Properties.ReadOnly = True
        Me.txtcode.Size = New System.Drawing.Size(144, 28)
        Me.txtcode.TabIndex = 0
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(21, 36)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 20)
        Me.Label7.TabIndex = 535
        Me.Label7.Text = "Ledger Code"
        '
        'lblLedgerId
        '
        Me.lblLedgerId.AutoSize = True
        Me.lblLedgerId.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLedgerId.ForeColor = System.Drawing.Color.Black
        Me.lblLedgerId.Location = New System.Drawing.Point(200, 73)
        Me.lblLedgerId.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLedgerId.Name = "lblLedgerId"
        Me.lblLedgerId.Size = New System.Drawing.Size(107, 20)
        Me.lblLedgerId.TabIndex = 534
        Me.lblLedgerId.Text = "lblLedgerId"
        Me.lblLedgerId.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(21, 73)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(123, 20)
        Me.Label4.TabIndex = 533
        Me.Label4.Text = "Ledger Name"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnDelete.ImageOptions.Image = Global.GarmentERP.My.Resources.Resources.trash_16x16
        Me.btnDelete.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnDelete.Location = New System.Drawing.Point(280, 472)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(84, 37)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.TabStop = False
        Me.btnDelete.Text = "&Delete"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnExit.Location = New System.Drawing.Point(464, 472)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(84, 37)
        Me.btnExit.TabIndex = 6
        Me.btnExit.TabStop = False
        Me.btnExit.Text = "Cl&ose"
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.Appearance.Font = New System.Drawing.Font("Calibri", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.Appearance.Options.UseFont = True
        Me.btnCancel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.btnCancel.ImageOptions.Image = CType(resources.GetObject("btnCancel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCancel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnCancel.Location = New System.Drawing.Point(376, 472)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(84, 37)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.TabStop = False
        Me.btnCancel.Text = "&Cansel"
        '
        'txtLedgerName
        '
        Me.txtLedgerName.EditValue = ""
        Me.txtLedgerName.Location = New System.Drawing.Point(158, 69)
        Me.txtLedgerName.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLedgerName.Name = "txtLedgerName"
        Me.txtLedgerName.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell
        Me.txtLedgerName.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLedgerName.Properties.Appearance.Options.UseBackColor = True
        Me.txtLedgerName.Properties.Appearance.Options.UseFont = True
        Me.txtLedgerName.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtLedgerName.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtLedgerName.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtLedgerName.Properties.MaxLength = 100
        Me.txtLedgerName.Properties.ReadOnly = True
        Me.txtLedgerName.Size = New System.Drawing.Size(379, 28)
        Me.txtLedgerName.TabIndex = 532
        Me.txtLedgerName.TabStop = False
        '
        'txtFilePath
        '
        Me.txtFilePath.EditValue = ""
        Me.txtFilePath.Location = New System.Drawing.Point(658, 32)
        Me.txtFilePath.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFilePath.Name = "txtFilePath"
        Me.txtFilePath.Properties.Appearance.BackColor = System.Drawing.Color.SeaShell
        Me.txtFilePath.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFilePath.Properties.Appearance.Options.UseBackColor = True
        Me.txtFilePath.Properties.Appearance.Options.UseFont = True
        Me.txtFilePath.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtFilePath.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtFilePath.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtFilePath.Properties.MaxLength = 100
        Me.txtFilePath.Properties.ReadOnly = True
        Me.txtFilePath.Size = New System.Drawing.Size(379, 28)
        Me.txtFilePath.TabIndex = 2
        Me.txtFilePath.TabStop = False
        '
        'txtRemark
        '
        Me.txtRemark.EditValue = ""
        Me.txtRemark.Location = New System.Drawing.Point(158, 108)
        Me.txtRemark.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRemark.Name = "txtRemark"
        Me.txtRemark.Properties.Appearance.Font = New System.Drawing.Font("Verdana", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemark.Properties.Appearance.Options.UseFont = True
        Me.txtRemark.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.txtRemark.Properties.LookAndFeel.SkinName = "Seven Classic"
        Me.txtRemark.Properties.LookAndFeel.UseDefaultLookAndFeel = False
        Me.txtRemark.Properties.MaxLength = 100
        Me.txtRemark.Size = New System.Drawing.Size(379, 28)
        Me.txtRemark.TabIndex = 5
        '
        'FrmDocument
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1155, 514)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.pnl1)
        Me.Controls.Add(Me.lblDocId)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.gcData)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDocument"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Document"
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.pnl1.ResumeLayout(False)
        Me.pnl1.PerformLayout()
        CType(Me.cmbDocType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFileName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFileType.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtcode.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLedgerName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFilePath.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemark.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RenameColumnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveLayoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnEdit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lblDocId As Label
    Friend WithEvents pnl1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents cmbDocType As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents txtFileName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtFileType As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label17 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblBrowse As LinkLabel
    Friend WithEvents txtcode As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label7 As Label
    Friend WithEvents lblLedgerId As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtRemark As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtFilePath As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtLedgerName As DevExpress.XtraEditors.TextEdit
End Class
