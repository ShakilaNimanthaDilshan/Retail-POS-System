Imports System.Data.SqlClient

Public Class CustomerListForm

    Public SelectedCustomerID As String = ""
    Public SelectedCustomerName As String = ""
    Public SelectedContactNo As String = ""
    Public SelectedAddress As String = ""

    Private Sub CustomerListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
        txtKeyword.Focus()
        SetupGrid()
        LoadCustomers()
    End Sub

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
        dgvCustomers.MultiSelect = False
    End Sub

    Private Sub LoadCustomers(Optional keyword As String = "")
        Try
            Dim sql As String = "
        SELECT CustomerID, CustomerName, Address, ContactNo, RegisteredDate
        FROM Customers
        WHERE IsActive = 1 "

            If keyword <> "" Then
                ' 👉 AUTO detect: number = phone, text = name
                If IsNumeric(keyword) Then
                    sql &= "AND ContactNo LIKE @kw "
                Else
                    sql &= "AND CustomerName LIKE @kw "
                End If
            End If

            sql &= "ORDER BY CustomerName"

            Dim cmd As New SqlCommand(sql, con)

            If keyword <> "" Then
                cmd.Parameters.AddWithValue("@kw", "%" & keyword & "%")
            End If

            Dim sda As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            sda.Fill(dt)

            dgvCustomers.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' Auto search customers
    Private Sub txtKeyword_TextChanged(sender As Object, e As EventArgs) Handles txtKeyword.TextChanged
        LoadCustomers(txtKeyword.Text.Trim())
    End Sub

    ' ── Row single click → highlight and set selection
    Private Sub dgvCustomers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomers.CellClick
        If e.RowIndex < 0 Then Return

        Dim row = dgvCustomers.Rows(e.RowIndex)

        SelectedCustomerID = row.Cells("CustomerID").Value.ToString()
        SelectedCustomerName = row.Cells("CustomerName").Value.ToString()
        SelectedContactNo = If(row.Cells("ContactNo").Value Is DBNull.Value, "", row.Cells("ContactNo").Value.ToString())
        SelectedAddress = If(row.Cells("Address").Value Is DBNull.Value, "", row.Cells("Address").Value.ToString())

        ' 👉 AUTO CLOSE (NO BUTTON NEEDED)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub




    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtKeyword.Text = ""
        LoadCustomers()
        txtKeyword.Focus()
        LoadCustomers()
    End Sub



    Private Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Dim frm As New CustomerRegistrationForm()
        frm.ShowDialog()
        LoadCustomers()
    End Sub

End Class