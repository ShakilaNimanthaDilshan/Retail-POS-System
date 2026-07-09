Imports System.Data.SqlClient
Imports System.IO

Public Class PurchaseReturnListForm

    Public SelectedPRID As Integer = 0
    Private dtAll As New DataTable

    ' ─────────────────────────────────────────────
    '  FORM LOAD
    ' ─────────────────────────────────────────────
    Private Sub PurchaseReturnListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFrom.Value = Today
        dtpTo.Value = Today
        LoadReturns(Today, Today)
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD RETURNS WITH DATE RANGE
    ' ─────────────────────────────────────────────
    Private Sub LoadReturns(fromDate As Date, toDate As Date)
        Try
            If con.State = ConnectionState.Closed Then con.Open()

            Dim cmd As New SqlCommand("
                SELECT
                    pr.PRID,
                    pr.PRNo,
                    pr.Date,
                    s.SupplierName,
                    pr.InvoiceNo,
                    pr.SubTotal,
                    pr.Discount,
                    pr.VAT,
                    pr.GrandTotal
                FROM PurchaseReturn pr
                LEFT JOIN Suppliers s ON pr.SupplierID = s.SupplierID
                WHERE CAST(pr.Date AS DATE) BETWEEN @FromDate AND @ToDate
                ORDER BY pr.PRID DESC", con)

            cmd.Parameters.AddWithValue("@FromDate", fromDate.Date)
            cmd.Parameters.AddWithValue("@ToDate", toDate.Date)

            Dim da As New SqlDataAdapter(cmd)
            dtAll = New DataTable()
            da.Fill(dtAll)
            dgvReturnList.DataSource = dtAll

            If dgvReturnList.Columns.Contains("PRID") Then
                dgvReturnList.Columns("PRID").Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  CLIENT-SIDE FILTER BY SUPPLIER NAME
    ' ─────────────────────────────────────────────
    Private Sub ApplyFilter()
        Dim nameFilter As String = txtSearchSName.Text.Trim()
        Dim view As DataView = dtAll.DefaultView

        If nameFilter <> "" Then
            view.RowFilter = $"SupplierName LIKE '%{nameFilter.Replace("'", "''")}%'"
        Else
            view.RowFilter = ""
        End If

        dgvReturnList.DataSource = view

        ' Re-hide PRID after rebind
        If dgvReturnList.Columns.Contains("PRID") Then
            dgvReturnList.Columns("PRID").Visible = False
        End If
    End Sub

    ' ─────────────────────────────────────────────
    '  LIVE SEARCH AS USER TYPES
    ' ─────────────────────────────────────────────
    Private Sub txtSearchSName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchSName.TextChanged
        ApplyFilter()
    End Sub

    ' ─────────────────────────────────────────────
    '  GET DATA BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        If dtpFrom.Value.Date > dtpTo.Value.Date Then
            MessageBox.Show("'From' date cannot be later than 'To' date.", "Date Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        LoadReturns(dtpFrom.Value.Date, dtpTo.Value.Date)
        ApplyFilter()
    End Sub

    ' ─────────────────────────────────────────────
    '  RESET BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearchSName.Clear()

        dtpFrom.Value = Today
        dtpTo.Value = Today

        ' 🔥 Reload today's data instead of clearing
        LoadReturns(Today, Today)
    End Sub

    ' ─────────────────────────────────────────────
    '  EXPORT EXCEL BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If dgvReturnList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files (*.xlsx)|*.xlsx"
            sfd.FileName = $"PurchaseReturnList_{Today:yyyyMMdd}.xlsx"

            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                Dim sb As New System.Text.StringBuilder()

                ' Header row
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvReturnList.Columns
                    If col.Visible Then
                        headers.Add($"""{col.HeaderText}""")
                    End If
                Next
                sb.AppendLine(String.Join(",", headers))

                ' Data rows
                For Each row As DataGridViewRow In dgvReturnList.Rows
                    If row.IsNewRow Then Continue For
                    Dim cells As New List(Of String)
                    For Each col As DataGridViewColumn In dgvReturnList.Columns
                        If col.Visible Then
                            Dim val As String = If(row.Cells(col.Index).Value?.ToString(), "")
                            cells.Add($"""{val.Replace("""", """""")}""")
                        End If
                    Next
                    sb.AppendLine(String.Join(",", cells))
                Next

                File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("Exported successfully!", "Export Excel",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Process.Start(sfd.FileName)

            Catch ex As Exception
                MessageBox.Show("Export failed: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' ─────────────────────────────────────────────
    '  DOUBLE CLICK ROW → SELECT AND CLOSE
    ' ─────────────────────────────────────────────
    Private Sub dgvReturnList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvReturnList.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        SelectedPRID = CInt(dgvReturnList.Rows(e.RowIndex).Cells("PRID").Value)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

End Class