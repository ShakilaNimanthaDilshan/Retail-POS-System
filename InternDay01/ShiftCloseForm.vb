Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class ShiftCloseForm

    Private _shiftID As Integer
    Private _totalSales As Decimal
    Private _openAmount As Decimal
    Private _userID As String
    Private _tillDetails As String
    Private _openTime As DateTime

    Public Sub New(shiftID As Integer)
        InitializeComponent()
        _shiftID = shiftID
    End Sub

    Private Sub ShiftCloseForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadShiftDetails()
        LoadTotalSales()
        txtPIN.PasswordChar = "*"c
        txtPIN.MaxLength = 4
        txtCloseAmount.Text = "0.00"
        txtCloseAmount.Focus()
    End Sub

    Private Sub LoadShiftDetails()
        Try
            Dim cmd As New SqlCommand("
                SELECT ShiftID, UserID, OpenTime, OpenAmount, TillDetails
                FROM Shifts
                WHERE ShiftID = @id", con)
            cmd.Parameters.AddWithValue("@id", _shiftID)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim dr As SqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then
                _userID = dr("UserID").ToString()
                _openAmount = If(IsDBNull(dr("OpenAmount")), 0, CDec(dr("OpenAmount")))
                _openTime = If(IsDBNull(dr("OpenTime")), DateTime.Now, CDate(dr("OpenTime")))
                _tillDetails = If(IsDBNull(dr("TillDetails")), Environment.MachineName, dr("TillDetails").ToString())

                lblCloseID.Text = _shiftID.ToString()
                lblTillDetails.Text = _tillDetails
                lblOpenID.Text = _shiftID.ToString()
                lblClosingDate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")
                lblUserID.Text = _userID
                lblOpeningAmount.Text = _openAmount.ToString("N2")
            End If

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Error loading shift: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadTotalSales()
        Try
            Dim cmd As New SqlCommand("
                SELECT 
                    ISNULL(SUM(GrandTotal), 0) AS TotalSales,
                    COUNT(*) AS InvoiceCount
                FROM Sales
                WHERE ShiftID = @id", con)
            cmd.Parameters.AddWithValue("@id", _shiftID)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim dr As SqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then
                _totalSales = CDec(dr("TotalSales"))
                lblTotalSales.Text = _totalSales.ToString("N2")
            End If

            dr.Close()
            con.Close()

        Catch ex As Exception
            lblTotalSales.Text = "0.00"
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        ' ── 1. Validate closing amount
        Dim closeAmt As Decimal
        If Not Decimal.TryParse(txtCloseAmount.Text, closeAmt) OrElse closeAmt < 0 Then
            MessageBox.Show("Please enter a valid closing amount.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCloseAmount.Focus()
            Return
        End If

        ' ── 2. Validate PIN — ONLY the logged-in user's PIN is accepted
        If txtPIN.Text.Trim() = "" Then
            MessageBox.Show("Please enter your PIN to confirm.", "PIN Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPIN.Focus()
            Return
        End If

        If Not VerifyPIN(txtPIN.Text.Trim()) Then
            MessageBox.Show("Incorrect PIN. Only the logged-in user can close this shift.",
                            "Invalid PIN", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPIN.Clear()
            txtPIN.Focus()
            Return
        End If

        ' ── 3. Confirm summary before closing
        Dim diff As Decimal = closeAmt - (_openAmount + _totalSales)
        Dim diffMsg As String = If(diff >= 0,
            "Surplus : " & diff.ToString("N2"),
            "Shortage: " & Math.Abs(diff).ToString("N2"))

        Dim confirm As DialogResult = MessageBox.Show(
            "Closing Summary:" & vbCrLf &
            "  Opening Amount : " & _openAmount.ToString("N2") & vbCrLf &
            "  Total Sales    : " & _totalSales.ToString("N2") & vbCrLf &
            "  Cash in Till   : " & closeAmt.ToString("N2") & vbCrLf &
            "  " & diffMsg & vbCrLf & vbCrLf &
            "Confirm close shift?",
            "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirm = DialogResult.No Then Return

        ' ── 4. Save to DB
        Try
            Dim cmd As New SqlCommand("
                UPDATE Shifts
                SET CloseTime   = GETDATE(),
                    CloseAmount = @amt,
                    IsClosed    = 1
                WHERE ShiftID = @id", con)
            cmd.Parameters.AddWithValue("@amt", closeAmt)
            cmd.Parameters.AddWithValue("@id", _shiftID)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Error closing shift: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' ── 5. Print prompt
        If MessageBox.Show("Print shift closing report?", "Print Report",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            PrintShiftReport(closeAmt)
        End If

        ' ── 6. Clear global login so next user starts fresh
        LoggedInUser = ""
        LoggedInPIN = ""

        Me.Close()
    End Sub

    ' ── Only the logged-in PIN is accepted ──
    Private Function VerifyPIN(pin As String) As Boolean
        Return pin = LoggedInPIN
    End Function

    ' ─────────────────────────────────────────
    '  PRINT SHIFT CLOSING REPORT
    ' ─────────────────────────────────────────
    Private _printLines As List(Of String)

    Private Sub PrintShiftReport(closeAmt As Decimal)
        Try
            _printLines = New List(Of String)

            Dim cashSales As Decimal = 0
            Dim cardSales As Decimal = 0
            Dim invoiceCount As Integer = 0
            Dim itemCount As Integer = 0

            ' ── Sales breakdown
            Dim cmdSales As New SqlCommand("
                SELECT 
                    ISNULL(SUM(GrandTotal), 0) AS TotalSales,
                    COUNT(*) AS InvoiceCount,
                    ISNULL(SUM(CASE WHEN PaymentMethod = 'Cash' THEN GrandTotal ELSE 0 END), 0) AS CashTotal,
                    ISNULL(SUM(CASE WHEN PaymentMethod = 'Card' THEN GrandTotal ELSE 0 END), 0) AS CardTotal
                FROM Sales
                WHERE ShiftID = @id", con)
            cmdSales.Parameters.AddWithValue("@id", _shiftID)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim drS As SqlDataReader = cmdSales.ExecuteReader()
            If drS.Read() Then
                cashSales = CDec(drS("CashTotal"))
                cardSales = CDec(drS("CardTotal"))
                invoiceCount = CInt(drS("InvoiceCount"))
            End If
            drS.Close()

            ' ── Item count (adjust table name if yours is SalesItems not SaleItems)
            Dim cmdItems As New SqlCommand("
                SELECT ISNULL(SUM(si.Qty), 0)
                FROM SaleItems si
                INNER JOIN Sales s ON s.SaleID = si.SaleID
                WHERE s.ShiftID = @id", con)
            cmdItems.Parameters.AddWithValue("@id", _shiftID)
            itemCount = CInt(cmdItems.ExecuteScalar())
            con.Close()

            Dim expectedCash As Decimal = _openAmount + cashSales
            Dim diff As Decimal = closeAmt - expectedCash
            Dim diffLabel As String = If(diff >= 0, "SURPLUS", "SHORTAGE")

            Dim eq As String = New String("="c, 40)
            Dim dsh As String = New String("-"c, 40)

            _printLines.Add(eq)
            _printLines.Add("       SHIFT CLOSING REPORT")
            _printLines.Add(eq)
            _printLines.Add(String.Format("{0,-18} {1}", "Till ID:", _tillDetails))
            _printLines.Add(String.Format("{0,-18} {1}", "Cashier:", _userID))
            _printLines.Add(String.Format("{0,-18} {1}", "Shift ID:", _shiftID))
            _printLines.Add(String.Format("{0,-18} {1}", "Open Time:", _openTime.ToString("dd/MM/yyyy hh:mm tt")))
            _printLines.Add(String.Format("{0,-18} {1}", "Close Time:", DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")))
            _printLines.Add(dsh)
            _printLines.Add("SALES SUMMARY")
            _printLines.Add(dsh)
            _printLines.Add(String.Format("{0,-25} {1,8}", "Total Invoices:", invoiceCount))
            _printLines.Add(String.Format("{0,-25} {1,8}", "Total Items Sold:", itemCount))
            _printLines.Add(dsh)
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Cash Sales:", cashSales))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Card Sales:", cardSales))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "TOTAL SALES:", _totalSales))
            _printLines.Add(dsh)
            _printLines.Add("CASH RECONCILIATION")
            _printLines.Add(dsh)
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Opening Float:", _openAmount))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Cash Sales:", cashSales))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Expected in Till:", expectedCash))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", "Actual in Till:", closeAmt))
            _printLines.Add(String.Format("{0,-25} {1,10:N2}", diffLabel & ":", Math.Abs(diff)))
            _printLines.Add(eq)
            _printLines.Add("  Signature: _______________________")
            _printLines.Add("")
            _printLines.Add("  Printed: " & DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"))
            _printLines.Add(eq)

            Dim pd As New PrintDocument()
            AddHandler pd.PrintPage, AddressOf pd_PrintPage
            pd.Print()

        Catch ex As Exception
            MessageBox.Show("Print error: " & ex.Message, "Print Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub pd_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim font As New Font("Courier New", 9)
        Dim bold As New Font("Courier New", 10, FontStyle.Bold)
        Dim y As Single = 20
        Dim lh As Single = 16

        For Each line As String In _printLines
            Dim useFont As Font = If(
                line.StartsWith("===") OrElse
                line.StartsWith("---") OrElse
                line = "SALES SUMMARY" OrElse
                line = "CASH RECONCILIATION" OrElse
                line.Contains("REPORT"),
                bold, font)
            e.Graphics.DrawString(line, useFont, Brushes.Black, 10, y)
            y += lh
        Next
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub txtPIN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPIN.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

End Class