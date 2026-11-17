Public Class Welcome
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        'load Player Data
        PlayerLoader.ShowDialog()
    End Sub

    Private Sub PlayerLoader_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles PlayerLoader.FileOk
        'load Player Data, ignoring blank lines
        Dim players() As String

        Try
            players = IO.File.ReadAllLines(PlayerLoader.FileName).
                Select(Function(line) line.Trim()).
                Where(Function(line) line <> "").
                ToArray()
        Catch ex As Exception
            MessageBox.Show("The player file could not be read." & vbCrLf & ex.Message, "Otaku Jet Set", MessageBoxButtons.OK, MessageBoxIcon.Error)
            e.Cancel = True
            Exit Sub
        End Try

        If players.Length < 5 Then
            MessageBox.Show("The player file needs 5 player names, one per line. This file has " & players.Length & ".", "Otaku Jet Set", MessageBoxButtons.OK, MessageBoxIcon.Error)
            e.Cancel = True
            Exit Sub
        End If

        EnterHost.contestants = players
        InTheRed.contestants = players

        'show the Opening Theme
        OpeningTheme.Show()
        PlayerBoard.Show()
    End Sub
End Class
