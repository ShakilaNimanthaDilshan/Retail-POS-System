Imports System.Data.SqlClient
Imports System.IO

Public Class PurchaseListForm

    Private dtAll As New DataTable   ' holds full result set for client-side filtering

    Private Sub PurchaseListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Default date pickers to today
        dtpFrom.Value = Today
        dtpTo.Value = Today
        LoadPurchases(Today, Today)
    End Sub

    ' ── Data Load ────────────────────────────────────────────────────────────────
    Private Sub LoadPurchases(fromDate As Date, toDate As Date)
        Try
            con.Open()
            Dim query As String = "
            SELECT
                p.PurchaseID,
                p.SupplierID,
                s.SupplierName,
                p.InvoiceNo,
                p.InvoiceDate,
                p.TotalAmount,
                ISNULL(SUM(pi.Quantity), 0)                    AS TotalPurchasedQty,
                ISNULL(SUM(ret.ReturnedQty), 0)                AS TotalReturnedQty,
                ISNULL(SUM(pi.Quantity), 0)
                    - ISNULL(SUM(ret.ReturnedQty), 0)          AS RemainingQty
            FROM Purchases p
            INNER JOIN Suppliers s ON p.SupplierID = s.SupplierID
            LEFT JOIN PurchaseItems pi ON p.PurchaseID = pi.PurchaseID
            LEFT JOIN (
                SELECT PurchaseID, SUM(Qty) AS ReturnedQty
                FROM PurchaseReturnItems
                WHERE PurchaseID IS NOT NULL
                GROUP BY PurchaseID
            ) ret ON p.PurchaseID = ret.PurchaseID
            WHERE CAST(p.InvoiceDate AS DATE) BETWEEN @FromDate AND @ToDate
            GROUP BY
                p.PurchaseID, p.SupplierID, s.SupplierName,
                p.InvoiceNo, p.InvoiceDate, p.TotalAmount
            ORDER BY p.PurchaseID DESC"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@FromDate", fromDate.Date)
            cmd.Parameters.AddWithValue("@ToDate", toDate.Date)

            Dim sda As New SqlDataAdapter(cmd)
            dtAll = New DataTable
            sda.Fill(dtAll)
            dgvPurchaseList.DataSource = dtAll
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub


    ' ── Client-side filter (Name + Barcode search boxes) ─────────────────────────
    Private Sub ApplyFilter()
        Dim nameFilter As String = txtSearchName.Text.Trim()
        Dim barcodeFilter As String = txtInvoiceNo.Text.Trim()

        Dim view As DataView = dtAll.DefaultView

        Dim filterParts As New List(Of String)

        If nameFilter <> "" Then
            filterParts.Add($"SupplierName LIKE '%{nameFilter.Replace("'", "''")}%'")
        End If

        If barcodeFilter <> "" Then
            filterParts.Add($"InvoiceNo LIKE '%{barcodeFilter.Replace("'", "''")}%'")
        End If

        view.RowFilter = If(filterParts.Count > 0, String.Join(" AND ", filterParts), "")
        dgvPurchaseList.DataSource = view
    End Sub

    ' ── Search boxes – live filter ────────────────────────────────────────────────
    Private Sub txtSearchName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchName.TextChanged
        ApplyFilter()
    End Sub

    Private Sub txtInvoiceNo_TextChanged(sender As Object, e As EventArgs) Handles txtInvoiceNo.TextChanged
        ApplyFilter()
    End Sub

    ' ── Get Data button ───────────────────────────────────────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        If dtpFrom.Value.Date > dtpTo.Value.Date Then
            MessageBox.Show("'From' date cannot be later than 'To' date.", "Date Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        LoadPurchases(dtpFrom.Value.Date, dtpTo.Value.Date)
        ApplyFilter()   ' re-apply any active text filters on the fresh data
    End Sub

    ' ── Reset button ─────────────────────────────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearchName.Clear()
        txtInvoiceNo.Clear()
        dtpFrom.Value = Today
        dtpTo.Value = Today
        LoadPurchases(Today, Today)
    End Sub

    ' ── Export Excel button ───────────────────────────────────────────────────────
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If dgvPurchaseList.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files (*.xlsx)|*.xlsx"
            sfd.FileName = $"PurchaseList_{Today:yyyyMMdd}.xlsx"
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                ' Build a simple CSV-based Excel-compatible file (no external library needed)
                Dim sb As New System.Text.StringBuilder

                ' Header row
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvPurchaseList.Columns
                    If col.Visible Then headers.Add($"""{col.HeaderText}""")
                Next
                sb.AppendLine(String.Join(",", headers))

                ' Data rows
                For Each row As DataGridViewRow In dgvPurchaseList.Rows
                    If row.IsNewRow Then Continue For
                    Dim cells As New List(Of String)
                    For Each col As DataGridViewColumn In dgvPurchaseList.Columns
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

                ' Optionally open the file right away
                Process.Start(sfd.FileName)

            Catch ex As Exception
                MessageBox.Show("Export failed: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' ── Double-click row selection (existing behaviour) ───────────────────────────
    Public SelectedRow As DataGridViewRow
    Public SelectedPurchaseID As Integer = 0

    Private Sub dgvPurchaseList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPurchaseList.CellDoubleClick
        If e.RowIndex >= 0 Then
            SelectedRow = dgvPurchaseList.Rows(e.RowIndex)
            SelectedPurchaseID = CInt(SelectedRow.Cells("PurchaseID").Value)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        End If
    End Sub

End Class