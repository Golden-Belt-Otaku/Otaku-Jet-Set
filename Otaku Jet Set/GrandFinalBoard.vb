Public Class GrandFinalBoard
    Friend GrandFinal(9) As Integer
    Dim choice As Integer = 0
    Dim EnglishCount As Integer = 0
    Dim JapaneseCount As Integer = 0
    Dim ThirdLanguageCount As Integer = 0
    Dim count As Integer = 0
    Dim question As Integer = 0

    Private Sub GrandFinalBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'load the Grand Final topics
        Topic1.Text = "Amuro Ray"
        Topic2.Text = "Murrue Ramius"
        Topic3.Text = "Cherami Leigh"
        Topic4.Text = "UC 0079"
        Topic5.Text = "Duo Maxwell"
        Topic6.Text = "Atra Mixta"
        Topic7.Text = "Lisa Ann Beley"
        Topic8.Text = "∀ Gundam"
        Topic9.Text = "Mu La Flaga"

        PlayerBoard.Topic1.Text = Topic1.Text
        PlayerBoard.Topic2.Text = Topic2.Text
        PlayerBoard.Topic3.Text = Topic3.Text
        PlayerBoard.Topic4.Text = Topic4.Text
        PlayerBoard.Topic5.Text = Topic5.Text
        PlayerBoard.Topic6.Text = Topic6.Text
        PlayerBoard.Topic7.Text = Topic7.Text
        PlayerBoard.Topic8.Text = Topic8.Text
        PlayerBoard.Topic9.Text = Topic9.Text

        'display the final board
        PlayerBoard.Final1.Visible = True
        PlayerBoard.Final2.Visible = True
        PlayerBoard.Final3.Visible = True
        PlayerBoard.Final4.Visible = True
        PlayerBoard.Final5.Visible = True
        PlayerBoard.Final6.Visible = True
        PlayerBoard.Final7.Visible = True
        PlayerBoard.Final8.Visible = True
        PlayerBoard.Final9.Visible = True
        PlayerBoard.Mintunes.Visible = True
        PlayerBoard.Colin.Visible = True
        PlayerBoard.Seconds.Visible = True
        PlayerBoard.Point.Visible = True
        PlayerBoard.Tenths.Visible = True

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

        'load up the first topic
        NumberInSequence.Text = GrandFinal(0)
        question = 1

        'show the languages on the PlayerBoard
        PlayerBoard.Language1.Visible = True
        PlayerBoard.Language2.Visible = True
        PlayerBoard.Language3.Visible = True

        'the choices stay disabled until the clock starts
        SetChoicesEnabled(False)
    End Sub

    Sub SetChoicesEnabled(enabled As Boolean)
        Choice1.Enabled = enabled
        Choice2.Enabled = enabled
        Choice3.Enabled = enabled
        Choice4.Enabled = enabled
        Choice5.Enabled = enabled
        Choice6.Enabled = enabled
        Choice7.Enabled = enabled
        Choice8.Enabled = enabled
        Choice9.Enabled = enabled
    End Sub

    Private Sub GrandFinalBoard_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Async Sub MasterButton_Click(sender As Object, e As EventArgs) Handles MasterButton.Click
        If count = 0 Then
            'start the clock
            FinalClock.Start()

            'disable the MasterButton
            MasterButton.Enabled = False

            'enable the choices
            SetChoicesEnabled(True)

            'add one to count
            count += 1
        Else
            'disable the MasterButton so the theme cannot be started twice
            MasterButton.Enabled = False

            'play ending theme without freezing the windows
            Await Task.Run(Sub() My.Computer.Audio.Play(My.Resources.Otaku_Jet_Set_Theme, AudioPlayMode.WaitToComplete))

            End
        End If
    End Sub

    Private Sub FinalClock_Tick(sender As Object, e As EventArgs) Handles FinalClock.Tick
        If Tenths.Text = 0 Then
            If Seconds.Text = 0 Then
                If Mintunes.Text = 0 Then
                    'stop the FinalClock
                    FinalClock.Stop()
                Else
                    'take away one form mintune
                    Mintunes.Text -= 1

                    'put seconds to 59
                    Seconds.Text = 59

                    'put tenths, hundardths, and thousands to 9
                    Tenths.Text = 9
                End If
            Else
                'take away one from second
                Seconds.Text = (CInt(Seconds.Text) - 1).ToString("00")

                'put tenths, hundardths, and thousands to 9
                Tenths.Text = 9
            End If
        Else
            'take away one from tenths
            Tenths.Text -= 1
        End If

        'update the PlayerBoard clock
        PlayerBoard.Mintunes.Text = Mintunes.Text
        PlayerBoard.Seconds.Text = Seconds.Text
        PlayerBoard.Tenths.Text = Tenths.Text
    End Sub

    Private Sub Choice1_Click(sender As Object, e As EventArgs) Handles Choice1.Click
        'set choice to 1
        choice = 1

        If choice = NumberInSequence.Text Then
            'hide button
            Choice1.Visible = False
            Topic1.Visible = True
            PlayerBoard.Final1.Visible = False
            PlayerBoard.Topic1.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice2_Click(sender As Object, e As EventArgs) Handles Choice2.Click
        'set choice to 2
        choice = 2

        If choice = NumberInSequence.Text Then
            'hide button
            Choice2.Visible = False
            Topic2.Visible = True
            PlayerBoard.Final2.Visible = False
            PlayerBoard.Topic2.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice3_Click(sender As Object, e As EventArgs) Handles Choice3.Click
        'set choice to 3
        choice = 3

        If choice = NumberInSequence.Text Then
            'hide button
            Choice3.Visible = False
            Topic3.Visible = True
            PlayerBoard.Final3.Visible = False
            PlayerBoard.Topic3.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice4_Click(sender As Object, e As EventArgs) Handles Choice4.Click
        'set choice to 4
        choice = 4

        If choice = NumberInSequence.Text Then
            'hide button
            Choice4.Visible = False
            Topic4.Visible = True
            PlayerBoard.Final4.Visible = False
            PlayerBoard.Topic4.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice5_Click(sender As Object, e As EventArgs) Handles Choice5.Click
        'set choice to 5
        choice = 5

        If choice = NumberInSequence.Text Then
            'hide button
            Choice5.Visible = False
            Topic5.Visible = True
            PlayerBoard.Final5.Visible = False
            PlayerBoard.Topic5.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice6_Click(sender As Object, e As EventArgs) Handles Choice6.Click
        'set choice to 6
        choice = 6

        If choice = NumberInSequence.Text Then
            'hide button
            Choice6.Visible = False
            Topic6.Visible = True
            PlayerBoard.Final6.Visible = False
            PlayerBoard.Topic6.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice7_Click(sender As Object, e As EventArgs) Handles Choice7.Click
        'set choice to 7
        choice = 7

        If choice = NumberInSequence.Text Then
            'hide button
            Choice7.Visible = False
            Topic7.Visible = True
            PlayerBoard.Final7.Visible = False
            PlayerBoard.Topic7.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice8_Click(sender As Object, e As EventArgs) Handles Choice8.Click
        'set choice to 8
        choice = 8

        If choice = NumberInSequence.Text Then
            'hide button
            Choice8.Visible = False
            Topic8.Visible = True
            PlayerBoard.Final8.Visible = False
            PlayerBoard.Topic8.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 9
                    Choice9.Visible = False
                    Topic9.Visible = True
                    PlayerBoard.Final9.Visible = False
                    PlayerBoard.Topic9.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub Choice9_Click(sender As Object, e As EventArgs) Handles Choice9.Click
        'set choice to 9
        choice = 9

        If choice = NumberInSequence.Text Then
            'hide button
            Choice9.Visible = False
            Topic9.Visible = True
            PlayerBoard.Final9.Visible = False
            PlayerBoard.Topic9.Visible = True
        Else
            Select Case NumberInSequence.Text
                Case 1
                    Choice1.Visible = False
                    Topic1.Visible = True
                    PlayerBoard.Final1.Visible = False
                    PlayerBoard.Topic1.Visible = True
                Case 2
                    Choice2.Visible = False
                    Topic2.Visible = True
                    PlayerBoard.Final2.Visible = False
                    PlayerBoard.Topic2.Visible = True
                Case 3
                    Choice3.Visible = False
                    Topic3.Visible = True
                    PlayerBoard.Final3.Visible = False
                    PlayerBoard.Topic3.Visible = True
                Case 4
                    Choice4.Visible = False
                    Topic4.Visible = True
                    PlayerBoard.Final4.Visible = False
                    PlayerBoard.Topic4.Visible = True
                Case 5
                    Choice5.Visible = False
                    Topic5.Visible = True
                    PlayerBoard.Final5.Visible = False
                    PlayerBoard.Topic5.Visible = True
                Case 6
                    Choice6.Visible = False
                    Topic6.Visible = True
                    PlayerBoard.Final6.Visible = False
                    PlayerBoard.Topic6.Visible = True
                Case 7
                    Choice7.Visible = False
                    Topic7.Visible = True
                    PlayerBoard.Final7.Visible = False
                    PlayerBoard.Topic7.Visible = True
                Case 8
                    Choice8.Visible = False
                    Topic8.Visible = True
                    PlayerBoard.Final8.Visible = False
                    PlayerBoard.Topic8.Visible = True
            End Select
        End If

        'enable the Langaue buttons
        English.Enabled = True
        Japanese.Enabled = True
        ThirdLanguage.Enabled = True

        'disable the choice buttons
        Choice1.Enabled = False
        Choice2.Enabled = False
        Choice3.Enabled = False
        Choice4.Enabled = False
        Choice5.Enabled = False
        Choice6.Enabled = False
        Choice7.Enabled = False
        Choice8.Enabled = False
        Choice9.Enabled = False
    End Sub

    Private Sub English_Click(sender As Object, e As EventArgs) Handles English.Click
        'add one to English Count
        EnglishCount += 1

        If EnglishCount = 3 Then
            'hide the English Button
            English.Visible = False
            PlayerBoard.Language1.Visible = False
        End If

        'hide the topics
        Topic1.Visible = False
        Topic2.Visible = False
        Topic3.Visible = False
        Topic4.Visible = False
        Topic5.Visible = False
        Topic6.Visible = False
        Topic7.Visible = False
        Topic8.Visible = False
        Topic9.Visible = False
        PlayerBoard.Topic1.Visible = False
        PlayerBoard.Topic2.Visible = False
        PlayerBoard.Topic3.Visible = False
        PlayerBoard.Topic4.Visible = False
        PlayerBoard.Topic5.Visible = False
        PlayerBoard.Topic6.Visible = False
        PlayerBoard.Topic7.Visible = False
        PlayerBoard.Topic8.Visible = False
        PlayerBoard.Topic9.Visible = False

        'enable scordboard
        Player1Final.Enabled = True
        Player2Final.Enabled = True

        'disable the langue buttons
        English.Enabled = False
        Japanese.Enabled = False
        ThirdLanguage.Enabled = False
    End Sub

    Private Sub Japanese_Click(sender As Object, e As EventArgs) Handles Japanese.Click
        'add one to Japanese Count
        JapaneseCount += 1

        If JapaneseCount = 3 Then
            'hide the Japanese Button
            Japanese.Visible = False
            PlayerBoard.Language2.Visible = False
        End If

        'hide the topics
        Topic1.Visible = False
        Topic2.Visible = False
        Topic3.Visible = False
        Topic4.Visible = False
        Topic5.Visible = False
        Topic6.Visible = False
        Topic7.Visible = False
        Topic8.Visible = False
        Topic9.Visible = False
        PlayerBoard.Topic1.Visible = False
        PlayerBoard.Topic2.Visible = False
        PlayerBoard.Topic3.Visible = False
        PlayerBoard.Topic4.Visible = False
        PlayerBoard.Topic5.Visible = False
        PlayerBoard.Topic6.Visible = False
        PlayerBoard.Topic7.Visible = False
        PlayerBoard.Topic8.Visible = False
        PlayerBoard.Topic9.Visible = False

        'enable scordboard
        Player1Final.Enabled = True
        Player2Final.Enabled = True

        'disable the langue buttons
        English.Enabled = False
        Japanese.Enabled = False
        ThirdLanguage.Enabled = False
    End Sub

    Private Sub ThirdLanguage_Click(sender As Object, e As EventArgs) Handles ThirdLanguage.Click
        'add one to Third Language Count
        ThirdLanguageCount += 1

        If ThirdLanguageCount = 3 Then
            'hid the thrid language button
            ThirdLanguage.Visible = False
            PlayerBoard.Language3.Visible = False
        End If

        'hide the topics
        Topic1.Visible = False
        Topic2.Visible = False
        Topic3.Visible = False
        Topic4.Visible = False
        Topic5.Visible = False
        Topic6.Visible = False
        Topic7.Visible = False
        Topic8.Visible = False
        Topic9.Visible = False
        PlayerBoard.Topic1.Visible = False
        PlayerBoard.Topic2.Visible = False
        PlayerBoard.Topic3.Visible = False
        PlayerBoard.Topic4.Visible = False
        PlayerBoard.Topic5.Visible = False
        PlayerBoard.Topic6.Visible = False
        PlayerBoard.Topic7.Visible = False
        PlayerBoard.Topic8.Visible = False
        PlayerBoard.Topic9.Visible = False

        'enable scordboard
        Player1Final.Enabled = True
        Player2Final.Enabled = True

        'disable the langue buttons
        English.Enabled = False
        Japanese.Enabled = False
        ThirdLanguage.Enabled = False
    End Sub

    Private Sub Player1Final_Click(sender As Object, e As EventArgs) Handles Player1Final.Click
        'add one point to the Player 1 score
        Player1Score.Text += 1
        PlayerBoard.Player1FinalScore.Text = Player1Score.Text

        If Player1Score.Text = 5 Or (Mintunes.Text = 0 And Seconds.Text = 0 And Tenths.Text = 0 And (Player1Score.Text > Player2Score.Text)) Then
            If Player1Score.Text = 5 Then
                'stop the finalclock
                FinalClock.Stop()
            End If

            'hide player2 yen
            Player2Yen.Visible = False
            Player2YenScore.Visible = False
            PlayerBoard.Player2YenFinal.Visible = False
            PlayerBoard.Player2YenScore.Visible = False

            'disable the score
            Player1Final.Enabled = False
            Player2Final.Enabled = False

            'enable the Masterbutton
            MasterButton.Enabled = True
        Else
            'enable the choices
            Choice1.Enabled = True
            Choice2.Enabled = True
            Choice3.Enabled = True
            Choice4.Enabled = True
            Choice5.Enabled = True
            Choice6.Enabled = True
            Choice7.Enabled = True
            Choice8.Enabled = True
            Choice9.Enabled = True

            'set the next number in sequence
            NumberInSequence.Text = GrandFinal(question)

            'add one to question
            question += 1

            'disable the score
            Player1Final.Enabled = False
            Player2Final.Enabled = False
        End If
    End Sub

    Private Sub Player2Final_Click(sender As Object, e As EventArgs) Handles Player2Final.Click
        'add one point to the Player 2 score
        Player2Score.Text += 1
        PlayerBoard.Player2FinalScore.Text = Player2Score.Text

        If Player2Score.Text = 5 Or (Mintunes.Text = 0 And Seconds.Text = 0 And Tenths.Text = 0 And (Player2Score.Text > Player1Score.Text)) Then
            If Player2Score.Text = 5 Then
                'stop the finalclock
                FinalClock.Stop()
            End If

            'hide player1 yen
            Player1Yen.Visible = False
            Player1YenScore.Visible = False
            PlayerBoard.Player1YenFinal.Visible = False
            PlayerBoard.Player1YenScore.Visible = False

            'disable the score
            Player1Final.Enabled = False
            Player2Final.Enabled = False

            'enable the Masterbutton
            MasterButton.Enabled = True
        Else
            'enable the choices
            Choice1.Enabled = True
            Choice2.Enabled = True
            Choice3.Enabled = True
            Choice4.Enabled = True
            Choice5.Enabled = True
            Choice6.Enabled = True
            Choice7.Enabled = True
            Choice8.Enabled = True
            Choice9.Enabled = True

            'set the next number in sequence
            NumberInSequence.Text = GrandFinal(question)

            'add one to question
            question += 1

            'disable the score
            Player1Final.Enabled = False
            Player2Final.Enabled = False
        End If
    End Sub
End Class