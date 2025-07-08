Public Class EnterHost
    Friend contestants(5) As String
    Private Sub EnterHost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close the Opening Theme
        OpeningTheme.Close()

        'load Player Data
        Player1.Text = contestants(0)
        Player2.Text = contestants(1)
        Player3.Text = contestants(2)
        Player4.Text = contestants(3)
        Player5.Text = contestants(4)
    End Sub

    Private Sub StartRound1_Click(sender As Object, e As EventArgs) Handles StartRound1.Click
        'start Round 1
        InTheRed.Show()
    End Sub
End Class