Public Class InTheRed
    Friend contestants(5) As String
    Dim scores(3) As Integer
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
                If Player1.Visible = True Then
                    'add score to array
                    scores(0) = Player1Score.Text
                End If

                If Player2.Visible = True Then
                    If Player1.Visible = False Then
                        'add score to array
                        scores(0) = Player2Score.Text
                    Else
                        'add score to array
                        scores(1) = Player2Score.Text
                    End If
                End If

                If Player3.Visible = True Then
                    If Player2.Visible = False And Player1.Visible = False Then
                        'add score to array
                        scores(0) = Player3Score.Text
                    ElseIf Player1.Visible = True And Player2.Visible = False Then
                        'add score to array
                        scores(1) = Player3Score.Text
                    Else
                        'add score to array
                        scores(2) = Player3Score.Text
                    End If
                End If

                If Player4.Visible = True Then
                    If Player2.Visible = False And Player3.Visible = False Then
                        'add score to array
                        scores(1) = Player4Score.Text
                    Else
                        'add score to array
                        scores(2) = Player4Score.Text
                    End If
                End If

                If Player5.Visible = True Then
                    'add score to array
                    scores(2) = Player5Score.Text
                End If

                'check to see if there is a player in the red
                If playerinred = 1 Then
                    'transfer player to lower bracket
                    LowerBracketPlayOrPass.Player2.Text = Player1.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player1Score.Text

                    'check the score of the remaining players
                    If scores(1) > scores(2) Then
                        'transfer player to upper bracket player 1
                        If Player2.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player2.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                        ElseIf Player3.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player3.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player3.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player3.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player3.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                        ElseIf Player4.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player4.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    Else
                        'transfer player to upper bracket player 1
                        If Player3.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player3.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                        ElseIf Player4.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player5.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player5Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player2.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player2.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player2.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                        ElseIf Player3.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player3.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player3.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        End If
                    End If
                ElseIf playerinred = 2 Then
                    'transfer player to lower bracket
                    LowerBracketPlayOrPass.Player2.Text = Player2.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player2Score.Text

                    'check the score of the remaining players
                    If scores(0) > scores(2) Then
                        'transfer player to upper bracket player 1
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        ElseIf Player3.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player3.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player3.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player3.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player3.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                        ElseIf Player4.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player4.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    Else
                        'transfer player to upper bracket player 1
                        If Player3.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player3.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                        ElseIf Player4.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player5.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player5Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player1.Visible = True And UpperBracketPlayOrPass.Player1.Text <> player Then
                            UpperBracketPlayOrPass.Player2.Text = Player1.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player1Score.Text
                        ElseIf Player3.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player3.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player3.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        End If
                    End If
                ElseIf playerinred = 3 Then
                    'transfer player to lower bracket
                    LowerBracketPlayOrPass.Player2.Text = Player3.Text
                    LowerBracketPlayOrPass.Player2Score.Text = Player3Score.Text

                    'check the score of the remaining players
                    If scores(0) > scores(1) Then
                        'transfer player to upper bracket player 1
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player2.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player4.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player4.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    ElseIf scores(1) > scores(0) Then
                        'transfer player to upper bracket player 1
                        If Player2.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player2.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        End If
                        'transfer player to upper bracket player 2
                        If Player4.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player4.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    ElseIf scores(1) > scores(2) Then
                        If Player2.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player2.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player4.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player4.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    Else
                        'transfer player to upper bracket player 1
                        If Player4.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player4.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                        Else
                            UpperBracketPlayOrPass.Player1.Text = Player5.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player5Score.Text
                        End If

                        'transfer player to upper bracket player 2
                        If Player1.Visible = True And UpperBracketPlayOrPass.Player1.Text <> player Then
                            UpperBracketPlayOrPass.Player2.Text = Player1.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player1Score.Text
                        ElseIf Player2.Visible = True And UpperBracketPlayOrPass.Player1.Text <> Player2.Text Then
                            UpperBracketPlayOrPass.Player2.Text = Player2.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                        Else
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    End If
                ElseIf playerinred = 4 Then
                End If
        End Select
    End Sub
End Class