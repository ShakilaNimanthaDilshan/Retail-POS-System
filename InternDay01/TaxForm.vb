Imports System.Data.SqlClient

Public Class TaxForm
    Private Sub TaxForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadTaxes()
        ClearForm()

        btnUpdate.Enabled = False
        btnDelete.Enabled = False
    End Sub


    Private Sub LoadTaxes()
        Dim da As New SqlDataAdapter("SELECT * FROM Taxes", con)
        Dim dt As New DataTable
        da.Fill(dt)

        dgvTax.DataSource = dt
    End Sub

    'Load datx data in to grid
    Private selectedID As Integer
    Private Sub dgvTax_SelectionChanged(sender As Object, e As EventArgs) Handles dgvTax.SelectionChanged
        If dgvTax.CurrentRow IsNot Nothing AndAlso dgvTax.CurrentRow.Index >= 0 Then

            Dim row As DataGridViewRow = dgvTax.CurrentRow

            If row.Cells("TaxID").Value IsNot Nothing Then
                selectedID = Convert.ToInt32(row.Cells("TaxID").Value)
                txtTaxName.Text = row.Cells("TaxName").Value.ToString()
                cmbTaxType.Text = row.Cells("TaxType").Value.ToString()
                txtTaxPercent.Text = row.Cells("TaxPercent").Value.ToString()

                btnUpdate.Enabled = True
                btnDelete.Enabled = True
            End If

        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtTaxName.Text = "" Then
            MessageBox.Show("Enter Tax Name")
            Exit Sub
        End If

        con.Open()

        Dim cmd As New SqlCommand("INSERT INTO Taxes (TaxName, TaxType, TaxPercent) VALUES (@name, @type, @percent)", con)
        cmd.Parameters.AddWithValue("@name", txtTaxName.Text)
        cmd.Parameters.AddWithValue("@type", cmbTaxType.Text)
        cmd.Parameters.AddWithValue("@percent", Val(txtTaxPercent.Text))

        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Saved!")

        LoadTaxes()
        ClearForm()
    End Sub

    'Update
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedID = 0 Then Exit Sub

        con.Open()

        Dim cmd As New SqlCommand("UPDATE Taxes SET TaxName=@name, TaxType=@type, TaxPercent=@percent WHERE TaxID=@id", con)
        cmd.Parameters.AddWithValue("@name", txtTaxName.Text)
        cmd.Parameters.AddWithValue("@type", cmbTaxType.Text)
        cmd.Parameters.AddWithValue("@percent", Val(txtTaxPercent.Text))
        cmd.Parameters.AddWithValue("@id", selectedID)

        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Updated!")

        LoadTaxes()
        ClearForm()
    End Sub

    'delete
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete this tax?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            con.Open()

            Dim cmd As New SqlCommand("DELETE FROM Taxes WHERE TaxID=@id", con)
            cmd.Parameters.AddWithValue("@id", selectedID)

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Deleted!")

            LoadTaxes()
            ClearForm()
        End If
    End Sub

    Private Sub ClearForm()
        txtTaxName.Clear()
        cmbTaxType.Clear()

        txtTaxPercent.Text = "0.00"
        selectedID = 0

        btnUpdate.Enabled = False
        btnDelete.Enabled = False
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearForm()
    End Sub
End Class