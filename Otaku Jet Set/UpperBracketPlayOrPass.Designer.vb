<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpperBracketPlayOrPass
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Player2 = New System.Windows.Forms.Label()
        Me.Player1 = New System.Windows.Forms.Label()
        Me.Player1Score = New System.Windows.Forms.Label()
        Me.Player2Score = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Player2YenScore = New System.Windows.Forms.Label()
        Me.Player1YenScore = New System.Windows.Forms.Label()
        Me.Player2Yen = New System.Windows.Forms.Label()
        Me.Player1Yen = New System.Windows.Forms.Label()
        Me.PassButton = New System.Windows.Forms.Button()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Player2
        '
        Me.Player2.AutoSize = True
        Me.Player2.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2.Location = New System.Drawing.Point(725, 372)
        Me.Player2.Name = "Player2"
        Me.Player2.Size = New System.Drawing.Size(122, 33)
        Me.Player2.TabIndex = 17
        Me.Player2.Text = "Player 2"
        '
        'Player1
        '
        Me.Player1.AutoSize = True
        Me.Player1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1.Location = New System.Drawing.Point(157, 372)
        Me.Player1.Name = "Player1"
        Me.Player1.Size = New System.Drawing.Size(122, 33)
        Me.Player1.TabIndex = 16
        Me.Player1.Text = "Player 1"
        '
        'Player1Score
        '
        Me.Player1Score.AutoSize = True
        Me.Player1Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1Score.Location = New System.Drawing.Point(285, 372)
        Me.Player1Score.Name = "Player1Score"
        Me.Player1Score.Size = New System.Drawing.Size(31, 33)
        Me.Player1Score.TabIndex = 22
        Me.Player1Score.Text = "0"
        '
        'Player2Score
        '
        Me.Player2Score.AutoSize = True
        Me.Player2Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2Score.Location = New System.Drawing.Point(889, 372)
        Me.Player2Score.Name = "Player2Score"
        Me.Player2Score.Size = New System.Drawing.Size(31, 33)
        Me.Player2Score.TabIndex = 23
        Me.Player2Score.Text = "0"
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(423, 433)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(211, 23)
        Me.Button3.TabIndex = 24
        Me.Button3.Text = "Lower Bracket Final"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Player2YenScore
        '
        Me.Player2YenScore.AutoSize = True
        Me.Player2YenScore.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2YenScore.Location = New System.Drawing.Point(783, 433)
        Me.Player2YenScore.Name = "Player2YenScore"
        Me.Player2YenScore.Size = New System.Drawing.Size(31, 33)
        Me.Player2YenScore.TabIndex = 51
        Me.Player2YenScore.Text = "0"
        '
        'Player1YenScore
        '
        Me.Player1YenScore.AutoSize = True
        Me.Player1YenScore.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1YenScore.Location = New System.Drawing.Point(232, 433)
        Me.Player1YenScore.Name = "Player1YenScore"
        Me.Player1YenScore.Size = New System.Drawing.Size(31, 33)
        Me.Player1YenScore.TabIndex = 50
        Me.Player1YenScore.Text = "0"
        '
        'Player2Yen
        '
        Me.Player2Yen.AutoSize = True
        Me.Player2Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2Yen.Location = New System.Drawing.Point(746, 433)
        Me.Player2Yen.Name = "Player2Yen"
        Me.Player2Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player2Yen.TabIndex = 49
        Me.Player2Yen.Text = "¥"
        '
        'Player1Yen
        '
        Me.Player1Yen.AutoSize = True
        Me.Player1Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1Yen.Location = New System.Drawing.Point(195, 433)
        Me.Player1Yen.Name = "Player1Yen"
        Me.Player1Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player1Yen.TabIndex = 48
        Me.Player1Yen.Text = "¥"
        '
        'PassButton
        '
        Me.PassButton.Location = New System.Drawing.Point(562, 12)
        Me.PassButton.Name = "PassButton"
        Me.PassButton.Size = New System.Drawing.Size(285, 76)
        Me.PassButton.TabIndex = 55
        Me.PassButton.Text = "Pass"
        Me.PassButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Location = New System.Drawing.Point(228, 12)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(285, 76)
        Me.PlayButton.TabIndex = 54
        Me.PlayButton.Text = "Play"
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(694, 269)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(267, 76)
        Me.Button2.TabIndex = 53
        Me.Button2.Text = "Button2"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(105, 269)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(267, 76)
        Me.Button1.TabIndex = 52
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(298, 146)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(501, 117)
        Me.Button4.TabIndex = 56
        Me.Button4.Text = "Start Upper Bracket"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'UpperBracketPlayOrPass
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 537)
        Me.Controls.Add(Me.PassButton)
        Me.Controls.Add(Me.PlayButton)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Player2YenScore)
        Me.Controls.Add(Me.Player1YenScore)
        Me.Controls.Add(Me.Player2Yen)
        Me.Controls.Add(Me.Player1Yen)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Player2Score)
        Me.Controls.Add(Me.Player1Score)
        Me.Controls.Add(Me.Player2)
        Me.Controls.Add(Me.Player1)
        Me.Name = "UpperBracketPlayOrPass"
        Me.Text = "Upper Bracket Play Or Pass"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player2 As Label
    Friend WithEvents Player1 As Label
    Friend WithEvents Player1Score As Label
    Friend WithEvents Player2Score As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Player2YenScore As Label
    Friend WithEvents Player1YenScore As Label
    Friend WithEvents Player2Yen As Label
    Friend WithEvents Player1Yen As Label
    Friend WithEvents PassButton As Button
    Friend WithEvents PlayButton As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button4 As Button
End Class
