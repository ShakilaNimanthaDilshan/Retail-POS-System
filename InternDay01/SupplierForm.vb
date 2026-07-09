Imports System.Data.SqlClient

Public Class SupplierForm
    Public SelectedSupplierID As Integer
    Public SelectedSupplierName As String
    Public SelectedPhone As String
    Public SelectedAddress As String
    Public SelectedEmail As String
    Private Sub SupplierForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
    End Sub

    Private Sub LoadSuppliers()
        con.Open()
        Dim dsa As New SqlDataAdapter("SELECT * FROM Suppliers", con)
        Dim dt As New DataTable
        dsa.Fill(dt)
        DataGridView1.DataSource = dt
        con.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New AddSupplierForm
        f.ShowDialog()

        LoadSuppliers() 'refresh after adding
    End Sub

    'select supplier
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If DataGridView1.CurrentRow IsNot Nothing Then

            SelectedSupplierID = DataGridView1.CurrentRow.Cells("SupplierID").Value
            SelectedSupplierName = DataGridView1.CurrentRow.Cells("SupplierName").Value.ToString()
            SelectedPhone = DataGridView1.CurrentRow.Cells("Phone").Value.ToString
            SelectedAddress = DataGridView1.CurrentRow.Cells("Address").Value.ToString
            SelectedEmail = DataGridView1.CurrentRow.Cells("Email").Value.ToString

            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

    'Double click in the row to select
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Button2.PerformClick()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            SelectedSupplierID = row.Cells("SupplierID").Value
            SelectedSupplierName = row.Cells("SupplierName").Value.ToString()
        End If
    End Sub

    'delete supplier from db
    Private Sub btnDeleteSupplier_Click(sender As Object, e As EventArgs) Handles btnDeleteSupplier.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Select a supplier first!")
            Exit Sub
        End If

        Dim id As Integer = DataGridView1.CurrentRow.Cells("SupplierID").Value

        If MessageBox.Show("Delete this supplier?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()

                Dim cmd As New SqlCommand("DELETE FROM Suppliers WHERE SupplierID=@id", con)
                cmd.Parameters.AddWithValue("@id", id)

                cmd.ExecuteNonQuery()
                con.Close()

                MessageBox.Show("Supplier Deleted!")

                LoadSuppliers()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    Private Sub btnUpdateSupplier_Click(sender As Object, e As EventArgs) Handles btnUpdateSupplier.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("Select a supplier first!")
            Exit Sub
        End If

        Dim f As New AddSupplierForm

        'pass data
        f.SupplierID = DataGridView1.CurrentRow.Cells("SupplierID").Value
        f.txtName.Text = DataGridView1.CurrentRow.Cells("SupplierName").Value.ToString()
        f.txtPhone.Text = DataGridView1.CurrentRow.Cells("Phone").Value.ToString()
        f.txtEmail.Text = DataGridView1.CurrentRow.Cells("Email").Value.ToString()
        f.txtAddress.Text = DataGridView1.CurrentRow.Cells("Address").Value.ToString()

        f.ShowDialog()

        LoadSuppliers() 'refresh
    End Sub
End Class