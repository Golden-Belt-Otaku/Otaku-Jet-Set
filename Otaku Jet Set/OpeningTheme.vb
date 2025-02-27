Public Class OpeningTheme
    Private Sub OpeningTheme_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'hide welcome form
        Welcome.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'play opening theme
        'openingtheme

        'show Enter Host
        EnterHost.Show()
    End Sub
End Class