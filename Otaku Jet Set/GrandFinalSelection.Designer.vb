<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GrandFinalSelection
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
        Me.SetAButton = New System.Windows.Forms.Button()
        Me.SetBButton = New System.Windows.Forms.Button()
        Me.SetCButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'SetAButton
        '
        Me.SetAButton.Location = New System.Drawing.Point(68, 166)
        Me.SetAButton.Name = "SetAButton"
        Me.SetAButton.Size = New System.Drawing.Size(260, 194)
        Me.SetAButton.TabIndex = 0
        Me.SetAButton.Text = "Set A"
        Me.SetAButton.UseVisualStyleBackColor = True
        '
        'SetBButton
        '
        Me.SetBButton.Location = New System.Drawing.Point(403, 166)
        Me.SetBButton.Name = "SetBButton"
        Me.SetBButton.Size = New System.Drawing.Size(260, 194)
        Me.SetBButton.TabIndex = 1
        Me.SetBButton.Text = "Set B"
        Me.SetBButton.UseVisualStyleBackColor = True
        '
        'SetCButton
        '
        Me.SetCButton.Location = New System.Drawing.Point(718, 166)
        Me.SetCButton.Name = "SetCButton"
        Me.SetCButton.Size = New System.Drawing.Size(260, 194)
        Me.SetCButton.TabIndex = 2
        Me.SetCButton.Text = "Set C"
        Me.SetCButton.UseVisualStyleBackColor = True
        '
        'GrandFinalSelection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 537)
        Me.Controls.Add(Me.SetCButton)
        Me.Controls.Add(Me.SetBButton)
        Me.Controls.Add(Me.SetAButton)
        Me.Name = "GrandFinalSelection"
        Me.Text = "Grand Final Selection"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SetAButton As Button
    Friend WithEvents SetBButton As Button
    Friend WithEvents SetCButton As Button
End Class
