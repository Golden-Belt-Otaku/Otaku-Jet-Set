<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InTheRed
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
        Me.components = New System.ComponentModel.Container()
        Me.Player1Button = New System.Windows.Forms.Button()
        Me.Player2Button = New System.Windows.Forms.Button()
        Me.Player3Button = New System.Windows.Forms.Button()
        Me.Player4Button = New System.Windows.Forms.Button()
        Me.Player5Button = New System.Windows.Forms.Button()
        Me.Player1 = New System.Windows.Forms.Label()
        Me.Player2 = New System.Windows.Forms.Label()
        Me.Player3 = New System.Windows.Forms.Label()
        Me.Player4 = New System.Windows.Forms.Label()
        Me.Player5 = New System.Windows.Forms.Label()
        Me.RoundClock = New System.Windows.Forms.Label()
        Me.MasterButton = New System.Windows.Forms.Button()
        Me.Reset = New System.Windows.Forms.Button()
        Me.QuestionSec = New System.Windows.Forms.Label()
        Me.QuestionTenths = New System.Windows.Forms.Label()
        Me.QuestionPoint = New System.Windows.Forms.Label()
        Me.Player1Yen = New System.Windows.Forms.Label()
        Me.Player2Yen = New System.Windows.Forms.Label()
        Me.Player3Yen = New System.Windows.Forms.Label()
        Me.Player4Yen = New System.Windows.Forms.Label()
        Me.Player5Yen = New System.Windows.Forms.Label()
        Me.QuestionValueYen = New System.Windows.Forms.Label()
        Me.QuestionValue = New System.Windows.Forms.Label()
        Me.Player1Score = New System.Windows.Forms.Label()
        Me.Player2Score = New System.Windows.Forms.Label()
        Me.Player3Score = New System.Windows.Forms.Label()
        Me.Player4Score = New System.Windows.Forms.Label()
        Me.Player5Score = New System.Windows.Forms.Label()
        Me.QuestionsRemaining = New System.Windows.Forms.Label()
        Me.Choice1 = New System.Windows.Forms.Button()
        Me.Choice2 = New System.Windows.Forms.Button()
        Me.Choice3 = New System.Windows.Forms.Button()
        Me.Choice4 = New System.Windows.Forms.Button()
        Me.Choice5 = New System.Windows.Forms.Button()
        Me.Choice6 = New System.Windows.Forms.Button()
        Me.Choice7 = New System.Windows.Forms.Button()
        Me.Choice8 = New System.Windows.Forms.Button()
        Me.Choice9 = New System.Windows.Forms.Button()
        Me.Round = New System.Windows.Forms.Timer(Me.components)
        Me.Question = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Player1Button
        '
        Me.Player1Button.Location = New System.Drawing.Point(28, 60)
        Me.Player1Button.Name = "Player1Button"
        Me.Player1Button.Size = New System.Drawing.Size(217, 40)
        Me.Player1Button.TabIndex = 9
        Me.Player1Button.Text = "Player 1"
        Me.Player1Button.UseVisualStyleBackColor = True
        '
        'Player2Button
        '
        Me.Player2Button.Location = New System.Drawing.Point(28, 127)
        Me.Player2Button.Name = "Player2Button"
        Me.Player2Button.Size = New System.Drawing.Size(217, 40)
        Me.Player2Button.TabIndex = 10
        Me.Player2Button.Text = "Player 2"
        Me.Player2Button.UseVisualStyleBackColor = True
        '
        'Player3Button
        '
        Me.Player3Button.Location = New System.Drawing.Point(28, 198)
        Me.Player3Button.Name = "Player3Button"
        Me.Player3Button.Size = New System.Drawing.Size(217, 40)
        Me.Player3Button.TabIndex = 11
        Me.Player3Button.Text = "Player 3"
        Me.Player3Button.UseVisualStyleBackColor = True
        '
        'Player4Button
        '
        Me.Player4Button.Location = New System.Drawing.Point(28, 264)
        Me.Player4Button.Name = "Player4Button"
        Me.Player4Button.Size = New System.Drawing.Size(217, 40)
        Me.Player4Button.TabIndex = 12
        Me.Player4Button.Text = "Player 4"
        Me.Player4Button.UseVisualStyleBackColor = True
        '
        'Player5Button
        '
        Me.Player5Button.Location = New System.Drawing.Point(28, 327)
        Me.Player5Button.Name = "Player5Button"
        Me.Player5Button.Size = New System.Drawing.Size(217, 40)
        Me.Player5Button.TabIndex = 13
        Me.Player5Button.Text = "Player 5"
        Me.Player5Button.UseVisualStyleBackColor = True
        '
        'Player1
        '
        Me.Player1.AutoSize = True
        Me.Player1.BackColor = System.Drawing.Color.Green
        Me.Player1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1.ForeColor = System.Drawing.Color.White
        Me.Player1.Location = New System.Drawing.Point(80, 418)
        Me.Player1.Name = "Player1"
        Me.Player1.Size = New System.Drawing.Size(122, 33)
        Me.Player1.TabIndex = 14
        Me.Player1.Text = "Player 1"
        '
        'Player2
        '
        Me.Player2.AutoSize = True
        Me.Player2.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2.Location = New System.Drawing.Point(260, 418)
        Me.Player2.Name = "Player2"
        Me.Player2.Size = New System.Drawing.Size(122, 33)
        Me.Player2.TabIndex = 15
        Me.Player2.Text = "Player 2"
        '
        'Player3
        '
        Me.Player3.AutoSize = True
        Me.Player3.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player3.Location = New System.Drawing.Point(483, 418)
        Me.Player3.Name = "Player3"
        Me.Player3.Size = New System.Drawing.Size(122, 33)
        Me.Player3.TabIndex = 16
        Me.Player3.Text = "Player 3"
        '
        'Player4
        '
        Me.Player4.AutoSize = True
        Me.Player4.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player4.Location = New System.Drawing.Point(678, 418)
        Me.Player4.Name = "Player4"
        Me.Player4.Size = New System.Drawing.Size(122, 33)
        Me.Player4.TabIndex = 17
        Me.Player4.Text = "Player 4"
        '
        'Player5
        '
        Me.Player5.AutoSize = True
        Me.Player5.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player5.Location = New System.Drawing.Point(835, 418)
        Me.Player5.Name = "Player5"
        Me.Player5.Size = New System.Drawing.Size(122, 33)
        Me.Player5.TabIndex = 18
        Me.Player5.Text = "Player 5"
        '
        'RoundClock
        '
        Me.RoundClock.AutoSize = True
        Me.RoundClock.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundClock.Location = New System.Drawing.Point(472, 9)
        Me.RoundClock.Name = "RoundClock"
        Me.RoundClock.Size = New System.Drawing.Size(47, 33)
        Me.RoundClock.TabIndex = 29
        Me.RoundClock.Text = "60"
        '
        'MasterButton
        '
        Me.MasterButton.Location = New System.Drawing.Point(28, 9)
        Me.MasterButton.Name = "MasterButton"
        Me.MasterButton.Size = New System.Drawing.Size(217, 45)
        Me.MasterButton.TabIndex = 32
        Me.MasterButton.Text = "Start Clock"
        Me.MasterButton.UseVisualStyleBackColor = True
        '
        'Reset
        '
        Me.Reset.Location = New System.Drawing.Point(283, 153)
        Me.Reset.Name = "Reset"
        Me.Reset.Size = New System.Drawing.Size(99, 51)
        Me.Reset.TabIndex = 34
        Me.Reset.Text = "Reset"
        Me.Reset.UseVisualStyleBackColor = True
        '
        'QuestionSec
        '
        Me.QuestionSec.AutoSize = True
        Me.QuestionSec.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionSec.Location = New System.Drawing.Point(633, 9)
        Me.QuestionSec.Name = "QuestionSec"
        Me.QuestionSec.Size = New System.Drawing.Size(31, 33)
        Me.QuestionSec.TabIndex = 36
        Me.QuestionSec.Text = "5"
        '
        'QuestionTenths
        '
        Me.QuestionTenths.AutoSize = True
        Me.QuestionTenths.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionTenths.Location = New System.Drawing.Point(696, 9)
        Me.QuestionTenths.Name = "QuestionTenths"
        Me.QuestionTenths.Size = New System.Drawing.Size(31, 33)
        Me.QuestionTenths.TabIndex = 37
        Me.QuestionTenths.Text = "0"
        '
        'QuestionPoint
        '
        Me.QuestionPoint.AutoSize = True
        Me.QuestionPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionPoint.Location = New System.Drawing.Point(667, 9)
        Me.QuestionPoint.Name = "QuestionPoint"
        Me.QuestionPoint.Size = New System.Drawing.Size(23, 33)
        Me.QuestionPoint.TabIndex = 38
        Me.QuestionPoint.Text = "."
        '
        'Player1Yen
        '
        Me.Player1Yen.AutoSize = True
        Me.Player1Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1Yen.Location = New System.Drawing.Point(80, 473)
        Me.Player1Yen.Name = "Player1Yen"
        Me.Player1Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player1Yen.TabIndex = 39
        Me.Player1Yen.Text = "¥"
        '
        'Player2Yen
        '
        Me.Player2Yen.AutoSize = True
        Me.Player2Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2Yen.Location = New System.Drawing.Point(260, 473)
        Me.Player2Yen.Name = "Player2Yen"
        Me.Player2Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player2Yen.TabIndex = 40
        Me.Player2Yen.Text = "¥"
        '
        'Player3Yen
        '
        Me.Player3Yen.AutoSize = True
        Me.Player3Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player3Yen.Location = New System.Drawing.Point(483, 473)
        Me.Player3Yen.Name = "Player3Yen"
        Me.Player3Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player3Yen.TabIndex = 41
        Me.Player3Yen.Text = "¥"
        '
        'Player4Yen
        '
        Me.Player4Yen.AutoSize = True
        Me.Player4Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player4Yen.Location = New System.Drawing.Point(678, 473)
        Me.Player4Yen.Name = "Player4Yen"
        Me.Player4Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player4Yen.TabIndex = 42
        Me.Player4Yen.Text = "¥"
        '
        'Player5Yen
        '
        Me.Player5Yen.AutoSize = True
        Me.Player5Yen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player5Yen.Location = New System.Drawing.Point(835, 473)
        Me.Player5Yen.Name = "Player5Yen"
        Me.Player5Yen.Size = New System.Drawing.Size(31, 33)
        Me.Player5Yen.TabIndex = 43
        Me.Player5Yen.Text = "¥"
        '
        'QuestionValueYen
        '
        Me.QuestionValueYen.AutoSize = True
        Me.QuestionValueYen.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionValueYen.Location = New System.Drawing.Point(820, 9)
        Me.QuestionValueYen.Name = "QuestionValueYen"
        Me.QuestionValueYen.Size = New System.Drawing.Size(31, 33)
        Me.QuestionValueYen.TabIndex = 44
        Me.QuestionValueYen.Text = "¥"
        '
        'QuestionValue
        '
        Me.QuestionValue.AutoSize = True
        Me.QuestionValue.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionValue.Location = New System.Drawing.Point(857, 9)
        Me.QuestionValue.Name = "QuestionValue"
        Me.QuestionValue.Size = New System.Drawing.Size(47, 33)
        Me.QuestionValue.TabIndex = 45
        Me.QuestionValue.Text = "25"
        '
        'Player1Score
        '
        Me.Player1Score.AutoSize = True
        Me.Player1Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1Score.Location = New System.Drawing.Point(117, 473)
        Me.Player1Score.Name = "Player1Score"
        Me.Player1Score.Size = New System.Drawing.Size(31, 33)
        Me.Player1Score.TabIndex = 46
        Me.Player1Score.Text = "0"
        '
        'Player2Score
        '
        Me.Player2Score.AutoSize = True
        Me.Player2Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2Score.Location = New System.Drawing.Point(297, 473)
        Me.Player2Score.Name = "Player2Score"
        Me.Player2Score.Size = New System.Drawing.Size(31, 33)
        Me.Player2Score.TabIndex = 47
        Me.Player2Score.Text = "0"
        '
        'Player3Score
        '
        Me.Player3Score.AutoSize = True
        Me.Player3Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player3Score.Location = New System.Drawing.Point(520, 473)
        Me.Player3Score.Name = "Player3Score"
        Me.Player3Score.Size = New System.Drawing.Size(31, 33)
        Me.Player3Score.TabIndex = 48
        Me.Player3Score.Text = "0"
        '
        'Player4Score
        '
        Me.Player4Score.AutoSize = True
        Me.Player4Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player4Score.Location = New System.Drawing.Point(715, 473)
        Me.Player4Score.Name = "Player4Score"
        Me.Player4Score.Size = New System.Drawing.Size(31, 33)
        Me.Player4Score.TabIndex = 49
        Me.Player4Score.Text = "0"
        '
        'Player5Score
        '
        Me.Player5Score.AutoSize = True
        Me.Player5Score.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player5Score.Location = New System.Drawing.Point(872, 473)
        Me.Player5Score.Name = "Player5Score"
        Me.Player5Score.Size = New System.Drawing.Size(31, 33)
        Me.Player5Score.TabIndex = 50
        Me.Player5Score.Text = "0"
        '
        'QuestionsRemaining
        '
        Me.QuestionsRemaining.AutoSize = True
        Me.QuestionsRemaining.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuestionsRemaining.Location = New System.Drawing.Point(319, 9)
        Me.QuestionsRemaining.Name = "QuestionsRemaining"
        Me.QuestionsRemaining.Size = New System.Drawing.Size(47, 33)
        Me.QuestionsRemaining.TabIndex = 51
        Me.QuestionsRemaining.Text = "12"
        '
        'Choice1
        '
        Me.Choice1.Location = New System.Drawing.Point(425, 60)
        Me.Choice1.Name = "Choice1"
        Me.Choice1.Size = New System.Drawing.Size(145, 93)
        Me.Choice1.TabIndex = 0
        Me.Choice1.Text = "Choice 1"
        Me.Choice1.UseVisualStyleBackColor = True
        '
        'Choice2
        '
        Me.Choice2.Location = New System.Drawing.Point(622, 60)
        Me.Choice2.Name = "Choice2"
        Me.Choice2.Size = New System.Drawing.Size(135, 93)
        Me.Choice2.TabIndex = 1
        Me.Choice2.Text = "Choice 2"
        Me.Choice2.UseVisualStyleBackColor = True
        '
        'Choice3
        '
        Me.Choice3.Location = New System.Drawing.Point(807, 60)
        Me.Choice3.Name = "Choice3"
        Me.Choice3.Size = New System.Drawing.Size(147, 93)
        Me.Choice3.TabIndex = 2
        Me.Choice3.Text = "Choice 3"
        Me.Choice3.UseVisualStyleBackColor = True
        '
        'Choice4
        '
        Me.Choice4.Location = New System.Drawing.Point(425, 172)
        Me.Choice4.Name = "Choice4"
        Me.Choice4.Size = New System.Drawing.Size(145, 93)
        Me.Choice4.TabIndex = 3
        Me.Choice4.Text = "Choice 4"
        Me.Choice4.UseVisualStyleBackColor = True
        '
        'Choice5
        '
        Me.Choice5.Location = New System.Drawing.Point(622, 172)
        Me.Choice5.Name = "Choice5"
        Me.Choice5.Size = New System.Drawing.Size(135, 93)
        Me.Choice5.TabIndex = 4
        Me.Choice5.Text = "Choice 5"
        Me.Choice5.UseVisualStyleBackColor = True
        '
        'Choice6
        '
        Me.Choice6.Location = New System.Drawing.Point(807, 172)
        Me.Choice6.Name = "Choice6"
        Me.Choice6.Size = New System.Drawing.Size(147, 93)
        Me.Choice6.TabIndex = 5
        Me.Choice6.Text = "Choice 6"
        Me.Choice6.UseVisualStyleBackColor = True
        '
        'Choice7
        '
        Me.Choice7.Location = New System.Drawing.Point(425, 301)
        Me.Choice7.Name = "Choice7"
        Me.Choice7.Size = New System.Drawing.Size(145, 93)
        Me.Choice7.TabIndex = 6
        Me.Choice7.Text = "Choice 7"
        Me.Choice7.UseVisualStyleBackColor = True
        '
        'Choice8
        '
        Me.Choice8.Location = New System.Drawing.Point(622, 301)
        Me.Choice8.Name = "Choice8"
        Me.Choice8.Size = New System.Drawing.Size(135, 93)
        Me.Choice8.TabIndex = 7
        Me.Choice8.Text = "Choice 8"
        Me.Choice8.UseVisualStyleBackColor = True
        '
        'Choice9
        '
        Me.Choice9.Location = New System.Drawing.Point(807, 301)
        Me.Choice9.Name = "Choice9"
        Me.Choice9.Size = New System.Drawing.Size(147, 93)
        Me.Choice9.TabIndex = 8
        Me.Choice9.Text = "Choice 9"
        Me.Choice9.UseVisualStyleBackColor = True
        '
        'Round
        '
        Me.Round.Interval = 1000
        '
        'Question
        '
        '
        'InTheRed
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 537)
        Me.Controls.Add(Me.QuestionsRemaining)
        Me.Controls.Add(Me.Player5Score)
        Me.Controls.Add(Me.Player4Score)
        Me.Controls.Add(Me.Player3Score)
        Me.Controls.Add(Me.Player2Score)
        Me.Controls.Add(Me.Player1Score)
        Me.Controls.Add(Me.QuestionValue)
        Me.Controls.Add(Me.QuestionValueYen)
        Me.Controls.Add(Me.Player5Yen)
        Me.Controls.Add(Me.Player4Yen)
        Me.Controls.Add(Me.Player3Yen)
        Me.Controls.Add(Me.Player2Yen)
        Me.Controls.Add(Me.Player1Yen)
        Me.Controls.Add(Me.QuestionPoint)
        Me.Controls.Add(Me.QuestionTenths)
        Me.Controls.Add(Me.QuestionSec)
        Me.Controls.Add(Me.Reset)
        Me.Controls.Add(Me.MasterButton)
        Me.Controls.Add(Me.RoundClock)
        Me.Controls.Add(Me.Player5)
        Me.Controls.Add(Me.Player4)
        Me.Controls.Add(Me.Player3)
        Me.Controls.Add(Me.Player2)
        Me.Controls.Add(Me.Player1)
        Me.Controls.Add(Me.Player5Button)
        Me.Controls.Add(Me.Player4Button)
        Me.Controls.Add(Me.Player3Button)
        Me.Controls.Add(Me.Player2Button)
        Me.Controls.Add(Me.Player1Button)
        Me.Controls.Add(Me.Choice9)
        Me.Controls.Add(Me.Choice8)
        Me.Controls.Add(Me.Choice7)
        Me.Controls.Add(Me.Choice6)
        Me.Controls.Add(Me.Choice5)
        Me.Controls.Add(Me.Choice4)
        Me.Controls.Add(Me.Choice3)
        Me.Controls.Add(Me.Choice2)
        Me.Controls.Add(Me.Choice1)
        Me.Name = "InTheRed"
        Me.Text = "In The Red"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Player1Button As Button
    Friend WithEvents Player2Button As Button
    Friend WithEvents Player3Button As Button
    Friend WithEvents Player4Button As Button
    Friend WithEvents Player5Button As Button
    Friend WithEvents Player1 As Label
    Friend WithEvents Player2 As Label
    Friend WithEvents Player3 As Label
    Friend WithEvents Player4 As Label
    Friend WithEvents Player5 As Label
    Friend WithEvents RoundClock As Label
    Friend WithEvents MasterButton As Button
    Friend WithEvents Reset As Button
    Friend WithEvents QuestionSec As Label
    Friend WithEvents QuestionTenths As Label
    Friend WithEvents QuestionPoint As Label
    Friend WithEvents Player1Yen As Label
    Friend WithEvents Player2Yen As Label
    Friend WithEvents Player3Yen As Label
    Friend WithEvents Player4Yen As Label
    Friend WithEvents Player5Yen As Label
    Friend WithEvents QuestionValueYen As Label
    Friend WithEvents QuestionValue As Label
    Friend WithEvents Player1Score As Label
    Friend WithEvents Player2Score As Label
    Friend WithEvents Player3Score As Label
    Friend WithEvents Player4Score As Label
    Friend WithEvents Player5Score As Label
    Friend WithEvents QuestionsRemaining As Label
    Friend WithEvents Choice1 As Button
    Friend WithEvents Choice2 As Button
    Friend WithEvents Choice3 As Button
    Friend WithEvents Choice4 As Button
    Friend WithEvents Choice5 As Button
    Friend WithEvents Choice6 As Button
    Friend WithEvents Choice7 As Button
    Friend WithEvents Choice8 As Button
    Friend WithEvents Choice9 As Button
    Friend WithEvents Round As Timer
    Friend WithEvents Question As Timer
End Class
