Imports System.Data.SqlClient
Imports System.IO

Public Class SalesListForm

    Public SelectionMode As Boolean = False
    Public SelectedSaleID As Integer = 0

    ' ──────────────────────────────────────────────
    '  FORM LOAD
    ' ──────────────────────────────────────────────
    Private Sub SalesListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadSales(DateTime.Today, DateTime.Today, "")
    End Sub

    ' ──────────────────────────────────────────────
    '  SETUP GRID STYLING
    ' ──────────────────────────────────────────────
    Private Sub SetupGrid()
        dgvSales.RowHeadersVisible = False
        dgvSales.AllowUserToAddRows = False
        dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSales.BackgroundColor = Color.White
        dgvSales.BorderStyle = BorderStyle.None
        dgvSales.GridColor = Color.LightGray
        dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvSales.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvSales.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvSales.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvSales.EnableHeadersVisualStyles = False
        dgvSales.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
    End Sub

    ' ──────────────────────────────────────────────
    '  LOAD SALES DATA
    ' ──────────────────────────────────────────────
    Private Sub LoadSales(fromDate As DateTime, toDate As DateTime, searchText As String)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "
                SELECT 
                    s.SaleID,
                    s.SaleDate,
                    s.GrandTotal,
                    s.TotalPaid,
                    s.ChangeAmount,
                    COUNT(si.SaleItemID) AS TotalItems,
                    SUM(si.Qty) AS TotalQty,
                    ISNULL(
                        STUFF((
                            SELECT DISTINCT ', ' + p.ProductName
                            FROM SaleItems si2
                            INNER JOIN Products p ON si2.ProductID = p.ProductID
                            WHERE si2.SaleID = s.SaleID
                            FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, ''),
                        '') AS ItemsSold
                FROM dbo.Sales s
                INNER JOIN dbo.SaleItems si ON s.SaleID = si.SaleID
                WHERE CAST(s.SaleDate AS DATE) BETWEEN @fromDate AND @toDate"

            If searchText.Trim() <> "" Then
                query &= " AND (
                    CAST(s.SaleID AS NVARCHAR) LIKE @search
                    OR EXISTS (
                        SELECT 1 FROM SaleItems si3
                        INNER JOIN Products p2 ON si3.ProductID = p2.ProductID
                        WHERE si3.SaleID = s.SaleID AND p2.ProductName LIKE @search
                    )
                )"
            End If

            query &= " GROUP BY s.SaleID, s.SaleDate, s.GrandTotal, s.TotalPaid, s.ChangeAmount
                       ORDER BY s.SaleDate DESC"

            Dim dt As New System.Data.DataTable
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@fromDate", fromDate.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@toDate", toDate.ToString("yyyy-MM-dd"))

            If searchText.Trim() <> "" Then
                cmd.Parameters.AddWithValue("@search", "%" & searchText.Trim() & "%")
            End If

            Dim sda As New SqlDataAdapter(cmd)
            sda.Fill(dt)
            con.Close()

            ' Rename columns for display
            dt.Columns("SaleID").ColumnName = "Sale ID"
            dt.Columns("SaleDate").ColumnName = "Date & Time"
            dt.Columns("GrandTotal").ColumnName = "Grand Total"
            dt.Columns("TotalPaid").ColumnName = "Amount Paid"
            dt.Columns("ChangeAmount").ColumnName = "Change"
            dt.Columns("TotalItems").ColumnName = "Items"
            dt.Columns("TotalQty").ColumnName = "Total Qty"
            dt.Columns("ItemsSold").ColumnName = "Products Sold"

            dgvSales.DataSource = dt

            ' Format columns
            If dgvSales.Columns.Contains("Grand Total") Then
                dgvSales.Columns("Grand Total").DefaultCellStyle.Format = "N2"
                dgvSales.Columns("Grand Total").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgvSales.Columns.Contains("Amount Paid") Then
                dgvSales.Columns("Amount Paid").DefaultCellStyle.Format = "N2"
                dgvSales.Columns("Amount Paid").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgvSales.Columns.Contains("Change") Then
                dgvSales.Columns("Change").DefaultCellStyle.Format = "N2"
                dgvSales.Columns("Change").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If

            UpdateSummary(dt)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ──────────────────────────────────────────────
    '  UPDATE SUMMARY LABELS
    ' ──────────────────────────────────────────────
    Private Sub UpdateSummary(dt As System.Data.DataTable)
        Dim totalSales As Integer = dt.Rows.Count
        Dim totalRevenue As Decimal = 0
        Dim totalQty As Decimal = 0

        For Each row As System.Data.DataRow In dt.Rows
            If Not IsDBNull(row("Grand Total")) Then
                totalRevenue += Convert.ToDecimal(row("Grand Total"))
            End If
            If Not IsDBNull(row("Total Qty")) Then
                totalQty += Convert.ToDecimal(row("Total Qty"))
            End If
        Next

        lblTotalSales.Text = "Total Sales: " & totalSales
        lblTotalRevenue.Text = "Total Revenue: " & totalRevenue.ToString("N2")
        lblTotalQty.Text = "Total Items Sold: " & totalQty.ToString("0")
    End Sub

    ' ──────────────────────────────────────────────
    '  SEARCH BUTTON
    ' ──────────────────────────────────────────────
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadSales(dtpFrom.Value, dtpTo.Value, txtSearch.Text)
    End Sub

    ' ──────────────────────────────────────────────
    '  LIVE SEARCH AS USER TYPES
    ' ──────────────────────────────────────────────
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadSales(dtpFrom.Value, dtpTo.Value, txtSearch.Text)
    End Sub

    ' ──────────────────────────────────────────────
    '  RESET BUTTON
    ' ──────────────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Clear()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        LoadSales(DateTime.Today, DateTime.Today, "")
    End Sub

    ' ──────────────────────────────────────────────
    '  ROW CLICK → SHOW SALE DETAILS
    ' ──────────────────────────────────────────────
    Private Sub dgvSales_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSales.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim saleID As Integer = Convert.ToInt32(dgvSales.Rows(e.RowIndex).Cells("Sale ID").Value)

        If SelectionMode Then
            ' Called from SalesReturnForm — just return the selected ID
            SelectedSaleID = saleID
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            ' Normal mode — show detail as before
            LoadSaleDetail(saleID)
        End If
    End Sub

    ' ──────────────────────────────────────────────
    '  LOAD SALE DETAIL INTO BOTTOM GRID
    ' ──────────────────────────────────────────────
    Private Sub LoadSaleDetail(saleID As Integer)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "
                SELECT 
                    p.ProductName AS Product,
                    p.Barcode,
                    si.Qty AS Quantity,
                    si.Rate AS [Unit Price],
                    si.Discount AS [Discount %],
                    si.Total AS [Line Total]
                FROM dbo.SaleItems si
                INNER JOIN dbo.Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID = @sid
                ORDER BY si.SaleItemID"

            Dim dt As New System.Data.DataTable
            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@sid", saleID)
            Dim sda As New SqlDataAdapter(cmd)
            sda.Fill(dt)
            con.Close()

            dgvDetail.DataSource = dt
            dgvDetail.Columns("Line Total").DefaultCellStyle.Format = "N2"
            dgvDetail.Columns("Unit Price").DefaultCellStyle.Format = "N2"
            dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            lblDetailHeader.Text = "  Sale Details — Sale ID: " & saleID

        Catch ex As Exception
            MessageBox.Show("Detail Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ──────────────────────────────────────────────
    '  EXPORT TO EXCEL
    ' ──────────────────────────────────────────────
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            If dgvSales.Rows.Count = 0 Then
                MessageBox.Show("No data to export!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Files (*.xls)|*.xls"
            saveDialog.FileName = "SalesReport_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim dt As System.Data.DataTable = TryCast(dgvSales.DataSource, System.Data.DataTable)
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
                MessageBox.Show("Exported Successfully!" & vbNewLine & saveDialog.FileName,
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Export Error: " & ex.Message)
        End Try
    End Sub

    ' ──────────────────────────────────────────────
    '  CLOSE
    ' ──────────────────────────────────────────────
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class