Public Class OpeningTheme
    Private Sub OpeningTheme_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'hide welcome form
        Welcome.Hide()
    End Sub

    Private Sub OpeningTheme_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'play opening theme
        My.Computer.Audio.Play(My.Resources.Otaku_Jet_Set_Theme, AudioPlayMode.Background)

        'show Enter Host
        EnterHost.Show()
    End Sub
End Class