Imports System.Data.SqlClient


Public Class AddSupplierForm
    Public SupplierID As Integer = 0
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If txtName.Text = "" Then
                MessageBox.Show("Supplier Name Required")
                Exit Sub
            End If

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As SqlCommand

            If SupplierID = 0 Then
                'INSERT
                cmd = New SqlCommand("INSERT INTO Suppliers (SupplierName, Phone, Email, Address) VALUES (@name,@phone,@email,@address)", con)
            Else
                'UPDATE
                cmd = New SqlCommand("UPDATE Suppliers SET SupplierName=@name, Phone=@phone, Email=@email, Address=@address WHERE SupplierID=@id", con)
                cmd.Parameters.AddWithValue("@id", SupplierID)
            End If

            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@address", txtAddress.Text)

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Saved Successfully!")
            Me.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub
End Class