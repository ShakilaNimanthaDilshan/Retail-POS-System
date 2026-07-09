Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO

Public Class SalePaymentForm

    Public CurrentShiftID As Integer

    Public SalesmanID As String = ""
    Public SalesmanName As String = ""

    Public BillDiscountPercent As Decimal = 0
    Public CustomerID As String = ""
    Public CustomerName As String = "Walk-in Customer"
    Public CustomerContact As String = ""
    Public CustomerAddress As String = ""
    Public InvoiceNo As String = ""

    ' ── Passed in from POSForm ──
    Private grandTotal As Decimal
    Private billData As DataTable
    Public SaleCompleted As Boolean = False

    ' ── Payment rows grid ──
    Private payTable As New DataTable()

    ' ── Number entry buffer ──
    Private numBuffer As String = ""

    ' ── Round Off amount ──
    Private roundOff As Decimal = 0

    ' ── Constructor ──
    Public Sub New(total As Decimal, bill As DataTable)
        InitializeComponent()
        grandTotal = total
        billData = bill
    End Sub

    ' ──────────────────────────────────────────────
    '  FORM LOAD
    ' ──────────────────────────────────────────────
    Private Sub PaymentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupPaymentGrid()
        RefreshTotals()
        ' Wire Round Off textbox
        AddHandler txtRoundOff.TextChanged, AddressOf txtRoundOff_TextChanged
        AddHandler txtRoundOff.KeyPress, AddressOf txtRoundOff_KeyPress
    End Sub


    ' ── Allow only numbers and decimal point in Round Off box ──
    Private Sub txtRoundOff_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' Allow digits, one decimal point, backspace
        If Not Char.IsDigit(e.KeyChar) AndAlso
       e.KeyChar <> "."c AndAlso
       e.KeyChar <> ControlChars.Back Then
            e.Handled = True
            Return
        End If
        ' Prevent multiple decimal points
        If e.KeyChar = "."c AndAlso txtRoundOff.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    ' ── When Round Off value changes, recalculate grand total ──
    Private Sub txtRoundOff_TextChanged(sender As Object, e As EventArgs)
        Dim enteredRoundOff As Decimal = 0
        If txtRoundOff.Text.Trim() <> "" Then
            Decimal.TryParse(txtRoundOff.Text.Trim(), enteredRoundOff)
        End If
        roundOff = enteredRoundOff
        RefreshTotals()
    End Sub



    ' ──────────────────────────────────────────────
    '  PAYMENT GRID SETUP
    ' ──────────────────────────────────────────────
    Private Sub SetupPaymentGrid()
        payTable.Columns.Add("Payment Mode", GetType(String))
        payTable.Columns.Add("Amount", GetType(Decimal))

        dgvPayments.DataSource = payTable
        dgvPayments.AllowUserToAddRows = False
        dgvPayments.RowHeadersVisible = False
        dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPayments.BackgroundColor = Color.White
        dgvPayments.Columns("Amount").DefaultCellStyle.Format = "N2"
        dgvPayments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(180, 130, 50)
        dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvPayments.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvPayments.EnableHeadersVisualStyles = False

        For Each col As DataGridViewColumn In dgvPayments.Columns
            col.ReadOnly = True
        Next
    End Sub

    ' ──────────────────────────────────────────────
    '  REFRESH TOTALS DISPLAY
    ' ──────────────────────────────────────────────
    Private Sub RefreshTotals()
        ' grandTotal is the ORIGINAL total passed from POSForm
        ' effectiveTotal = grandTotal - roundOff
        Dim effectiveTotal As Decimal = grandTotal - roundOff
        If effectiveTotal < 0 Then effectiveTotal = 0

        Dim totalPaid As Decimal = GetTotalPaid()
        Dim change As Decimal = totalPaid - effectiveTotal

        lblGrandTotal.Text = "GRAND TOTAL :  " & effectiveTotal.ToString("N2")
        lblTotalPaid.Text = "TOTAL PAID :    " & totalPaid.ToString("N2")
        lblChange.Text = "CHANGE :          " & If(change < 0, "0.00", change.ToString("N2"))
        lblEnteredAmount.Text = If(numBuffer = "", "0.00", FormatNumber(numBuffer))
    End Sub

    Private Function GetTotalPaid() As Decimal
        Dim total As Decimal = 0
        For Each row As DataRow In payTable.Rows
            total += CDec(row("Amount"))
        Next
        Return total
    End Function

    Private Function FormatNumber(s As String) As String
        Dim d As Decimal = 0
        If Decimal.TryParse(s, d) Then Return d.ToString("N2")
        Return s
    End Function

    ' ──────────────────────────────────────────────
    '  NUMBER PAD BUTTONS
    ' ──────────────────────────────────────────────
    Private Sub AppendNumber(val As String)
        If val = "CE" Then
            numBuffer = ""
        ElseIf val = "." Then
            If Not numBuffer.Contains(".") Then numBuffer &= "."
        Else
            numBuffer &= val
        End If
        RefreshTotals()
    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        AppendNumber("1")
    End Sub
    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        AppendNumber("2")
    End Sub
    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        AppendNumber("3")
    End Sub
    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        AppendNumber("4")
    End Sub
    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        AppendNumber("5")
    End Sub
    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        AppendNumber("6")
    End Sub
    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        AppendNumber("7")
    End Sub
    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        AppendNumber("8")
    End Sub
    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        AppendNumber("9")
    End Sub
    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        AppendNumber("0")
    End Sub
    Private Sub btnDot_Click(sender As Object, e As EventArgs) Handles btnDot.Click
        AppendNumber(".")
    End Sub
    Private Sub btnCE_Click(sender As Object, e As EventArgs) Handles btnCE.Click
        AppendNumber("CE")
    End Sub
    Private Sub btn10_Click(sender As Object, e As EventArgs) Handles btn10.Click
        AppendNumber("10")
    End Sub
    Private Sub btn20_Click(sender As Object, e As EventArgs) Handles btn20.Click
        AppendNumber("20")
    End Sub
    Private Sub btn50_Click(sender As Object, e As EventArgs) Handles btn50.Click
        AppendNumber("50")
    End Sub
    Private Sub btn100_Click(sender As Object, e As EventArgs) Handles btn100.Click
        AppendNumber("100")
    End Sub

    ' ──────────────────────────────────────────────
    '  PAYMENT METHOD BUTTONS
    ' ──────────────────────────────────────────────
    Private Sub AddPayment(mode As String)
        Dim effectiveTotal As Decimal = grandTotal - roundOff
        If effectiveTotal < 0 Then effectiveTotal = 0

        Dim amount As Decimal = 0
        If numBuffer <> "" Then
            Decimal.TryParse(numBuffer, amount)
        Else
            amount = effectiveTotal - GetTotalPaid()
            If amount <= 0 Then
                MessageBox.Show("Bill is already fully paid.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        End If

        If amount <= 0 Then
            MessageBox.Show("Please enter a valid amount.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If mode = "Cash" Then
            Dim remaining As Decimal = effectiveTotal - GetTotalPaid()
            If amount >= remaining Then
                Dim row = payTable.NewRow()
                row("Payment Mode") = mode
                row("Amount") = amount
                payTable.Rows.Add(row)
                numBuffer = ""
                RefreshTotals()
                CompleteSale()
                Return
            End If
        End If

        Dim newRow = payTable.NewRow()
        newRow("Payment Mode") = mode
        newRow("Amount") = amount
        payTable.Rows.Add(newRow)
        numBuffer = ""
        RefreshTotals()
    End Sub

    Private Sub btnCash_Click(sender As Object, e As EventArgs) Handles btnCash.Click
        AddPayment("Cash")
    End Sub
    Private Sub btnCheque_Click(sender As Object, e As EventArgs) Handles btnCheque.Click
        AddPayment("Cheque")
    End Sub
    Private Sub btnDebitCard_Click(sender As Object, e As EventArgs) Handles btnDebitCard.Click
        AddPayment("Debit Card")
    End Sub
    Private Sub btnWallet_Click(sender As Object, e As EventArgs) Handles btnWallet.Click
        Dim frm As New WalletListForm()
        If frm.ShowDialog() = DialogResult.OK Then
            Dim walletName As String = frm.SelectedWalletName
            Dim effectiveTotal As Decimal = grandTotal - roundOff
            If effectiveTotal < 0 Then effectiveTotal = 0

            Dim amount As Decimal = 0
            If numBuffer <> "" Then
                Decimal.TryParse(numBuffer, amount)
            Else
                amount = effectiveTotal - GetTotalPaid()
                If amount <= 0 Then
                    MessageBox.Show("Bill is already fully paid.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
            End If

            If amount <= 0 Then
                MessageBox.Show("Please enter a valid amount.", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim newRow = payTable.NewRow()
            newRow("Payment Mode") = walletName
            newRow("Amount") = amount
            payTable.Rows.Add(newRow)
            numBuffer = ""
            RefreshTotals()

            If GetTotalPaid() >= effectiveTotal Then
                CompleteSale()
            End If
        End If
    End Sub


    ' ── ADD THESE FIELDS at top of SalePaymentForm ──
    Private _creditCustomerID As String = ""
    Private _creditCustomerName As String = ""
    Private _creditBalance As Decimal = 0

    ' ── REPLACE or UPDATE the credit customer button handler ──
    Private Sub btnCreditCustomer_Click(sender As Object, e As EventArgs) Handles btnCreditCustomer.Click
        Dim frm As New CreditCustomerListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK Then
            _creditCustomerID = frm.SelectedCustomerID
            _creditCustomerName = frm.SelectedCustomerName
            _creditBalance = frm.SelectedBalance

            ' ✅ IMPORTANT: assign to main variables
            CustomerID = _creditCustomerID
            CustomerName = _creditCustomerName

            ' Show on UI
            lblCreditCustomerName.Text = _creditCustomerName
            lblCreditCustomerBalance.Text = "Balance: " & _creditBalance.ToString("N2") & " DR"

            ' Auto fill amount
            numBuffer = grandTotal.ToString("N2")
            RefreshTotals()

            ' 🔥 OPTIONAL: directly add credit payment
            AddPaymentCredit()
        End If
    End Sub

    ' ── UPDATE AddPayment to handle Credit Customer mode ──
    ' In the existing AddPayment("Credit Customer") call chain,
    ' after payTable.Rows.Add, if mode = "Credit Customer", call CompleteSale directly:
    Private Sub AddPaymentCredit()
        If _creditCustomerID = "" Then
            MessageBox.Show("Please select a credit customer first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim effectiveTotal As Decimal = grandTotal - roundOff
        If effectiveTotal < 0 Then effectiveTotal = 0

        Dim amount As Decimal = effectiveTotal  ' full effective total on credit

        Dim availableCredit As Decimal = _creditBalance
        Dim creditLimit As Decimal = GetCreditLimit(_creditCustomerID)
        Dim available As Decimal = creditLimit - availableCredit

        If effectiveTotal > available Then
            MessageBox.Show("Credit limit exceeded!" & vbCrLf &
                    "Credit Limit: " & creditLimit.ToString("N2") & vbCrLf &
                    "Current Balance: " & availableCredit.ToString("N2") & vbCrLf &
                    "Available: " & available.ToString("N2"),
                    "Credit Limit Exceeded",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim newRow = payTable.NewRow()
        newRow("Payment Mode") = "Credit Customer"
        newRow("Amount") = amount
        payTable.Rows.Add(newRow)
        numBuffer = ""
        RefreshTotals()
        CompleteSale()
    End Sub

    Private Function GetCreditLimit(custID As String) As Decimal
        Try
            Dim sda As New SqlDataAdapter(
            "SELECT CreditLimit FROM CreditCustomers WHERE CustomerID = @id", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", custID)
            Dim dt As New DataTable : sda.Fill(dt)
            If dt.Rows.Count > 0 Then Return CDec(dt.Rows(0)(0))
        Catch
        End Try
        Return 0
    End Function

    ' ── Also update btnCreditCustomer to call AddPaymentCredit ──
    ' Change the existing btnCreditCustomer handler to:
    '    AddPaymentCredit()
    ' instead of:
    '    AddPayment("Credit Customer")
    Private Sub btnLoyaltyCard_Click(sender As Object, e As EventArgs) Handles btnLoyaltyCard.Click
        AddPayment("Loyalty Card")
    End Sub

    ' ──────────────────────────────────────────────
    '  COMPLETE SALE
    ' ──────────────────────────────────────────────
    Private Sub btnCompleteSale_Click(sender As Object, e As EventArgs) Handles btnCompleteSale.Click
        CompleteSale()
    End Sub

    ' ── REDUCE STOCK AFTER SALE ──
    Private Sub ReduceStock()
        Try
            con.Open()
            For Each row As DataRow In billData.Rows
                Dim cmd As New SqlCommand("
                    INSERT INTO StockAdjustments (ProductID, AdjQty, Reason, AdjDate)
                    VALUES (@pid, @qty, 'Sale', GETDATE())", con)
                cmd.Parameters.AddWithValue("@pid", row("ProductID"))
                cmd.Parameters.AddWithValue("@qty", -CDec(row("Qty")))
                cmd.ExecuteNonQuery()
            Next
            con.Close()
        Catch ex As Exception
            MessageBox.Show("Stock update error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ── SAVE SALE TO DB ──
    '  FIX: Returns the generated SaleID so InvoiceNo is set BEFORE printing
    Private Function SaveSaleToDB(change As Decimal) As Integer
        Dim saleID As Integer = 0
        Dim effectiveTotal As Decimal = grandTotal - roundOff
        If effectiveTotal < 0 Then effectiveTotal = 0

        Try
            con.Open()

            Dim cmdSale As New SqlCommand("
            INSERT INTO Sales 
            (GrandTotal, TotalPaid, ChangeAmount, ShiftID,
             SaleDate, PaymentMethod,
             CustomerID, CustomerName, CustomerContact, CustomerAddress,
             BillDiscount, InvoiceNo, SalesmanID, RoundOff)
            OUTPUT INSERTED.SaleID
            VALUES 
            (@gt, @paid, @change, @shift,
             GETDATE(), @method,
             @custid, @custname, @custcontact, @custaddr,
             @billdisc, @inv, @SalesmanID, @roundoff)", con)

            ' Use effectiveTotal as the GrandTotal saved in DB
            cmdSale.Parameters.AddWithValue("@gt", effectiveTotal)
            cmdSale.Parameters.AddWithValue("@paid", GetTotalPaid())
            cmdSale.Parameters.AddWithValue("@change", change)
            cmdSale.Parameters.AddWithValue("@shift", CurrentShiftID)
            cmdSale.Parameters.AddWithValue("@SalesmanID",
            If(SalesmanID = "", DBNull.Value, CObj(SalesmanID)))
            cmdSale.Parameters.AddWithValue("@roundoff", roundOff)

            Dim payMethod As String = ""
            If payTable.Rows.Count > 0 Then
                payMethod = payTable.Rows(0)("Payment Mode").ToString()
            End If
            cmdSale.Parameters.AddWithValue("@method", payMethod)

            cmdSale.Parameters.AddWithValue("@custid",
            If(String.IsNullOrEmpty(CustomerID), CObj(DBNull.Value), CObj(CustomerID)))
            cmdSale.Parameters.AddWithValue("@custname", CustomerName)
            cmdSale.Parameters.AddWithValue("@custcontact", CustomerContact)
            cmdSale.Parameters.AddWithValue("@custaddr", CustomerAddress)
            cmdSale.Parameters.AddWithValue("@billdisc", BillDiscountPercent)
            cmdSale.Parameters.AddWithValue("@inv", "")

            saleID = Convert.ToInt32(cmdSale.ExecuteScalar())

            ' Generate and save the real InvoiceNo
            InvoiceNo = "INV-" & saleID.ToString("D4")

            Dim cmdUpdate As New SqlCommand(
            "UPDATE Sales SET InvoiceNo = @inv WHERE SaleID = @id", con)
            cmdUpdate.Parameters.AddWithValue("@inv", InvoiceNo)
            cmdUpdate.Parameters.AddWithValue("@id", saleID)
            cmdUpdate.ExecuteNonQuery()

            ' Insert sale items
            For Each row As DataRow In billData.Rows
                Dim cmdItem As New SqlCommand("
                INSERT INTO SaleItems 
                (SaleID, ProductID, Qty, Rate, Discount, Total)
                VALUES (@sid, @pid, @qty, @rate, @disc, @tot)", con)
                cmdItem.Parameters.AddWithValue("@sid", saleID)
                cmdItem.Parameters.AddWithValue("@pid", row("ProductID"))
                cmdItem.Parameters.AddWithValue("@qty", row("Qty"))
                cmdItem.Parameters.AddWithValue("@rate", row("Rate"))
                cmdItem.Parameters.AddWithValue("@disc", row("Discount %"))
                cmdItem.Parameters.AddWithValue("@tot", row("Total"))
                cmdItem.ExecuteNonQuery()
            Next

            con.Close()
        Catch ex As Exception
            MessageBox.Show("Error saving sale: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
        Return saleID
    End Function

    Private Sub CompleteSale()
        Dim effectiveTotal As Decimal = grandTotal - roundOff
        If effectiveTotal < 0 Then effectiveTotal = 0

        Dim totalPaid As Decimal = GetTotalPaid()

        If totalPaid < effectiveTotal Then
            MessageBox.Show("Total paid (" & totalPaid.ToString("N2") & ") is less than Grand Total (" &
                        effectiveTotal.ToString("N2") & ")." & vbCrLf &
                        "Please add more payment methods.",
                        "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim change As Decimal = totalPaid - effectiveTotal

        ' Save FIRST so InvoiceNo is ready before the print dialog
        SaveSaleToDB(change)

        Dim result = MessageBox.Show("CHANGE :  " & change.ToString("N2") & vbCrLf & vbCrLf & "Print Receipt?",
                                 "Print Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            PrintReceipt(change)
        End If

        ReduceStock()

        SaleCompleted = True
        Me.Close()
    End Sub

    ' ──────────────────────────────────────────────
    '  CLEAR / REMOVE
    ' ──────────────────────────────────────────────
    Private Sub btnClearAmount_Click(sender As Object, e As EventArgs) Handles btnClearAmount.Click
        numBuffer = ""
        RefreshTotals()
    End Sub

    Private Sub btnRemovePayment_Click(sender As Object, e As EventArgs) Handles btnRemovePayment.Click
        If dgvPayments.SelectedRows.Count > 0 Then
            payTable.Rows.RemoveAt(dgvPayments.SelectedRows(0).Index)
            RefreshTotals()
        End If
    End Sub

    Private Sub btnClosePayment_Click(sender As Object, e As EventArgs) Handles btnClosePayment.Click
        Me.Close()
    End Sub

    ' ──────────────────────────────────────────────
    '  RECEIPT PRINTING
    ' ──────────────────────────────────────────────
    Private changeAmount As Decimal = 0

    Private Sub PrintReceipt(change As Decimal)
        changeAmount = change
        Dim pd As New PrintDocument()
        AddHandler pd.PrintPage, AddressOf PrintReceiptPage

        Dim pdlg As New PrintDialog()
        pdlg.Document = pd
        If pdlg.ShowDialog() = DialogResult.OK Then
            pd.Print()
        End If
    End Sub

    Private Sub PrintReceiptPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim x As Integer = 20
        Dim y As Integer = 10
        Dim lineH As Integer = 20
        Dim receiptWidth As Integer = 280

        Dim fontTitle As New Font("Courier New", 11, FontStyle.Bold)
        Dim fontNormal As New Font("Courier New", 9)
        Dim fontBold As New Font("Courier New", 9, FontStyle.Bold)
        Dim fontSmall As New Font("Courier New", 8)

        ' ── Logo (add this BEFORE the shop name text) ──
        Try
            Dim logoBytes As Byte() = GetLogoFromDB()
            Dim showLogo As Boolean = GetShowLogoSetting()

            If showLogo AndAlso logoBytes IsNot Nothing AndAlso logoBytes.Length > 0 Then
                Using ms As New MemoryStream(logoBytes)
                    Dim logoImg As Image = Image.FromStream(ms)
                    ' Scale logo to fit receipt width (max 80px tall)
                    Dim logoW As Integer = Math.Min(logoImg.Width, receiptWidth)
                    Dim logoH As Integer = CInt(logoImg.Height * (logoW / logoImg.Width))
                    logoH = Math.Min(logoH, 80)
                    Dim logoX As Integer = x + (receiptWidth - logoW) \ 2
                    g.DrawImage(logoImg, logoX, y, logoW, logoH)
                    y += logoH + 5
                End Using
            End If
        Catch
            ' skip logo on error
        End Try

        ' ── Header ──
        Dim shopName As String = GetShopSetting("ShopName", "MY SHOP")
        Dim shopAddress As String = GetShopSetting("Address", "")
        Dim shopPhone As String = GetShopSetting("Phone", "")

        g.DrawString(shopName, fontTitle, Brushes.Black, CenterText(shopName, receiptWidth, g, fontTitle) + x, y)
        y += lineH + 4

        If shopAddress <> "" Then
            g.DrawString(shopAddress, fontNormal, Brushes.Black, CenterText(shopAddress, receiptWidth, g, fontNormal) + x, y)
            y += lineH
        End If

        If shopPhone <> "" Then
            g.DrawString("Tel: " & shopPhone, fontNormal, Brushes.Black, CenterText("Tel: " & shopPhone, receiptWidth, g, fontNormal) + x, y)
            y += lineH
        End If

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH

        ' ── Invoice + Date ──
        g.DrawString("Invoice: " & InvoiceNo, fontNormal, Brushes.Black, x, y)
        y += lineH

        g.DrawString("Date: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontNormal, Brushes.Black, x, y)
        y += lineH

        ' ── Salesman ──
        If SalesmanName <> "" Then
            g.DrawString("Salesman: " & SalesmanName, fontNormal, Brushes.Black, x, y)
            y += lineH
        End If

        ' ── Customer ──
        If CustomerName <> "" Then
            g.DrawString("Customer: " & CustomerName, fontNormal, Brushes.Black, x, y)
            y += lineH
        End If

        If CustomerContact <> "" Then
            g.DrawString("Contact: " & CustomerContact, fontNormal, Brushes.Black, x, y)
            y += lineH
        End If

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH

        ' ── Column headers ──
        g.DrawString("Item", fontBold, Brushes.Black, x, y)
        g.DrawString("Qty", fontBold, Brushes.Black, x + 130, y)
        g.DrawString("Price", fontBold, Brushes.Black, x + 170, y)
        g.DrawString("Total", fontBold, Brushes.Black, x + 225, y)
        y += lineH

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH

        ' ── Items ──
        Dim subtotal As Decimal = 0
        Dim totalQty As Decimal = 0
        Dim itemCount As Integer = 0

        For Each row As DataRow In billData.Rows
            Dim itemName As String = row("Item Name").ToString()
            If itemName.Length > 18 Then itemName = itemName.Substring(0, 18)

            Dim qty As Decimal = CDec(row("Qty"))
            Dim rate As Decimal = CDec(row("Rate"))
            Dim total As Decimal = CDec(row("Total"))
            Dim disc As Decimal = CDec(row("Discount %"))

            subtotal += total
            totalQty += qty
            itemCount += 1

            If disc > 0 Then itemName &= " (" & disc.ToString("N0") & "%)"

            g.DrawString(itemName, fontNormal, Brushes.Black, x, y)
            g.DrawString(qty.ToString(), fontNormal, Brushes.Black, x + 130, y)
            g.DrawString(rate.ToString("N2"), fontNormal, Brushes.Black, x + 160, y)
            g.DrawString(total.ToString("N2"), fontNormal, Brushes.Black, x + 220, y)
            y += lineH
        Next

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH

        g.DrawString("Items: " & itemCount & "  Qty: " & totalQty.ToString("N2"), fontNormal, Brushes.Black, x, y)
        y += lineH

        ' ── Totals ──
        g.DrawString("SUBTOTAL:", fontBold, Brushes.Black, x, y)
        g.DrawString(subtotal.ToString("N2"), fontBold, Brushes.Black, x + 200, y)
        y += lineH

        Dim grandTotalCalc As Decimal = subtotal * (1 - BillDiscountPercent / 100)

        If BillDiscountPercent > 0 Then
            g.DrawString("DISCOUNT (" & BillDiscountPercent.ToString("N0") & "%):", fontBold, Brushes.Black, x, y)
            g.DrawString((subtotal - grandTotalCalc).ToString("N2"), fontBold, Brushes.Black, x + 200, y)
            y += lineH
        End If

        g.DrawString("GRAND TOTAL:", fontBold, Brushes.Black, x, y)
        g.DrawString(grandTotalCalc.ToString("N2"), fontBold, Brushes.Black, x + 200, y)
        y += lineH

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH

        ' ── Payments ──
        For Each row As DataRow In payTable.Rows
            g.DrawString(row("Payment Mode").ToString() & ":", fontNormal, Brushes.Black, x, y)
            g.DrawString(CDec(row("Amount")).ToString("N2"), fontNormal, Brushes.Black, x + 200, y)
            y += lineH
        Next

        ' ── Change ──
        g.DrawString("CHANGE:", fontBold, Brushes.Black, x, y)
        g.DrawString(changeAmount.ToString("N2"), fontBold, Brushes.Black, x + 200, y)
        y += lineH

        g.DrawString(New String("-"c, 38), fontSmall, Brushes.Black, x, y)
        y += lineH + 5

        ' ── BARCODE ──
        ' FIX: Use only digits from InvoiceNo (e.g. "0014") — safest for Code 128B scanners
        ' OR use the full InvoiceNo string — both are valid Code 128B characters.
        ' We use the numeric part only for maximum scanner compatibility.
        Try
            If Not String.IsNullOrEmpty(InvoiceNo) Then
                ' Extract digits only: "INV-0014" → "0014"
                Dim numericOnly As String = ""
                For Each ch As Char In InvoiceNo
                    If Char.IsDigit(ch) Then numericOnly &= ch
                Next

                If numericOnly <> "" Then
                    Dim barcodeImg As Bitmap = GenerateBarcode128(numericOnly, 250, 60)
                    Dim barcodeX As Integer = x + (receiptWidth - barcodeImg.Width) \ 2
                    g.DrawImage(barcodeImg, barcodeX, y)
                    y += barcodeImg.Height + 4

                    ' Print human-readable invoice number below barcode
                    g.DrawString(InvoiceNo, fontSmall, Brushes.Black,
                                 CenterText(InvoiceNo, receiptWidth, g, fontSmall) + x, y)
                    y += lineH
                End If
            End If
        Catch ex As Exception
            ' Show the actual error so you can debug it
            g.DrawString("Barcode Err: " & ex.Message.Substring(0, Math.Min(ex.Message.Length, 30)),
                         fontSmall, Brushes.Black, x, y)
            y += lineH
        End Try

        ' ── Footer ──
        Dim footer1 As String = "Thank you for shopping!"
        Dim footer2 As String = "     Software by Sunil's Pvt Ltd"

        g.DrawString(footer1, fontNormal, Brushes.Black, CenterText(footer1, receiptWidth, g, fontNormal) + x, y)
        y += lineH
        g.DrawString(footer2, fontSmall, Brushes.Black, x, y)
    End Sub



    Private Function GetLogoFromDB() As Byte()
        Try
            Dim sda As New SqlDataAdapter(
            "SELECT TOP 1 LogoImageData FROM ShopSettings", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return CType(dt.Rows(0)(0), Byte())
            End If
        Catch
        End Try
        Return Nothing
    End Function

    Private Function GetShowLogoSetting() As Boolean
        Try
            Dim sda As New SqlDataAdapter(
            "SELECT TOP 1 ShowLogoInPOS FROM ShopSettings", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return CBool(dt.Rows(0)(0))
            End If
        Catch
        End Try
        Return False
    End Function



    Private Function CenterText(text As String, width As Integer, g As Graphics, f As Font) As Single
        Dim textW As Single = g.MeasureString(text, f).Width
        Return Math.Max(0, (width - textW) / 2)
    End Function

    Private Function GetShopSetting(key As String, defaultVal As String) As String
        Try
            Dim sda As New SqlDataAdapter("SELECT TOP 1 " & key & " FROM ShopSettings", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return dt.Rows(0)(0).ToString()
            End If
        Catch
        End Try
        Return defaultVal
    End Function

End Class