<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MenuForm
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
        Me.btnBackOffice = New System.Windows.Forms.Button()
        Me.btnPOS = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnClockOut = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnBackOffice
        '
        Me.btnBackOffice.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBackOffice.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBackOffice.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.btnBackOffice.ForeColor = System.Drawing.Color.White
        Me.btnBackOffice.Location = New System.Drawing.Point(40, 33)
        Me.btnBackOffice.Name = "btnBackOffice"
        Me.btnBackOffice.Size = New System.Drawing.Size(200, 150)
        Me.btnBackOffice.TabIndex = 0
        Me.btnBackOffice.Text = "Back Office"
        Me.btnBackOffice.UseVisualStyleBackColor = False
        '
        'btnPOS
        '
        Me.btnPOS.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPOS.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.btnPOS.ForeColor = System.Drawing.Color.White
        Me.btnPOS.Location = New System.Drawing.Point(246, 33)
        Me.btnPOS.Name = "btnPOS"
        Me.btnPOS.Size = New System.Drawing.Size(200, 150)
        Me.btnPOS.TabIndex = 1
        Me.btnPOS.Text = "POS"
        Me.btnPOS.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(246, 189)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(200, 150)
        Me.btnClose.TabIndex = 3
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnClockOut
        '
        Me.btnClockOut.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnClockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClockOut.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.btnClockOut.ForeColor = System.Drawing.Color.White
        Me.btnClockOut.Location = New System.Drawing.Point(40, 189)
        Me.btnClockOut.Name = "btnClockOut"
        Me.btnClockOut.Size = New System.Drawing.Size(200, 150)
        Me.btnClockOut.TabIndex = 2
        Me.btnClockOut.Text = "Clock Out"
        Me.btnClockOut.UseVisualStyleBackColor = False
        '
        'MenuForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(478, 373)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnClockOut)
        Me.Controls.Add(Me.btnPOS)
        Me.Controls.Add(Me.btnBackOffice)
        Me.MaximizeBox = False
        Me.Name = "MenuForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MenuForm"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnBackOffice As Button
    Friend WithEvents btnPOS As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnClockOut As Button
End Class
