Imports AForge.Video
Imports AForge.Video.DirectShow

Public Class WebcamCaptureForm

    Public CapturedImage As Image = Nothing
    Private videoSource As VideoCaptureDevice
    Private lastFrame As Image = Nothing

    Private Sub WebcamCaptureForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnSavePhoto.Enabled = False
        btnRetake.Enabled = False
        StartCamera()
    End Sub

    Private Sub StartCamera()
        Try
            Dim videoDevices As New FilterInfoCollection(FilterCategory.VideoInputDevice)
            If videoDevices.Count = 0 Then
                MessageBox.Show("No webcam found.", "Webcam", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            videoSource = New VideoCaptureDevice(videoDevices(0).MonikerString)
            AddHandler videoSource.NewFrame, AddressOf VideoSource_NewFrame
            videoSource.Start()
        Catch ex As Exception
            MessageBox.Show("Cannot start webcam: " & ex.Message)
        End Try
    End Sub

    Private Sub VideoSource_NewFrame(sender As Object, eventArgs As NewFrameEventArgs)
        Dim bmp As Bitmap = CType(eventArgs.Frame.Clone(), Bitmap)
        If picWebcam.InvokeRequired Then
            picWebcam.Invoke(Sub() picWebcam.Image = bmp)
        Else
            picWebcam.Image = bmp
        End If
        lastFrame = bmp
    End Sub

    Private Sub btnCapture_Click(sender As Object, e As EventArgs) Handles btnCapture.Click
        If lastFrame IsNot Nothing Then
            picWebcam.Image = CType(lastFrame.Clone(), Bitmap)
            CapturedImage = CType(lastFrame.Clone(), Bitmap)
            StopCamera()
            btnSavePhoto.Enabled = True
            btnRetake.Enabled = True
            btnCapture.Enabled = False
        End If
    End Sub

    Private Sub btnSavePhoto_Click(sender As Object, e As EventArgs) Handles btnSavePhoto.Click
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnRetake_Click(sender As Object, e As EventArgs) Handles btnRetake.Click
        CapturedImage = Nothing
        btnSavePhoto.Enabled = False
        btnRetake.Enabled = False
        btnCapture.Enabled = True
        StartCamera()
    End Sub

    Private Sub btnCancelCam_Click(sender As Object, e As EventArgs) Handles btnCancelCam.Click
        CapturedImage = Nothing
        StopCamera()
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub StopCamera()
        If videoSource IsNot Nothing AndAlso videoSource.IsRunning Then
            videoSource.SignalToStop()
            videoSource.WaitForStop()
        End If
    End Sub

    Private Sub WebcamCaptureForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        StopCamera()
    End Sub

End Class