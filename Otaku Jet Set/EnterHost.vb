Public Class EnterHost
    Friend contestants(5) As String
    Private Sub EnterHost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'hide the Opening Theme
        OpeningTheme.Hide()

        'load Player Data
        Player1.Text = contestants(0)
        Player2.Text = contestants(1)
        Player3.Text = contestants(2)
        Player4.Text = contestants(3)
        Player5.Text = contestants(4)
        PlayerBoard.Player1.Text = Player1.Text
        PlayerBoard.Player2.Text = Player2.Text
        PlayerBoard.Player3.Text = Player3.Text
        PlayerBoard.Player4.Text = Player4.Text
        PlayerBoard.Player5.Text = Player5.Text

        'show PlayerBoard Names
        PlayerBoard.Player1.Visible = True
        PlayerBoard.Player2.Visible = True
        PlayerBoard.Player3.Visible = True
        PlayerBoard.Player4.Visible = True
        PlayerBoard.Player5.Visible = True
    End Sub

    Private Sub EnterHost_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Sub StartRound1_Click(sender As Object, e As EventArgs) Handles StartRound1.Click
        'start Round 1
        InTheRed.Show()

        'hide the Enter Host form
        Me.Hide()
    End Sub
End Class