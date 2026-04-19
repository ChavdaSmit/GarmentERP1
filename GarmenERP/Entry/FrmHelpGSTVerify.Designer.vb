<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmHelpGSTVerify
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
        Dim Animation1 As Guna.UI2.AnimatorNS.Animation = New Guna.UI2.AnimatorNS.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmHelpGSTVerify))
        Me.Guna2TabControl1 = New Guna.UI2.WinForms.Guna2TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnClose = New Guna.UI2.WinForms.Guna2Button()
        Me.btnFetchData = New Guna.UI2.WinForms.Guna2Button()
        Me.lblmsg = New System.Windows.Forms.Label()
        Me.btnVerify = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSubmit = New Guna.UI2.WinForms.Guna2Button()
        Me.txtcapCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Pbcapture = New System.Windows.Forms.PictureBox()
        Me.txtGSTNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblGSTNo = New System.Windows.Forms.Label()
        Me.Guna2Transition1 = New Guna.UI2.WinForms.Guna2Transition()
        Me.Guna2TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.Pbcapture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2TabControl1
        '
        Me.Guna2TabControl1.Controls.Add(Me.TabPage1)
        Me.Guna2Transition1.SetDecoration(Me.Guna2TabControl1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Guna2TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Guna2TabControl1.ItemSize = New System.Drawing.Size(180, 40)
        Me.Guna2TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2TabControl1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2TabControl1.Name = "Guna2TabControl1"
        Me.Guna2TabControl1.SelectedIndex = 0
        Me.Guna2TabControl1.Size = New System.Drawing.Size(531, 278)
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
        Me.Guna2TabControl1.TabButtonSize = New System.Drawing.Size(180, 40)
        Me.Guna2TabControl1.TabIndex = 0
        Me.Guna2TabControl1.TabMenuBackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2TabControl1.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.btnClose)
        Me.TabPage1.Controls.Add(Me.btnFetchData)
        Me.TabPage1.Controls.Add(Me.lblmsg)
        Me.TabPage1.Controls.Add(Me.btnVerify)
        Me.TabPage1.Controls.Add(Me.btnSubmit)
        Me.TabPage1.Controls.Add(Me.txtcapCode)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Controls.Add(Me.Pbcapture)
        Me.Guna2Transition1.SetDecoration(Me.TabPage1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.TabPage1.Location = New System.Drawing.Point(4, 44)
        Me.TabPage1.Margin = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(4)
        Me.TabPage1.Size = New System.Drawing.Size(523, 230)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Fetch GST Data                    "
        Me.TabPage1.ToolTipText = "Fetch GST Data From Server"
        '
        'btnClose
        '
        Me.btnClose.BorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnClose.BorderRadius = 2
        Me.btnClose.BorderThickness = 1
        Me.btnClose.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2Transition1.SetDecoration(Me.btnClose, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnClose.FillColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnClose.FocusedColor = System.Drawing.Color.PowderBlue
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Image = CType(resources.GetObject("btnClose.Image"), System.Drawing.Image)
        Me.btnClose.Location = New System.Drawing.Point(223, 153)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(96, 39)
        Me.btnClose.TabIndex = 220
        Me.btnClose.Text = "&Close"
        '
        'btnFetchData
        '
        Me.btnFetchData.BorderColor = System.Drawing.Color.Green
        Me.btnFetchData.BorderRadius = 2
        Me.btnFetchData.BorderThickness = 1
        Me.btnFetchData.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2Transition1.SetDecoration(Me.btnFetchData, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnFetchData.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnFetchData.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnFetchData.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFetchData.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnFetchData.FillColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnFetchData.FocusedColor = System.Drawing.Color.PowderBlue
        Me.btnFetchData.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.btnFetchData.ForeColor = System.Drawing.Color.White
        Me.btnFetchData.Image = CType(resources.GetObject("btnFetchData.Image"), System.Drawing.Image)
        Me.btnFetchData.Location = New System.Drawing.Point(408, 48)
        Me.btnFetchData.Margin = New System.Windows.Forms.Padding(4)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(95, 71)
        Me.btnFetchData.TabIndex = 3
        Me.btnFetchData.Text = "&Featch Data "
        Me.btnFetchData.Visible = False
        '
        'lblmsg
        '
        Me.lblmsg.AutoSize = True
        Me.Guna2Transition1.SetDecoration(Me.lblmsg, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblmsg.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmsg.Location = New System.Drawing.Point(324, 165)
        Me.lblmsg.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblmsg.Name = "lblmsg"
        Me.lblmsg.Size = New System.Drawing.Size(56, 21)
        Me.lblmsg.TabIndex = 219
        Me.lblmsg.Text = "Label2"
        Me.lblmsg.Visible = False
        '
        'btnVerify
        '
        Me.btnVerify.BorderColor = System.Drawing.Color.Green
        Me.btnVerify.BorderRadius = 2
        Me.btnVerify.BorderThickness = 1
        Me.Guna2Transition1.SetDecoration(Me.btnVerify, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnVerify.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnVerify.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnVerify.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnVerify.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnVerify.FillColor = System.Drawing.Color.PowderBlue
        Me.btnVerify.FocusedColor = System.Drawing.Color.SteelBlue
        Me.btnVerify.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnVerify.ForeColor = System.Drawing.Color.Black
        Me.btnVerify.Image = CType(resources.GetObject("btnVerify.Image"), System.Drawing.Image)
        Me.btnVerify.Location = New System.Drawing.Point(408, 10)
        Me.btnVerify.Margin = New System.Windows.Forms.Padding(4)
        Me.btnVerify.Name = "btnVerify"
        Me.btnVerify.Size = New System.Drawing.Size(95, 31)
        Me.btnVerify.TabIndex = 0
        Me.btnVerify.Text = "&Verify"
        '
        'btnSubmit
        '
        Me.btnSubmit.BorderColor = System.Drawing.Color.Green
        Me.btnSubmit.BorderRadius = 2
        Me.btnSubmit.BorderThickness = 1
        Me.btnSubmit.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.Guna2Transition1.SetDecoration(Me.btnSubmit, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnSubmit.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSubmit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSubmit.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSubmit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSubmit.FillColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnSubmit.FocusedColor = System.Drawing.Color.PowderBlue
        Me.btnSubmit.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnSubmit.ForeColor = System.Drawing.Color.White
        Me.btnSubmit.Image = CType(resources.GetObject("btnSubmit.Image"), System.Drawing.Image)
        Me.btnSubmit.Location = New System.Drawing.Point(92, 153)
        Me.btnSubmit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(116, 39)
        Me.btnSubmit.TabIndex = 2
        Me.btnSubmit.Text = "&Submit"
        '
        'txtcapCode
        '
        Me.txtcapCode.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtcapCode.BorderColor = System.Drawing.Color.DarkGray
        Me.txtcapCode.BorderRadius = 3
        Me.txtcapCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcapCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Guna2Transition1.SetDecoration(Me.txtcapCode, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.txtcapCode.DefaultText = ""
        Me.txtcapCode.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcapCode.ForeColor = System.Drawing.Color.Black
        Me.txtcapCode.Location = New System.Drawing.Point(89, 114)
        Me.txtcapCode.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtcapCode.MaxLength = 30
        Me.txtcapCode.Name = "txtcapCode"
        Me.txtcapCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtcapCode.PlaceholderText = "Enter Capture Code"
        Me.txtcapCode.ReadOnly = True
        Me.txtcapCode.SelectedText = ""
        Me.txtcapCode.Size = New System.Drawing.Size(229, 30)
        Me.txtcapCode.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Guna2Transition1.SetDecoration(Me.Label1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label1.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(7, 48)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(71, 23)
        Me.Label1.TabIndex = 215
        Me.Label1.Text = "Capture"
        '
        'Pbcapture
        '
        Me.Pbcapture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Guna2Transition1.SetDecoration(Me.Pbcapture, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Pbcapture.Location = New System.Drawing.Point(92, 54)
        Me.Pbcapture.Margin = New System.Windows.Forms.Padding(4)
        Me.Pbcapture.Name = "Pbcapture"
        Me.Pbcapture.Size = New System.Drawing.Size(226, 55)
        Me.Pbcapture.TabIndex = 0
        Me.Pbcapture.TabStop = False
        '
        'txtGSTNo
        '
        Me.txtGSTNo.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.txtGSTNo.BorderColor = System.Drawing.Color.DarkGray
        Me.txtGSTNo.BorderRadius = 3
        Me.txtGSTNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtGSTNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Guna2Transition1.SetDecoration(Me.txtGSTNo, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.txtGSTNo.DefaultText = ""
        Me.txtGSTNo.Font = New System.Drawing.Font("Verdana", 10.0!)
        Me.txtGSTNo.ForeColor = System.Drawing.Color.Black
        Me.txtGSTNo.Location = New System.Drawing.Point(95, 64)
        Me.txtGSTNo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtGSTNo.MaxLength = 15
        Me.txtGSTNo.Name = "txtGSTNo"
        Me.txtGSTNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtGSTNo.PlaceholderText = ""
        Me.txtGSTNo.SelectedText = ""
        Me.txtGSTNo.Size = New System.Drawing.Size(311, 30)
        Me.txtGSTNo.TabIndex = 0
        '
        'lblGSTNo
        '
        Me.lblGSTNo.AutoSize = True
        Me.Guna2Transition1.SetDecoration(Me.lblGSTNo, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblGSTNo.Font = New System.Drawing.Font("Calibri", 11.0!)
        Me.lblGSTNo.ForeColor = System.Drawing.Color.Black
        Me.lblGSTNo.Location = New System.Drawing.Point(15, 68)
        Me.lblGSTNo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGSTNo.Name = "lblGSTNo"
        Me.lblGSTNo.Size = New System.Drawing.Size(71, 23)
        Me.lblGSTNo.TabIndex = 214
        Me.lblGSTNo.Text = "GST No."
        '
        'Guna2Transition1
        '
        Me.Guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.HorizSlide
        Me.Guna2Transition1.Cursor = Nothing
        Animation1.AnimateOnlyDifferences = True
        Animation1.BlindCoeff = CType(resources.GetObject("Animation1.BlindCoeff"), System.Drawing.PointF)
        Animation1.LeafCoeff = 0!
        Animation1.MaxTime = 1.0!
        Animation1.MinTime = 0!
        Animation1.MosaicCoeff = CType(resources.GetObject("Animation1.MosaicCoeff"), System.Drawing.PointF)
        Animation1.MosaicShift = CType(resources.GetObject("Animation1.MosaicShift"), System.Drawing.PointF)
        Animation1.MosaicSize = 0
        Animation1.Padding = New System.Windows.Forms.Padding(0)
        Animation1.RotateCoeff = 0!
        Animation1.RotateLimit = 0!
        Animation1.ScaleCoeff = CType(resources.GetObject("Animation1.ScaleCoeff"), System.Drawing.PointF)
        Animation1.SlideCoeff = CType(resources.GetObject("Animation1.SlideCoeff"), System.Drawing.PointF)
        Animation1.TimeCoeff = 0!
        Animation1.TransparencyCoeff = 0!
        Me.Guna2Transition1.DefaultAnimation = Animation1
        Me.Guna2Transition1.TimeStep = 0.01!
        '
        'FrmHelpGSTVerify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(531, 278)
        Me.Controls.Add(Me.txtGSTNo)
        Me.Controls.Add(Me.lblGSTNo)
        Me.Controls.Add(Me.Guna2TabControl1)
        Me.Guna2Transition1.SetDecoration(Me, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FrmHelpGSTVerify"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "GST Detail"
        Me.Guna2TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.Pbcapture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Guna2TabControl1 As Guna.UI2.WinForms.Guna2TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents btnVerify As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSubmit As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtcapCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Pbcapture As PictureBox
    Friend WithEvents txtGSTNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblGSTNo As Label
    Friend WithEvents lblmsg As Label
    Friend WithEvents btnFetchData As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Transition1 As Guna.UI2.WinForms.Guna2Transition
    Friend WithEvents btnClose As Guna.UI2.WinForms.Guna2Button
End Class
