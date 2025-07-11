Public Class Welcome
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        'load Player Data
        PlayerLoader.ShowDialog()
    End Sub

    Private Sub PlayerLoader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles PlayerLoader.FileOk
        'load Player Data
        EnterHost.contestants = IO.File.ReadAllLines(PlayerLoader.FileName)

        'load Round1
        Round1Loader.ShowDialog()
    End Sub

    Private Sub Round1Loader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Round1Loader.FileOk
        InTheRed.round1Answer = IO.File.ReadAllLines(Round1Loader.FileName)

        'load Round2
        Round2Loader.ShowDialog()
    End Sub

    Private Sub Round2Loader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Round2Loader.FileOk
        InTheRed.round2Answer = IO.File.ReadAllLines(Round2Loader.FileName)

        'load Round3
        Round3Loader.ShowDialog()
    End Sub

    Private Sub Round3Loader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Round3Loader.FileOk
        InTheRed.round3Answer = IO.File.ReadAllLines(Round3Loader.FileName)

        'show the Opening Theme
        OpeningTheme.Show()
        PlayerBoard.Show()
    End Sub
End Class
