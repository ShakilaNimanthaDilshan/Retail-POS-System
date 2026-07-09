<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WebcamCaptureForm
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
        Me.picWebcam = New System.Windows.Forms.PictureBox()
        Me.btnCapture = New System.Windows.Forms.Button()
        Me.btnSavePhoto = New System.Windows.Forms.Button()
        Me.btnRetake = New System.Windows.Forms.Button()
        Me.btnCancelCam = New System.Windows.Forms.Button()
        CType(Me.picWebcam, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picWebcam
        '
        Me.picWebcam.BackColor = System.Drawing.Color.White
        Me.picWebcam.Location = New System.Drawing.Point(48, 29)
        Me.picWebcam.Name = "picWebcam"
        Me.picWebcam.Size = New System.Drawing.Size(450, 248)
        Me.picWebcam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picWebcam.TabIndex = 0
        Me.picWebcam.TabStop = False
        '
        'btnCapture
        '
        Me.btnCapture.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCapture.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCapture.Location = New System.Drawing.Point(164, 310)
        Me.btnCapture.Name = "btnCapture"
        Me.btnCapture.Size = New System.Drawing.Size(91, 45)
        Me.btnCapture.TabIndex = 1
        Me.btnCapture.Text = "Capture"
        Me.btnCapture.UseVisualStyleBackColor = False
        '
        'btnSavePhoto
        '
        Me.btnSavePhoto.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSavePhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSavePhoto.Location = New System.Drawing.Point(164, 376)
        Me.btnSavePhoto.Name = "btnSavePhoto"
        Me.btnSavePhoto.Size = New System.Drawing.Size(91, 45)
        Me.btnSavePhoto.TabIndex = 2
        Me.btnSavePhoto.Text = "Save"
        Me.btnSavePhoto.UseVisualStyleBackColor = False
        '
        'btnRetake
        '
        Me.btnRetake.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRetake.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRetake.Location = New System.Drawing.Point(269, 310)
        Me.btnRetake.Name = "btnRetake"
        Me.btnRetake.Size = New System.Drawing.Size(91, 45)
        Me.btnRetake.TabIndex = 3
        Me.btnRetake.Text = "Retake"
        Me.btnRetake.UseVisualStyleBackColor = False
        '
        'btnCancelCam
        '
        Me.btnCancelCam.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnCancelCam.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancelCam.Location = New System.Drawing.Point(269, 376)
        Me.btnCancelCam.Name = "btnCancelCam"
        Me.btnCancelCam.Size = New System.Drawing.Size(91, 45)
        Me.btnCancelCam.TabIndex = 4
        Me.btnCancelCam.Text = "Cancel"
        Me.btnCancelCam.UseVisualStyleBackColor = False
        '
        'WebcamCaptureForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(554, 450)
        Me.Controls.Add(Me.btnCancelCam)
        Me.Controls.Add(Me.btnRetake)
        Me.Controls.Add(Me.btnSavePhoto)
        Me.Controls.Add(Me.btnCapture)
        Me.Controls.Add(Me.picWebcam)
        Me.MaximizeBox = False
        Me.Name = "WebcamCaptureForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "WebcamCaptureForm"
        CType(Me.picWebcam, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picWebcam As PictureBox
    Friend WithEvents btnCapture As Button
    Friend WithEvents btnSavePhoto As Button
    Friend WithEvents btnRetake As Button
    Friend WithEvents btnCancelCam As Button
End Class
