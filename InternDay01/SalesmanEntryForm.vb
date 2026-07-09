Imports System.Data.SqlClient
Imports System.Drawing.Imaging
Imports System.IO
Imports AForge.Video
Imports AForge.Video.DirectShow

Public Class SalesmanEntryForm

    Private _currentSalesmanID As String = ""
    Private _isEditMode As Boolean = False

    ' ── For webcam
    Private videoSource As VideoCaptureDevice
    Private capturedImage As Image = Nothing

    ' ─────────────────────────────────────────
    '  FORM LOAD
    ' ─────────────────────────────────────────
    Private Sub SalesmanEntryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStates()
        GenerateNewSalesmanID()
        SetEditMode(False)
    End Sub

    Private Sub LoadStates()
        cmbState.Items.Clear()
        cmbState.Items.AddRange(New String() {
            "", "Western", "Central", "Southern", "Northern",
            "North Western", "North Central", "Uva", "Sabaragamuwa",
            "Eastern"})
        cmbState.SelectedIndex = 0
    End Sub

    Private Sub GenerateNewSalesmanID()
        Try
            Dim cmd As New SqlCommand(
                "SELECT TOP 1 SalesmanID FROM Salesmans ORDER BY SalesmanID DESC", con)
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim result As Object = cmd.ExecuteScalar()
            con.Close()

            Dim nextNum As Integer = 1
            If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                Dim last As String = result.ToString() ' e.g. SM-0001
                Dim numPart As Integer = 0
                If Integer.TryParse(last.Replace("SM-", ""), numPart) Then
                    nextNum = numPart + 1
                End If
            End If
            txtSalesmanID.Text = "SM-" & nextNum.ToString("D4")
        Catch ex As Exception
            MessageBox.Show("Error generating ID: " & ex.Message)
        End Try
    End Sub

    ' ─────────────────────────────────────────
    '  NEW BUTTON — clear all fields
    ' ─────────────────────────────────────────
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearAll()
        GenerateNewSalesmanID()
        SetEditMode(False)
        txtSalesmanName.Focus()
    End Sub

    Private Sub ClearAll()
        _currentSalesmanID = ""
        txtSalesmanName.Text = ""
        txtAddress.Text = ""
        txtCity.Text = ""
        cmbState.SelectedIndex = 0
        txtPostalCode.Text = ""
        txtContactNo.Text = ""
        txtEmail.Text = ""
        label9.Text = "0.00"
        txtRemarks.Text = ""
        picPhoto.Image = Nothing
        capturedImage = Nothing
    End Sub

    Private Sub SetEditMode(editing As Boolean)
        _isEditMode = editing
        btnSave.Enabled = Not editing
        btnUpdate.Enabled = editing
        btnDelete.Enabled = editing
    End Sub

    ' ─────────────────────────────────────────
    '  SAVE BUTTON
    ' ─────────────────────────────────────────
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtSalesmanName.Text.Trim() = "" Then
            MessageBox.Show("Salesman Name is required.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSalesmanName.Focus()
            Return
        End If

        Try
            Dim photoBytes As Byte() = Nothing
            If picPhoto.Image IsNot Nothing Then
                photoBytes = ImageToBytes(picPhoto.Image)
            End If

            Dim cmd As New SqlCommand("
                INSERT INTO Salesmans 
                    (SalesmanID, SalesmanName, Address, City, State, PostalCode,
                     ContactNo, EmailID, CommissionPct, Remarks, Photo)
                VALUES 
                    (@ID, @Name, @Addr, @City, @State, @Post,
                     @Contact, @Email, @Comm, @Remarks, @Photo)", con)

            cmd.Parameters.AddWithValue("@ID", txtSalesmanID.Text.Trim())
            cmd.Parameters.AddWithValue("@Name", txtSalesmanName.Text.Trim())
            cmd.Parameters.AddWithValue("@Addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim())
            cmd.Parameters.AddWithValue("@State", cmbState.Text)
            cmd.Parameters.AddWithValue("@Post", txtPostalCode.Text.Trim())
            cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text.Trim())
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())

            Dim comm As Decimal = 0
            Decimal.TryParse(label9.Text, comm)
            cmd.Parameters.AddWithValue("@Comm", comm)
            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim())

            If photoBytes IsNot Nothing Then
                cmd.Parameters.AddWithValue("@Photo", photoBytes)
            Else
                cmd.Parameters.AddWithValue("@Photo", DBNull.Value)
            End If

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Salesman saved successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information)

            _currentSalesmanID = txtSalesmanID.Text.Trim()
            SetEditMode(True)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving: " & ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────
    '  UPDATE BUTTON
    ' ─────────────────────────────────────────
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _currentSalesmanID = "" Then Return
        If txtSalesmanName.Text.Trim() = "" Then
            MessageBox.Show("Salesman Name is required.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim photoBytes As Byte() = Nothing
            If picPhoto.Image IsNot Nothing Then
                photoBytes = ImageToBytes(picPhoto.Image)
            End If

            Dim cmd As New SqlCommand("
                UPDATE Salesmans SET
                    SalesmanName = @Name,
                    Address      = @Addr,
                    City         = @City,
                    State        = @State,
                    PostalCode   = @Post,
                    ContactNo    = @Contact,
                    EmailID      = @Email,
                    CommissionPct= @Comm,
                    Remarks      = @Remarks,
                    Photo        = @Photo
                WHERE SalesmanID = @ID", con)

            cmd.Parameters.AddWithValue("@ID", _currentSalesmanID)
            cmd.Parameters.AddWithValue("@Name", txtSalesmanName.Text.Trim())
            cmd.Parameters.AddWithValue("@Addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim())
            cmd.Parameters.AddWithValue("@State", cmbState.Text)
            cmd.Parameters.AddWithValue("@Post", txtPostalCode.Text.Trim())
            cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text.Trim())
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim())

            Dim comm As Decimal = 0
            Decimal.TryParse(label9.Text, comm)
            cmd.Parameters.AddWithValue("@Comm", comm)
            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim())

            If photoBytes IsNot Nothing AndAlso photoBytes.Length > 0 Then
                cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = photoBytes
            Else
                cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = DBNull.Value
            End If

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Salesman updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error updating: " & ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────
    '  DELETE BUTTON
    ' ─────────────────────────────────────────
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _currentSalesmanID = "" Then Return

        If MessageBox.Show("Delete salesman '" & txtSalesmanName.Text & "'?",
                           "Confirm Delete", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.No Then Return

        Try
            Dim cmd As New SqlCommand(
                "DELETE FROM Salesmans WHERE SalesmanID = @ID", con)
            cmd.Parameters.AddWithValue("@ID", _currentSalesmanID)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Salesman deleted.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information)

            ClearAll()
            GenerateNewSalesmanID()
            SetEditMode(False)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error deleting: " & ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────
    '  BROWSE PHOTO
    ' ─────────────────────────────────────────
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Photo"
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            If ofd.ShowDialog() = DialogResult.OK Then
                picPhoto.Image = Image.FromFile(ofd.FileName)
            End If
        End Using
    End Sub

    ' ─────────────────────────────────────────
    '  REMOVE PHOTO
    ' ─────────────────────────────────────────
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        picPhoto.Image = Nothing
        capturedImage = Nothing
    End Sub

    ' ─────────────────────────────────────────
    '  WEBCAM
    ' ─────────────────────────────────────────
    Private Sub btnWebcam_Click(sender As Object, e As EventArgs) Handles btnWebcam.Click
        Dim frm As New WebcamCaptureForm()
        frm.ShowDialog()
        If frm.CapturedImage IsNot Nothing Then
            picPhoto.Image = frm.CapturedImage
        End If
    End Sub

    ' ─────────────────────────────────────────
    '  GET DATA — Open Salesman List
    ' ─────────────────────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim frm As New SalesmanListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK AndAlso frm.SelectedSalesmanID <> "" Then
            LoadSalesmanIntoForm(frm.SelectedSalesmanID)
        End If
    End Sub

    Public Sub LoadSalesmanIntoForm(salesmanID As String)
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT * FROM Salesmans WHERE SalesmanID = @id", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", salesmanID)
            Dim dt As New DataTable()
            sda.Fill(dt)

            If dt.Rows.Count = 0 Then Return
            Dim row = dt.Rows(0)

            _currentSalesmanID = row("SalesmanID").ToString()
            txtSalesmanID.Text = _currentSalesmanID
            txtSalesmanName.Text = row("SalesmanName").ToString()
            txtAddress.Text = row("Address").ToString()
            txtCity.Text = row("City").ToString()
            cmbState.Text = row("State").ToString()
            txtPostalCode.Text = row("PostalCode").ToString()
            txtContactNo.Text = row("ContactNo").ToString()
            txtEmail.Text = row("EmailID").ToString()
            label9.Text = row("CommissionPct").ToString()
            txtRemarks.Text = row("Remarks").ToString()

            If Not IsDBNull(row("Photo")) Then
                Dim photoBytes As Byte() = CType(row("Photo"), Byte())
                Using ms As New MemoryStream(photoBytes)
                    picPhoto.Image = Image.FromStream(ms)
                End Using
            Else
                picPhoto.Image = Nothing
            End If

            SetEditMode(True)

        Catch ex As Exception
            MessageBox.Show("Error loading salesman: " & ex.Message)
        End Try
    End Sub

    ' ─────────────────────────────────────────
    '  HELPER
    ' ─────────────────────────────────────────
    Private Function ImageToBytes(img As Image) As Byte()
        Try
            Using ms As New MemoryStream()

                ' 🔥 Create a copy (VERY IMPORTANT)
                Using bmp As New Bitmap(img)
                    bmp.Save(ms, ImageFormat.Jpeg)
                End Using

                Return ms.ToArray()
            End Using

        Catch ex As Exception
            MessageBox.Show("Image conversion error: " & ex.Message)
            Return Nothing
        End Try
    End Function

    Private Sub SalesmanEntryForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Stop webcam if still running
        If videoSource IsNot Nothing AndAlso videoSource.IsRunning Then
            videoSource.SignalToStop()
        End If
    End Sub

End Class