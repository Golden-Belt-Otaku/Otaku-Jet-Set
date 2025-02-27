Public Class EnterHost
    Private Sub EnterHost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close the Opening Theme
        OpeningTheme.Close()
    End Sub

    Private Sub StartRound1_Click(sender As Object, e As EventArgs) Handles StartRound1.Click
        'start Round 1
        InTheRed.Show()
    End Sub
End Class