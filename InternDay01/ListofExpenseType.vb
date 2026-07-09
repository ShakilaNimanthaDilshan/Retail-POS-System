Imports System.Data.SqlClient

Public Class ListofExpenseType

    Private selectedTypeID As Integer = 0

    ' =========================================================
    '  FORM LOAD
    ' =========================================================
    Private Sub ListofExpenseType_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadTypes()
    End Sub

    ' =========================================================
    '  GRID SETUP
    ' =========================================================
    Private Sub SetupGrid()
        dgvTypes.Columns.Clear()
        dgvTypes.Columns.Add("colTypeID", "ID")
        dgvTypes.Columns.Add("colTypeName", "Expense Type")

        dgvTypes.Columns("colTypeID").Width = 50
        dgvTypes.Columns("colTypeName").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        dgvTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTypes.AllowUserToAddRows = False
        dgvTypes.ReadOnly = True
        dgvTypes.Columns("colTypeID").Visible = False
    End Sub

    ' =========================================================
    '  LOAD ALL TYPES INTO GRID
    ' =========================================================
    Private Sub LoadTypes()
        dgvTypes.Rows.Clear()
        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT TypeID, TypeName FROM ExpenseTypes ORDER BY TypeName", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                dgvTypes.Rows.Add(dr("TypeID").ToString(), dr("TypeName").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading types: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  ROW CLICKED — fill text box
    ' =========================================================
    Private Sub dgvTypes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTypes.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvTypes.Rows(e.RowIndex)
        selectedTypeID = CInt(row.Cells("colTypeID").Value)
        txtExpenseType.Text = row.Cells("colTypeName").Value?.ToString()
    End Sub

    ' =========================================================
    '  NEW — clear fields only (grid stays)
    ' =========================================================
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtExpenseType.Clear()
        selectedTypeID = 0
        txtExpenseType.Focus()
    End Sub

    ' =========================================================
    '  SAVE — insert new type
    ' =========================================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtExpenseType.Text) Then
            MessageBox.Show("Please enter an Expense Type.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtExpenseType.Focus()
            Return
        End If

        Try
            con.Open()
            ' Check duplicate
            Dim chk As New SqlCommand(
                "SELECT COUNT(*) FROM ExpenseTypes WHERE TypeName = @tn", con)
            chk.Parameters.AddWithValue("@tn", txtExpenseType.Text.Trim())
            If CInt(chk.ExecuteScalar()) > 0 Then
                MessageBox.Show("This Expense Type already exists.", "Duplicate",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim cmd As New SqlCommand(
                "INSERT INTO ExpenseTypes (TypeName) VALUES (@tn)", con)
            cmd.Parameters.AddWithValue("@tn", txtExpenseType.Text.Trim())
            cmd.ExecuteNonQuery()
            MessageBox.Show("Expense Type saved!", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpenseType.Clear()
        selectedTypeID = 0
        LoadTypes()

        ' Refresh parent combo if open
        If Me.Owner IsNot Nothing AndAlso TypeOf Me.Owner Is ExpenseMasterEntry Then
            CType(Me.Owner, ExpenseMasterEntry).RefreshTypeCombo()
        End If
    End Sub

    ' =========================================================
    '  UPDATE — edit selected type
    ' =========================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedTypeID = 0 Then
            MessageBox.Show("Please select a row to update.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If String.IsNullOrWhiteSpace(txtExpenseType.Text) Then
            MessageBox.Show("Please enter an Expense Type.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "UPDATE ExpenseTypes SET TypeName = @tn WHERE TypeID = @id", con)
            cmd.Parameters.AddWithValue("@tn", txtExpenseType.Text.Trim())
            cmd.Parameters.AddWithValue("@id", selectedTypeID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Updated successfully!", "Updated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpenseType.Clear()
        selectedTypeID = 0
        LoadTypes()

        If Me.Owner IsNot Nothing AndAlso TypeOf Me.Owner Is ExpenseMasterEntry Then
            CType(Me.Owner, ExpenseMasterEntry).RefreshTypeCombo()
        End If
    End Sub

    ' =========================================================
    '  DELETE — remove selected type
    ' =========================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedTypeID = 0 Then
            MessageBox.Show("Please select a row to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Delete this Expense Type?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "DELETE FROM ExpenseTypes WHERE TypeID = @id", con)
            cmd.Parameters.AddWithValue("@id", selectedTypeID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Deleted successfully!", "Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error deleting: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpenseType.Clear()
        selectedTypeID = 0
        LoadTypes()

        If Me.Owner IsNot Nothing AndAlso TypeOf Me.Owner Is ExpenseMasterEntry Then
            CType(Me.Owner, ExpenseMasterEntry).RefreshTypeCombo()
        End If
    End Sub

End Class