Public Class GrandFinalSelection
    Private Sub GrandFinalSelection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'setup playerboard
        PlayerBoard.Topic4.Visible = False
        PlayerBoard.Topic6.Visible = False

        PlayerBoard.Player1Final.Visible = False
        PlayerBoard.Player2Final.Visible = False
        PlayerBoard.Player1FinalScore.Visible = False
        PlayerBoard.Player2FinalScore.Visible = False
        PlayerBoard.Player1YenScore.Visible = False
        PlayerBoard.Player2YenScore.Visible = False
        PlayerBoard.Player1YenFinal.Visible = False
        PlayerBoard.Player2YenFinal.Visible = False

        PlayerBoard.Player1FinalScore.Text = "0"
        PlayerBoard.Player2FinalScore.Text = "0"

    End Sub

    Private Sub GrandFinalSelection_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        'closing the host window ends the game
        Application.Exit()
    End Sub

    Private Sub SetAButton_Click(sender As Object, e As EventArgs) Handles SetAButton.Click
        'load up Grand Final Board with Set A
        GrandFinalBoard.GrandFinal(0) = 4
        GrandFinalBoard.GrandFinal(1) = 2
        GrandFinalBoard.GrandFinal(2) = 1
        GrandFinalBoard.GrandFinal(3) = 8
        GrandFinalBoard.GrandFinal(4) = 6
        GrandFinalBoard.GrandFinal(5) = 5
        GrandFinalBoard.GrandFinal(6) = 7
        GrandFinalBoard.GrandFinal(7) = 3
        GrandFinalBoard.GrandFinal(8) = 9

        'show the Grand Final Board
        GrandFinalBoard.Show()

        'hide the selection form
        Me.Hide()
    End Sub

    Private Sub SetBButton_Click(sender As Object, e As EventArgs) Handles SetBButton.Click
        'load up Grand Final Board with Set B
        GrandFinalBoard.GrandFinal(0) = 2
        GrandFinalBoard.GrandFinal(1) = 7
        GrandFinalBoard.GrandFinal(2) = 9
        GrandFinalBoard.GrandFinal(3) = 6
        GrandFinalBoard.GrandFinal(4) = 8
        GrandFinalBoard.GrandFinal(5) = 1
        GrandFinalBoard.GrandFinal(6) = 3
        GrandFinalBoard.GrandFinal(7) = 5
        GrandFinalBoard.GrandFinal(8) = 4

        'show the Grand Final Board
        GrandFinalBoard.Show()

        'hide the selection form
        Me.Hide()
    End Sub

    Private Sub SetCButton_Click(sender As Object, e As EventArgs) Handles SetCButton.Click
        'load up Grand Final Board with Set C
        GrandFinalBoard.GrandFinal(0) = 3
        GrandFinalBoard.GrandFinal(1) = 8
        GrandFinalBoard.GrandFinal(2) = 5
        GrandFinalBoard.GrandFinal(3) = 6
        GrandFinalBoard.GrandFinal(4) = 4
        GrandFinalBoard.GrandFinal(5) = 2
        GrandFinalBoard.GrandFinal(6) = 9
        GrandFinalBoard.GrandFinal(7) = 1
        GrandFinalBoard.GrandFinal(8) = 7

        'show the Grand Final Board
        GrandFinalBoard.Show()

        'hide the selection form
        Me.Hide()
    End Sub

End Class