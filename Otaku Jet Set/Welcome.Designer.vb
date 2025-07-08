<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Welcome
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
        Me.btnStart = New System.Windows.Forms.Button()
        Me.Round1Loader = New System.Windows.Forms.OpenFileDialog()
        Me.Round2Loader = New System.Windows.Forms.OpenFileDialog()
        Me.Round3Loader = New System.Windows.Forms.OpenFileDialog()
        Me.PlayerLoader = New System.Windows.Forms.OpenFileDialog()
        Me.SuspendLayout()
        '
        'btnStart
        '
        Me.btnStart.Location = New System.Drawing.Point(694, 51)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(279, 440)
        Me.btnStart.TabIndex = 0
        Me.btnStart.Text = "Start Game"
        Me.btnStart.UseVisualStyleBackColor = True
        '
        'Round1Loader
        '
        Me.Round1Loader.FileName = "OpenFileDialog1"
        '
        'Round2Loader
        '
        Me.Round2Loader.FileName = "OpenFileDialog1"
        '
        'Round3Loader
        '
        Me.Round3Loader.FileName = "OpenFileDialog1"
        '
        'PlayerLoader
        '
        Me.PlayerLoader.FileName = "OpenFileDialog1"
        '
        'Welcome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 537)
        Me.Controls.Add(Me.btnStart)
        Me.Name = "Welcome"
        Me.Text = "Welcome"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnStart As Button
    Friend WithEvents Round1Loader As OpenFileDialog
    Friend WithEvents Round2Loader As OpenFileDialog
    Friend WithEvents Round3Loader As OpenFileDialog
    Friend WithEvents PlayerLoader As OpenFileDialog
End Class
