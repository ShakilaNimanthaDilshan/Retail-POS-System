Imports System.Data.SqlClient
Imports System.IO

Public Class SalesReturnRecordsForm

    Public SelectedReturnID As Integer = 0

    Private Sub SalesReturnRecordsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadRecords(DateTime.Today, DateTime.Today, "")
    End Sub

    Private Sub SetupGrid()
        dgvRecords.RowHeadersVisible = False
        dgvRecords.AllowUserToAddRows = False
        dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecords.BackgroundColor = Color.White
        dgvRecords.BorderStyle = BorderStyle.None
        dgvRecords.GridColor = Color.LightGray
        dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvRecords.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvRecords.EnableHeadersVisualStyles = False
        dgvRecords.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
    End Sub

    Private Sub LoadRecords(fromDate As DateTime, toDate As DateTime, searchText As String)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "
                SELECT
                    r.ReturnID,
                    r.ReturnNo        AS [Return No],
                    CAST(r.ReturnDate AS DATE) AS [Return Date],
                    r.InvoiceNo       AS [Invoice No],
                    COUNT(ri.ReturnItemID)       AS [Items],
                    ISNULL(SUM(ri.ReturnQty), 0) AS [Total Qty],
                    ISNULL(SUM(ri.Total), 0)     AS [Grand Total]
                FROM SalesReturns r
                LEFT JOIN SalesReturnItems ri ON ri.ReturnID = r.ReturnID
                WHERE CAST(r.ReturnDate AS DATE) BETWEEN @from AND @to"

            If searchText.Trim() <> "" Then
                query &= " AND (r.ReturnNo LIKE @search
                           OR CAST(r.InvoiceNo AS NVARCHAR) LIKE @search)"
            End If

            query &= " GROUP BY r.ReturnID, r.ReturnNo, r.ReturnDate, r.InvoiceNo
                       ORDER BY r.ReturnDate DESC, r.ReturnID DESC"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@from", fromDate.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@to", toDate.ToString("yyyy-MM-dd"))
            If searchText.Trim() <> "" Then
                cmd.Parameters.AddWithValue("@search", "%" & searchText.Trim() & "%")
            End If

            Dim sda As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            sda.Fill(dt)
            con.Close()

            dgvRecords.DataSource = dt

            If dgvRecords.Columns.Contains("ReturnID") Then
                dgvRecords.Columns("ReturnID").Visible = False
            End If
            If dgvRecords.Columns.Contains("Grand Total") Then
                dgvRecords.Columns("Grand Total").DefaultCellStyle.Format = "N2"
                dgvRecords.Columns("Grand Total").DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight
            End If
            If dgvRecords.Columns.Contains("Total Qty") Then
                dgvRecords.Columns("Total Qty").DefaultCellStyle.Format = "0.##"
                dgvRecords.Columns("Total Qty").DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight
            End If

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error loading records: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadRecords(dtpFrom.Value, dtpTo.Value, txtSearch.Text)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Clear()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadRecords(DateTime.Today, DateTime.Today, "")
    End Sub

    ' ── ROW CLICK → pass ReturnID back to SalesReturnForm
    Private Sub dgvRecords_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dgvRecords.CellClick

        If e.RowIndex < 0 Then Return

        Dim cell = dgvRecords.Rows(e.RowIndex).Cells("ReturnID")
        If cell.Value Is Nothing OrElse IsDBNull(cell.Value) Then Return

        SelectedReturnID = Convert.ToInt32(cell.Value)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            If dgvRecords.Rows.Count = 0 Then
                MessageBox.Show("No data to export!", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim dlg As New SaveFileDialog()
            dlg.Filter = "Excel Files (*.xls)|*.xls"
            dlg.FileName = "SalesReturns_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

            If dlg.ShowDialog() = DialogResult.OK Then
                Dim dt As DataTable = TryCast(dgvRecords.DataSource, DataTable)
                If dt Is Nothing Then
                    MessageBox.Show("No data source found.")
                    Return
                End If

                Dim sb As New System.Text.StringBuilder()

                Dim headers As New List(Of String)
                For Each col As DataColumn In dt.Columns
                    If col.ColumnName <> "ReturnID" Then headers.Add(col.ColumnName)
                Next
                sb.AppendLine(String.Join(vbTab, headers))

                For Each row As DataRow In dt.Rows
                    Dim vals As New List(Of String)
                    For Each col As DataColumn In dt.Columns
                        If col.ColumnName <> "ReturnID" Then
                            vals.Add(If(row(col) Is DBNull.Value, "", row(col).ToString()))
                        End If
                    Next
                    sb.AppendLine(String.Join(vbTab, vals))
                Next

                File.WriteAllText(dlg.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("Exported successfully!" & vbNewLine & dlg.FileName,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Export Error: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        SelectedReturnID = 0
        Me.Close()
    End Sub

End Class