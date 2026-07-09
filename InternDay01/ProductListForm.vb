Imports System.Data.SqlClient
Imports Microsoft.Office.Interop

Public Class ProductListForm
    Public SelectedProductID As Integer
    Public SelectedRow As DataGridViewRow

    Private Sub LoadProducts(Optional name As String = "", Optional category As String = "", Optional barcode As String = "")
        Try
            con.Open()
            Dim query As String = "SELECT * FROM Products WHERE 1=1"

            'Appending query
            If Not String.IsNullOrWhiteSpace(name) Then
                query &= " AND ProductName LIKE @name"
            End If

            If Not String.IsNullOrWhiteSpace(category) Then
                query &= " AND Category LIKE @category"
            End If

            If Not String.IsNullOrWhiteSpace(barcode) Then
                query &= " AND Barcode LIKE @barcode"
            End If

            Using cmd As New SqlCommand(query, con)
                If Not String.IsNullOrWhiteSpace(name) Then
                    cmd.Parameters.AddWithValue("@name", "%" & name & "%")
                End If

                If Not String.IsNullOrWhiteSpace(category) Then
                    cmd.Parameters.AddWithValue("@category", "%" & category & "%")
                End If

                If Not String.IsNullOrWhiteSpace(barcode) Then
                    cmd.Parameters.AddWithValue("@barcode", "%" & barcode & "%")
                End If

                Dim sda As New SqlDataAdapter(cmd)
                Dim dt As New DataTable
                sda.Fill(dt)
                datagridview1.DataSource = dt

            End Using

            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    'search by name category or barcode
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        LoadProducts(txtSearchName.Text, txtSearchCategory.Text, txtSearchBarcode.Text)
    End Sub

    'show all products
    Private Sub btnShowAll_Click(sender As Object, e As EventArgs) Handles btnShowAll.Click
        LoadProducts()
    End Sub

    'reset the search list
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearchName.Clear()
        txtSearchCategory.Clear()
        txtSearchBarcode.Clear()
        datagridview1.DataSource = Nothing
    End Sub

    'Export an excel file of product list
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            If datagridview1.Rows.Count = 0 Then
                MessageBox.Show("No data to export!")
                Exit Sub
            End If

            Dim app As New Excel.Application
            Dim wb As Excel.Workbook = app.Workbooks.Add
            Dim ws As Excel.Worksheet = wb.Sheets(1)

            'Headers
            For i As Integer = 0 To datagridview1.Columns.Count - 1
                ws.Cells(1, i + 1) = datagridview1.Columns(i).HeaderText
            Next

            'Data
            For i As Integer = 0 To datagridview1.Rows.Count - 1
                For j As Integer = 0 To datagridview1.Columns.Count - 1
                    ws.Cells(i + 2, j + 1) = datagridview1.Rows(i).Cells(j).Value
                Next
            Next

            app.Visible = True

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    'load all data when from loads
    'Private Sub ProductListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    LoadProducts()
    'End Sub

    'Double click row to select in product list

    Private Sub dgvProducts_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles datagridview1.CellDoubleClick
        If e.RowIndex >= 0 Then
            SelectedRow = datagridview1.Rows(e.RowIndex)
            SelectedProductID = SelectedRow.Cells("ProductID").Value

            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub


    'Auto Load Data When ProductListForm Opens for purchase
    Private Sub ProductListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts(txtSearchName.Text)
    End Sub

End Class