<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EnterHost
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
        Me.Player5 = New System.Windows.Forms.Label()
        Me.Player4 = New System.Windows.Forms.Label()
        Me.Player3 = New System.Windows.Forms.Label()
        Me.Player2 = New System.Windows.Forms.Label()
        Me.Player1 = New System.Windows.Forms.Label()
        Me.StartRound1 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Player5
        '
        Me.Player5.AutoSize = True
        Me.Player5.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player5.Location = New System.Drawing.Point(840, 388)
        Me.Player5.Name = "Player5"
        Me.Player5.Size = New System.Drawing.Size(122, 33)
        Me.Player5.TabIndex = 23
        Me.Player5.Text = "Player 5"
        '
        'Player4
        '
        Me.Player4.AutoSize = True
        Me.Player4.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player4.Location = New System.Drawing.Point(683, 388)
        Me.Player4.Name = "Player4"
        Me.Player4.Size = New System.Drawing.Size(122, 33)
        Me.Player4.TabIndex = 22
        Me.Player4.Text = "Player 4"
        '
        'Player3
        '
        Me.Player3.AutoSize = True
        Me.Player3.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player3.Location = New System.Drawing.Point(488, 388)
        Me.Player3.Name = "Player3"
        Me.Player3.Size = New System.Drawing.Size(122, 33)
        Me.Player3.TabIndex = 21
        Me.Player3.Text = "Player 3"
        '
        'Player2
        '
        Me.Player2.AutoSize = True
        Me.Player2.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player2.Location = New System.Drawing.Point(265, 388)
        Me.Player2.Name = "Player2"
        Me.Player2.Size = New System.Drawing.Size(122, 33)
        Me.Player2.TabIndex = 20
        Me.Player2.Text = "Player 2"
        '
        'Player1
        '
        Me.Player1.AutoSize = True
        Me.Player1.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Player1.Location = New System.Drawing.Point(85, 388)
        Me.Player1.Name = "Player1"
        Me.Player1.Size = New System.Drawing.Size(122, 33)
        Me.Player1.TabIndex = 19
        Me.Player1.Text = "Player 1"
        '
        'StartRound1
        '
        Me.StartRound1.Location = New System.Drawing.Point(689, 47)
        Me.StartRound1.Name = "StartRound1"
        Me.StartRound1.Size = New System.Drawing.Size(329, 278)
        Me.StartRound1.TabIndex = 24
        Me.StartRound1.Text = "Start Round 1"
        Me.StartRound1.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Otaku_Jet_Set.My.Resources.Resources.Otaku_Jet_Set
        Me.PictureBox1.Location = New System.Drawing.Point(60, 86)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(576, 192)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 25
        Me.PictureBox1.TabStop = False
        '
        'EnterHost
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 537)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.StartRound1)
        Me.Controls.Add(Me.Player5)
        Me.Controls.Add(Me.Player4)
        Me.Controls.Add(Me.Player3)
        Me.Controls.Add(Me.Player2)
        Me.Controls.Add(Me.Player1)
        Me.Name = "EnterHost"
        Me.Text = "Enter Host"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Player5 As Label
    Friend WithEvents Player4 As Label
    Friend WithEvents Player3 As Label
    Friend WithEvents Player2 As Label
    Friend WithEvents Player1 As Label
    Friend WithEvents StartRound1 As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
