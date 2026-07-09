Imports System.Data.SqlClient

Public Class CategoryForm

    Public TableName As String
    Public ColumnName As String
    Private Sub CategoryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    'Load Categories to Grid
    Private Sub LoadData()
        Dim query As String = "SELECT ID, " & ColumnName & " FROM " & TableName
        Dim da As New SqlDataAdapter(query, con)
        Dim dt As New DataTable
        da.Fill(dt)

        dgvData.DataSource = dt
    End Sub


    'When Row Click → Fill TextBox
    Private selectedID As Integer

    Private Sub dgvData_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvData.Rows(e.RowIndex)

            selectedID = row.Cells("ID").Value
            txtCategory.Text = row.Cells(ColumnName).Value.ToString()

            btnUpdate.Enabled = True
            btnDelete.Enabled = True
        End If
    End Sub

    'Save category data to db
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        con.Open()

        Dim query As String = "INSERT INTO " & TableName & " (" & ColumnName & ") VALUES (@name)"
        Dim cmd As New SqlCommand(query, con)
        cmd.Parameters.AddWithValue("@name", txtCategory.Text)

        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Saved!")

        LoadData()
        txtCategory.Clear()
    End Sub

    'Update the selected category
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        con.Open()
        Dim query As String = "UPDATE " & TableName & " SET " & ColumnName & "=@name WHERE ID=@id"
        Dim cmd As New SqlCommand(query, con)
        cmd.Parameters.AddWithValue("@name", txtCategory.Text)
        cmd.Parameters.AddWithValue("@id", selectedID)

        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Updated!")

        LoadData()
        txtCategory.Clear()
    End Sub

    'delete the clicked category from db
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete this category?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            con.Open()
            Dim query As String = "DELETE FROM " & TableName & " WHERE ID=@id"
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@id", selectedID)

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Deleted!")

            LoadData()
            txtCategory.Clear()
        End If
    End Sub

    'New button to reset text field data
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtCategory.Clear()
        selectedID = 0
    End Sub


End Class