Public Class InTheRed
    Friend contestants(5) As String
    Dim currentQuestion As Integer = 0
    Dim player As Integer = 1
    Dim currentPlayer As Integer = 1
    Dim playerinred As Integer = 0
    Dim playersingame As Integer = 5
    Dim currentRound As Integer = 1

    Private Sub InTheRed_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'hide PlayerBoard Logo
        PlayerBoard.Logo.Visible = False

        'load Player Data
        Player1.Text = EnterHost.Player1.Text
        Player2.Text = EnterHost.Player2.Text
        Player3.Text = EnterHost.Player3.Text
        Player4.Text = EnterHost.Player4.Text
        Player5.Text = EnterHost.Player5.Text

        'show In The Red Board
        PlayerBoard.QuestionsRemaining.Visible = True
        PlayerBoard.QuestionValue.Visible = True
        PlayerBoard.Player1Score.Visible = True
        PlayerBoard.Player2Score.Visible = True
        PlayerBoard.Player3Score.Visible = True
        PlayerBoard.Player4Score.Visible = True
        PlayerBoard.Player5Score.Visible = True
        PlayerBoard.Player1Yen.Visible = True
        PlayerBoard.Player2Yen.Visible = True
        PlayerBoard.Player3Yen.Visible = True
        PlayerBoard.Player4Yen.Visible = True
        PlayerBoard.Player5Yen.Visible = True
        PlayerBoard.QuestionValueYen.Visible = True
        PlayerBoard.RoundClock.Visible = True

        'set Player1 to green on PlayerBoard
        PlayerBoard.Player1.BackColor = Color.Green
        PlayerBoard.Player1.ForeColor = Color.White

        'close EnterHost
        EnterHost.Hide()
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click

    End Sub
End Class