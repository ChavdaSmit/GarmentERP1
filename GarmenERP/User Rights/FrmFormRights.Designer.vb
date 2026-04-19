<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFormRights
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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFormRights))
        Me.gcData = New DevExpress.XtraGrid.GridControl()
        Me.gvData = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PageViewId = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PageViewName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PageView = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PageText = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.IsActive = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.AllowAccess = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.NewRecord = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ModifyRecord = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.DeleteRecord = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gcUser = New DevExpress.XtraGrid.GridControl()
        Me.gvUser = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcData
        '
        Me.gcData.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcData.Location = New System.Drawing.Point(10, 14)
        Me.gcData.LookAndFeel.SkinName = "Office 2010 Silver"
        Me.gcData.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcData.MainView = Me.gvData
        Me.gcData.Name = "gcData"
        Me.gcData.Size = New System.Drawing.Size(601, 596)
        Me.gcData.TabIndex = 80
        Me.gcData.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvData})
        '
        'gvData
        '
        Me.gvData.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvData.Appearance.FocusedCell.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvData.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvData.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvData.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.gvData.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvData.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.FooterPanel.Options.UseFont = True
        Me.gvData.Appearance.HeaderPanel.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvData.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvData.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvData.Appearance.Row.Options.UseFont = True
        Me.gvData.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.PageViewId, Me.PageViewName, Me.PageView, Me.PageText, Me.IsActive, Me.AllowAccess, Me.NewRecord, Me.ModifyRecord, Me.DeleteRecord})
        Me.gvData.GridControl = Me.gcData
        Me.gvData.Name = "gvData"
        Me.gvData.OptionsSelection.MultiSelect = True
        Me.gvData.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect
        Me.gvData.OptionsView.ShowAutoFilterRow = True
        Me.gvData.OptionsView.ShowFooter = True
        Me.gvData.OptionsView.ShowGroupPanel = False
        Me.gvData.RowHeight = 40
        '
        'PageViewId
        '
        Me.PageViewId.Caption = "PageViewId"
        Me.PageViewId.FieldName = "PageViewId"
        Me.PageViewId.Name = "PageViewId"
        Me.PageViewId.OptionsColumn.ReadOnly = True
        '
        'PageViewName
        '
        Me.PageViewName.Caption = "Page Name"
        Me.PageViewName.FieldName = "PageViewName"
        Me.PageViewName.Name = "PageViewName"
        Me.PageViewName.OptionsColumn.AllowEdit = False
        Me.PageViewName.OptionsColumn.AllowFocus = False
        Me.PageViewName.OptionsColumn.ReadOnly = True
        Me.PageViewName.Visible = True
        Me.PageViewName.VisibleIndex = 1
        Me.PageViewName.Width = 170
        '
        'PageView
        '
        Me.PageView.Caption = "Form/Page"
        Me.PageView.FieldName = "PageView"
        Me.PageView.Name = "PageView"
        Me.PageView.OptionsColumn.AllowEdit = False
        Me.PageView.OptionsColumn.AllowFocus = False
        Me.PageView.OptionsColumn.ReadOnly = True
        '
        'PageText
        '
        Me.PageText.Caption = "PageText"
        Me.PageText.FieldName = "PageText"
        Me.PageText.Name = "PageText"
        Me.PageText.Visible = True
        Me.PageText.VisibleIndex = 2
        Me.PageText.Width = 113
        '
        'IsActive
        '
        Me.IsActive.Caption = "IsActive"
        Me.IsActive.FieldName = "IsActive"
        Me.IsActive.Name = "IsActive"
        Me.IsActive.OptionsColumn.AllowEdit = False
        Me.IsActive.OptionsColumn.AllowFocus = False
        Me.IsActive.OptionsColumn.ReadOnly = True
        '
        'AllowAccess
        '
        Me.AllowAccess.Caption = "Allow"
        Me.AllowAccess.FieldName = "AllowAccess"
        Me.AllowAccess.Name = "AllowAccess"
        Me.AllowAccess.UnboundType = DevExpress.Data.UnboundColumnType.[Boolean]
        Me.AllowAccess.Visible = True
        Me.AllowAccess.VisibleIndex = 3
        Me.AllowAccess.Width = 56
        '
        'NewRecord
        '
        Me.NewRecord.Caption = "New"
        Me.NewRecord.FieldName = "NewRecord"
        Me.NewRecord.Name = "NewRecord"
        Me.NewRecord.UnboundType = DevExpress.Data.UnboundColumnType.[Boolean]
        Me.NewRecord.Visible = True
        Me.NewRecord.VisibleIndex = 4
        Me.NewRecord.Width = 56
        '
        'ModifyRecord
        '
        Me.ModifyRecord.Caption = "Modify"
        Me.ModifyRecord.FieldName = "ModifyRecord"
        Me.ModifyRecord.Name = "ModifyRecord"
        Me.ModifyRecord.UnboundType = DevExpress.Data.UnboundColumnType.[Boolean]
        Me.ModifyRecord.Visible = True
        Me.ModifyRecord.VisibleIndex = 5
        Me.ModifyRecord.Width = 56
        '
        'DeleteRecord
        '
        Me.DeleteRecord.Caption = "Delete"
        Me.DeleteRecord.FieldName = "DeleteRecord"
        Me.DeleteRecord.Name = "DeleteRecord"
        Me.DeleteRecord.UnboundType = DevExpress.Data.UnboundColumnType.[Boolean]
        Me.DeleteRecord.Visible = True
        Me.DeleteRecord.VisibleIndex = 6
        Me.DeleteRecord.Width = 56
        '
        'gcUser
        '
        Me.gcUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcUser.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        GridLevelNode1.RelationName = "Level1"
        Me.gcUser.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.gcUser.Location = New System.Drawing.Point(616, 14)
        Me.gcUser.LookAndFeel.SkinName = "Office 2013 Dark Gray"
        Me.gcUser.LookAndFeel.UseDefaultLookAndFeel = False
        Me.gcUser.MainView = Me.gvUser
        Me.gcUser.Name = "gcUser"
        Me.gcUser.Size = New System.Drawing.Size(235, 243)
        Me.gcUser.TabIndex = 79
        Me.gcUser.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvUser})
        '
        'gvUser
        '
        Me.gvUser.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvUser.Appearance.FocusedCell.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvUser.Appearance.FocusedCell.Options.UseBackColor = True
        Me.gvUser.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvUser.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.gvUser.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvUser.Appearance.FooterPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvUser.Appearance.FooterPanel.Options.UseFont = True
        Me.gvUser.Appearance.HeaderPanel.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvUser.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvUser.Appearance.Row.Font = New System.Drawing.Font("Calibri", 11.25!)
        Me.gvUser.Appearance.Row.Options.UseFont = True
        Me.gvUser.GridControl = Me.gcUser
        Me.gvUser.GroupPanelText = "All Department "
        Me.gvUser.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "", Nothing, "")})
        Me.gvUser.Name = "gvUser"
        Me.gvUser.OptionsBehavior.Editable = False
        Me.gvUser.OptionsCustomization.AllowGroup = False
        Me.gvUser.OptionsMenu.EnableFooterMenu = False
        Me.gvUser.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvUser.OptionsView.ShowAutoFilterRow = True
        Me.gvUser.OptionsView.ShowFooter = True
        Me.gvUser.OptionsView.ShowGroupPanel = False
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExit.Appearance.BorderColor = System.Drawing.Color.Red
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Appearance.Options.UseBorderColor = True
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.btnExit.ImageOptions.Image = CType(resources.GetObject("btnExit.ImageOptions.Image"), System.Drawing.Image)
        Me.btnExit.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnExit.Location = New System.Drawing.Point(700, 262)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(72, 31)
        Me.btnExit.TabIndex = 84
        Me.btnExit.Text = "Cl&ose"
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Appearance.BorderColor = System.Drawing.Color.ForestGreen
        Me.btnSave.Appearance.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Appearance.Options.UseBorderColor = True
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSave.Location = New System.Drawing.Point(616, 262)
        Me.btnSave.LookAndFeel.SkinName = "Office 2013 Dark Gray"
        Me.btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Style3D
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(72, 31)
        Me.btnSave.TabIndex = 83
        Me.btnSave.Text = "&Save"
        '
        'FrmFormRights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(861, 621)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.gcData)
        Me.Controls.Add(Me.gcUser)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmFormRights"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User Perimisson"
        CType(Me.gcData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents gcData As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvData As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PageViewId As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents PageViewName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents PageView As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents PageText As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents IsActive As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents AllowAccess As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents NewRecord As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModifyRecord As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents DeleteRecord As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gcUser As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvUser As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
End Class
