Public Class InTheRed
    Friend contestants(5) As String
    Dim currentQuestion As Integer = 0
    Dim player As Integer = 1
    Dim currentPlayer As Integer = 1
    Dim playerinred As Integer = 0
    Dim playersingame As Integer = 5
    Dim currentRound As Integer = 1
    Dim count As Integer = 0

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
        Select Case count
            Case 0, 2, 4
                'start timer
                Round.Start()
            Case 1, 3
                'check to see if player is in the red
                If playerinred = 1 Then
                    'eliminate player
                    Player1.Visible = False
                    PlayerBoard.Player1.Visible = False
                    Player1Yen.Visible = False
                    PlayerBoard.Player1Yen.Visible = False
                    Player1Score.Visible = False
                    PlayerBoard.Player1Score.Visible = False
                    Player1Button.Enabled = False
                    Player1Correct.Enabled = False
                    Player1Incorrect.Enabled = False
                    playersingame = playersingame - 1
                    playerinred = 0
                ElseIf playerinred = 2 Then
                    'eliminate player
                    Player2.Visible = False
                    PlayerBoard.Player2.Visible = False
                    Player2Yen.Visible = False
                    PlayerBoard.Player2Yen.Visible = False
                    Player2Score.Visible = False
                    PlayerBoard.Player2Score.Visible = False
                    Player2Button.Enabled = False
                    Player2Correct.Enabled = False
                    Player2Incorrect.Enabled = False
                    playersingame = playersingame - 1
                    playerinred = 0
                ElseIf playerinred = 3 Then
                    'eliminate player
                    Player3.Visible = False
                    PlayerBoard.Player3.Visible = False
                    Player3Yen.Visible = False
                    PlayerBoard.Player3Yen.Visible = False
                    Player3Score.Visible = False
                    PlayerBoard.Player3Score.Visible = False
                    Player3Button.Enabled = False
                    Player3Correct.Enabled = False
                    Player3Incorrect.Enabled = False
                    playersingame = playersingame - 1
                    playerinred = 0
                ElseIf playerinred = 4 Then
                    'eliminate player
                    Player4.Visible = False
                    PlayerBoard.Player4.Visible = False
                    Player4Yen.Visible = False
                    PlayerBoard.Player4Yen.Visible = False
                    Player4Score.Visible = False
                    PlayerBoard.Player4Score.Visible = False
                    Player4Button.Enabled = False
                    Player4Correct.Enabled = False
                    Player4Incorrect.Enabled = False
                    playersingame = playersingame - 1
                    playerinred = 0
                ElseIf playerinred = 5 Then
                    'eliminate player
                    Player5.Visible = False
                    PlayerBoard.Player5.Visible = False
                    Player5Yen.Visible = False
                    PlayerBoard.Player5Yen.Visible = False
                    Player5Score.Visible = False
                    PlayerBoard.Player5Score.Visible = False
                    Player5Button.Enabled = False
                    Player5Correct.Enabled = False
                    Player5Incorrect.Enabled = False
                    playersingame = playersingame - 1
                    playerinred = 0
                End If
            Case 5
                'check to see if there is a player in the red
                If playerinred = 1 Then
                    'put player1 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player1.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player1Score.Text
                ElseIf playerinred = 2 Then
                    'put player2 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player2.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                ElseIf playerinred = 3 Then
                    'put player3 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player3.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                ElseIf playerinred = 4 Then
                    'put player4 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player4.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                ElseIf playerinred = 5 Then
                    'put player5 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player5.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                End If

                'put player not in red in upper play or pass
                If playerinred <> 1 And Player1.Visible = True Then
                    If (Player1Score.Text > Player2Score.Text) Or (Player1Score.Text > Player3Score.Text) Or (Player1Score.Text > Player4Score.Text) Or (Player1Score.Text > Player5Score.Text) Then
                        UpperBracketPlayOrPass.Player1.Text = Player1.Text
                        UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player1.Text
                        UpperBracketPlayOrPass.Player2Score.Text = Player1Score.Text
                    End If
                End If

                If playerinred <> 2 And Player2.Visible = True Then
                    If (Player2Score.Text > Player1Score.Text) Or (Player2Score.Text > Player3Score.Text) Or (Player2Score.Text > Player4Score.Text) Or (Player2Score.Text > Player5Score.Text) Then
                        UpperBracketPlayOrPass.Player1.Text = Player2.Text
                        UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player2.Text
                        UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                    End If
                End If

                If playerinred <> 3 And Player3.Visible = True Then
                    If (Player3Score.Text > Player1Score.Text) Or (Player3Score.Text > Player2Score.Text) Or (Player3Score.Text > Player4Score.Text) Or (Player3Score.Text > Player5Score.Text) Then
                        UpperBracketPlayOrPass.Player1.Text = Player3.Text
                        UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player3.Text
                        UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                    End If
                End If

                If playerinred <> 4 And Player4.Visible = True Then
                    If (Player4Score.Text > Player1Score.Text) Or (Player4Score.Text > Player2Score.Text) Or (Player4Score.Text > Player3Score.Text) Or (Player4Score.Text > Player5Score.Text) Then
                        UpperBracketPlayOrPass.Player1.Text = Player4.Text
                        UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player4.Text
                        UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                    End If
                End If

                If playerinred <> 5 And Player5.Visible = True Then
                    If (Player5Score.Text > Player1Score.Text) Or (Player5Score.Text > Player2Score.Text) Or (Player5Score.Text > Player3Score.Text) Or (Player5Score.Text > Player4Score.Text) Then
                        UpperBracketPlayOrPass.Player1.Text = Player5.Text
                        UpperBracketPlayOrPass.Player1Score.Text = Player5Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player5.Text
                        UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                    End If
                End If

                'open UpperBracketPlayOrPass
                UpperBracketPlayOrPass.Show()
        End Select
    End Sub
End Class