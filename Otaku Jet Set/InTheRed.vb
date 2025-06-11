Public Class InTheRed
    Dim answer(12) As Integer
    Dim player As Integer = 1

    Private Sub InTheRed_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'close EnterHost
        EnterHost.Close()
    End Sub

    Private Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        'check if round clock is running
        If Round.Enabled = True Then
            'start question clock
            Question.Start()
        Else
            If RoundClock.Text = 60 Then
                'start round clock
                Round.Start()
            Else
                If RoundClock.Text = 0 And QuestionsRemaining.Text <> 0 Then
                    'start question clock
                    Question.Start()

                    'set QuestionsRemaining to 0
                    QuestionsRemaining.Text = 0
                Else
                    If QuestionsRemaining.Text = 0 Then
                        If Player1.BackColor = Color.Red Then
                            'hide Player1
                            Player1.Visible = False
                            Player1Score.Visible = False
                            Player1Yen.Visible = False
                            Player1Button.Visible = False
                        ElseIf Player2.BackColor = Color.Red Then
                            'hide Player2
                            Player2.Visible = False
                            Player2Score.Visible = False
                            Player2Yen.Visible = False
                            Player2Button.Visible = False
                        ElseIf Player3.BackColor = Color.Red Then
                            'hide Player3
                            Player3.Visible = False
                            Player3Score.Visible = False
                            Player3Yen.Visible = False
                            Player3Button.Visible = False
                        ElseIf Player4.BackColor = Color.Red Then
                            'hide Player4
                            Player4.Visible = False
                            Player4Score.Visible = False
                            Player4Yen.Visible = False
                            Player4Button.Visible = False
                        Else
                            'hide Player5
                            Player5.Visible = False
                            Player5Score.Visible = False
                            Player5Yen.Visible = False
                            Player5Button.Visible = False
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Player1Button_Click(sender As Object, e As EventArgs) Handles Player1Button.Click
        If Player1.BackColor = Control.DefaultBackColor Then
            'Change Player1's background color to orange
            Player1.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Player2Button_Click(sender As Object, e As EventArgs) Handles Player2Button.Click
        If Player2.BackColor = Control.DefaultBackColor Then
            'Change Player2's background color to orange
            Player2.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Player3Button_Click(sender As Object, e As EventArgs) Handles Player3Button.Click
        If Player3.BackColor = Control.DefaultBackColor Then
            'Change Player3's background color to orange
            Player3.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Player4Button_Click(sender As Object, e As EventArgs) Handles Player4Button.Click
        If Player4.BackColor = Control.DefaultBackColor Then
            'Change Player4's background color to orange
            Player4.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Player5Button_Click(sender As Object, e As EventArgs) Handles Player5Button.Click
        If Player5.BackColor = Control.DefaultBackColor Then
            'Change Player5's background color to orange
            Player5.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Choice1_Click(sender As Object, e As EventArgs) Handles Choice1.Click

    End Sub

    Private Sub Choice2_Click(sender As Object, e As EventArgs) Handles Choice2.Click

    End Sub

    Private Sub Choice3_Click(sender As Object, e As EventArgs) Handles Choice3.Click

    End Sub

    Private Sub Choice4_Click(sender As Object, e As EventArgs) Handles Choice4.Click

    End Sub

    Private Sub Choice5_Click(sender As Object, e As EventArgs) Handles Choice5.Click

    End Sub

    Private Sub Choice6_Click(sender As Object, e As EventArgs) Handles Choice6.Click

    End Sub

    Private Sub Choice7_Click(sender As Object, e As EventArgs) Handles Choice7.Click

    End Sub

    Private Sub Choice8_Click(sender As Object, e As EventArgs) Handles Choice8.Click

    End Sub

    Private Sub Choice9_Click(sender As Object, e As EventArgs) Handles Choice9.Click

    End Sub

    Sub Correct()
        'increment the player's score
        If player = 1 Then
            Player1Score.Text = CInt(Player1Score.Text) + CInt(QuestionValue.Text)
        ElseIf player = 2 Then
            Player2Score.Text = CInt(Player2Score.Text) + CInt(QuestionValue.Text)
        ElseIf player = 3 Then
            Player3Score.Text = CInt(Player3Score.Text) + CInt(QuestionValue.Text)
        ElseIf player = 4 Then
            Player4Score.Text = CInt(Player4Score.Text) + CInt(QuestionValue.Text)
        ElseIf player = 5 Then
            Player5Score.Text = CInt(Player5Score.Text) + CInt(QuestionValue.Text)
        End If

        If Player1.BackColor = Color.Orange Then
            If player = 1 Then
                Player1.BackColor = Color.Green
                Player1.ForeColor = Color.White
            Else
                Player1.BackColor = Control.DefaultBackColor
                Player1.ForeColor = Control.DefaultForeColor
            End If

            Select Case player
                Case 2
                    Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
            End Select
        ElseIf Player2.BackColor = Color.Orange Then
            If player = 2 Then
                Player2.BackColor = Color.Green
                Player2.ForeColor = Color.White
            Else
                Player2.BackColor = Control.DefaultBackColor
                Player2.ForeColor = Control.DefaultForeColor
            End If
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
            End Select
        ElseIf Player3.BackColor = Color.Orange Then
            If player = 3 Then
                Player3.BackColor = Color.Green
                Player3.ForeColor = Color.White
            Else
                Player3.BackColor = Control.DefaultBackColor
                Player3.ForeColor = Control.DefaultForeColor
            End If
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
            End Select
        ElseIf Player4.BackColor = Color.Orange Then
            If player = 4 Then
                Player4.BackColor = Color.Green
                Player4.ForeColor = Color.White
            Else
                Player4.BackColor = Control.DefaultBackColor
                Player4.ForeColor = Control.DefaultForeColor
            End If
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                Case 5
                    Player5.BackColor = Color.Red
            End Select
        Else
            If player = 5 Then
                Player5.BackColor = Color.Green
                Player5.ForeColor = Color.White
            Else
                Player5.BackColor = Control.DefaultBackColor
                Player5.ForeColor = Control.DefaultForeColor
            End If
            Select Case player
                Case 1
                    Player1.BackColor = Color.Red
                Case 2
                    Player2.BackColor = Color.Red
                Case 3
                    Player3.BackColor = Color.Red
                Case 4
                    Player4.BackColor = Color.Red
            End Select
        End If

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
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    End If
                Else
                    Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                End If
            Case 2
                If Player2.BackColor = Color.Red Or Player2.Visible = False Then
                    If Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    End If
                Else
                    Player2.BackColor = Color.Green
                    Player2.ForeColor = Color.White
                End If
            Case 3
                If Player3.BackColor = Color.Red Or Player3.Visible = False Then
                    If Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    End If
                Else
                    Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    End If
            Case 4
                If Player4.BackColor = Color.Red Or Player4.Visible = False Then
                    If Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                    End If
                Else
                    Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    End If
            Case 5
                If Player5.BackColor = Color.Red Or Player5.Visible = False Then
                    If Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    End If
                Else
                    Player5.BackColor = Color.Green
                    Player5.ForeColor = Color.White
                End If
        End Select
    End Sub

    Sub Incorrect()
        If Player1.BackColor = Color.Orange Or player = 1 Then
            Player1.BackColor = Color.Red
            Player1.ForeColor = Color.White

            Select Case player
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player2.BackColor = Color.Orange Or player = 2 Then
            Player2.BackColor = Color.Red
            Player2.ForeColor = Color.White

            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player3.BackColor = Color.Orange Or player = 3 Then
            Player3.BackColor = Color.Red
            Player3.ForeColor = Color.White
            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player4.BackColor = Color.Orange Or player = 4 Then
            Player4.BackColor = Color.Red
            Player4.ForeColor = Color.White
            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                Case 5
                    Player5.BackColor = Control.DefaultBackColor
                    Player5.ForeColor = Control.DefaultForeColor
            End Select
        ElseIf Player5.BackColor = Color.Orange Or player = 5 Then
            Player5.BackColor = Color.Red
            Player5.ForeColor = Color.White
            Select Case player
                Case 1
                    Player1.BackColor = Control.DefaultBackColor
                    Player1.ForeColor = Control.DefaultForeColor
                Case 2
                    Player2.BackColor = Control.DefaultBackColor
                    Player2.ForeColor = Control.DefaultForeColor
                Case 3
                    Player3.BackColor = Control.DefaultBackColor
                    Player3.ForeColor = Control.DefaultForeColor
                Case 4
                    Player4.BackColor = Control.DefaultBackColor
                    Player4.ForeColor = Control.DefaultForeColor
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
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    End If
                Else
                    Player1.BackColor = Color.Green
                    Player1.ForeColor = Color.White
                End If
            Case 2
                If Player2.Visible = False Then
                    If Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    ElseIf Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    End If
                Else
                    Player2.BackColor = Color.Green
                    Player2.ForeColor = Color.White
                End If
            Case 3
                If Player3.Visible = False Then
                    If Player4.Visible = True Then
                        player = 4
                        Player4.BackColor = Color.Green
                        Player4.ForeColor = Color.White
                    ElseIf Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    End If
                Else
                    Player3.BackColor = Color.Green
                    Player3.ForeColor = Color.White
                End If
            Case 4
                If Player4.Visible = False Then
                    If Player5.Visible = True Then
                        player = 5
                        Player5.BackColor = Color.Green
                        Player5.ForeColor = Color.White
                    ElseIf Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                    End If
                Else
                    Player4.BackColor = Color.Green
                    Player4.ForeColor = Color.White
                End If
            Case 5
                If Player5.Visible = False Then
                    If Player1.Visible = True Then
                        player = 1
                        Player1.BackColor = Color.Green
                        Player1.ForeColor = Color.White
                    ElseIf Player2.Visible = True Then
                        player = 2
                        Player2.BackColor = Color.Green
                        Player2.ForeColor = Color.White
                    ElseIf Player3.Visible = True Then
                        player = 3
                        Player3.BackColor = Color.Green
                        Player3.ForeColor = Color.White
                    End If
                Else
                    Player5.BackColor = Color.Green
                    Player5.ForeColor = Color.White
                End If
        End Select
    End Sub
End Class