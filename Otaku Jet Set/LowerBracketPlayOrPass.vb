Public Class LowerBracketPlayOrPass
    Dim LowerBracketFinal(7) As String
    Dim control As String
    Dim originalControl As String
    Dim choice As String
    Dim questionNumber As Integer

    Private Sub LowerBracketPlayOrPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load up the upper bracket players
        PlayerBoard.Player1Final.Text = Player1.Text
        PlayerBoard.Player1YenScore.Text = Player1YenScore.Text
        PlayerBoard.Player2Final.Text = Player2.Text
        PlayerBoard.Player2YenScore.Text = Player2YenScore.Text
        PlayerBoard.Player1FinalScore.Text = "0"
        PlayerBoard.Player2FinalScore.Text = "0"

        'set the control to the first player
        control = Player1.Text
        originalControl = control
    End Sub

    Private Sub StartLowerBracket_Click(sender As Object, e As EventArgs) Handles StartLowerBracket.Click
        'show the play or pass buttons
        PlayButton.Visible = True
        PassButton.Visible = True

        'show the player point buttons but do not enable the buttons
        Player1Point.Visible = True
        Player2Point.Visible = True

        'hide the start button
        StartLowerBracket.Visible = False

        'set question number to 1
        questionNumber = 1

    End Sub

    Private Sub PlayButton_Click(sender As Object, e As EventArgs) Handles PlayButton.Click
        'disable the play and pass buttons
        PlayButton.Enabled = False
        PassButton.Enabled = False

        'enable the points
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

        'enable the points
        Player1Point.Enabled = True
        Player2Point.Enabled = True
    End Sub

    Private Sub GrandFinalSelection_Click(sender As Object, e As EventArgs) Handles GrandFinalSelectionButton.Click
        'show the Grand Final selection form
        GrandFinalSelection.Show()

        'hide the Lower Bracket Play or Pass form
        Me.Hide()
    End Sub

    Private Sub LowerBracketPlayOrPass_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Sub Player1Point_Click(sender As Object, e As EventArgs) Handles Player1Point.Click
        'add one point to Player 1
        Player1Score.Text += 1
        PlayerBoard.Player1FinalScore.Text = Player1Score.Text

        If Player1Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player2.Text = Player1.Text
            GrandFinalBoard.Player2YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            PlayButton.Visible = False
            PassButton.Visible = False
            Player1Point.Visible = False
            Player2Point.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelectionButton.Visible = True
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
            GrandFinalBoard.Player2.Text = Player2.Text
            GrandFinalBoard.Player2YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            PlayButton.Visible = False
            PassButton.Visible = False
            Player1Point.Visible = False
            Player2Point.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelectionButton.Visible = True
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