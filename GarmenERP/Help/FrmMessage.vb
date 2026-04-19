Public Class FrmMessage
    Private Sub FrmMessage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.VertSlide  ' You can use different types like VertSlide, Fade, etc.
        Guna2Transition1.MaxAnimationTime = 500
        Guna2Transition1.ShowSync(Me)
        Threading.Thread.Sleep(10000)
        Me.Close()
    End Sub
End Class