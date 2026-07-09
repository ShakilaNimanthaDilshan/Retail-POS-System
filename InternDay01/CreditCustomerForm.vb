Imports System.Data.SqlClient

Public Class CreditCustomerForm

    Private customerTable As New DataTable()
    Private isEditing As Boolean = False

    ' ── UI Controls (add these in designer or declare here) ──
    ' Labels + TextBoxes: txtCustomerID (readonly), txtName, txtAddress, txtContact
    ' NumericUpDowns: nudOpeningBalance, nudCreditLimit
    ' ComboBox: cboBalanceType  (items: CR, DR)
    ' CheckBox: chkActive
    ' Buttons: btnNew, btnSave, btnUpdate, btnDelete
    ' TextBox: txtSearch  (at top of lower panel)
    ' DataGridView: dgvCustomers

    Private Sub CreditCustomerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadNextID()
        LoadCustomers()
        SetButtonState(False) ' new record mode — no Update/Delete yet
        txtSearch.Focus()
    End Sub

    ' ── AUTO SEARCH ──────────────────────────────
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim filter As String = txtSearch.Text.Trim().Replace("'", "''")
        If filter = "" Then
            customerTable.DefaultView.RowFilter = ""
        Else
            customerTable.DefaultView.RowFilter =
                "CustomerName LIKE '%" & filter & "%' OR ContactNo LIKE '%" & filter & "%'"
        End If
    End Sub

    ' ── GRID SETUP ───────────────────────────────
    Private Sub SetupGrid()
        dgvCustomers.AllowUserToAddRows = False
        dgvCustomers.ReadOnly = True
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvCustomers.RowHeadersVisible = False
        dgvCustomers.BackgroundColor = Color.White
        dgvCustomers.BorderStyle = BorderStyle.None
        dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvCustomers.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvCustomers.EnableHeadersVisualStyles = False
    End Sub

    ' ── LOAD CUSTOMERS ───────────────────────────
    Private Sub LoadCustomers()
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT CustomerID, CustomerName, Address, ContactNo, IsActive,
                        OpeningBalance, CreditLimit, RegisteredDate
                 FROM CreditCustomers
                 ORDER BY CustomerID", con)
            customerTable = New DataTable()
            sda.Fill(customerTable)
            dgvCustomers.DataSource = customerTable

            If dgvCustomers.Columns.Contains("RegisteredDate") Then
                dgvCustomers.Columns("RegisteredDate").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading customers: " & ex.Message)
        End Try
    End Sub

    ' ── LOAD NEXT AUTO ID ────────────────────────
    Private Sub LoadNextID()
        Try
            Dim sda As New SqlDataAdapter("SELECT dbo.GetNextCreditCustomerID()", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            txtCustomerID.Text = dt.Rows(0)(0).ToString()
        Catch ex As Exception
            txtCustomerID.Text = "CC-0001"
        End Try
    End Sub

    ' ── ROW CLICK → FILL FIELDS ──────────────────
    Private Sub dgvCustomers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick
        If e.RowIndex < 0 Then Return
        Dim row = customerTable.Rows(e.RowIndex)
        txtCustomerID.Text = row("CustomerID").ToString()
        txtName.Text = row("CustomerName").ToString()
        txtAddress.Text = row("Address").ToString()
        txtContact.Text = row("ContactNo").ToString()
        nudOpeningBalance.Value = CDec(row("OpeningBalance"))
        nudCreditLimit.Value = CDec(row("CreditLimit"))
        chkActive.Checked = CBool(row("IsActive"))
        isEditing = True
        SetButtonState(True)
    End Sub

    ' ── BUTTON STATES ────────────────────────────
    Private Sub SetButtonState(editing As Boolean)
        btnSave.Enabled = Not editing
        btnUpdate.Enabled = editing
        btnDelete.Enabled = editing
    End Sub

    ' ── NEW ──────────────────────────────────────
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
        LoadNextID()
        isEditing = False
        SetButtonState(False)
        txtName.Focus()
    End Sub

    Private Sub ClearFields()
        txtCustomerID.Text = ""
        txtName.Text = ""
        txtAddress.Text = ""
        txtContact.Text = ""
        nudOpeningBalance.Value = 0
        nudCreditLimit.Value = 0
        chkActive.Checked = True
        isEditing = False
    End Sub

    ' ── SAVE (INSERT) ────────────────────────────
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not Validate() Then Return
        Try
            ' Re-fetch the next ID to be safe (another user might have saved)
            Dim sda As New SqlDataAdapter("SELECT dbo.GetNextCreditCustomerID()", con)
            Dim dt As New DataTable : sda.Fill(dt)
            Dim newID As String = dt.Rows(0)(0).ToString()

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
                INSERT INTO CreditCustomers 
                    (CustomerID, CustomerName, Address, ContactNo, 
                     OpeningBalance, CreditLimit, IsActive)
                VALUES 
                    (@id, @name, @addr, @contact,
                     @ob, @cl, @active)", con)
            cmd.Parameters.AddWithValue("@id", newID)
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim())
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim())
            cmd.Parameters.AddWithValue("@ob", nudOpeningBalance.Value)
            cmd.Parameters.AddWithValue("@cl", nudCreditLimit.Value)
            cmd.Parameters.AddWithValue("@active", If(chkActive.Checked, 1, 0))
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Customer saved! ID: " & newID, "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCustomers()
            btnNew_Click(Nothing, Nothing)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── UPDATE ───────────────────────────────────
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not Validate() Then Return
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
                UPDATE CreditCustomers SET
                    CustomerName   = @name,
                    Address        = @addr,
                    ContactNo      = @contact,
                    OpeningBalance = @ob,
                    CreditLimit    = @cl,
                    IsActive       = @active
                WHERE CustomerID = @id", con)
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim())
            cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim())
            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim())
            cmd.Parameters.AddWithValue("@ob", nudOpeningBalance.Value)
            cmd.Parameters.AddWithValue("@cl", nudCreditLimit.Value)
            cmd.Parameters.AddWithValue("@active", If(chkActive.Checked, 1, 0))
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Customer updated!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCustomers()
            btnNew_Click(Nothing, Nothing)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error updating: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── DELETE ───────────────────────────────────
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete customer " & txtCustomerID.Text & "?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand(
                "DELETE FROM CreditCustomers WHERE CustomerID = @id", con)
            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text)
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Customer deleted!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCustomers()
            btnNew_Click(Nothing, Nothing)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Cannot delete — customer may have transactions.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── VALIDATION ───────────────────────────────
    Private Function Validate() As Boolean
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Customer name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return False
        End If
        Return True
    End Function

End Class