Imports System.Data.SqlClient
Imports System.IO

Public Class PaymentListForm
    Public SelectedRow As DataGridViewRow

    Private Sub PaymentListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadPayments(DateTime.Today, DateTime.Today, "")
    End Sub

    Private Sub LoadPayments(fromDate As DateTime, toDate As DateTime, searchText As String)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "
                SELECT 
                    p.PaymentID, 
                    p.TransactionNo, 
                    p.SupplierID, 
                    s.SupplierName, 
                    s.Address, 
                    s.Phone, 
                    p.PaymentDate, 
                    p.Amount, 
                    p.PaymentMode, 
                    p.Remarks
                FROM dbo.SupplierPayments p
                INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
                WHERE CAST(p.PaymentDate AS DATE) BETWEEN @fromDate AND @toDate"

            If searchText.Trim() <> "" Then
                query &= " AND s.SupplierName LIKE @search"
            End If

            query &= " ORDER BY p.PaymentDate DESC"

            Dim dt As New System.Data.DataTable
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@fromDate", fromDate.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@toDate", toDate.ToString("yyyy-MM-dd"))

            If searchText.Trim() <> "" Then
                cmd.Parameters.AddWithValue("@search", "%" & searchText.Trim() & "%")
            End If

            Dim sda As New SqlDataAdapter(cmd)
            sda.Fill(dt)
            dgvPayments.DataSource = dt
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPayments(dtpFrom.Value, dtpTo.Value, txtSearch.Text)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadPayments(dtpFrom.Value, dtpTo.Value, txtSearch.Text)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Clear()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadPayments(DateTime.Today, DateTime.Today, "")
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            If dgvPayments.Rows.Count = 0 Then
                MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Files (*.xls)|*.xls"
            saveDialog.FileName = "SupplierPayments_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim dt As System.Data.DataTable = TryCast(dgvPayments.DataSource, System.Data.DataTable)

                If dt Is Nothing Then
                    MessageBox.Show("No data source found.")
                    Exit Sub
                End If

                Dim sb As New System.Text.StringBuilder()

                Dim headers As New List(Of String)
                For Each col As System.Data.DataColumn In dt.Columns
                    headers.Add(col.ColumnName)
                Next
                sb.AppendLine(String.Join(vbTab, headers))

                For Each row As System.Data.DataRow In dt.Rows
                    Dim rowData As New List(Of String)
                    For Each col As System.Data.DataColumn In dt.Columns
                        Dim val As String = If(row(col) Is DBNull.Value, "", row(col).ToString())
                        rowData.Add(val)
                    Next
                    sb.AppendLine(String.Join(vbTab, rowData))
                Next

                File.WriteAllText(saveDialog.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("Exported Successfully!" & vbNewLine & saveDialog.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Export Error: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvPayments_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPayments.CellContentClick
        If e.RowIndex >= 0 Then
            SelectedRow = dgvPayments.Rows(e.RowIndex)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

End Class