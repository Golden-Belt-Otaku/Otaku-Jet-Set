Public Class InTheRed
    Dim answer(9) As Integer
    Friend round1Answer(9) As String
    Friend round2Answer(9) As String
    Friend round3Answer(9) As String
    Dim currentAnswer As Integer = 0
    Dim currentQuestion As Integer = 0
    Dim player As Integer = 1
    Dim currentRound As Integer = 1

    Private Sub InTheRed_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close EnterHost
        EnterHost.Close()

        'load Player Data
        Player1.Text = EnterHost.Player1.Text
        Player2.Text = EnterHost.Player2.Text
        Player3.Text = EnterHost.Player3.Text
        Player4.Text = EnterHost.Player4.Text
        Player5.Text = EnterHost.Player5.Text

        'load round1 to answer array
        answer(0) = CInt(round1Answer(0))
        answer(1) = CInt(round1Answer(1))
        answer(2) = CInt(round1Answer(2))
        answer(3) = CInt(round1Answer(3))
        answer(4) = CInt(round1Answer(4))
        answer(5) = CInt(round1Answer(5))
        answer(6) = CInt(round1Answer(6))
        answer(7) = CInt(round1Answer(7))
        answer(8) = CInt(round1Answer(8))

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
        PlayerBoard.QuestionSec.Visible = True
        PlayerBoard.QuestionPoint.Visible = True
        PlayerBoard.QuestionTenths.Visible = True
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
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'check if round clock is running
        If Round.Enabled = True Then
            'start question clock
            Question.Start()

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
                If RoundClock.Text = 0 And currentRound < 3 Then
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

                    'reset round clock
                    RoundClock.Text = 60

                    'reset question clock
                    QuestionSec.Text = 5

                    'reset current question
                    currentQuestion = 0

                    'add one to PlayerBoard count
                    PlayerBoard.count += 1

                    currentRound += 1

                    If currentRound = 2 Then
                        'Load Round2 to answer array
                        ReDim answer(9)

                        answer(0) = CInt(round2Answer(0))
                        answer(1) = CInt(round2Answer(1))
                        answer(2) = CInt(round2Answer(2))
                        answer(3) = CInt(round2Answer(3))
                        answer(4) = CInt(round2Answer(4))
                        answer(5) = CInt(round2Answer(5))
                        answer(6) = CInt(round2Answer(6))
                        answer(7) = CInt(round2Answer(7))
                        answer(8) = CInt(round2Answer(8))

                    Else
                        'Load Round3 to answer array
                        ReDim answer(9)

                        answer(0) = CInt(round3Answer(0))
                        answer(1) = CInt(round3Answer(1))
                        answer(2) = CInt(round3Answer(2))
                        answer(3) = CInt(round3Answer(3))
                        answer(4) = CInt(round3Answer(4))
                        answer(5) = CInt(round3Answer(5))
                        answer(6) = CInt(round3Answer(6))
                        answer(7) = CInt(round3Answer(7))
                        answer(8) = CInt(round3Answer(8))
                    End If
                Else
                    If Player1.BackColor = Color.Red And Player1.Visible = True Then
                        'put Player1 in the LowerBracketPlay
                        LowerBracketPlayOrPass.Player2.Text = Player1.Text
                        LowerBracketPlayOrPass.Player2Score.Text = Player1Score.Text

                        'transfer other players to UpperBracketPlayOrPass
                        If Player2.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player2.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                        ElseIf Player3.Visible = True Then
                            If Player2.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player3.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player3.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                            End If
                        ElseIf Player4.Visible = True Then
                            If Player2.Visible = True Or Player3.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player4.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player4.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                            End If
                        ElseIf Player5.Visible = True Then
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    ElseIf Player2.BackColor = Color.Red And Player2.Visible = True Then
                        'put Player2 in the LowerBracketPlay
                        LowerBracketPlayOrPass.Player2.Text = Player2.Text
                        LowerBracketPlayOrPass.Player2Score.Text = Player2Score.Text

                        'transfer other players to UpperBracketPlayOrPass
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        ElseIf Player3.Visible = True Then
                            If Player1.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player3.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player3.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                            End If
                        ElseIf Player4.Visible = True Then
                            If Player1.Visible = True Or Player3.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player4.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player4.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                            End If
                        ElseIf Player5.Visible = True Then
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    ElseIf Player3.BackColor = Color.Red And Player3.Visible = True Then
                        'put Player3 in the LowerBracketPlay
                        LowerBracketPlayOrPass.Player2.Text = Player3.Text
                        LowerBracketPlayOrPass.Player2Score.Text = Player3Score.Text

                        'transfer other players to UpperBracketPlayOrPass
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        ElseIf Player2.Visible = True Then
                            If Player1.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player2.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player2.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                            End If
                        ElseIf Player4.Visible = True Then
                            If Player1.Visible = True Or Player2.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player4.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player4.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player4Score.Text
                            End If
                        ElseIf Player5.Visible = True Then
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    ElseIf Player4.BackColor = Color.Red And Player4.Visible = True Then
                        'put Player4 in the LowerBracketPlay
                        LowerBracketPlayOrPass.Player2.Text = Player4.Text
                        LowerBracketPlayOrPass.Player2Score.Text = Player4Score.Text

                        'transfer other players to UpperBracketPlayOrPass
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        ElseIf Player2.Visible = True Then
                            If Player1.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player2.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player2.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                            End If
                        ElseIf Player3.Visible = True Then
                            If Player1.Visible = True Or Player2.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player3.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player3.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                            End If
                        ElseIf Player5.Visible = True Then
                            UpperBracketPlayOrPass.Player2.Text = Player5.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player5Score.Text
                        End If
                    Else
                        'put Player5 in the LowerBracketPlay
                        LowerBracketPlayOrPass.Player2.Text = Player5.Text
                        LowerBracketPlayOrPass.Player2Score.Text = Player5Score.Text

                        'transfer other players to UpperBracketPlayOrPass
                        If Player1.Visible = True Then
                            UpperBracketPlayOrPass.Player1.Text = Player1.Text
                            UpperBracketPlayOrPass.Player1Score.Text = Player1Score.Text
                        ElseIf Player2.Visible = True Then
                            If Player1.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player2.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player2Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player2.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player2Score.Text
                            End If
                        ElseIf Player3.Visible = True Then
                            If Player1.Visible = True Or Player2.Visible = True Then
                                UpperBracketPlayOrPass.Player2.Text = Player3.Text
                                UpperBracketPlayOrPass.Player2Score.Text = Player3Score.Text
                            Else
                                UpperBracketPlayOrPass.Player1.Text = Player3.Text
                                UpperBracketPlayOrPass.Player1Score.Text = Player3Score.Text
                            End If
                        ElseIf Player4.Visible = True Then
                            UpperBracketPlayOrPass.Player2.Text = Player4.Text
                            UpperBracketPlayOrPass.Player2Score.Text = Player4Score.Text
                        End If
                    End If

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
        End Select
    End Sub

    Private Sub Player2Button_Click(sender As Object, e As EventArgs) Handles Player2Button.Click
        If Player2.BackColor = Control.DefaultBackColor Then
            'Change Player2's background color to orange
            Player2.BackColor = Color.Orange
            PlayerBoard.Player2.BackColor = Color.Orange
        End If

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
        End Select
    End Sub

    Private Sub Player3Button_Click(sender As Object, e As EventArgs) Handles Player3Button.Click
        If Player3.BackColor = Control.DefaultBackColor Then
            'Change Player3's background color to orange
            Player3.BackColor = Color.Orange
            PlayerBoard.Player3.BackColor = Color.Orange
        End If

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
        End Select
    End Sub

    Private Sub Player4Button_Click(sender As Object, e As EventArgs) Handles Player4Button.Click
        If Player4.BackColor = Control.DefaultBackColor Then
            'Change Player4's background color to orange
            Player4.BackColor = Color.Orange
            PlayerBoard.Player4.BackColor = Color.Orange
        End If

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
        End Select
    End Sub

    Private Sub Player5Button_Click(sender As Object, e As EventArgs) Handles Player5Button.Click
        If Player5.BackColor = Control.DefaultBackColor Then
            'Change Player5's background color to orange
            Player5.BackColor = Color.Orange
            PlayerBoard.Player5.BackColor = Color.Orange
        End If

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
    End Sub

    Private Sub Choice2_Click(sender As Object, e As EventArgs) Handles Choice2.Click
        If currentAnswer = 2 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice3_Click(sender As Object, e As EventArgs) Handles Choice3.Click
        If currentAnswer = 3 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice4_Click(sender As Object, e As EventArgs) Handles Choice4.Click
        If currentAnswer = 4 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice5_Click(sender As Object, e As EventArgs) Handles Choice5.Click
        If currentAnswer = 5 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice6_Click(sender As Object, e As EventArgs) Handles Choice6.Click
        If currentAnswer = 6 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice7_Click(sender As Object, e As EventArgs) Handles Choice7.Click
        If currentAnswer = 7 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice8_Click(sender As Object, e As EventArgs) Handles Choice8.Click
        If currentAnswer = 8 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Private Sub Choice9_Click(sender As Object, e As EventArgs) Handles Choice9.Click
        If currentAnswer = 9 Then
            'correct answer
            Correct()
        Else
            'incorrect answer
            Incorrect()
        End If
    End Sub

    Sub Correct()
        'increment the player's score
        If player = 1 Then
            Player1Score.Text = CInt(Player1Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player1Score.Text = Player1Score.Text
        ElseIf player = 2 Then
            Player2Score.Text = CInt(Player2Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player2Score.Text = Player2Score.Text
        ElseIf player = 3 Then
            Player3Score.Text = CInt(Player3Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player3Score.Text = Player3Score.Text
        ElseIf player = 4 Then
            Player4Score.Text = CInt(Player4Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player4Score.Text = Player4Score.Text
        ElseIf player = 5 Then
            Player5Score.Text = CInt(Player5Score.Text) + CInt(QuestionValue.Text)
            PlayerBoard.Player5Score.Text = Player5Score.Text
        End If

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

            Select Case player
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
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
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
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
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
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
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
                    PlayerBoard.Player5.BackColor = Color.Red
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
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                    PlayerBoard.Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                    PlayerBoard.Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                    PlayerBoard.Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                    PlayerBoard.Player4.BackColor = Color.Red
            End Select
        End If

        'reset the question clock
        QuestionSec.Text = 5

        If player = 5 Then
            player = 1
        Else
            player += 1
        End If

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

        If currentQuestion = 9 Then
            Round.Stop()

            'set RoundClock to zero
            RoundClock.Text = "0"

            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        ElseIf RoundClock.Text = 0 Then
            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        Else
            'take one away from the QuestionsRemaining
            QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

            'add one to PlayerBoard count
            PlayerBoard.count += 1
        End If

    End Sub

    Sub Incorrect()
        If Player1.BackColor = Color.Orange Or player = 1 Then
            Player1.BackColor = Color.Red
            Player1.ForeColor = Color.White
            PlayerBoard.Player1.BackColor = Color.Red
            PlayerBoard.Player1.ForeColor = Color.White

            Select Case player
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player2.BackColor = Color.Orange Or player = 2 Then
            Player2.BackColor = Color.Red
            Player2.ForeColor = Color.White
            PlayerBoard.Player2.BackColor = Color.Red
            PlayerBoard.Player2.ForeColor = Color.White

            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player3.BackColor = Color.Orange Or player = 3 Then
            Player3.BackColor = Color.Red
            Player3.ForeColor = Color.White
            PlayerBoard.Player3.BackColor = Color.Red
            PlayerBoard.Player3.ForeColor = Color.White

            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player4.BackColor = Color.Orange Or player = 4 Then
            Player4.BackColor = Color.Red
            Player4.ForeColor = Color.White
            PlayerBoard.Player4.BackColor = Color.Red
            PlayerBoard.Player4.ForeColor = Color.White

            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player5.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player5.BackColor = Color.Orange Or player = 5 Then
            Player5.BackColor = Color.Red
            Player5.ForeColor = Color.White
            PlayerBoard.Player5.BackColor = Color.Red
            PlayerBoard.Player5.ForeColor = Color.White

            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player1.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player2.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player3.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                    PlayerBoard.Player4.BackColor = Control.DefaultBackColor
                    PlayerBoard.Player4.ForeColor = Control.DefaultForeColor
            End Select
        End If

        If player = 5 Then
            player = 1
        Else
            player += 1
        End If

        Select Case player
            Case 1
                If Player1.Visible = False Then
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
                If Player2.Visible = False Then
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
                If Player3.Visible = False Then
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
                If Player4.Visible = False Then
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
                If Player5.Visible = False Then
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

        If currentQuestion = 9 Then
            Round.Stop()

            'set RoundClock to zero
            RoundClock.Text = "0"

            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        ElseIf RoundClock.Text = 0 Then
            'set the QuestionsRemaining to 0
            QuestionsRemaining.Text = "0"
        Else
            'take one away from the QuestionsRemaining
            QuestionsRemaining.Text = CInt(QuestionsRemaining.Text) - 1

            'add one to PlayerBoard count
            PlayerBoard.count += 1
        End If
    End Sub

    Private Sub Round_Tick(sender As Object, e As EventArgs) Handles Round.Tick
        If RoundClock.Text > 0 Then
            'take away one second
            RoundClock.Text = CInt(RoundClock.Text) - 1
        Else
            'stop the roundClock
            Round.Stop()

            If Question.Enabled = False Then
                'set the QuestionsRemaining to 0
                QuestionsRemaining.Text = "0"
            End If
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
    End Sub

    Private Sub Question_Tick(sender As Object, e As EventArgs) Handles Question.Tick
        If QuestionSec.Text > 0 And QuestionTenths.Text = 0 Then
            'take away one second
            QuestionSec.Text = CInt(QuestionSec.Text) - 1

            'set the QuestionTenths to 9
            QuestionTenths.Text = "9"
        ElseIf QuestionSec.Text = 0 And QuestionTenths.Text = 0 Then
            'stop the Question
            Question.Stop()

            'rule Incorrect
            Incorrect()
        Else
            'take away one tenth of a second
            QuestionTenths.Text = CInt(QuestionTenths.Text) - 1
        End If

        'set the roundquestionclock on playerboard
        PlayerBoard.QuestionSec.Text = QuestionSec.Text
        PlayerBoard.QuestionTenths.Text = QuestionTenths.Text
    End Sub

    Private Sub Reset_Click(sender As Object, e As EventArgs) Handles Reset.Click
        'reset the question clock to 5 seconds
        QuestionSec.Text = "5"
        QuestionTenths.Text = "0"

        'reset the player
        PlayerBoard.QuestionSec.Text = QuestionSec.Text
        PlayerBoard.QuestionTenths.Text = QuestionTenths.Text
    End Sub
End Class