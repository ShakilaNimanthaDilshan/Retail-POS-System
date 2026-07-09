Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class CustomerLedgerForm

    ' ── State ─────────────────────────────────────────────────
    Private _custID As String = ""
    Private _custName As String = ""
    Private ledgerTable As New DataTable()

    ' ── Print data holders ────────────────────────────────────
    Private _printShopName As String = ""
    Private _printShopAddr As String = ""
    Private _printShopPhone As String = ""
    Private _printPageIndex As Integer = 0
    Private _rowsPerPage As Integer = 30          ' 80mm receipt rows per page

    ' ═══════════════════════════════════════════════════════════
    '  FORM LOAD
    ' ═══════════════════════════════════════════════════════════
    Private Sub CustomerLedgerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Customer Ledger"
        SetupLedgerGrid()
        ' Default date range = current month
        dtpFrom.Value = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
        dtpTo.Value = DateTime.Today
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  GRID SETUP
    ' ═══════════════════════════════════════════════════════════
    Private Sub SetupLedgerGrid()
        dgvLedger.AllowUserToAddRows = False
        dgvLedger.ReadOnly = True
        dgvLedger.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLedger.RowHeadersVisible = False
        dgvLedger.BackgroundColor = Color.White
        dgvLedger.BorderStyle = BorderStyle.None
        dgvLedger.GridColor = Color.LightGray
        dgvLedger.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 100, 180)
        dgvLedger.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvLedger.ColumnHeadersDefaultCellStyle.Font =
            New Font("Segoe UI", 9, FontStyle.Bold)
        dgvLedger.EnableHeadersVisualStyles = False
        dgvLedger.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  THREE DOTS → OPEN CREDIT CUSTOMER PICKER
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnSelectCust_Click(sender As Object, e As EventArgs) Handles btnSelectCust.Click
        Dim frm As New CreditCustomerListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK AndAlso frm.SelectedCustomerID <> "" Then
            _custID = frm.SelectedCustomerID
            _custName = frm.SelectedCustomerName
            txtCustomerID.Text = _custID
            txtCustomerName.Text = _custName
        End If
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  VIEW REPORT — load ledger into grid
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnViewReport_Click(sender As Object, e As EventArgs) Handles btnViewReport.Click
        If _custID = "" Then
            MessageBox.Show("Please select a customer first.",
                            "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        LoadLedger()
    End Sub

    Private Sub LoadLedger()
        Try
            Dim sql As String = "
                SELECT
                    CAST(s.SaleDate AS DATE)  AS [Date],
                    s.InvoiceNo               AS [Reference],
                    'Sale (Credit)'           AS [Type],
                    s.GrandTotal              AS [Debit],
                    CAST(0 AS DECIMAL(18,2))  AS [Credit]
                FROM Sales s
                WHERE s.CustomerID  = @id
                  AND s.PaymentMethod = 'Credit Customer'
                  AND CAST(s.SaleDate AS DATE) BETWEEN @from AND @to

                UNION ALL

                SELECT
                    ct.TransactionDate         AS [Date],
                    ct.TransactionID           AS [Reference],
                    'Payment Received'         AS [Type],
                    CAST(0 AS DECIMAL(18,2))   AS [Debit],
                    ct.Amount                  AS [Credit]
                FROM CreditTransactions ct
                WHERE ct.CustomerID     = @id
                  AND ct.TransactionDate BETWEEN @from AND @to

                ORDER BY [Date], [Reference]"

            Dim sda As New SqlDataAdapter(sql, con)
            sda.SelectCommand.Parameters.AddWithValue("@id", _custID)
            sda.SelectCommand.Parameters.AddWithValue("@from", dtpFrom.Value.Date)
            sda.SelectCommand.Parameters.AddWithValue("@to", dtpTo.Value.Date)

            ledgerTable = New DataTable()
            sda.Fill(ledgerTable)

            ' ── Add running balance column ──
            ledgerTable.Columns.Add("Balance", GetType(Decimal))
            Dim opening As Decimal = GetOpeningBalance(_custID)
            Dim running As Decimal = opening

            For Each row As DataRow In ledgerTable.Rows
                running += CDec(row("Debit")) - CDec(row("Credit"))
                row("Balance") = running
            Next

            dgvLedger.DataSource = ledgerTable

            ' ── Format columns ──
            If dgvLedger.Columns.Contains("Date") Then
                dgvLedger.Columns("Date").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            For Each col As DataGridViewColumn In dgvLedger.Columns
                Select Case col.Name
                    Case "Debit", "Credit", "Balance"
                        col.DefaultCellStyle.Format = "N2"
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End Select
            Next

            ' Colour balance cells — red if positive (owes us), green if 0 or negative
            AddHandler dgvLedger.CellFormatting, AddressOf dgvLedger_CellFormatting

        Catch ex As Exception
            MessageBox.Show("Error loading ledger: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvLedger_CellFormatting(sender As Object,
                                         e As DataGridViewCellFormattingEventArgs)
        If dgvLedger.Columns(e.ColumnIndex).Name = "Balance" AndAlso e.Value IsNot Nothing Then
            Dim bal As Decimal = CDec(e.Value)
            e.CellStyle.ForeColor = If(bal > 0, Color.Red, Color.DarkGreen)
        End If
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  HELPERS
    ' ═══════════════════════════════════════════════════════════
    Private Function GetOpeningBalance(custID As String) As Decimal
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT OpeningBalance FROM CreditCustomers WHERE CustomerID = @id", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", custID)
            Dim dt As New DataTable() : sda.Fill(dt)
            If dt.Rows.Count > 0 Then Return CDec(dt.Rows(0)(0))
        Catch
        End Try
        Return 0
    End Function

    ''' <summary>Read ANY column from ShopSettings — never hardcode shop details.</summary>
    Private Function GetShopSetting(columnName As String,
                                    Optional defaultVal As String = "") As String
        Try
            ' Use parameterised column via CASE to stay safe
            Dim sda As New SqlDataAdapter(
                "SELECT TOP 1 " & columnName & " FROM ShopSettings", con)
            Dim dt As New DataTable() : sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return dt.Rows(0)(0).ToString().Trim()
            End If
        Catch
        End Try
        Return defaultVal
    End Function

    Private Sub LoadShopDetails()
        _printShopName = GetShopSetting("ShopName", "MY SHOP")
        _printShopAddr = GetShopSetting("Address", "")
        _printShopPhone = GetShopSetting("ContactNo", "")
    End Sub

    Private Function CenterX(text As String, width As Integer,
                              g As Graphics, f As Font) As Single
        Return Math.Max(0, (width - g.MeasureString(text, f).Width) / 2)
    End Function

    ' ═══════════════════════════════════════════════════════════
    '  PRINT LEDGER — 80mm receipt printer
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnPrintLedger_Click(sender As Object, e As EventArgs) Handles btnPrintLedger.Click
        If ledgerTable Is Nothing OrElse ledgerTable.Rows.Count = 0 Then
            MessageBox.Show("No ledger data to print. Please click 'View Report' first.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        LoadShopDetails()

        Dim pd As New PrintDocument()
        pd.DefaultPageSettings.PaperSize =
            New PaperSize("Receipt80mm", 315, 1100)  ' 80mm ≈ 315 pts; tall enough
        pd.DefaultPageSettings.Margins =
            New Printing.Margins(10, 10, 10, 10)

        _printPageIndex = 0
        AddHandler pd.PrintPage, AddressOf PrintLedger80mm

        Dim dlg As New PrintDialog()
        dlg.Document = pd
        If dlg.ShowDialog() = DialogResult.OK Then
            pd.Print()
        End If
    End Sub

    Private Sub PrintLedger80mm(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim x As Integer = 5
        Dim y As Integer = 5
        Dim lh As Integer = 16
        Dim rw As Integer = 280   ' receipt width in pts

        Dim fT As New Font("Courier New", 9, FontStyle.Bold)    ' title
        Dim fN As New Font("Courier New", 8)                     ' normal
        Dim fB As New Font("Courier New", 8, FontStyle.Bold)     ' bold
        Dim fS As New Font("Courier New", 7)                     ' small

        ' ── Shop header ──
        g.DrawString(_printShopName, fT, Brushes.Black,
                     CenterX(_printShopName, rw, g, fT) + x, y) : y += lh + 2
        If _printShopAddr <> "" Then
            g.DrawString(_printShopAddr, fN, Brushes.Black,
                         CenterX(_printShopAddr, rw, g, fN) + x, y) : y += lh
        End If
        If _printShopPhone <> "" Then
            Dim ph As String = "Tel: " & _printShopPhone
            g.DrawString(ph, fN, Brushes.Black,
                         CenterX(ph, rw, g, fN) + x, y) : y += lh
        End If

        g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh
        Dim title As String = "CUSTOMER LEDGER"
        g.DrawString(title, fT, Brushes.Black,
                     CenterX(title, rw, g, fT) + x, y) : y += lh
        g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh

        g.DrawString("Customer : " & _custName, fB, Brushes.Black, x, y) : y += lh
        g.DrawString("ID       : " & _custID, fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Period   : " & dtpFrom.Value.ToString("dd/MM/yy") &
                     " - " & dtpTo.Value.ToString("dd/MM/yy"), fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Printed  : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                     fS, Brushes.Black, x, y) : y += lh
        g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh

        ' ── Column headers ──
        g.DrawString("Date", fB, Brushes.Black, x, y)
        g.DrawString("Ref", fB, Brushes.Black, x + 60, y)
        g.DrawString("Debit", fB, Brushes.Black, x + 140, y)
        g.DrawString("Cr", fB, Brushes.Black, x + 195, y)
        g.DrawString("Bal", fB, Brushes.Black, x + 232, y)
        y += lh
        g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh

        ' ── Rows ──
        Dim pageH As Integer = e.PageBounds.Height - 60
        Dim rowStart As Integer = _printPageIndex * _rowsPerPage
        Dim rowEnd As Integer = Math.Min(rowStart + _rowsPerPage, ledgerTable.Rows.Count)

        For i As Integer = rowStart To rowEnd - 1
            If y + lh > pageH Then
                e.HasMorePages = True
                _printPageIndex += 1
                Return
            End If

            Dim row As DataRow = ledgerTable.Rows(i)
            Dim dt2 As String = CDate(row("Date")).ToString("dd/MM")
            Dim ref2 As String = row("Reference").ToString()
            If ref2.Length > 10 Then ref2 = ref2.Substring(0, 10)
            Dim deb As Decimal = CDec(row("Debit"))
            Dim cred As Decimal = CDec(row("Credit"))
            Dim bal As Decimal = CDec(row("Balance"))

            Dim balBrush As Brush = If(bal > 0, Brushes.Red, Brushes.Black)

            g.DrawString(dt2, fN, Brushes.Black, x, y)
            g.DrawString(ref2, fS, Brushes.Black, x + 60, y)

            If deb > 0 Then
                g.DrawString(deb.ToString("N0"), fN, Brushes.Black, x + 135, y)
            End If
            If cred > 0 Then
                g.DrawString(cred.ToString("N0"), fN, Brushes.Black, x + 192, y)
            End If

            g.DrawString(bal.ToString("N0"), fN, balBrush, x + 230, y)
            y += lh
        Next

        ' ── Summary totals ──
        If rowEnd = ledgerTable.Rows.Count Then
            Dim totalDeb As Decimal = ledgerTable.AsEnumerable().Sum(
                Function(r) CDec(r("Debit")))
            Dim totalCred As Decimal = ledgerTable.AsEnumerable().Sum(
                Function(r) CDec(r("Credit")))
            Dim finalBal As Decimal = If(ledgerTable.Rows.Count > 0,
                CDec(ledgerTable.Rows(ledgerTable.Rows.Count - 1)("Balance")), 0)

            g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh
            g.DrawString("Total Debit  : " & totalDeb.ToString("N2"),
                         fB, Brushes.Black, x, y) : y += lh
            g.DrawString("Total Credit : " & totalCred.ToString("N2"),
                         fB, Brushes.Black, x, y) : y += lh
            g.DrawString("Balance      : " & finalBal.ToString("N2") & " DR",
                         fB, If(finalBal > 0, Brushes.Red, Brushes.Black), x, y) : y += lh
            g.DrawString(New String("-"c, 38), fS, Brushes.Black, x, y) : y += lh
            g.DrawString("Thank you!", fN, Brushes.Black,
                         CenterX("Thank you!", rw, g, fN) + x, y)
            e.HasMorePages = False
        End If
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  BALANCE REPORT — shows preview form first, then prints
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnBalanceReport_Click(sender As Object, e As EventArgs) Handles btnBalanceReport.Click
        LoadShopDetails()
        ' Open the dedicated preview/print form
        Dim frm As New CreditBalanceReportForm()
        frm.ShopName = _printShopName
        frm.ShopAddr = _printShopAddr
        frm.ShopPhone = _printShopPhone
        frm.ShowDialog()
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  RESET
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        _custID = ""
        _custName = ""
        txtCustomerID.Text = ""
        txtCustomerName.Text = ""
        dgvLedger.DataSource = Nothing
        ledgerTable = New DataTable()
        dtpFrom.Value = New DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
        dtpTo.Value = DateTime.Today
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  CLOSE — fixed
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub


End Class