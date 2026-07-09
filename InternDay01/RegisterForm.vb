Imports System.Data.SqlClient

Public Class RegisterForm

    'form load
    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers()
    End Sub

    'load users into grid
    Private Sub LoadUsers()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim da As New SqlDataAdapter("SELECT * FROM Users", con)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvUsers.DataSource = dt
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    'validate and add user
    Private Function IsValidPIN(pin As String) As Boolean
        Return pin.Length = 4 AndAlso IsNumeric(pin)
    End Function


    'save button
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not IsValidPIN(txtPIN.Text) Then
            MessageBox.Show("PIN must be exactly 4 digits")
            Return
        End If

        If Not IsUserIDAvailable(txtUserID.Text.Trim()) Then
            MessageBox.Show("User ID already exists. Try another one.")
            Return
        End If


        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
        INSERT INTO Users(UserID, UserType, PIN, Name, Email, ContactNo, SSN, IsActive)
        VALUES(@id,@type,@pin,@name,@mail,@contact,@ssn,@active)", con)

            cmd.Parameters.AddWithValue("@id", txtUserID.Text)
            cmd.Parameters.AddWithValue("@type", cmbUserType.Text)
            cmd.Parameters.AddWithValue("@pin", txtPIN.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@mail", txtEmail.Text)
            cmd.Parameters.AddWithValue("@contact", txtContact.Text)
            cmd.Parameters.AddWithValue("@ssn", txtSSN.Text)
            cmd.Parameters.AddWithValue("@active", chkActive.Checked)

            cmd.ExecuteNonQuery()

            MessageBox.Show("User Saved!")


        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try

        LoadUsers()
    End Sub





    Private selectedUserID As String = ""

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 Then Return

        Dim row = dgvUsers.Rows(e.RowIndex)

        selectedUserID = row.Cells("UserID").Value.ToString()

        txtUserID.Text = selectedUserID
        cmbUserType.Text = row.Cells("UserType").Value.ToString()
        txtPIN.Text = row.Cells("PIN").Value.ToString()
        txtName.Text = row.Cells("Name").Value.ToString()
        txtEmail.Text = row.Cells("Email").Value.ToString()
        txtContact.Text = row.Cells("ContactNo").Value.ToString()
        txtSSN.Text = row.Cells("SSN").Value.ToString()
        chkActive.Checked = Convert.ToBoolean(row.Cells("IsActive").Value)
    End Sub


    'new button - clear fields 
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtUserID.Clear()
        txtPIN.Clear()
        txtName.Clear()
        txtEmail.Clear()
        txtContact.Clear()
        txtSSN.Clear()
        cmbUserType.SelectedIndex = -1
        chkActive.Checked = True
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedUserID = "" Then
            MessageBox.Show("Select user first")
            Return
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
        UPDATE Users SET 
        UserType=@type, PIN=@pin, Name=@name, Email=@mail,
        ContactNo=@contact, SSN=@ssn, IsActive=@active
        WHERE UserID=@id", con)

            cmd.Parameters.AddWithValue("@id", selectedUserID)
            cmd.Parameters.AddWithValue("@type", cmbUserType.Text)
            cmd.Parameters.AddWithValue("@pin", txtPIN.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@mail", txtEmail.Text)
            cmd.Parameters.AddWithValue("@contact", txtContact.Text)
            cmd.Parameters.AddWithValue("@ssn", txtSSN.Text)
            cmd.Parameters.AddWithValue("@active", chkActive.Checked)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Updated!")
            LoadUsers()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedUserID = "" Then Return

        If MessageBox.Show("Delete this user?", "Confirm",
            MessageBoxButtons.YesNo) = DialogResult.No Then Return

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("DELETE FROM Users WHERE UserID=@id", con)
            cmd.Parameters.AddWithValue("@id", selectedUserID)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Deleted!")
            LoadUsers()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            con.Close()
        End Try
    End Sub


    'a function to check UserID availability
    Private Function IsUserIDAvailable(userID As String) As Boolean
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Users WHERE UserID = @id", con)
            cmd.Parameters.AddWithValue("@id", userID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            ' If count > 0 → already exists
            Return count = 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return False
        Finally
            con.Close()
        End Try
    End Function

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If txtUserID.Text.Trim() = "" Then
            MessageBox.Show("Enter User ID first")
            Return
        End If

        If IsUserIDAvailable(txtUserID.Text.Trim()) Then
            MessageBox.Show("✅ User ID is Available", "Success")
        Else
            MessageBox.Show("❌ User ID already exists", "Warning")
        End If
    End Sub
End Class