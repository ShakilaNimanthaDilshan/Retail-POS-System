Imports System.Data.SqlClient

Public Class ExpenseMasterEntry

    Private selectedCategoryID As Integer = 0

    ' =========================================================
    '  FORM LOAD
    ' =========================================================
    Private Sub ExpenseMasterEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        RefreshTypeCombo()
        LoadAllExpenses()
    End Sub

    ' =========================================================
    '  GRID SETUP
    ' =========================================================
    Private Sub SetupGrid()
        dgvExpenses.Columns.Clear()
        dgvExpenses.Columns.Add("colCatID", "ID")
        dgvExpenses.Columns.Add("colCatName", "Expense Name")
        dgvExpenses.Columns.Add("colTypeName", "Expense Type")

        dgvExpenses.Columns("colCatID").Visible = False
        dgvExpenses.Columns("colCatName").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        dgvExpenses.Columns("colTypeName").Width = 150
        dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvExpenses.AllowUserToAddRows = False
        dgvExpenses.ReadOnly = True
    End Sub

    ' =========================================================
    '  LOAD EXPENSE TYPE COMBO  (called from ListofExpenseType too)
    ' =========================================================
    Public Sub RefreshTypeCombo()
        Dim saved As String = ""
        If cmbExpenseType.SelectedItem IsNot Nothing Then
            saved = cmbExpenseType.SelectedItem.ToString()
        End If

        cmbExpenseType.Items.Clear()
        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT TypeName FROM ExpenseTypes ORDER BY TypeName", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbExpenseType.Items.Add(dr("TypeName").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading types: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        ' Restore previous selection if still valid
        If saved <> "" Then
            Dim idx As Integer = cmbExpenseType.Items.IndexOf(saved)
            If idx >= 0 Then cmbExpenseType.SelectedIndex = idx
        End If
    End Sub

    ' =========================================================
    '  LOAD ALL EXPENSES INTO GRID
    ' =========================================================
    Private Sub LoadAllExpenses(Optional filter As String = "")
        dgvExpenses.Rows.Clear()
        Try
            con.Open()
            Dim sql As String =
                "SELECT ec.CategoryID, ec.CategoryName, ISNULL(et.TypeName,'') AS TypeName " &
                "FROM ExpenseCategories ec " &
                "LEFT JOIN ExpenseTypes et ON ec.TypeID = et.TypeID "

            If filter <> "" Then
                sql &= "WHERE ec.CategoryName LIKE @f "
            End If
            sql &= "ORDER BY ec.CategoryName"

            Dim cmd As New SqlCommand(sql, con)
            If filter <> "" Then
                cmd.Parameters.AddWithValue("@f", "%" & filter & "%")
            End If

            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                dgvExpenses.Rows.Add(
                    dr("CategoryID").ToString(),
                    dr("CategoryName").ToString(),
                    dr("TypeName").ToString()
                )
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading expenses: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  LIVE SEARCH AS YOU TYPE
    ' =========================================================
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadAllExpenses(txtSearch.Text.Trim())
    End Sub

    ' =========================================================
    '  ROW CLICKED — fill fields
    ' =========================================================
    Private Sub dgvExpenses_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvExpenses.CellClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvExpenses.Rows(e.RowIndex)
        selectedCategoryID = CInt(row.Cells("colCatID").Value)
        txtExpense.Text = row.Cells("colCatName").Value?.ToString()

        Dim typeName As String = row.Cells("colTypeName").Value?.ToString()
        Dim idx As Integer = cmbExpenseType.Items.IndexOf(typeName)
        cmbExpenseType.SelectedIndex = If(idx >= 0, idx, -1)
    End Sub

    ' =========================================================
    '  NEW — clear fields only
    ' =========================================================
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtExpense.Clear()
        txtSearch.Clear()
        cmbExpenseType.SelectedIndex = -1
        selectedCategoryID = 0
        txtExpense.Focus()
        LoadAllExpenses()
    End Sub

    ' =========================================================
    '  SAVE — insert new expense category
    ' =========================================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtExpense.Text) Then
            MessageBox.Show("Please enter an Expense name.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtExpense.Focus()
            Return
        End If

        Dim typeID As Object = DBNull.Value
        If cmbExpenseType.SelectedIndex >= 0 Then
            typeID = GetTypeID(cmbExpenseType.SelectedItem.ToString())
        End If

        Try
            con.Open()
            ' Check duplicate
            Dim chk As New SqlCommand(
                "SELECT COUNT(*) FROM ExpenseCategories WHERE CategoryName = @nm", con)
            chk.Parameters.AddWithValue("@nm", txtExpense.Text.Trim())
            If CInt(chk.ExecuteScalar()) > 0 Then
                MessageBox.Show("This Expense already exists.", "Duplicate",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim cmd As New SqlCommand(
                "INSERT INTO ExpenseCategories (CategoryName, TypeID) VALUES (@nm, @tid)", con)
            cmd.Parameters.AddWithValue("@nm", txtExpense.Text.Trim())
            cmd.Parameters.AddWithValue("@tid", typeID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Expense saved!", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error saving: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpense.Clear()
        cmbExpenseType.SelectedIndex = -1
        selectedCategoryID = 0
        LoadAllExpenses()

        ' Refresh particulars combo on VoucherExpenceForm if open
        RefreshVoucherParticulars()
    End Sub

    ' =========================================================
    '  UPDATE
    ' =========================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedCategoryID = 0 Then
            MessageBox.Show("Please select a row to update.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If String.IsNullOrWhiteSpace(txtExpense.Text) Then
            MessageBox.Show("Please enter an Expense name.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim typeID As Object = DBNull.Value
        If cmbExpenseType.SelectedIndex >= 0 Then
            typeID = GetTypeID(cmbExpenseType.SelectedItem.ToString())
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "UPDATE ExpenseCategories SET CategoryName = @nm, TypeID = @tid " &
                "WHERE CategoryID = @id", con)
            cmd.Parameters.AddWithValue("@nm", txtExpense.Text.Trim())
            cmd.Parameters.AddWithValue("@tid", typeID)
            cmd.Parameters.AddWithValue("@id", selectedCategoryID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Updated successfully!", "Updated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpense.Clear()
        cmbExpenseType.SelectedIndex = -1
        selectedCategoryID = 0
        LoadAllExpenses()
        RefreshVoucherParticulars()
    End Sub

    ' =========================================================
    '  DELETE
    ' =========================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedCategoryID = 0 Then
            MessageBox.Show("Please select a row to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Delete this Expense?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "DELETE FROM ExpenseCategories WHERE CategoryID = @id", con)
            cmd.Parameters.AddWithValue("@id", selectedCategoryID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Deleted successfully!", "Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error deleting: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        txtExpense.Clear()
        cmbExpenseType.SelectedIndex = -1
        selectedCategoryID = 0
        LoadAllExpenses()
        RefreshVoucherParticulars()
    End Sub

    ' =========================================================
    '  GREEN + BUTTON — open ListofExpenseType
    ' =========================================================
    Private Sub btnAddType_Click(sender As Object, e As EventArgs) Handles btnAddType.Click
        Dim frm As New ListofExpenseType()
        frm.Owner = Me
        frm.ShowDialog()
    End Sub

    ' =========================================================
    '  HELPER — get TypeID from TypeName
    ' =========================================================
    Private Function GetTypeID(typeName As String) As Integer
        Dim result As Integer = 0
        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT TypeID FROM ExpenseTypes WHERE TypeName = @tn", con)
            cmd.Parameters.AddWithValue("@tn", typeName)
            Dim val As Object = cmd.ExecuteScalar()
            If val IsNot Nothing AndAlso val IsNot DBNull.Value Then
                result = CInt(val)
            End If
        Catch
        Finally
            con.Close()
        End Try
        Return result
    End Function

    ' =========================================================
    '  HELPER — tell VoucherExpenceForm to refresh its combo
    ' =========================================================
    Private Sub RefreshVoucherParticulars()
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is VoucherExpenceForm Then
                CType(frm, VoucherExpenceForm).LoadParticulars()
                Exit For
            End If
        Next
    End Sub

End Class