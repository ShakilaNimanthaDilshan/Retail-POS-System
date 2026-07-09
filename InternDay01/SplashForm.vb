Public Class SplashForm
    Private Sub SplashForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()

        ' Open Login Form
        Dim frm As New LoginForm()
        frm.Show()

        Me.Hide()
    End Sub


End Class