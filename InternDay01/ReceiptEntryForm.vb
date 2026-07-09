Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class ReceiptEntryForm

    Private receiptTable As New DataTable()  ' list of receipts grid
    Private invoiceTable As New DataTable()  ' credit purchases grid

    ' Current loaded receipt for print
    Private _printTransID As String = ""
    Private _printCustName As String = ""
    Private _printCustID As String = ""
    Private _printAddress As String = ""
    Private _printContact As String = ""
    Private _printBalance As Decimal = 0
    Private _printAmount As Decimal = 0
    Private _printMode As String = ""
    Private _printDate As String = ""

    Private _selectedInvoiceNo As String = ""

    Private Sub ReceiptEntryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Receipt Entry"
        SetupReceiptGrid()
        SetupInvoiceGrid()
        LoadNextTransactionID()

        ' Default dates = today
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today

        cboPaymentMode.Items.AddRange({"By Cash", "Cheque", "Online Transfer"})
        cboPaymentMode.SelectedIndex = 0

        LoadTodayReceipts()
    End Sub

    ' ── GRIDS ────────────────────────────────────
    Private Sub SetupReceiptGrid()
        dgvReceipts.AllowUserToAddRows = False
        dgvReceipts.ReadOnly = True
        dgvReceipts.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReceipts.RowHeadersVisible = False
        dgvReceipts.BackgroundColor = Color.White
        dgvReceipts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvReceipts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvReceipts.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvReceipts.EnableHeadersVisualStyles = False
    End Sub

    Private Sub SetupInvoiceGrid()
        dgvInvoices.AllowUserToAddRows = False
        dgvInvoices.ReadOnly = True
        dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInvoices.RowHeadersVisible = False
        dgvInvoices.BackgroundColor = Color.White
        dgvInvoices.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvInvoices.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvInvoices.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvInvoices.EnableHeadersVisualStyles = False
    End Sub

    ' ── LOAD NEXT TRANS ID ───────────────────────
    Private Sub LoadNextTransactionID()
        Try
            Dim sda As New SqlDataAdapter("SELECT dbo.GetNextTransactionID()", con)
            Dim dt As New DataTable : sda.Fill(dt)
            txtTransactionNo.Text = dt.Rows(0)(0).ToString()
        Catch
            txtTransactionNo.Text = "TC-0001"
        End Try
    End Sub

    ' ── THREE DOTS → OPEN CUSTOMER LIST ──────────
    Private Sub btnSelectCustomer_Click(sender As Object, e As EventArgs) Handles btnSelectCustomer.Click
        Dim frm As New CreditCustomerListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK Then
            txtCustomerID.Text = frm.SelectedCustomerID
            txtName.Text = frm.SelectedCustomerName
            lblBalance.Text = "Balance: " & frm.SelectedBalance.ToString("N2") & " DR"
            txtAddress.Text = frm.SelectedContactNo  ' reuse as contact for now
            ' Load the credit invoices for this customer
            LoadCustomerInvoices(frm.SelectedCustomerID, dtpFrom.Value, dtpTo.Value)
        End If
    End Sub

    ' ── LOAD TODAY RECEIPTS ──────────────────────
    Private Sub LoadTodayReceipts()
        LoadReceipts(DateTime.Today, DateTime.Today, "", "")
    End Sub

    ' ── GET DATA BUTTON ──────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        LoadReceipts(dtpFrom.Value, dtpTo.Value, txtSearchReceipt.Text.Trim(), txtCustomerID.Text.Trim())
        If txtCustomerID.Text <> "" Then
            LoadCustomerInvoices(txtCustomerID.Text, dtpFrom.Value, dtpTo.Value)
        End If
    End Sub

    Private Sub LoadReceipts(fromDate As DateTime, toDate As DateTime, search As String, custID As String)
        Try
            Dim sql As String = "
                SELECT ct.TransactionID, ct.TransactionDate, ct.PaymentMode,
                       ct.CustomerID, cc.CustomerName, ct.Amount AS TransactionAmount,
                       ct.ModeDetails
                FROM CreditTransactions ct
                INNER JOIN CreditCustomers cc ON cc.CustomerID = ct.CustomerID
                WHERE ct.TransactionDate BETWEEN @from AND @to"

            If search <> "" Then
                sql &= " AND (cc.CustomerName LIKE @search OR ct.TransactionID LIKE @search)"
            End If
            If custID <> "" Then
                sql &= " AND ct.CustomerID = @custid"
            End If
            sql &= " ORDER BY ct.TransactionDate DESC, ct.TransactionID DESC"

            Dim sda As New SqlDataAdapter(sql, con)
            sda.SelectCommand.Parameters.AddWithValue("@from", fromDate.Date)
            sda.SelectCommand.Parameters.AddWithValue("@to", toDate.Date)
            If search <> "" Then sda.SelectCommand.Parameters.AddWithValue("@search", "%" & search & "%")
            If custID <> "" Then sda.SelectCommand.Parameters.AddWithValue("@custid", custID)

            receiptTable = New DataTable()
            sda.Fill(receiptTable)
            dgvReceipts.DataSource = receiptTable

            If dgvReceipts.Columns.Contains("TransactionDate") Then
                dgvReceipts.Columns("TransactionDate").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading receipts: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadCustomerInvoices(custID As String, fromDate As DateTime, toDate As DateTime)
        Try
            Dim sda As New SqlDataAdapter("
                SELECT InvoiceNo, CAST(SaleDate AS DATE) AS SaleDate, GrandTotal
                FROM Sales
                WHERE CustomerID = @id
                  AND PaymentMethod = 'Credit Customer'
                  AND CAST(SaleDate AS DATE) BETWEEN @from AND @to
                ORDER BY SaleDate DESC", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", custID)
            sda.SelectCommand.Parameters.AddWithValue("@from", fromDate.Date)
            sda.SelectCommand.Parameters.AddWithValue("@to", toDate.Date)
            invoiceTable = New DataTable()
            sda.Fill(invoiceTable)
            dgvInvoices.DataSource = invoiceTable
        Catch ex As Exception
            MessageBox.Show("Invoice load error: " & ex.Message)
        End Try
    End Sub

    ' ── AUTO SEARCH IN RECEIPT LIST ──────────────
    Private Sub txtSearchReceipt_TextChanged(sender As Object, e As EventArgs) Handles txtSearchReceipt.TextChanged
        Dim f As String = txtSearchReceipt.Text.Trim().Replace("'", "''")
        If receiptTable Is Nothing OrElse receiptTable.Rows.Count = 0 Then Return
        If f = "" Then
            receiptTable.DefaultView.RowFilter = ""
        Else
            receiptTable.DefaultView.RowFilter =
                "CustomerName LIKE '%" & f & "%' OR TransactionID LIKE '%" & f & "%'"
        End If
    End Sub

    ' ── RECEIPT ROW CLICK → FILL FIELDS ──────────
    Private Sub dgvReceipts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvReceipts.CellClick
        If e.RowIndex < 0 Then Return
        Dim row = receiptTable.Rows(e.RowIndex)
        txtTransactionNo.Text = row("TransactionID").ToString()
        txtCustomerID.Text = row("CustomerID").ToString()
        txtName.Text = row("CustomerName").ToString()
        dtpTransDate.Value = CDate(row("TransactionDate"))
        cboPaymentMode.Text = row("PaymentMode").ToString()
        txtAmount.Text = CDec(row("TransactionAmount")).ToString("N2")
        txtModeDetails.Text = row("ModeDetails").ToString()

        ' Load balance
        LoadCustomerBalance(row("CustomerID").ToString())
    End Sub

    Private Sub LoadCustomerBalance(custID As String)
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT Balance FROM vw_CreditCustomerBalance WHERE CustomerID = @id", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", custID)
            Dim dt As New DataTable : sda.Fill(dt)
            If dt.Rows.Count > 0 Then
                lblBalance.Text = "Balance: " & CDec(dt.Rows(0)("Balance")).ToString("N2") & " DR"
            End If
        Catch
        End Try
    End Sub

    ' ── INVOICE ROW CLICK → GET INVOICE NO ───────
    Private Sub dgvInvoices_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInvoices.CellClick
        If e.RowIndex < 0 Then Return
        _selectedInvoiceNo = invoiceTable.Rows(e.RowIndex)("InvoiceNo").ToString()
        txtSelectedInvoice.Text = _selectedInvoiceNo
    End Sub

    ' ── NEW ──────────────────────────────────────
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearFields()
        LoadNextTransactionID()
    End Sub

    Private Sub ClearFields()
        txtCustomerID.Text = ""
        txtName.Text = ""
        txtAddress.Text = ""
        lblBalance.Text = "Balance: 0.00"
        txtAmount.Text = ""
        txtModeDetails.Text = ""
        txtRemarks.Text = ""
        dtpTransDate.Value = DateTime.Today
        cboPaymentMode.SelectedIndex = 0
        _selectedInvoiceNo = ""
        txtSelectedInvoice.Text = ""
        dgvInvoices.DataSource = Nothing
    End Sub

    ' ── SAVE ─────────────────────────────────────
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtCustomerID.Text.Trim() = "" Then
            MessageBox.Show("Please select a customer.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim amount As Decimal = 0
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Please enter a valid amount.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Get fresh next ID
            Dim sda As New SqlDataAdapter("SELECT dbo.GetNextTransactionID()", con)
            Dim dt As New DataTable : sda.Fill(dt)
            Dim newID As String = dt.Rows(0)(0).ToString()

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
                INSERT INTO CreditTransactions
                    (TransactionID, CustomerID, TransactionDate, PaymentMode, Amount, ModeDetails, Remarks)
                VALUES
                    (@tid, @cid, @date, @mode, @amt, @mdet, @rem)", con)
            cmd.Parameters.AddWithValue("@tid", newID)
            cmd.Parameters.AddWithValue("@cid", txtCustomerID.Text)
            cmd.Parameters.AddWithValue("@date", dtpTransDate.Value.Date)
            cmd.Parameters.AddWithValue("@mode", cboPaymentMode.Text)
            cmd.Parameters.AddWithValue("@amt", amount)
            cmd.Parameters.AddWithValue("@mdet", txtModeDetails.Text.Trim())
            cmd.Parameters.AddWithValue("@rem", txtRemarks.Text.Trim())
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Receipt saved! ID: " & newID, "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadReceipts(dtpFrom.Value, dtpTo.Value, "", "")
            LoadCustomerBalance(txtCustomerID.Text)
            LoadNextTransactionID()
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── UPDATE ───────────────────────────────────
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim amount As Decimal = 0
        If Not Decimal.TryParse(txtAmount.Text, amount) OrElse amount <= 0 Then
            MessageBox.Show("Please enter a valid amount.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
                UPDATE CreditTransactions SET
                    TransactionDate = @date,
                    PaymentMode     = @mode,
                    Amount          = @amt,
                    ModeDetails     = @mdet,
                    Remarks         = @rem
                WHERE TransactionID = @tid", con)
            cmd.Parameters.AddWithValue("@tid", txtTransactionNo.Text)
            cmd.Parameters.AddWithValue("@date", dtpTransDate.Value.Date)
            cmd.Parameters.AddWithValue("@mode", cboPaymentMode.Text)
            cmd.Parameters.AddWithValue("@amt", amount)
            cmd.Parameters.AddWithValue("@mdet", txtModeDetails.Text.Trim())
            cmd.Parameters.AddWithValue("@rem", txtRemarks.Text.Trim())
            cmd.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadReceipts(dtpFrom.Value, dtpTo.Value, "", "")
            LoadCustomerBalance(txtCustomerID.Text)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error updating: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── DELETE ───────────────────────────────────
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Delete transaction " & txtTransactionNo.Text & "?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand(
                "DELETE FROM CreditTransactions WHERE TransactionID = @tid", con)
            cmd.Parameters.AddWithValue("@tid", txtTransactionNo.Text)
            cmd.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadReceipts(dtpFrom.Value, dtpTo.Value, "", "")
            btnNew_Click(Nothing, Nothing)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ── RESET ────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearchReceipt.Clear()
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
        receiptTable.DefaultView.RowFilter = ""
        ClearFields()
        LoadNextTransactionID()
        LoadTodayReceipts()
    End Sub

    ' ── EXPORT EXCEL ─────────────────────────────
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If receiptTable Is Nothing OrElse receiptTable.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel Files|*.csv"
        sfd.FileName = "Receipts_" & DateTime.Today.ToString("yyyyMMdd")
        If sfd.ShowDialog() = DialogResult.OK Then
            Dim sb As New System.Text.StringBuilder()
            Dim headers = (From col As DataColumn In receiptTable.Columns Select col.ColumnName)
            sb.AppendLine(String.Join(",", headers))
            For Each row As DataRow In receiptTable.Rows
                Dim vals = (From col As DataColumn In receiptTable.Columns
                            Select """" & row(col).ToString().Replace("""", """""") & """")
                sb.AppendLine(String.Join(",", vals))
            Next
            IO.File.WriteAllText(sfd.FileName, sb.ToString())
            MessageBox.Show("Exported!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ── PRINT PR (80mm receipt) ───────────────────
    Private Sub btnPrintPR_Click(sender As Object, e As EventArgs) Handles btnPrintPR.Click
        If txtTransactionNo.Text = "" Then
            MessageBox.Show("Please select a receipt first.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ' Fill print data from current fields
        _printTransID = txtTransactionNo.Text
        _printCustID = txtCustomerID.Text
        _printCustName = txtName.Text
        _printBalance = If(lblBalance.Text.Contains(":"),
                             CDec(lblBalance.Text.Split(":"c)(1).Replace("DR", "").Trim()),
                             0)
        _printAmount = If(Decimal.TryParse(txtAmount.Text, _printAmount), _printAmount, 0)
        _printMode = cboPaymentMode.Text
        _printDate = dtpTransDate.Value.ToString("dd/MM/yyyy")

        Dim pd As New PrintDocument()
        AddHandler pd.PrintPage, AddressOf PrintReceiptPage_80mm
        Dim pdlg As New PrintDialog() : pdlg.Document = pd
        If pdlg.ShowDialog() = DialogResult.OK Then pd.Print()
    End Sub

    Private Sub PrintReceiptPage_80mm(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim x As Integer = 10
        Dim y As Integer = 10
        Dim lh As Integer = 18
        Dim w As Integer = 270
        Dim fN = New Font("Courier New", 9)
        Dim fB = New Font("Courier New", 9, FontStyle.Bold)
        Dim fT = New Font("Courier New", 11, FontStyle.Bold)

        Dim shopName As String = GetShopSetting("ShopName", "MY SHOP")
        Dim shopAddr As String = GetShopSetting("Address", "")
        Dim shopPhone As String = GetShopSetting("Phone", "")

        g.DrawString(shopName, fT, Brushes.Black, CenterX(shopName, w, g, fT) + x, y) : y += lh + 4
        If shopAddr <> "" Then g.DrawString(shopAddr, fN, Brushes.Black, CenterX(shopAddr, w, g, fN) + x, y) : y += lh
        If shopPhone <> "" Then g.DrawString("Tel: " & shopPhone, fN, Brushes.Black, CenterX("Tel: " & shopPhone, w, g, fN) + x, y) : y += lh

        g.DrawString(New String("-"c, 36), fN, Brushes.Black, x, y) : y += lh
        g.DrawString("RECEIPT", fT, Brushes.Black, CenterX("RECEIPT", w, g, fT) + x, y) : y += lh
        g.DrawString(New String("-"c, 36), fN, Brushes.Black, x, y) : y += lh

        g.DrawString("Trans No : " & _printTransID, fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Date     : " & _printDate, fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Customer : " & _printCustName, fB, Brushes.Black, x, y) : y += lh
        g.DrawString("Cust ID  : " & _printCustID, fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Balance  : " & _printBalance.ToString("N2") & " DR", fN, Brushes.Black, x, y) : y += lh
        g.DrawString(New String("-"c, 36), fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Payment Mode : " & _printMode, fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Amount   : " & _printAmount.ToString("N2"), fB, Brushes.Black, x, y) : y += lh
        g.DrawString(New String("-"c, 36), fN, Brushes.Black, x, y) : y += lh
        g.DrawString("Thank you for your payment!", fN, Brushes.Black, CenterX("Thank you for your payment!", w, g, fN) + x, y) : y += lh
    End Sub

    ' ── PRINT A4 ─────────────────────────────────
    Private Sub btnPrintA4_Click(sender As Object, e As EventArgs) Handles btnPrintA4.Click
        If txtTransactionNo.Text = "" Then
            MessageBox.Show("Please select a receipt first.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        _printTransID = txtTransactionNo.Text
        _printCustID = txtCustomerID.Text
        _printCustName = txtName.Text
        _printAmount = If(Decimal.TryParse(txtAmount.Text, _printAmount), _printAmount, 0)
        _printMode = cboPaymentMode.Text
        _printDate = dtpTransDate.Value.ToString("dd/MM/yyyy")

        Dim pd As New PrintDocument()
        AddHandler pd.PrintPage, AddressOf PrintReceiptPage_A4
        Dim pdlg As New PrintDialog() : pdlg.Document = pd
        If pdlg.ShowDialog() = DialogResult.OK Then pd.Print()
    End Sub

    Private Sub PrintReceiptPage_A4(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim x As Integer = 60
        Dim y As Integer = 40
        Dim lh As Integer = 22

        Dim shopName As String = GetShopSetting("ShopName", "MY SHOP")
        Dim shopAddr As String = GetShopSetting("Address", "")
        Dim shopPhone As String = GetShopSetting("Phone", "")

        Dim fTitle = New Font("Segoe UI", 16, FontStyle.Bold)
        Dim fHeader = New Font("Segoe UI", 11, FontStyle.Bold)
        Dim fNormal = New Font("Segoe UI", 10)
        Dim fBold = New Font("Segoe UI", 10, FontStyle.Bold)

        ' Header
        g.DrawString(shopName, fTitle, Brushes.DarkBlue, x, y) : y += 30
        g.DrawString(shopAddr, fNormal, Brushes.Gray, x, y) : y += 20
        g.DrawString("Tel: " & shopPhone, fNormal, Brushes.Gray, x, y) : y += 30

        g.DrawLine(Pens.DarkBlue, x, y, 740, y) : y += 15
        g.DrawString("PAYMENT RECEIPT", fHeader, Brushes.DarkBlue, x, y) : y += 30
        g.DrawLine(Pens.LightGray, x, y, 740, y) : y += 15

        g.DrawString("Transaction No:", fBold, Brushes.Black, x, y)
        g.DrawString(_printTransID, fNormal, Brushes.Black, x + 180, y) : y += lh
        g.DrawString("Date:", fBold, Brushes.Black, x, y)
        g.DrawString(_printDate, fNormal, Brushes.Black, x + 180, y) : y += lh * 2

        g.DrawString("Customer Details", fHeader, Brushes.DarkBlue, x, y) : y += lh
        g.DrawLine(Pens.LightGray, x, y, 740, y) : y += 8
        g.DrawString("Customer ID:", fBold, Brushes.Black, x, y)
        g.DrawString(_printCustID, fNormal, Brushes.Black, x + 180, y) : y += lh
        g.DrawString("Name:", fBold, Brushes.Black, x, y)
        g.DrawString(_printCustName, fNormal, Brushes.Black, x + 180, y) : y += lh
        g.DrawString("Balance:", fBold, Brushes.Black, x, y)
        g.DrawString(_printBalance.ToString("N2") & " DR", fNormal, Brushes.Black, x + 180, y) : y += lh * 2

        g.DrawString("Payment Details", fHeader, Brushes.DarkBlue, x, y) : y += lh
        g.DrawLine(Pens.LightGray, x, y, 740, y) : y += 8
        g.DrawString("Payment Mode:", fBold, Brushes.Black, x, y)
        g.DrawString(_printMode, fNormal, Brushes.Black, x + 180, y) : y += lh
        g.DrawString("Amount Paid:", fBold, Brushes.Black, x, y)
        g.DrawString(_printAmount.ToString("N2"), fBold, Brushes.DarkGreen, x + 180, y) : y += lh * 2

        g.DrawLine(Pens.DarkBlue, x, y, 740, y) : y += 10
        g.DrawString("Thank you for your payment!", fNormal, Brushes.Gray, x, y)
    End Sub

    ' ── PRINT INVOICE (from invoice grid) ────────
    Private Sub btnPrintInvoice_Click(sender As Object, e As EventArgs) Handles btnPrintInvoice.Click
        If _selectedInvoiceNo = "" Then
            MessageBox.Show("Please click an invoice row first.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ' Open PrintBillForm or reuse your existing crystal reports / print form
        ' Here we open a simple re-print of the sale:
        Dim frm As New PrintBillForm()
        frm.InvoiceNo = _selectedInvoiceNo  ' set this property in PrintBillForm
        frm.ShowDialog()
    End Sub

    ' ── HELPERS ──────────────────────────────────
    Private Function CenterX(text As String, width As Integer, g As Graphics, f As Font) As Single
        Return Math.Max(0, (width - g.MeasureString(text, f).Width) / 2)
    End Function

    Private Function GetShopSetting(key As String, defaultVal As String) As String
        Try
            Dim sda As New SqlDataAdapter("SELECT TOP 1 " & key & " FROM ShopSettings", con)
            Dim dt As New DataTable : sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return dt.Rows(0)(0).ToString()
            End If
        Catch
        End Try
        Return defaultVal
    End Function

End Class