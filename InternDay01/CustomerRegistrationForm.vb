Imports System.Data.SqlClient

Public Class CustomerRegistrationForm

    Private Sub CustomerRegistrationForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadCustomers()
        GenerateNewID()
        btnUpdate.Enabled = False
    End Sub

    ' ── Grid Setup
    Private Sub SetupGrid()
        dgvCustomers.AutoGenerateColumns = True
        dgvCustomers.ReadOnly = True
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCustomers.AllowUserToAddRows = False
        dgvCustomers.RowHeadersVisible = False
        dgvCustomers.BackgroundColor = Color.White
        dgvCustomers.BorderStyle = BorderStyle.None
        dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvCustomers.EnableHeadersVisualStyles = False
    End Sub

    ' ── Generate Next Customer ID
    Private Sub GenerateNewID()
        Try
            Dim cmd As New SqlCommand("SELECT TOP 1 CustomerID FROM Customers ORDER BY CustomerID DESC", con)
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim result As Object = cmd.ExecuteScalar()
            con.Close()

            If result Is Nothing OrElse result Is DBNull.Value Then
                txtCustomerID.Text = "C-0001"
            Else
                Dim lastNum As Integer = CInt(result.ToString().Replace("C-", ""))
                txtCustomerID.Text = "C-" & (lastNum + 1).ToString("D4")
            End If
        Catch ex As Exception
            txtCustomerID.Text = "C-0001"
        End Try
    End Sub

    ' ── Load All Active Customers (or all for admin view)
    Private Sub LoadCustomers(Optional searchName As String = "", Optional searchField As String = "Name")
        Try
            Dim sql As String
            If searchName = "" Then
                sql = "SELECT CustomerID, CustomerName, Address, ContactNo, NIC, 
                              CASE WHEN IsActive=1 THEN 'Yes' ELSE 'No' END AS Active, 
                              RegisteredDate 
                       FROM Customers ORDER BY CustomerID"
            ElseIf searchField = "Name" Then
                sql = "SELECT CustomerID, CustomerName, Address, ContactNo, NIC, 
                              CASE WHEN IsActive=1 THEN 'Yes' ELSE 'No' END AS Active, 
                              RegisteredDate 
                       FROM Customers WHERE CustomerName LIKE '%" & searchName & "%' ORDER BY CustomerID"
            Else
                sql = "SELECT CustomerID, CustomerName, Address, ContactNo, NIC, 
                              CASE WHEN IsActive=1 THEN 'Yes' ELSE 'No' END AS Active, 
                              RegisteredDate 
                       FROM Customers WHERE ContactNo LIKE '%" & searchName & "%' ORDER BY CustomerID"
            End If

            Dim sda As New SqlDataAdapter(sql, con)
            Dim dt As New DataTable
            sda.Fill(dt)
            dgvCustomers.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading customers: " & ex.Message)
        End Try
    End Sub

    ' ── NEW Button
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
        GenerateNewID()
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        txtCustomerName.Focus()
    End Sub

    ' ── SAVE Button
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtCustomerName.Text.Trim() = "" Then
            MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim cmd As New SqlCommand(
                "INSERT INTO Customers (CustomerID, CustomerName, Address, ContactNo, NIC, IsActive)
                 VALUES (@id, @name, @addr, @contact, @nic, @active)", con)
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim())
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim())
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim())
            cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim())
            cmd.Parameters.AddWithValue("@active", If(chkActive.Checked, 1, 0))

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Customer saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCustomers()
            ClearFields()
            GenerateNewID()
            btnUpdate.Enabled = False
        Catch ex As Exception
            MessageBox.Show("Error saving customer: " & ex.Message)
        End Try
    End Sub

    ' ── UPDATE Button
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtCustomerName.Text.Trim() = "" Then
            MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim cmd As New SqlCommand(
                "UPDATE Customers SET CustomerName=@name, Address=@addr, 
                 ContactNo=@contact, NIC=@nic, IsActive=@active
                 WHERE CustomerID=@id", con)
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim())
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim())
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim())
            cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim())
            cmd.Parameters.AddWithValue("@active", If(chkActive.Checked, 1, 0))

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCustomers()
        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message)
        End Try
    End Sub

    ' ── Row Click → Fill Fields
    Private Sub dgvCustomers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick
        If e.RowIndex < 0 Then Return
        Dim row = dgvCustomers.Rows(e.RowIndex)
        txtCustomerID.Text = row.Cells("CustomerID").Value.ToString()
        txtCustomerName.Text = row.Cells("CustomerName").Value.ToString()
        txtAddress.Text = If(row.Cells("Address").Value Is DBNull.Value, "", row.Cells("Address").Value.ToString())
        txtContactNo.Text = If(row.Cells("ContactNo").Value Is DBNull.Value, "", row.Cells("ContactNo").Value.ToString())
        txtNIC.Text = If(row.Cells("NIC").Value Is DBNull.Value, "", row.Cells("NIC").Value.ToString())
        chkActive.Checked = (row.Cells("Active").Value.ToString() = "Yes")
        btnSave.Enabled = False
        btnUpdate.Enabled = True
    End Sub

    ' ── Search TextBox Change
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadCustomers(txtSearch.Text.Trim(), "Name")
    End Sub

    ' ── Clear Fields
    Private Sub ClearFields()
        txtCustomerID.Text = ""
        txtCustomerName.Text = ""
        txtAddress.Text = ""
        txtContactNo.Text = ""
        txtNIC.Text = ""
        chkActive.Checked = True
    End Sub

End Class