Public Class LowerBracketPlayOrPass
    Dim LowerBracketFinal(7) As String
    Dim control As String
    Dim originalControl As String
    Dim choice As String
    Dim questionNumber As Integer

    Private Sub LowerBracketPlayOrPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'set up the LowerBracketFinal array with the answers
        LowerBracketFinal(0) = "January 6, 2007"
        LowerBracketFinal(1) = "January 26, 2024"
        LowerBracketFinal(2) = "July 5, 2006"
        LowerBracketFinal(3) = "April 17, 2011"
        LowerBracketFinal(4) = "October 8, 1998"
        LowerBracketFinal(5) = "April 18, 1999"
        LowerBracketFinal(6) = "April 1, 2007"

        'set up the first choices for the final round
        Choice1.Text = "January 6, 2006"
        Choice2.Text = "January 6, 2007"
        PlayerBoard.Topic4.Text = Choice1.Text
        PlayerBoard.Topic5.Text = Choice2.Text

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

        'show the choices but do not enable the buttons
        Choice1.Visible = True
        Choice2.Visible = True

        'hide the start button
        StartLowerBracket.Visible = False

        'set question number to 1
        questionNumber = 1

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
                If choice = LowerBracketFinal(0) Then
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
                If choice = LowerBracketFinal(1) Then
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
                If choice = LowerBracketFinal(2) Then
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
                If choice = LowerBracketFinal(3) Then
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
                If choice = LowerBracketFinal(4) Then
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
                If choice = LowerBracketFinal(5) Then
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
                If choice = LowerBracketFinal(6) Then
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
            GrandFinalBoard.Player2.Text = Player1.Text
            GrandFinalBoard.Player2YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelection.Visible = True
        ElseIf Player2Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player2.Text = Player2.Text
            GrandFinalBoard.Player2YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelection.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the choices
            Choice1.Enabled = False
            Choice2.Enabled = False
            choice = ""

            Select Case questionNumber
                Case 2
                    Choice1.Text = "January 26, 2020"
                    Choice2.Text = "January 26, 2024"
                Case 3
                    Choice1.Text = "July 5, 2006"
                    Choice2.Text = "July 5, 2008"
                Case 4
                    Choice1.Text = "April 17, 2011"
                    Choice2.Text = "April 17, 2016"
                Case 5
                    Choice1.Text = "October 8, 1998"
                    Choice2.Text = "October 8, 1999"
                Case 6
                    Choice1.Text = "April 18, 1998"
                    Choice2.Text = "April 18, 1999"
                Case 7
                    Choice1.Text = "April 1, 2007"
                    Choice2.Text = "April 1, 2017"
            End Select

            PlayerBoard.Topic4.Text = Choice1.Text
            PlayerBoard.Topic5.Text = Choice2.Text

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
                If choice = LowerBracketFinal(0) Then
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
                If choice = LowerBracketFinal(1) Then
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
                If choice = LowerBracketFinal(2) Then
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
                If choice = LowerBracketFinal(3) Then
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
                If choice = LowerBracketFinal(4) Then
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
                If choice = LowerBracketFinal(5) Then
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
                If choice = LowerBracketFinal(6) Then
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
            GrandFinalBoard.Player2.Text = Player1.Text
            GrandFinalBoard.Player2YenScore.Text = Player1YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelection.Visible = True
        ElseIf Player2Score.Text = 4 Then
            'transfer content to proper positions
            GrandFinalBoard.Player2.Text = Player2.Text
            GrandFinalBoard.Player2YenScore.Text = Player2YenScore.Text

            'hide the choices and Play/Pass buttons
            Choice1.Visible = False
            Choice2.Visible = False
            PlayButton.Visible = False
            PassButton.Visible = False

            'show the Grand Final Selection button
            GrandFinalSelection.Visible = True
        Else
            'add one to the question number
            questionNumber += 1

            'disable the choices
            Choice1.Enabled = False
            Choice2.Enabled = False
            choice = ""

            Select Case questionNumber
                Case 2
                    Choice1.Text = "January 26, 2020"
                    Choice2.Text = "January 26, 2024"
                Case 3
                    Choice1.Text = "July 5, 2006"
                    Choice2.Text = "July 5, 2008"
                Case 4
                    Choice1.Text = "April 17, 2011"
                    Choice2.Text = "April 17, 2016"
                Case 5
                    Choice1.Text = "October 8, 1998"
                    Choice2.Text = "October 8, 1999"
                Case 6
                    Choice1.Text = "April 18, 1998"
                    Choice2.Text = "April 18, 1999"
                Case 7
                    Choice1.Text = "April 1, 2007"
                    Choice2.Text = "April 1, 2017"
            End Select

            PlayerBoard.Topic4.Text = Choice1.Text
            PlayerBoard.Topic5.Text = Choice2.Text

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

    Private Sub GrandFinalSelection_Click(sender As Object, e As EventArgs) Handles GrandFinalSelection.Click
        'show the Grand Final selection form
        GrandFinalSelection.Show()

        'hide the Lower Bracket Play or Pass form
        Me.Hide()
    End Sub
End Class