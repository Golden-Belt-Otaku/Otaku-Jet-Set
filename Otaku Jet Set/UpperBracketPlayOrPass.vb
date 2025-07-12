Public Class UpperBracketPlayOrPass
    Dim UpperBracketFinal(7) As String
    Dim control As String
    Dim originalControl As String
    Dim choice As String
    Dim questionNumber As Integer

    Private Sub UpperBracketPlayOrPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load up the UpperBracketFinal array with the answers
        UpperBracketFinal(0) = "Before"
        UpperBracketFinal(1) = "After"
        UpperBracketFinal(2) = "Before"
        UpperBracketFinal(3) = "Before"
        UpperBracketFinal(4) = "After"
        UpperBracketFinal(5) = "After"
        UpperBracketFinal(6) = "After"

        'hide the In the Red Round
        PlayerBoard.QuestionsRemaining.Visible = False
        PlayerBoard.QuestionValue.Visible = False
        PlayerBoard.Player1Score.Visible = False
        PlayerBoard.Player2Score.Visible = False
        PlayerBoard.Player3Score.Visible = False
        PlayerBoard.Player4Score.Visible = False
        PlayerBoard.Player5Score.Visible = False
        PlayerBoard.Player1Yen.Visible = False
        PlayerBoard.Player2Yen.Visible = False
        PlayerBoard.Player3Yen.Visible = False
        PlayerBoard.Player4Yen.Visible = False
        PlayerBoard.Player5Yen.Visible = False
        PlayerBoard.QuestionValueYen.Visible = False
        PlayerBoard.RoundClock.Visible = False
        PlayerBoard.Topic1.Visible = False
        PlayerBoard.Topic2.Visible = False
        PlayerBoard.Topic3.Visible = False
        PlayerBoard.Topic4.Visible = False
        PlayerBoard.Topic5.Visible = False
        PlayerBoard.Topic6.Visible = False
        PlayerBoard.Topic7.Visible = False
        PlayerBoard.Topic8.Visible = False
        PlayerBoard.Topic9.Visible = False

        'load up the upper bracket players
        PlayerBoard.Player1Final.Text = Player1.Text
        PlayerBoard.Player1YenScore.Text = Player1YenScore.Text
        PlayerBoard.Player2Final.Text = Player2.Text
        PlayerBoard.Player2YenScore.Text = Player2YenScore.Text
        PlayerBoard.Player1Final.Visible = True
        PlayerBoard.Player2Final.Visible = True
        PlayerBoard.Player1FinalScore.Visible = True
        PlayerBoard.Player2FinalScore.Visible = True
        PlayerBoard.Player1YenScore.Visible = True
        PlayerBoard.Player2YenScore.Visible = True
        PlayerBoard.Player1YenFinal.Visible = True
        PlayerBoard.Player2YenFinal.Visible = True

        'load the upper bracket choices
        PlayerBoard.Topic4.Text = "Before"
        PlayerBoard.Topic6.Text = "After"
        PlayerBoard.Topic4.Visible = True
        PlayerBoard.Topic6.Visible = True

        'hide inthered
        InTheRed.Visible = False
    End Sub

    Private Sub StartUpperBracket_Click(sender As Object, e As EventArgs) Handles StartUpperBracket.Click
        'show the play or pass buttons
        PlayButton.Visible = True
        PassButton.Visible = True

        'show the choices but do not enable the buttons
        Choice1.Visible = True
        Choice2.Visible = True

        'hide the start button
        StartUpperBracket.Visible = False

        'set question number to 1
        questionNumber = 1

        If Player1YenScore.Text = Player2YenScore.Text Then
            'If both players have the same amount of money, Player 1 plays first
            control = InputBox("Both players have the same amount of money. Who won the Coin Toss?.", "Tie Money Amounts", "2")
        End If

        'check Money amounts
        If Player1YenScore.Text > Player2YenScore.Text Or control = "1" Then
            'Player 1 has more money, so they play first
            control = Player1.Text
        ElseIf Player1YenScore.Text < Player2YenScore.Text Or control = "2" Then
            'Player 2 has more money, so they play first
            control = Player2.Text
        End If

        'set the original control to the current control
        originalControl = control
    End Sub

    Private Sub PlayButton_Click(sender As Object, e As EventArgs) Handles PlayButton.Click
        'disable the play and pass buttons
        PlayButton.Enabled = False
        PassButton.Enabled = False

        'enable the choices
        Choice1.Enabled = True
        Choice2.Enabled = True
    End Sub

    Private Sub PassButton_Click(sender As Object, e As EventArgs) Handles PassButton.Click
        If control = Player1.Text Then
            'Player 1 passes, so Player 2 plays
            control = Player2.Text
        Else
            'Player 2 passes, so Player 1 plays
            control = Player1.Text
        End If

        'disable the play and pass buttons
        PlayButton.Enabled = False
        PassButton.Enabled = False

        'enable the choices
        Choice1.Enabled = True
        Choice2.Enabled = True
    End Sub

    Private Sub Choice1_Click(sender As Object, e As EventArgs) Handles Choice1.Click
        'set the choice to the first option
        choice = Choice1.Text

        'check if the choice is correct
        Select Case questionNumber
            Case 1
                If choice = UpperBracketFinal(0) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 2
                If choice = UpperBracketFinal(1) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 3
                If choice = UpperBracketFinal(2) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 4
                If choice = UpperBracketFinal(3) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 5
                If choice = UpperBracketFinal(4) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 6
                If choice = UpperBracketFinal(5) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 7
                If choice = UpperBracketFinal(6) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
        End Select

        If Player1Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player1.Text
            GrandFinalBoard.Player1YenScore.Text = Player1YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player2.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the LowerBracketFinal button
            LowerBracketFinal.Visible = True
        ElseIf Player2Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player2.Text
            GrandFinalBoard.Player1YenScore.Text = Player2YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player1.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the LowerBracketFinal button
            LowerBracketFinal.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the choices
            Choice1.Enabled = False
            Choice2.Enabled = False
            choice = ""

            'reenable the play and pass buttons
            PlayButton.Enabled = True
            PassButton.Enabled = True

            If originalControl = Player1.Text Then
                'set the control to Player 2
                control = Player2.Text

                originalControl = control
            Else
                'set the control to Player 1
                control = Player1.Text

                originalControl = control
            End If
        End If
    End Sub

    Private Sub Choice2_Click(sender As Object, e As EventArgs) Handles Choice2.Click
        'set the choice to the second option
        choice = Choice2.Text

        'check if the choice is correct
        Select Case questionNumber
            Case 1
                If choice = UpperBracketFinal(0) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 2
                If choice = UpperBracketFinal(1) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 3
                If choice = UpperBracketFinal(2) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 4
                If choice = UpperBracketFinal(3) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 5
                If choice = UpperBracketFinal(4) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 6
                If choice = UpperBracketFinal(5) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
            Case 7
                If choice = UpperBracketFinal(6) Then
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    End If
                Else
                    'check who has control
                    If control = Player1.Text Then
                        'add one point to Player 2
                        Player2Score.Text = (CInt(Player2Score.Text) + 1).ToString()
                    Else
                        'add one point to Player 1
                        Player1Score.Text = (CInt(Player1Score.Text) + 1).ToString()
                    End If
                End If
        End Select

        If Player1Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player1.Text
            GrandFinalBoard.Player1YenScore.Text = Player1YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player2.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the LowerBracketFinal button
            LowerBracketFinal.Visible = True
        ElseIf Player2Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player2.Text
            GrandFinalBoard.Player1YenScore.Text = Player2YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player1.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the LowerBracketFinal button
            LowerBracketFinal.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the choices
            Choice1.Enabled = False
            Choice2.Enabled = False
            choice = ""

            'reenable the play and pass buttons
            PlayButton.Enabled = True
            PassButton.Enabled = True

            If originalControl = Player1.Text Then
                'set the control to Player 2
                control = Player2.Text

                originalControl = control
            Else
                'set the control to Player 1
                control = Player1.Text

                originalControl = control
            End If
        End If
    End Sub

    Private Sub LowerBracketFinal_Click(sender As Object, e As EventArgs) Handles LowerBracketFinal.Click
        'open up the LowerBracketPlayOrPass form
        LowerBracketPlayOrPass.Show()

        'hide the UpperBracketPlayOrPass form
        Me.Hide()
    End Sub
End Class