Public Class InTheRed
    Friend answer(27) As String
    Friend contestants(5) As String
    Dim currentAnswer As Integer = 0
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
        PlayerBoard.Topic1.Visible = True
        PlayerBoard.Topic2.Visible = True
        PlayerBoard.Topic3.Visible = True
        PlayerBoard.Topic4.Visible = True
        PlayerBoard.Topic5.Visible = True
        PlayerBoard.Topic6.Visible = True
        PlayerBoard.Topic7.Visible = True
        PlayerBoard.Topic8.Visible = True
        PlayerBoard.Topic9.Visible = True

        'close EnterHost
        EnterHost.Hide()
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'check if round clock is running
        If Round.Enabled = True Then
            If currentRound = 1 Then
                'set Player1 to green on PlayerBoard
                PlayerBoard.Player1.BackColor = Color.Green
                PlayerBoard.Player1.ForeColor = Color.White
            End If
        Else
            If RoundClock.Text = 60 Then
                'start round clock
                Round.Start()
            Else
                If RoundClock.Text = 0 And currentRound < 2 Then
                    If Player1.BackColor = Color.Red Then
                        'hide Player1
                        Player1.Visible = False
                        Player1Score.Visible = False
                        Player1Yen.Visible = False
                        Player1Button.Visible = False
                        PlayerBoard.Player1.Visible = False
                        PlayerBoard.Player1Score.Visible = False
                        PlayerBoard.Player1Yen.Visible = False
                    ElseIf Player2.BackColor = Color.Red Then
                        'hide Player2
                        Player2.Visible = False
                        Player2Score.Visible = False
                        Player2Yen.Visible = False
                        Player2Button.Visible = False
                        PlayerBoard.Player2.Visible = False
                        PlayerBoard.Player2Score.Visible = False
                        PlayerBoard.Player2Yen.Visible = False
                    ElseIf Player3.BackColor = Color.Red Then
                        'hide Player3
                        Player3.Visible = False
                        Player3Score.Visible = False
                        Player3Yen.Visible = False
                        Player3Button.Visible = False
                        PlayerBoard.Player3.Visible = False
                        PlayerBoard.Player3Score.Visible = False
                        PlayerBoard.Player3Yen.Visible = False
                    ElseIf Player4.BackColor = Color.Red Then
                        'hide Player4
                        Player4.Visible = False
                        Player4Score.Visible = False
                        Player4Yen.Visible = False
                        Player4Button.Visible = False
                        PlayerBoard.Player4.Visible = False
                        PlayerBoard.Player4Score.Visible = False
                        PlayerBoard.Player4Yen.Visible = False
                    Else
                        'hide Player5
                        Player5.Visible = False
                        Player5Score.Visible = False
                        Player5Yen.Visible = False
                        Player5Button.Visible = False
                        PlayerBoard.Player5.Visible = False
                        PlayerBoard.Player5Score.Visible = False
                        PlayerBoard.Player5Yen.Visible = False
                    End If

                    'takeway one from playersingame
                    playersingame -= 1

                    'reset round clock
                    RoundClock.Text = 60
                    PlayerBoard.RoundClock.Text = RoundClock.Text

                    currentRound += 1

                    If currentRound = 2 Then
                        'add nine to questions remaining
                        QuestionsRemaining.Text = QuestionsRemaining.Text + 9
                        PlayerBoard.QuestionsRemaining.Text = QuestionsRemaining.Text

                        'reset playerinred
                        playerinred = 0
                    End If
                Else
                    If Player1.BackColor = Color.Red Then
                        'hide Player1
                        Player1.Visible = False
                        Player1Score.Visible = False
                        Player1Yen.Visible = False
                        Player1Button.Visible = False
                        PlayerBoard.Player1.Visible = False
                        PlayerBoard.Player1Score.Visible = False
                        PlayerBoard.Player1Yen.Visible = False
                    ElseIf Player2.BackColor = Color.Red Then
                        'hide Player2
                        Player2.Visible = False
                        Player2Score.Visible = False
                        Player2Yen.Visible = False
                        Player2Button.Visible = False
                        PlayerBoard.Player2.Visible = False
                        PlayerBoard.Player2Score.Visible = False
                        PlayerBoard.Player2Yen.Visible = False
                    ElseIf Player3.BackColor = Color.Red Then
                        'hide Player3
                        Player3.Visible = False
                        Player3Score.Visible = False
                        Player3Yen.Visible = False
                        Player3Button.Visible = False
                        PlayerBoard.Player3.Visible = False
                        PlayerBoard.Player3Score.Visible = False
                        PlayerBoard.Player3Yen.Visible = False
                    ElseIf Player4.BackColor = Color.Red Then
                        'hide Player4
                        Player4.Visible = False
                        Player4Score.Visible = False
                        Player4Yen.Visible = False
                        Player4Button.Visible = False
                        PlayerBoard.Player4.Visible = False
                        PlayerBoard.Player4Score.Visible = False
                        PlayerBoard.Player4Yen.Visible = False
                    Else
                        'hide Player5
                        Player5.Visible = False
                        Player5Score.Visible = False
                        Player5Yen.Visible = False
                        Player5Button.Visible = False
                        PlayerBoard.Player5.Visible = False
                        PlayerBoard.Player5Score.Visible = False
                        PlayerBoard.Player5Yen.Visible = False
                    End If

                    'put Player1 in the LowerBracketPlay
                    LowerBracketPlayOrPass.Player2.Text = InputBox("Enter Name that goes to Lower Bracket Play or Pass", "Lower Bracket Play or Pass")
                    LowerBracketPlayOrPass.Player2YenScore.Text = InputBox("Enter Yen Score", "Lower Bracket Play or Pass")

                    'transfer other players to UpperBracketPlayOrPass
                    UpperBracketPlayOrPass.Player1.Text = InputBox("Enter First Player Name that goes to Upper Bracket Play or Pass", "Upper Bracket Play or Pass")
                    UpperBracketPlayOrPass.Player1YenScore.Text = InputBox("Enter First Player Yen Score", "Upper Bracket Play or Pass")
                    UpperBracketPlayOrPass.Player2.Text = InputBox("Enter Second Player Name that goes to Upper Bracket Play or Pass", "Upper Bracket Play or Pass")
                    UpperBracketPlayOrPass.Player2YenScore.Text = InputBox("Enter Second Player Yen Score", "Upper Bracket Play or Pass")

                    'open UpperBracketPlayOrPass
                    UpperBracketPlayOrPass.Show()
                End If
            End If
        End If
    End Sub

    Private Sub Player1Button_Click(sender As Object, e As EventArgs) Handles Player1Button.Click
        If Player1.BackColor = Control.DefaultBackColor Then
            'Change Player1's background color to orange
            Player1.BackColor = Color.Orange
            PlayerBoard.Player1.BackColor = Color.Orange
        End If

        'set current player to 1
        currentPlayer = 1

        'add one to currentQuestion
        currentQuestion += 1

        Select Case currentQuestion
            Case 1
                currentAnswer = answer(0)
            Case 2
                currentAnswer = answer(1)
            Case 3
                currentAnswer = answer(2)
            Case 4
                currentAnswer = answer(3)
            Case 5
                currentAnswer = answer(4)
            Case 6
                currentAnswer = answer(5)
            Case 7
                currentAnswer = answer(6)
            Case 8
                currentAnswer = answer(7)
            Case 9
                currentAnswer = answer(8)
            Case 10
                currentAnswer = answer(9)
            Case 11
                currentAnswer = answer(10)
            Case 12
                currentAnswer = answer(11)
            Case 13
                currentAnswer = answer(12)
            Case 14
                currentAnswer = answer(13)
            Case 15
                currentAnswer = answer(14)
            Case 16
                currentAnswer = answer(15)
            Case 17
                currentAnswer = answer(16)
            Case 18
                currentAnswer = answer(17)
        End Select
    End Sub

    Private Sub Player2Button_Click(sender As Object, e As EventArgs) Handles Player2Button.Click
        If Player2.BackColor = Control.DefaultBackColor Then
            'Change Player2's background color to orange
            Player2.BackColor = Color.Orange
            PlayerBoard.Player2.BackColor = Color.Orange
        End If

        'set current player to 2
        currentPlayer = 2

        'add one to currentQuestion
        currentQuestion += 1

        Select Case currentQuestion
            Case 1
                currentAnswer = answer(0)
            Case 2
                currentAnswer = answer(1)
            Case 3
                currentAnswer = answer(2)
            Case 4
                currentAnswer = answer(3)
            Case 5
                currentAnswer = answer(4)
            Case 6
                currentAnswer = answer(5)
            Case 7
                currentAnswer = answer(6)
            Case 8
                currentAnswer = answer(7)
            Case 9
                currentAnswer = answer(8)
            Case 10
                currentAnswer = answer(9)
            Case 11
                currentAnswer = answer(10)
            Case 12
                currentAnswer = answer(11)
            Case 13
                currentAnswer = answer(12)
            Case 14
                currentAnswer = answer(13)
            Case 15
                currentAnswer = answer(14)
            Case 16
                currentAnswer = answer(15)
            Case 17
                currentAnswer = answer(16)
            Case 18
                currentAnswer = answer(17)
        End Select
    End Sub

    Private Sub Player3Button_Click(sender As Object, e As EventArgs) Handles Player3Button.Click
        If Player3.BackColor = Control.DefaultBackColor Then
            'Change Player3's background color to orange
            Player3.BackColor = Color.Orange
            PlayerBoard.Player3.BackColor = Color.Orange
        End If

        'set current player to 3
        currentPlayer = 3

        'add one to currentQuestion
        currentQuestion += 1

        Select Case currentQuestion
            Case 1
                currentAnswer = answer(0)
            Case 2
                currentAnswer = answer(1)
            Case 3
                currentAnswer = answer(2)
            Case 4
                currentAnswer = answer(3)
            Case 5
                currentAnswer = answer(4)
            Case 6
                currentAnswer = answer(5)
            Case 7
                currentAnswer = answer(6)
            Case 8
                currentAnswer = answer(7)
            Case 9
                currentAnswer = answer(8)
            Case 10
                currentAnswer = answer(9)
            Case 11
                currentAnswer = answer(10)
            Case 12
                currentAnswer = answer(11)
            Case 13
                currentAnswer = answer(12)
            Case 14
                currentAnswer = answer(13)
            Case 15
                currentAnswer = answer(14)
            Case 16
                currentAnswer = answer(15)
            Case 17
                currentAnswer = answer(16)
            Case 18
                currentAnswer = answer(17)
        End Select
    End Sub

    Private Sub Player4Button_Click(sender As Object, e As EventArgs) Handles Player4Button.Click
        If Player4.BackColor = Control.DefaultBackColor Then
            'Change Player4's background color to orange
            Player4.BackColor = Color.Orange
            PlayerBoard.Player4.BackColor = Color.Orange
        End If

        'set current player to 4
        currentPlayer = 4

        'add one to currentQuestion
        currentQuestion += 1

        Select Case currentQuestion
            Case 1
                currentAnswer = answer(0)
            Case 2
                currentAnswer = answer(1)
            Case 3
                currentAnswer = answer(2)
            Case 4
                currentAnswer = answer(3)
            Case 5
                currentAnswer = answer(4)
            Case 6
                currentAnswer = answer(5)
            Case 7
                currentAnswer = answer(6)
            Case 8
                currentAnswer = answer(7)
            Case 9
                currentAnswer = answer(8)
            Case 10
                currentAnswer = answer(9)
            Case 11
                currentAnswer = answer(10)
            Case 12
                currentAnswer = answer(11)
            Case 13
                currentAnswer = answer(12)
            Case 14
                currentAnswer = answer(13)
            Case 15
                currentAnswer = answer(14)
            Case 16
                currentAnswer = answer(15)
            Case 17
                currentAnswer = answer(16)
            Case 18
                currentAnswer = answer(17)
        End Select
    End Sub

    Private Sub Player5Button_Click(sender As Object, e As EventArgs) Handles Player5Button.Click
        If Player5.BackColor = Control.DefaultBackColor Then
            'Change Player5's background color to orange
            Player5.BackColor = Color.Orange
            PlayerBoard.Player5.BackColor = Color.Orange
        End If

        'set current player to 5
        currentPlayer = 5

        'add one to currentQuestion
        currentQuestion += 1

        Select Case currentQuestion
            Case 1
                currentAnswer = answer(0)
            Case 2
                currentAnswer = answer(1)
            Case 3
                currentAnswer = answer(2)
            Case 4
                currentAnswer = answer(3)
            Case 5
                currentAnswer = answer(4)
            Case 6
                currentAnswer = answer(5)
            Case 7
                currentAnswer = answer(6)
            Case 8
                currentAnswer = answer(7)
            Case 9
                currentAnswer = answer(8)
            Case 10
                currentAnswer = answer(9)
            Case 11
                currentAnswer = answer(10)
            Case 12
                currentAnswer = answer(11)
            Case 13
                currentAnswer = answer(12)
            Case 14
                currentAnswer = answer(13)
            Case 15
                currentAnswer = answer(14)
            Case 16
                currentAnswer = answer(15)
            Case 17
                currentAnswer = answer(16)
            Case 18
                currentAnswer = answer(17)
        End Select
    End Sub

    Private Sub Choice1_Click(sender As Object, e As EventArgs) Handles Choice1.Click
        If currentAnswer = 1 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice2_Click(sender As Object, e As EventArgs) Handles Choice2.Click
        If currentAnswer = 2 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice3_Click(sender As Object, e As EventArgs) Handles Choice3.Click
        If currentAnswer = 3 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice4_Click(sender As Object, e As EventArgs) Handles Choice4.Click
        If currentAnswer = 4 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice5_Click(sender As Object, e As EventArgs) Handles Choice5.Click
        If currentAnswer = 5 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice6_Click(sender As Object, e As EventArgs) Handles Choice6.Click
        If currentAnswer = 6 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice7_Click(sender As Object, e As EventArgs) Handles Choice7.Click
        If currentAnswer = 7 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice8_Click(sender As Object, e As EventArgs) Handles Choice8.Click
        If currentAnswer = 8 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Private Sub Choice9_Click(sender As Object, e As EventArgs) Handles Choice9.Click
        If currentAnswer = 9 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If

        'perform choices in PlayerBoard
        PlayerBoard.choices()
    End Sub

    Sub Correct()
        'increment the player's score
        If currentPlayer = 1 Then
            Player1Score.Text = CInt(Player1Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player1Score.Text = Player1Score.Text
        ElseIf currentplayer = 2 Then
            Player2Score.Text = CInt(Player2Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player2Score.Text = Player2Score.Text
        ElseIf currentplayer = 3 Then
            Player3Score.Text = CInt(Player3Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player3Score.Text = Player3Score.Text
        ElseIf currentplayer = 4 Then
            Player4Score.Text = CInt(Player4Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player4Score.Text = Player4Score.Text
        ElseIf currentplayer = 5 Then
            Player5Score.Text = CInt(Player5Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player5Score.Text = Player5Score.Text
        End If

        If currentPlayer <> player Then
            'set playerinred to player
            playerinred = player

            'bad pass
            BadPass()
        Else
            'greenplayer
            GreenPlayer()
        End If

        If player = 5 Then
            player = 1
        Else
            player += 1
        End If

        currentPlayer = player

        Select Case player
            Case 1
                If Player1.BackColor = Color.Red Or Player1.Visible = False Then
                    If Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    End If
                Else
                    Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                    PlayerBoard.Player1.BackColor = Color.Green
                    PlayerBoard.Player1.ForeColor = Color.White
                End If
            Case 2
                If Player2.BackColor = Color.Red Or Player2.Visible = False Then
                    If Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    End If
                Else
                    Player2.BackColor = Color.Green
                    Player2.ForeColor = Color.White
                    PlayerBoard.Player2.BackColor = Color.Green
                    PlayerBoard.Player2.ForeColor = Color.White
                End If
            Case 3
                If Player3.BackColor = Color.Red Or Player3.Visible = False Then
                    If Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    End If
                Else
                    Player3.BackColor = Color.Green
                    Player3.ForeColor = Color.White
                    PlayerBoard.Player3.BackColor = Color.Green
                    PlayerBoard.Player3.ForeColor = Color.White
                End If
            Case 4
                If Player4.BackColor = Color.Red Or Player4.Visible = False Then
                    If Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    End If
                Else
                    Player4.BackColor = Color.Green
                    Player4.ForeColor = Color.White
                    PlayerBoard.Player4.BackColor = Color.Green
                    PlayerBoard.Player4.ForeColor = Color.White
                End If
            Case 5
                If Player5.BackColor = Color.Red Or Player5.Visible = False Then
                    If Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    End If
                Else
                    Player5.BackColor = Color.Green
                    Player5.ForeColor = Color.White
                    PlayerBoard.Player5.BackColor = Color.Green
                    PlayerBoard.Player5.ForeColor = Color.White
                End If
        End Select

        currentPlayer = player

        If currentQuestion = 9 Then
            Round.Stop()

            'set RoundClock to zero
            RoundClock.Text = "0"

            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        Else
            'take one away from the QuestionsRemaining
            QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1
            PlayerBoard.QuestionsRemaining.Text = QuestionsRemaining.Text
        End If

    End Sub

    Sub Incorrect()
        If currentPlayer = 1 Then
            'set player in red to 1
            playerinred = 1

            Player1.BackColor = Color.Red
            Player1.ForeColor = Color.White
            PlayerBoard.Player1.BackColor = Color.Red
            PlayerBoard.Player1.ForeColor = Color.White

            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        ElseIf currentPlayer = 2 Then
            'set player in red to 2
            playerinred = 2

            Player2.BackColor = Color.Red
            Player2.ForeColor = Color.White
            PlayerBoard.Player2.BackColor = Color.Red
            PlayerBoard.Player2.ForeColor = Color.White

            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        ElseIf currentPlayer = 3 Then
            'set player in red to 3
            playerinred = 3

            Player3.BackColor = Color.Red
            Player3.ForeColor = Color.White
            PlayerBoard.Player3.BackColor = Color.Red
            PlayerBoard.Player3.ForeColor = Color.White

            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        ElseIf currentPlayer = 4 Then
            'set player in red to 4
            playerinred = 4

            Player4.BackColor = Color.Red
            Player4.ForeColor = Color.White
            PlayerBoard.Player4.BackColor = Color.Red
            PlayerBoard.Player4.ForeColor = Color.White

            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        ElseIf currentPlayer = 5 Then
            'set player in red to 5
            playerinred = 5

            Player5.BackColor = Color.Red
            Player5.ForeColor = Color.White
            PlayerBoard.Player5.BackColor = Color.Red
            PlayerBoard.Player5.ForeColor = Color.White

            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        End If

        If player = 5 Then
            player = 1
        Else
            player += 1
        End If

        Select Case player
            Case 1
                If Player1.Visible = False Or Player1.BackColor = Color.Red Then
                    If Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    End If
                Else
                    Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                    PlayerBoard.Player1.BackColor = Color.Green
                    PlayerBoard.Player1.ForeColor = Color.White
                End If
            Case 2
                If Player2.Visible = False Or Player2.BackColor = Color.Red Then
                    If Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    End If
                Else
                    Player2.BackColor = Color.Green
                    Player2.ForeColor = Color.White
                    PlayerBoard.Player2.BackColor = Color.Green
                    PlayerBoard.Player2.ForeColor = Color.White
                End If
            Case 3
                If Player3.Visible = False Or Player3.BackColor = Color.Red Then
                    If Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                        PlayerBoard.Player4.BackColor = Color.Green
                        PlayerBoard.Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    End If
                Else
                    Player3.BackColor = Color.Green
                    Player3.ForeColor = Color.White
                    PlayerBoard.Player3.BackColor = Color.Green
                    PlayerBoard.Player3.ForeColor = Color.White
                End If
            Case 4
                If Player4.Visible = False Or Player4.BackColor = Color.Red Then
                    If Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                        PlayerBoard.Player5.BackColor = Color.Green
                        PlayerBoard.Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    End If
                Else
                    Player4.BackColor = Color.Green
                    Player4.ForeColor = Color.White
                    PlayerBoard.Player4.BackColor = Color.Green
                    PlayerBoard.Player4.ForeColor = Color.White
                End If
            Case 5
                If Player5.Visible = False Or Player5.BackColor = Color.Red Then
                    If Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                        PlayerBoard.Player1.BackColor = Color.Green
                        PlayerBoard.Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                        PlayerBoard.Player2.BackColor = Color.Green
                        PlayerBoard.Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                        PlayerBoard.Player3.BackColor = Color.Green
                        PlayerBoard.Player3.ForeColor = Color.White
                    End If
                Else
                    Player5.BackColor = Color.Green
                    Player5.ForeColor = Color.White
                    PlayerBoard.Player5.BackColor = Color.Green
                    PlayerBoard.Player5.ForeColor = Color.White
                End If
        End Select

        currentPlayer = player


        If currentQuestion = 9 Then
            Round.Stop()

            'set RoundClock to zero
            RoundClock.Text = "0"

            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        Else
            'take one away from the QuestionsRemaining
            QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1
            PlayerBoard.QuestionsRemaining.Text = QuestionsRemaining.Text
        End If
    End Sub

    Private Sub Round_Tick(sender As Object, e As EventArgs) Handles Round.Tick
        If RoundClock.Text > 0 Then
            'take away one second
            RoundClock.Text = CInt(RoundClock.Text) - 1
        Else
            'stop the roundClock
            Round.Stop()
        End If

        'set the roundclock on playerboard
        PlayerBoard.RoundClock.Text = RoundClock.Text

        If RoundClock.Text >= 40 Then
            Select Case currentRound
                Case 1
                    'set the QuestionValue to 25
                    QuestionValue.Text = "25"
                Case 2
                    'set the QuestionValue to 50
                    QuestionValue.Text = "50"
                Case 3
                    'set the QuestionValue to 100
                    QuestionValue.Text = "100"
            End Select
        ElseIf RoundClock.Text >= 20 Then
            Select Case currentRound
                Case 1
                    'set the QuestionValue to 50
                    QuestionValue.Text = "50"
                Case 2
                    'set the QuestionValue to 100
                    QuestionValue.Text = "100"
                Case 3
                    'set the QuestionValue to 200
                    QuestionValue.Text = "200"
            End Select
        Else
            Select Case currentRound
                Case 1
                    'set the QuestionValue to 75
                    QuestionValue.Text = "75"
                Case 2
                    'set the QuestionValue to 150
                    QuestionValue.Text = "150"
                Case 3
                    'set the QuestionValue to 300
                    QuestionValue.Text = "300"
            End Select
        End If

        PlayerBoard.QuestionValue.Text = QuestionValue.Text
    End Sub

    Sub GreenPlayer()
        If player = 1 Then
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
        ElseIf player = 2 Then
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
        ElseIf player = 3 Then
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
        ElseIf player = 4 Then
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
        Else
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
        End If
    End Sub

    Sub BadPass()
        If Player1.BackColor = Color.Orange Then
            If player = 1 Then
                Player1.BackColor = Color.Green
                Player1.ForeColor = Color.White
                PlayerBoard.Player1.BackColor = Color.Green
                PlayerBoard.Player1.ForeColor = Color.White
            Else
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
            End If

            Select Case playerinred
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player2.BackColor = Color.Orange Then
            If player = 2 Then
                Player2.BackColor = Color.Green
                Player2.ForeColor = Color.White
                PlayerBoard.Player2.BackColor = Color.Green
                PlayerBoard.Player2.ForeColor = Color.White
            Else
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
            End If
            Select Case playerinred
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player3.BackColor = Color.Orange Then
            If player = 3 Then
                Player3.BackColor = Color.Green
                Player3.ForeColor = Color.White
                PlayerBoard.Player3.BackColor = Color.Green
                PlayerBoard.Player3.ForeColor = Color.White
            Else
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            End If
            Select Case playerinred
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player4.BackColor = Color.Orange Then
            If player = 4 Then
                Player4.BackColor = Color.Green
                Player4.ForeColor = Color.White
                PlayerBoard.Player4.BackColor = Color.Green
                PlayerBoard.Player4.ForeColor = Color.White
            Else
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End If
            Select Case playerinred
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            End Select
        Else
            If player = 5 Then
                Player5.BackColor = Color.Green
                Player5.ForeColor = Color.White
                PlayerBoard.Player5.BackColor = Color.Green
                PlayerBoard.Player5.ForeColor = Color.White
            Else
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
                PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End If
            Select Case playerinred
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
            End Select
        End If
    End Sub

    Private Sub Reset_Click(sender As Object, e As EventArgs) Handles Reset.Click
        If Reset.Text = "reset" Then
            'stop the clock
            Round.Stop()

            Reset.Text = "resume"
        Else
            'resume the clock
            Round.Start()

            Reset.Text = "reset"
        End If
    End Sub

    Private Sub Player1_Click(sender As Object, e As EventArgs) Handles Player1.Click
        If Player1.BackColor = Color.Red Then
            'reset to control default
            Player1.BackColor = Control.DefaultBackColor
            Player1.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player1.BackColor = Control.DefaultBackColor
            PlayerBoard.Player1.ForeColor = Control.DefaultForeColor

            'set playerinred to zero
            playerinred = 0
        Else
            Player1.BackColor = Color.Red
            Player1.ForeColor = Color.White
            PlayerBoard.Player1.BackColor = Color.Red
            PlayerBoard.Player1.ForeColor = Color.White

            'set playerinred to one
            playerinred = 1
        End If
    End Sub

    Private Sub Player2_Click(sender As Object, e As EventArgs) Handles Player2.Click
        If Player2.BackColor = Color.Red Then
            'reset to control default
            Player2.BackColor = Control.DefaultBackColor
            Player2.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player2.BackColor = Control.DefaultBackColor
            PlayerBoard.Player2.ForeColor = Control.DefaultForeColor

            'set playerinred to zero
            playerinred = 0
        Else
            Player2.BackColor = Color.Red
            Player2.ForeColor = Color.White
            PlayerBoard.Player2.BackColor = Color.Red
            PlayerBoard.Player2.ForeColor = Color.White

            'set playerinred to two
            playerinred = 2
        End If
    End Sub

    Private Sub Player3_Click(sender As Object, e As EventArgs) Handles Player3.Click
        If Player3.BackColor = Color.Red Then
            'reset to control default
            Player3.BackColor = Control.DefaultBackColor
            Player3.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player3.BackColor = Control.DefaultBackColor
            PlayerBoard.Player3.ForeColor = Control.DefaultForeColor

            'set playerinred to zero
            playerinred = 0
        Else
            Player3.BackColor = Color.Red
            Player3.ForeColor = Color.White
            PlayerBoard.Player3.BackColor = Color.Red
            PlayerBoard.Player3.ForeColor = Color.White

            'set playerinred to three
            playerinred = 3
        End If
    End Sub

    Private Sub Player4_Click(sender As Object, e As EventArgs) Handles Player4.Click
        If Player4.BackColor = Color.Red Then
            'reset to control default
            Player4.BackColor = Control.DefaultBackColor
            Player4.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player4.BackColor = Control.DefaultBackColor
            PlayerBoard.Player4.ForeColor = Control.DefaultForeColor

            'set playerinred to zero
            playerinred = 0
        Else
            Player4.BackColor = Color.Red
            Player4.ForeColor = Color.White
            PlayerBoard.Player4.BackColor = Color.Red
            PlayerBoard.Player4.ForeColor = Color.White

            'set playerinred to four
            playerinred = 4
        End If
    End Sub

    Private Sub Player5_Click(sender As Object, e As EventArgs) Handles Player5.Click
        If Player5.BackColor = Color.Red Then
            'reset to control default
            Player5.BackColor = Control.DefaultBackColor
            Player5.ForeColor = Control.DefaultForeColor
            PlayerBoard.Player5.BackColor = Control.DefaultBackColor
            PlayerBoard.Player5.ForeColor = Control.DefaultForeColor

            'set playerinred to zero
            playerinred = 0
        Else
            Player5.BackColor = Color.Red
            Player5.ForeColor = Color.White
            PlayerBoard.Player5.BackColor = Color.Red
            PlayerBoard.Player5.ForeColor = Color.White

            'set playerinred to five
            playerinred = 5
        End If
    End Sub

    Private Sub Player1Score_Click(sender As Object, e As EventArgs) Handles Player1Score.Click
        'correct score
        Player1Score.Text = InputBox("Enter the new score for Player 1:", "Update Score", Player1Score.Text)
    End Sub

    Private Sub Player2Score_Click(sender As Object, e As EventArgs) Handles Player2Score.Click
        'correct score
        Player2Score.Text = InputBox("Enter the new score for Player 2:", "Update Score", Player2Score.Text)
    End Sub

    Private Sub Player3Score_Click(sender As Object, e As EventArgs) Handles Player3Score.Click
        'correct score
        Player3Score.Text = InputBox("Enter the new score for Player 3:", "Update Score", Player3Score.Text)
    End Sub

    Private Sub Player4Score_Click(sender As Object, e As EventArgs) Handles Player4Score.Click
        'correct score
        Player4Score.Text = InputBox("Enter the new score for Player 4:", "Update Score", Player4Score.Text)
    End Sub

    Private Sub Player5Score_Click(sender As Object, e As EventArgs) Handles Player5Score.Click
        'correct score
        Player5Score.Text = InputBox("Enter the new score for Player 5:", "Update Score", Player5Score.Text)
    End Sub
End Class