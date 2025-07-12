Public Class PlayerBoard
    Friend count As Integer = 1

    Private Sub PlayerBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Load the nine topics
        Topic1.Text = "Wendee Lee"
        Topic2.Text = "Chloe"
        Topic3.Text = "Favorite Flavor"
        Topic4.Text = "Mugen"
        Topic5.Text = "New Zealand"
        Topic6.Text = "Asuna"
        Topic7.Text = "Haseo"
        Topic8.Text = "Gundam Wing"
        Topic9.Text = "Sentai Filmworks"
    End Sub

    Sub choices()
        Select Case count
            Case 1
                'replace the correct answer with another answer
                Topic8.Text = "Progress"
            Case 2
                'replace the correct answer with another answer
                Topic4.Text = "Mayura Ichikawa"
            Case 3
                'replace the correct answer with another answer
                Topic2.Text = "The Cat and the Lizard"
            Case 4
                'replace the correct answer with another answer
                Topic5.Text = "Cosplay"
            Case 5
                'replace the correct answer with another answer
                Topic9.Text = "Top o Nerae!"
            Case 6
                'replace the correct answer with another answer
                Topic6.Text = "The Brave Wild Eagle: The Raynos vs the Zabats"
            Case 7
                'replace the correct answer with another answer
                Topic4.Text = "Recollection"
            Case 8
                'replace the correct answer with another answer
                Topic1.Text = "The Holy Woman's Anguish"
            Case 9
                'replace the correct answer with another answer
                Topic9.Text = "Reol"
            Case 10
                'replace the correct answer with another answer
                Topic4.Text = "High Card"
            Case 11
                'replace the correct answer with another answer
                Topic2.Text = "Innocent Invitation"
            Case 12
                'replace the correct answer with another answer
                Topic2.Text = "Dennō Senshi Porygon"
            Case 13
                'replace the correct answer with another answer
                Topic3.Text = "Azur Lane Queen's Orders"
            Case 14
                'replace the correct answer with another answer
                Topic1.Text = "Thaw"
            Case 15
                'replace the correct answer with another answer
                Topic1.Text = "Bryce Papenbrook"
            Case 16
                'replace the correct answer with another answer
                Topic2.Text = "Sailor Moon Cosmos"
            Case 17
                'replace the correct answer with another answer
                Topic8.Text = "Sand Land"
            Case 18
                'replace the correct answer with another answer
                Topic6.Text = "Peter Spellos"
            Case 19
                'replace the correct answer with another answer
                Topic4.Text = "The Fast and the Furious: Tokyo Drift"
            Case 20
                'replace the correct answer with another answer
                Topic9.Text = "Dropkick on my Devil! Apocalypsc Arc"
            Case 21
                'replace the correct answer with another answer
                Topic9.Text = "SSSS.Gridman"
            Case 22
                'replace the correct answer with another answer
                Topic3.Text = "Kazuto Narusaka"
            Case 23
                'replace the correct answer with another answer
                Topic6.Text = "Takashi Katagiri"
            Case 24
                'replace the correct answer with another answer
                Topic9.Text = "Dorothy Metendrez"
            Case 25
                'replace the correct answer with another answer
                Topic2.Text = "Houko Kuwashima"
            Case 26
                'replace the correct answer with another answer
                Topic8.Text = "Pokémon poaching"
        End Select

        count += 1
    End Sub
End Class