Public Class InTheRed
    Friend contestants(5) As String
    Dim currentQuestion As Integer = 0
    Dim player As Integer = 1
    Dim money As Integer = 25
    Dim currentPlayer As Integer = 0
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

                If count = 0 Then
                    'set player1 to green
                    Player1.BackColor = Color.Green
                    PlayerBoard.Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                    PlayerBoard.Player1.ForeColor = Color.White

                    'set current player
                    currentPlayer = 1
                End If

                'disable MasterButton
                MasterButton.Enabled = False

                'enable player buttons
                If Player1.Visible = True Then
                    Player1Button.Enabled = True
                End If
                If Player2.Visible = True Then
                    Player2Button.Enabled = True
                End If
                If Player3.Visible = True Then
                    Player3Button.Enabled = True
                End If
                If Player4.Visible = True Then
                    Player4Button.Enabled = True
                End If
                If Player5.Visible = True Then
                    Player5Button.Enabled = True
                End If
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

                'reset RoundClock to 180
                RoundClock.Text = "180"

                'reset QuestionsRemaining to 9
                QuestionsRemaining.Text = "9"

                'reset question value to the next round's first minute value
                If count = 1 Then
                    money = 50
                Else
                    money = 100
                End If
                QuestionValue.Text = money
            Case 5
                'check to see if there is a player in the red
                If playerinred = 1 Then
                    'put player1 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player1.Text
                    LowerBracketPlayOrPass.Player2YenScore.Text = Player1Score.Text

                    'hide the player
                    Player1.Visible = False
                ElseIf playerinred = 2 Then
                    'put player2 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player2.Text
                    LowerBracketPlayOrPass.Player2YenScore.Text = Player2Score.Text

                    'hide the player
                    Player2.Visible = False
                ElseIf playerinred = 3 Then
                    'put player3 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player3.Text
                    LowerBracketPlayOrPass.Player2YenScore.Text = Player3Score.Text

                    'hide the player
                    Player3.Visible = False
                ElseIf playerinred = 4 Then
                    'put player4 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player4.Text
                    LowerBracketPlayOrPass.Player2YenScore.Text = Player4Score.Text

                    'hide the player
                    Player4.Visible = False
                ElseIf playerinred = 5 Then
                    'put player5 in lower play or pass
                    LowerBracketPlayOrPass.Player2.Text = Player5.Text
                    LowerBracketPlayOrPass.Player2YenScore.Text = Player5Score.Text

                    'hide the player
                    Player5.Visible = False
                End If

                'put player not in red in upper play or pass
                If playerinred <> 1 And Player1.Visible = True Then
                    UpperBracketPlayOrPass.Player1.Text = Player1.Text
                    UpperBracketPlayOrPass.Player1YenScore.Text = Player1Score.Text
                End If

                If playerinred <> 2 And Player2.Visible = True Then
                    If Player1.Visible = False Then
                        UpperBracketPlayOrPass.Player1.Text = Player2.Text
                        UpperBracketPlayOrPass.Player1YenScore.Text = Player2Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player2.Text
                        UpperBracketPlayOrPass.Player2YenScore.Text = Player2Score.Text
                    End If
                End If

                If playerinred <> 3 And Player3.Visible = True Then
                    If Player1.Visible = False And Player2.Visible = False Then
                        UpperBracketPlayOrPass.Player1.Text = Player3.Text
                        UpperBracketPlayOrPass.Player1YenScore.Text = Player3Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player3.Text
                        UpperBracketPlayOrPass.Player2YenScore.Text = Player3Score.Text
                    End If
                End If

                If playerinred <> 4 And Player4.Visible = True Then
                    If Player1.Visible = False And Player2.Visible = False And Player3.Visible = False Then
                        UpperBracketPlayOrPass.Player1.Text = Player4.Text
                        UpperBracketPlayOrPass.Player1YenScore.Text = Player4Score.Text
                    Else
                        UpperBracketPlayOrPass.Player2.Text = Player4.Text
                        UpperBracketPlayOrPass.Player2YenScore.Text = Player4Score.Text
                    End If
                End If

                If playerinred <> 5 And Player5.Visible = True Then
                    UpperBracketPlayOrPass.Player2.Text = Player5.Text
                    UpperBracketPlayOrPass.Player2YenScore.Text = Player5Score.Text
                End If

                'open UpperBracketPlayOrPass
                UpperBracketPlayOrPass.Show()

                Exit Sub
        End Select

        'add one to count
        count = count + 1

        'update the PlayerBoard
        SyncBoard()
    End Sub

    Private Sub InTheRed_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Sub SyncBoard()
        'copy the clock, questions remaining, and question value to the PlayerBoard
        PlayerBoard.RoundClock.Text = RoundClock.Text
        PlayerBoard.QuestionsRemaining.Text = QuestionsRemaining.Text
        PlayerBoard.QuestionValue.Text = QuestionValue.Text
    End Sub

    Sub ClearOtherOrange(keep As Integer)
        'only one player can be answering, so undo any other player left in orange
        Dim names() As Control = {Player1, Player2, Player3, Player4, Player5}
        Dim boardNames() As Control = {PlayerBoard.Player1, PlayerBoard.Player2, PlayerBoard.Player3, PlayerBoard.Player4, PlayerBoard.Player5}
        Dim corrects() As Control = {Player1Correct, Player2Correct, Player3Correct, Player4Correct, Player5Correct}
        Dim incorrects() As Control = {Player1Incorrect, Player2Incorrect, Player3Incorrect, Player4Incorrect, Player5Incorrect}

        For i As Integer = 0 To 4
            If i + 1 <> keep AndAlso names(i).BackColor = Color.Orange Then
                If i + 1 = currentPlayer Then
                    'the player whose turn it is goes back to green
                    names(i).BackColor = Color.Green
                    boardNames(i).BackColor = Color.Green
                    names(i).ForeColor = Color.White
                    boardNames(i).ForeColor = Color.White
                Else
                    names(i).BackColor = Control.DefaultBackColor
                    boardNames(i).BackColor = Control.DefaultBackColor
                    names(i).ForeColor = Control.DefaultForeColor
                    boardNames(i).ForeColor = Control.DefaultForeColor
                End If

                corrects(i).Enabled = False
                incorrects(i).Enabled = False
            End If
        Next
    End Sub

    Private Sub Player1Button_Click(sender As Object, e As EventArgs) Handles Player1Button.Click
        ClearOtherOrange(1)

        'turn Player1 to orange
        Player1.BackColor = Color.Orange
        PlayerBoard.Player1.BackColor = Color.Orange

        'enable Player1Correct and Player1Incorrect
        Player1Correct.Enabled = True
        Player1Incorrect.Enabled = True
    End Sub

    Private Sub Player2Button_Click(sender As Object, e As EventArgs) Handles Player2Button.Click
        ClearOtherOrange(2)

        'turn Player2 to orange
        Player2.BackColor = Color.Orange
        PlayerBoard.Player2.BackColor = Color.Orange

        'enable Player2Correct and Player2Incorrect
        Player2Correct.Enabled = True
        Player2Incorrect.Enabled = True
    End Sub

    Private Sub Player3Button_Click(sender As Object, e As EventArgs) Handles Player3Button.Click
        ClearOtherOrange(3)

        'turn Player3 to orange
        Player3.BackColor = Color.Orange
        PlayerBoard.Player3.BackColor = Color.Orange

        'enable Player3Correct and Player3Incorrect
        Player3Correct.Enabled = True
        Player3Incorrect.Enabled = True
    End Sub

    Private Sub Player4Button_Click(sender As Object, e As EventArgs) Handles Player4Button.Click
        ClearOtherOrange(4)

        'turn Player4 to orange
        Player4.BackColor = Color.Orange
        PlayerBoard.Player4.BackColor = Color.Orange

        'enable Player4Correct and Player4Incorrect
        Player4Correct.Enabled = True
        Player4Incorrect.Enabled = True
    End Sub

    Private Sub Player5Button_Click(sender As Object, e As EventArgs) Handles Player5Button.Click
        ClearOtherOrange(5)

        'turn Player5 to orange
        Player5.BackColor = Color.Orange
        PlayerBoard.Player5.BackColor = Color.Orange

        'enable Player5Correct and Player5Incorrect
        Player5Correct.Enabled = True
        Player5Incorrect.Enabled = True
    End Sub

    Private Sub Player1Correct_Click(sender As Object, e As EventArgs) Handles Player1Correct.Click
        If Player1.BackColor = Color.Orange Then
            'reset Player1 backcolor to default
            Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        End If

        'add question value to Player1 score
        Player1Score.Text = CInt(Player1Score.Text) + money
        PlayerBoard.Player1Score.Text = Player1Score.Text

        'check to see if other players are in green for bad pass
        If Player2.BackColor = Color.Green Then
            'turn Player2 to red
            Player2.BackColor = Color.Red
            PlayerBoard.Player2.BackColor = Color.Red
            playerinred = 2

            If Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player3.BackColor = Color.Green Then
            'turn Player3 to red
            Player3.BackColor = Color.Red
            PlayerBoard.Player3.BackColor = Color.Red
            playerinred = 3

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player4.BackColor = Color.Green Then
            'turn Player4 to red
            Player4.BackColor = Color.Red
            PlayerBoard.Player4.BackColor = Color.Red
            playerinred = 4

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player5.BackColor = Color.Green Then
            'turn Player5 to red
            Player5.BackColor = Color.Red
            PlayerBoard.Player5.BackColor = Color.Red
            playerinred = 5

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        End If

        'disable Player1Correct and Player1Incorrect
        Player1Correct.Enabled = False
        Player1Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player2Correct_Click(sender As Object, e As EventArgs) Handles Player2Correct.Click
        If Player2.BackColor = Color.Orange Then
            'reset Player2 backcolor to default
            Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        End If

        'add question value to Player2 score
        Player2Score.Text = CInt(Player2Score.Text) + money
        PlayerBoard.Player2Score.Text = Player2Score.Text

        'check to see if other players are in green for bad pass
        If Player1.BackColor = Color.Green Then
            'turn Player1 to red
            Player1.BackColor = Color.Red
            PlayerBoard.Player1.BackColor = Color.Red
            playerinred = 1

            If Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player3.BackColor = Color.Green Then
            'turn Player3 to red
            Player3.BackColor = Color.Red
            PlayerBoard.Player3.BackColor = Color.Red
            playerinred = 3

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player4.BackColor = Color.Green Then
            'turn Player4 to red
            Player4.BackColor = Color.Red
            PlayerBoard.Player4.BackColor = Color.Red
            playerinred = 4

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player5.BackColor = Color.Green Then
            'turn Player5 to red
            Player5.BackColor = Color.Red
            PlayerBoard.Player5.BackColor = Color.Red
            playerinred = 5

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        End If

        'disable Player2Correct and Player2Incorrect
        Player2Correct.Enabled = False
        Player2Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player3Correct_Click(sender As Object, e As EventArgs) Handles Player3Correct.Click
        If Player3.BackColor = Color.Orange Then
            'reset Player3 backcolor to default
            Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        End If

        'add question value to Player3 score
        Player3Score.Text = CInt(Player3Score.Text) + money
        PlayerBoard.Player3Score.Text = Player3Score.Text

        'check to see if other players are in green for bad pass
        If Player1.BackColor = Color.Green Then
            'turn Player1 to red
            Player1.BackColor = Color.Red
            PlayerBoard.Player1.BackColor = Color.Red
            playerinred = 1

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player2.BackColor = Color.Green Then
            'turn Player2 to red
            Player2.BackColor = Color.Red
            PlayerBoard.Player2.BackColor = Color.Red
            playerinred = 2

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player4.BackColor = Color.Green Then
            'turn Player4 to red
            Player4.BackColor = Color.Red
            PlayerBoard.Player4.BackColor = Color.Red
            playerinred = 4

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player5.BackColor = Color.Green Then
            'turn Player5 to red
            Player5.BackColor = Color.Red
            PlayerBoard.Player5.BackColor = Color.Red
            playerinred = 5

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        End If

        'disable Player3Correct and Player3Incorrect
        Player3Correct.Enabled = False
        Player3Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player4Correct_Click(sender As Object, e As EventArgs) Handles Player4Correct.Click
        If Player4.BackColor = Color.Orange Then
            'reset Player4 backcolor to default
            Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        End If

        'add question value to Player4 score
        Player4Score.Text = CInt(Player4Score.Text) + money
        PlayerBoard.Player4Score.Text = Player4Score.Text

        'check to see if other players are in green for bad pass
        If Player1.BackColor = Color.Green Then
            'turn Player1 to red
            Player1.BackColor = Color.Red
            PlayerBoard.Player1.BackColor = Color.Red
            playerinred = 1

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player2.BackColor = Color.Green Then
            'turn Player2 to red
            Player2.BackColor = Color.Red
            PlayerBoard.Player2.BackColor = Color.Red
            playerinred = 2

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player3.BackColor = Color.Green Then
            'turn Player3 to red
            Player3.BackColor = Color.Red
            PlayerBoard.Player3.BackColor = Color.Red
            playerinred = 3

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player5.BackColor = Color.Red Then
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player5.BackColor = Color.Green Then
            'turn Player5 to red
            Player5.BackColor = Color.Red
            PlayerBoard.Player5.BackColor = Color.Red
            playerinred = 5

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            End If
        End If

        'disable Player4Correct and Player4Incorrect
        Player4Correct.Enabled = False
        Player4Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player5Correct_Click(sender As Object, e As EventArgs) Handles Player5Correct.Click
        If Player5.BackColor = Color.Orange Then
            'reset Player5 backcolor to default
            Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'add question value to Player5 score
        Player5Score.Text = CInt(Player5Score.Text) + money
        PlayerBoard.Player5Score.Text = Player5Score.Text

        'check to see if other players are in green for bad pass
        If Player1.BackColor = Color.Green Then
            'turn Player1 to red
            Player1.BackColor = Color.Red
            PlayerBoard.Player1.BackColor = Color.Red
            playerinred = 1

            If Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player2.BackColor = Color.Green Then
            'turn Player2 to red
            Player2.BackColor = Color.Red
            PlayerBoard.Player2.BackColor = Color.Red
            playerinred = 2

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player3.BackColor = Color.Green Then
            'turn Player3 to red
            Player3.BackColor = Color.Red
            PlayerBoard.Player3.BackColor = Color.Red
            playerinred = 3

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player4.BackColor = Color.Red Then
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
        ElseIf Player4.BackColor = Color.Green Then
            'turn Player4 to red
            Player4.BackColor = Color.Red
            PlayerBoard.Player4.BackColor = Color.Red
            playerinred = 4

            If Player1.BackColor = Color.Red Then
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            ElseIf Player2.BackColor = Color.Red Then
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            ElseIf Player3.BackColor = Color.Red Then
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            End If
        End If

        'disable Player5Correct and Player5Incorrect
        Player5Correct.Enabled = False
        Player5Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player1Incorrect_Click(sender As Object, e As EventArgs) Handles Player1Incorrect.Click
        'turn player1 to red
        Player1.BackColor = Color.Red
        Player1.ForeColor = Color.White
        PlayerBoard.Player1.BackColor = Color.Red
        PlayerBoard.Player1.ForeColor = Color.White
        playerinred = 1

        'reset other players backcolor if red
        If Player2.BackColor = Color.Red Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Red Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Red Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Red Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'reset other players backcolor if green
        If Player2.BackColor = Color.Green Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.green Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.green Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.green Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'disable Player1Correct and Player1Incorrect
        Player1Correct.Enabled = False
        Player1Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player2Incorrect_Click(sender As Object, e As EventArgs) Handles Player2Incorrect.Click
        'turn player2 to red
        Player2.BackColor = Color.Red
        Player2.ForeColor = Color.White
        PlayerBoard.Player2.BackColor = Color.Red
        PlayerBoard.Player2.ForeColor = Color.White
        playerinred = 2

        'reset other players backcolor if red
        If Player1.BackColor = Color.Red Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Red Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Red Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Red Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'reset other players backcolor if green
        If Player1.BackColor = Color.Green Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.green Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.green Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.green Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'disable Player2Correct and Player2Incorrect
        Player2Correct.Enabled = False
        Player2Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player3Incorrect_Click(sender As Object, e As EventArgs) Handles Player3Incorrect.Click
        'turn player3 to red
        Player3.BackColor = Color.Red
        Player3.ForeColor = Color.White
        PlayerBoard.Player3.BackColor = Color.Red
        PlayerBoard.Player3.ForeColor = Color.White
        playerinred = 3

        'reset other players backcolor if red
        If Player1.BackColor = Color.Red Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Red Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Red Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Red Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'reset other players backcolor if green
        If Player1.BackColor = Color.Green Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Green Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Green Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Green Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'disable Player3Correct and Player3Incorrect
        Player3Correct.Enabled = False
        Player3Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player4Incorrect_Click(sender As Object, e As EventArgs) Handles Player4Incorrect.Click
        'turn player4 to red
        Player4.BackColor = Color.Red
        Player4.ForeColor = Color.White
        PlayerBoard.Player4.BackColor = Color.Red
        PlayerBoard.Player4.ForeColor = Color.White
        playerinred = 4

        'reset other players backcolor if red
        If Player1.BackColor = Color.Red Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Red Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Red Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Red Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'reset other players backcolor if green
        If Player1.BackColor = Color.Green Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Green Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Green Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player5.BackColor = Color.Green Then
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If

        'disable Player4Correct and Player4Incorrect
        Player4Correct.Enabled = False
        Player4Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Private Sub Player5Incorrect_Click(sender As Object, e As EventArgs) Handles Player5Incorrect.Click
        'turn player5 to red
        Player5.BackColor = Color.Red
        Player5.ForeColor = Color.White
        PlayerBoard.Player5.BackColor = Color.Red
        PlayerBoard.Player5.ForeColor = Color.White
        playerinred = 5

        'reset other players backcolor if red
        If Player1.BackColor = Color.Red Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Red Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Red Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Red Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        End If

        'reset other players backcolor if green
        If Player1.BackColor = Color.Green Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf Player2.BackColor = Color.Green Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf Player3.BackColor = Color.Green Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf Player4.BackColor = Color.Green Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        End If

        'disable Player5Correct and Player5Incorrect
        Player5Correct.Enabled = False
        Player5Incorrect.Enabled = False

        'take one away from QuestionsRemaining
        QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

        'perform NextPlayer
        NextPlayer()
    End Sub

    Sub NextPlayer()
        'add one to current player
        currentPlayer = currentPlayer + 1

        If currentPlayer > 5 Then
            currentPlayer = 1
        End If

        'see who the next player is
        choiceMaker()

        If RoundClock.Text = 0 Then
            If count = 1 Then
                'reset value to round 2 first mintune value
                money = 50
            ElseIf count = 3 Then
                'reset value to round 3 first mintune value
                money = 100
            End If

            'set question value to money
            QuestionValue.Text = money

            'disable player buttons
            Player1Button.Enabled = False
            Player2Button.Enabled = False
            Player3Button.Enabled = False
            Player4Button.Enabled = False
            Player5Button.Enabled = False

            'update the PlayerBoard
            SyncBoard()

            Exit Sub
        End If

        'check to see if there is only one player left
        If QuestionsRemaining.Text = 0 Then
            'stop the clock
            Round.Stop()

            'enable MasterButton
            MasterButton.Enabled = True

            If count = 1 Then
                'reset value to round 2 first mintune value
                money = 50
            ElseIf count = 3 Then
                'reset value to round 3 first mintune value
                money = 100
            End If

            'set question value to money
            QuestionValue.Text = money

            'disable player buttons
            Player1Button.Enabled = False
            Player2Button.Enabled = False
            Player3Button.Enabled = False
            Player4Button.Enabled = False
            Player5Button.Enabled = False
        End If

        'update the PlayerBoard
        SyncBoard()
    End Sub

    Sub choiceMaker()
        Select Case currentPlayer
            Case 1
                'check if player is in red or hidden
                If Player1.BackColor = Color.Red Or Player1.Visible = False Then
                    'perform NextPlayer
                    NextPlayer()
                Else
                    'set player1 to green
                    Player1.BackColor = Color.Green
                    PlayerBoard.Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                    PlayerBoard.Player1.ForeColor = Color.White
                End If
            Case 2
                'check if player is in red or hidden
                If Player2.BackColor = Color.Red Or Player2.Visible = False Then
                    'perform NextPlayer
                    NextPlayer()
                Else
                    'set player2 to green
                    Player2.BackColor = Color.Green
                    PlayerBoard.Player2.BackColor = Color.Green
                    Player2.ForeColor = Color.White
                    PlayerBoard.Player2.ForeColor = Color.White
                End If
            Case 3
                'check if player is in red or hidden
                If Player3.BackColor = Color.Red Or Player3.Visible = False Then
                    'perform NextPlayer
                    NextPlayer()
                Else
                    'set player3 to green
                    Player3.BackColor = Color.Green
                    PlayerBoard.Player3.BackColor = Color.Green
                    Player3.ForeColor = Color.White
                    PlayerBoard.Player3.ForeColor = Color.White
                End If
            Case 4
                'check if player is in red or hidden
                If Player4.BackColor = Color.Red Or Player4.Visible = False Then
                    'perform NextPlayer
                    NextPlayer()
                Else
                    'set player4 to green
                    Player4.BackColor = Color.Green
                    PlayerBoard.Player4.BackColor = Color.Green
                    Player4.ForeColor = Color.White
                    PlayerBoard.Player4.ForeColor = Color.White
                End If
            Case 5
                'check if player is in red or hidden
                If Player5.BackColor = Color.Red Or Player5.Visible = False Then
                    'perform NextPlayer
                    NextPlayer()
                Else
                    'set player5 to green
                    Player5.BackColor = Color.Green
                    PlayerBoard.Player5.BackColor = Color.Green
                    Player5.ForeColor = Color.White
                    PlayerBoard.Player5.ForeColor = Color.White
                End If
        End Select
    End Sub

    Private Sub Round_Tick(sender As Object, e As EventArgs) Handles Round.Tick
        If RoundClock.Text = 0 Then
            'stop timer
            Round.Stop()

            'enable MasterButton
            MasterButton.Enabled = True
        Else
            'take one away from RoundClock
            RoundClock.Text = CInt(RoundClock.Text) - 1

            If RoundClock.Text = "120" Then
                Select Case count
                    Case 1
                        'set money to 50
                        money = 50
                    Case 3
                        'set money to 100
                        money = 100
                    Case 5
                        'set money to 200
                        money = 200
                End Select

                'set question value to money
                QuestionValue.Text = money
            ElseIf RoundClock.Text = "60" Then
                Select Case count
                    Case 1
                        'set money to 75
                        money = 75
                    Case 3
                        'set money to 150
                        money = 150
                    Case 5
                        'set money to 300
                        money = 300
                End Select

                'set question value to money
                QuestionValue.Text = money
            ElseIf RoundClock.Text = "0" Then
                'time is up, so stop timer
                Round.Stop()

                'enable MasterButton
                MasterButton.Enabled = True
            End If
        End If

        'update the PlayerBoard
        SyncBoard()
    End Sub
End Class