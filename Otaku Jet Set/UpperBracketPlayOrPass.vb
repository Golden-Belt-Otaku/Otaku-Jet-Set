Public Class UpperBracketPlayOrPass
    Dim UpperBracketFinal(7) As String
    Dim control As String
    Dim originalControl As String
    Dim choice As String
    Dim questionNumber As Integer

    Private Sub UpperBracketPlayOrPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load up the UpperBracketFinal array with the answers
        UpperBracketFinal(0) = "After"
        UpperBracketFinal(1) = "After"
        UpperBracketFinal(2) = "Before"
        UpperBracketFinal(3) = "Before"
        UpperBracketFinal(4) = "After"
        UpperBracketFinal(5) = "After"
        UpperBracketFinal(6) = "Before"

        'hide the In the Red Round
        PlayerBoard.QuestionsRemaining.Visible = False
        PlayerBoard.QuestionValue.Visible = False
        PlayerBoard.Player1.Visible = False
        PlayerBoard.Player2.Visible = False
        PlayerBoard.Player3.Visible = False
        PlayerBoard.Player4.Visible = False
        PlayerBoard.Player5.Visible = False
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

        'show the point buttons but do not enable the buttons
        Player1Point.Visible = True
        Player2Point.Visible = True

        'hide the start button
        StartUpperBracket.Visible = False

        'set question number to 1
        questionNumber = 1

        'check who plays first
        If CInt(Player1YenScore.Text) > CInt(Player2YenScore.Text) Then
            'Player 1 has higher yen score, so Player 1 plays first
            control = Player1.Text
        Else
            'Player 2 play first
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
        Player1Point.Enabled = True
        Player2Point.Enabled = True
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
        Player1Point.Enabled = True
        Player2Point.Enabled = True
    End Sub

    Private Sub LowerBracketFinal_Click(sender As Object, e As EventArgs) Handles LowerBracketFinal.Click
        'open up the LowerBracketPlayOrPass form
        LowerBracketPlayOrPass.Show()

        'hide the UpperBracketPlayOrPass form
        Me.Hide()
    End Sub

    Private Sub UpperBracketPlayOrPass_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Sub Player1Point_Click(sender As Object, e As EventArgs) Handles Player1Point.Click
        'add one point to Player 1
        Player1Score.Text += 1
        PlayerBoard.Player1FinalScore.Text = Player1Score.Text

        If Player1Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player1.Text
            GrandFinalBoard.Player1YenScore.Text = Player1YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player2.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            PlayButton.Visible = False
            PassButton.Visible = False
            Player1Point.Visible = False
            Player2Point.Visible = False

            'show the Grand Final Selection button
            LowerBracketFinal.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the point buttons
            Player1Point.Enabled = False
            Player2Point.Enabled = False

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

    Private Sub Player2Point_Click(sender As Object, e As EventArgs) Handles Player2Point.Click
        'add one point to Player 2
        Player2Score.Text += 1
        PlayerBoard.Player2FinalScore.Text = Player2Score.Text

        If Player2Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player1.Text = Player2.Text
            GrandFinalBoard.Player1YenScore.Text = Player2YenScore.Text
            LowerBracketPlayOrPass.Player1.Text = Player1.Text
            LowerBracketPlayOrPass.Player1YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            PlayButton.Visible = False
            PassButton.Visible = False
            Player1Point.Visible = False
            Player2Point.Visible = False

            'show the Grand Final Selection button
            LowerBracketFinal.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the point buttons
            Player1Point.Enabled = False
            Player2Point.Enabled = False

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
End Class