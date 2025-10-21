<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.btnShowTopProducts = New System.Windows.Forms.Button()
        Me.clbProducts = New System.Windows.Forms.CheckedListBox()
        Me.SuspendLayout()
        '
        'btnShowTopProducts
        '
        Me.btnShowTopProducts.Location = New System.Drawing.Point(319, 68)
        Me.btnShowTopProducts.Name = "btnShowTopProducts"
        Me.btnShowTopProducts.Size = New System.Drawing.Size(75, 23)
        Me.btnShowTopProducts.TabIndex = 0
        Me.btnShowTopProducts.Text = "Button1"
        Me.btnShowTopProducts.UseVisualStyleBackColor = True
        '
        'clbProducts
        '
        Me.clbProducts.FormattingEnabled = True
        Me.clbProducts.Location = New System.Drawing.Point(162, 156)
        Me.clbProducts.Name = "clbProducts"
        Me.clbProducts.Size = New System.Drawing.Size(377, 184)
        Me.clbProducts.TabIndex = 1
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.clbProducts)
        Me.Controls.Add(Me.btnShowTopProducts)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnShowTopProducts As Button
    Friend WithEvents clbProducts As CheckedListBox
End Class
