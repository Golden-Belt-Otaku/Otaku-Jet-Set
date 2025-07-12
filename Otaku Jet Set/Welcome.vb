Public Class Welcome
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        'load Player Data
        PlayerLoader.ShowDialog()
    End Sub

    Private Sub PlayerLoader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles PlayerLoader.FileOk
        'load Player Data
        EnterHost.contestants = IO.File.ReadAllLines(PlayerLoader.FileName)
        InTheRed.contestants = IO.File.ReadAllLines(PlayerLoader.FileName)

        'load Round1
        AnswerLoader.ShowDialog()
    End Sub

    Private Sub AnswerLoader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles AnswerLoader.FileOk
        InTheRed.answer = IO.File.ReadAllLines(AnswerLoader.FileName)

        'show the Opening Theme
        OpeningTheme.Show()
        PlayerBoard.Show()
    End Sub
End Class
