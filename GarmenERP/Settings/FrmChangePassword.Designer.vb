<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmChangePassword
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmChangePassword))
        Dim Animation1 As Guna.UI2.AnimatorNS.Animation = New Guna.UI2.AnimatorNS.Animation()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtConfirmPwd = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNewPwd = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtOldPassword = New System.Windows.Forms.TextBox()
        Me.btnSave = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCansel = New DevExpress.XtraEditors.SimpleButton()
        Me.Chkshowpwd = New System.Windows.Forms.CheckBox()
        Me.Guna2Transition1 = New Guna.UI2.WinForms.Guna2Transition()
        Me.SuspendLayout()
        '
        'Label3
        '
        resources.ApplyResources(Me.Label3, "Label3")
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Transition1.SetDecoration(Me.Label3, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Name = "Label3"
        '
        'txtConfirmPwd
        '
        Me.txtConfirmPwd.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtConfirmPwd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtConfirmPwd.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Guna2Transition1.SetDecoration(Me.txtConfirmPwd, Guna.UI2.AnimatorNS.DecorationType.None)
        resources.ApplyResources(Me.txtConfirmPwd, "txtConfirmPwd")
        Me.txtConfirmPwd.ForeColor = System.Drawing.Color.Black
        Me.txtConfirmPwd.Name = "txtConfirmPwd"
        Me.txtConfirmPwd.UseSystemPasswordChar = True
        '
        'Label1
        '
        resources.ApplyResources(Me.Label1, "Label1")
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Transition1.SetDecoration(Me.Label1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Name = "Label1"
        '
        'txtNewPwd
        '
        Me.txtNewPwd.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtNewPwd.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtNewPwd.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Guna2Transition1.SetDecoration(Me.txtNewPwd, Guna.UI2.AnimatorNS.DecorationType.None)
        resources.ApplyResources(Me.txtNewPwd, "txtNewPwd")
        Me.txtNewPwd.ForeColor = System.Drawing.Color.Black
        Me.txtNewPwd.Name = "txtNewPwd"
        Me.txtNewPwd.UseSystemPasswordChar = True
        '
        'Label2
        '
        resources.ApplyResources(Me.Label2, "Label2")
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Transition1.SetDecoration(Me.Label2, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Name = "Label2"
        '
        'txtOldPassword
        '
        Me.txtOldPassword.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtOldPassword.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtOldPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.Guna2Transition1.SetDecoration(Me.txtOldPassword, Guna.UI2.AnimatorNS.DecorationType.None)
        resources.ApplyResources(Me.txtOldPassword, "txtOldPassword")
        Me.txtOldPassword.ForeColor = System.Drawing.Color.Black
        Me.txtOldPassword.Name = "txtOldPassword"
        Me.txtOldPassword.UseSystemPasswordChar = True
        '
        'btnSave
        '
        Me.btnSave.Appearance.Font = CType(resources.GetObject("btnSave.Appearance.Font"), System.Drawing.Font)
        Me.btnSave.Appearance.Options.UseFont = True
        Me.btnSave.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.Guna2Transition1.SetDecoration(Me.btnSave, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnSave.ImageOptions.Image = CType(resources.GetObject("btnSave.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSave.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        resources.ApplyResources(Me.btnSave, "btnSave")
        Me.btnSave.Name = "btnSave"
        '
        'btnCansel
        '
        Me.btnCansel.Appearance.Font = CType(resources.GetObject("btnCansel.Appearance.Font"), System.Drawing.Font)
        Me.btnCansel.Appearance.Options.UseFont = True
        Me.btnCansel.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003
        Me.Guna2Transition1.SetDecoration(Me.btnCansel, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnCansel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCansel.ImageOptions.Image = CType(resources.GetObject("btnCansel.ImageOptions.Image"), System.Drawing.Image)
        Me.btnCansel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        resources.ApplyResources(Me.btnCansel, "btnCansel")
        Me.btnCansel.Name = "btnCansel"
        '
        'Chkshowpwd
        '
        resources.ApplyResources(Me.Chkshowpwd, "Chkshowpwd")
        Me.Guna2Transition1.SetDecoration(Me.Chkshowpwd, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Chkshowpwd.Name = "Chkshowpwd"
        Me.Chkshowpwd.UseVisualStyleBackColor = False
        '
        'Guna2Transition1
        '
        Me.Guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.VertSlide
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
        'FrmChangePassword
        '
        resources.ApplyResources(Me, "$this")
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Chkshowpwd)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCansel)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtConfirmPwd)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtNewPwd)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtOldPassword)
        Me.Guna2Transition1.SetDecoration(Me, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmChangePassword"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents txtConfirmPwd As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNewPwd As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtOldPassword As TextBox
    Friend WithEvents btnSave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnCansel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Chkshowpwd As CheckBox
    Friend WithEvents Guna2Transition1 As Guna.UI2.WinForms.Guna2Transition
End Class
