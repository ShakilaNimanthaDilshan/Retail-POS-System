Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class VoucherExpenceForm

    ' Tracks whether we are editing an existing voucher
    Private currentExpenseID As Integer = 0
    Private selectedRowIndex As Integer = -1

    ' --- Print variables ---
    Private printDoc As New PrintDocument()
    Private printData As New List(Of String())
    Private printVoucherNo As String = ""
    Private printDate As String = ""
    Private printName As String = ""
    Private printDetails As String = ""
    Private printPayMode As String = ""

    ' =========================================================
    '  FORM LOAD
    ' =========================================================
    Private Sub VoucherExpenceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadParticulars()
        GenerateVoucherNo()
        dtpDate.Value = Date.Today
        AddHandler printDoc.PrintPage, AddressOf PrintDoc_PrintPage
        printDoc.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
        printDoc.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

        AddHandler printDocReport.PrintPage, AddressOf PrintDocReport_PrintPage
        printDocReport.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
        printDocReport.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
    End Sub

    ' =========================================================
    '  GRID SETUP
    ' =========================================================
    Private Sub SetupGrid()
        dgvItems.Columns.Clear()
        dgvItems.Columns.Add("colItemID", "ItemID")
        dgvItems.Columns.Add("colParticular", "Particular")
        dgvItems.Columns.Add("colAmount", "Amount")
        dgvItems.Columns.Add("colNotes", "Notes")

        dgvItems.Columns("colItemID").Visible = False
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvItems.AllowUserToAddRows = False
        dgvItems.ReadOnly = True
    End Sub

    ' =========================================================
    '  LOAD PARTICULARS — Public so ExpenseMasterEntry can call it
    ' =========================================================
    Public Sub LoadParticulars()
        cmbParticulars.Items.Clear()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT CategoryName FROM ExpenseCategories ORDER BY CategoryName", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbParticulars.Items.Add(dr("CategoryName").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading particulars: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  AUTO-GENERATE VOUCHER NO
    ' =========================================================
    Private Sub GenerateVoucherNo()
        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(VoucherNo,4,LEN(VoucherNo)) AS INT)),0)+1 " &
                "FROM Expenses WHERE VoucherNo LIKE 'EXP%'", con)
            Dim num As Integer = CInt(cmd.ExecuteScalar())
            txtVoucherNo.Text = "EXP" & num.ToString("000")
        Catch
            txtVoucherNo.Text = "EXP001"
        Finally
            con.Close()
        End Try
        txtVoucherNo.ReadOnly = True
    End Sub

    ' =========================================================
    '  CALCULATE AND SHOW SUB TOTAL & GRAND TOTAL
    ' =========================================================
    Private Sub RecalcTotals()
        Dim subTotal As Decimal = 0
        For Each row As DataGridViewRow In dgvItems.Rows
            Dim amt As Decimal
            If Decimal.TryParse(row.Cells("colAmount").Value?.ToString(),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.CurrentCulture, amt) Then
                subTotal += amt
            End If
        Next
        txtSubTotal.Text = subTotal.ToString("N2")
        txtGrandTotal.Text = subTotal.ToString("N2")   ' No VAT for now
    End Sub

    ' =========================================================
    '  GET DATA BUTTON — open ListofVouchers
    ' =========================================================
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim frm As New ListofVouchers()
        frm.Owner = Me
        frm.ShowDialog()
    End Sub

    ' =========================================================
    '  LOAD VOUCHER BY ID — called from ListofVouchers row click
    ' =========================================================
    Public Sub LoadVoucherByID(expenseID As Integer)
        currentExpenseID = expenseID
        dgvItems.Rows.Clear()

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Load header
            Dim cmdH As New SqlCommand(
                "SELECT VoucherNo, ExpenseDate, Name, Details, PaymentMode " &
                "FROM Expenses WHERE ExpenseID = @id", con)
            cmdH.Parameters.AddWithValue("@id", expenseID)
            Dim drH As SqlDataReader = cmdH.ExecuteReader()
            If drH.Read() Then
                txtVoucherNo.Text = drH("VoucherNo").ToString()
                dtpDate.Value = CDate(drH("ExpenseDate"))
                txtName.Text = drH("Name").ToString()
                txtDetails.Text = drH("Details").ToString()

                Dim pm As String = drH("PaymentMode").ToString()
                Dim pmIdx As Integer = cmbPaymentMode.Items.IndexOf(pm)
                cmbPaymentMode.SelectedIndex = If(pmIdx >= 0, pmIdx, -1)
            End If
            drH.Close()

            ' Load items
            Dim cmdI As New SqlCommand(
                "SELECT ItemID, Particular, Amount, Notes " &
                "FROM ExpenseItems WHERE ExpenseID = @id ORDER BY ItemID", con)
            cmdI.Parameters.AddWithValue("@id", expenseID)
            Dim drI As SqlDataReader = cmdI.ExecuteReader()
            While drI.Read()
                dgvItems.Rows.Add(
                    drI("ItemID").ToString(),
                    drI("Particular").ToString(),
                    CDec(drI("Amount")).ToString("N2"),
                    drI("Notes").ToString()
                )
            End While
            drI.Close()

        Catch ex As Exception
            MessageBox.Show("Error loading voucher: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        RecalcTotals()
    End Sub

    ' =========================================================
    '  GREEN + BUTTON — open ExpenseMasterEntry
    ' =========================================================
    Private Sub btnAddParticular_Click_1(sender As Object, e As EventArgs) Handles btnAddParticular.Click
        Dim frm As New ExpenseMasterEntry()
        frm.Owner = Me
        frm.ShowDialog()
        LoadParticulars()
    End Sub

    ' =========================================================
    '  ADD TO GRID
    ' =========================================================
    Private Sub btnAddToGrid_Click(sender As Object, e As EventArgs) Handles btnAddToGrid.Click

        If String.IsNullOrWhiteSpace(cmbParticulars.Text) Then
            MessageBox.Show("Please select a Particular.")
            Return
        End If

        If String.IsNullOrWhiteSpace(txtAmount.Text) Then
            MessageBox.Show("Please enter an Amount.")
            Return
        End If

        If selectedRowIndex >= 0 Then
            ' 🔥 UPDATE EXISTING ROW
            dgvItems.Rows(selectedRowIndex).Cells("colParticular").Value = cmbParticulars.Text
            dgvItems.Rows(selectedRowIndex).Cells("colAmount").Value = txtAmount.Text
            dgvItems.Rows(selectedRowIndex).Cells("colNotes").Value = txtNotes.Text

            selectedRowIndex = -1 ' reset after update
        Else
            ' ➕ ADD NEW ROW (normal behavior)
            dgvItems.Rows.Add("0", cmbParticulars.Text, txtAmount.Text, txtNotes.Text)
        End If

        cmbParticulars.Text = ""
        txtAmount.Clear()
        txtNotes.Clear()

        RecalcTotals()
    End Sub

    ' =========================================================
    '  ROW CLICK IN GRID — fill item fields
    ' =========================================================
    Private Sub dgvItems_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvItems.CellClick
        If e.RowIndex < 0 Then Return

        selectedRowIndex = e.RowIndex ' ⭐ track selected row

        Dim row As DataGridViewRow = dgvItems.Rows(e.RowIndex)

        cmbParticulars.Text = row.Cells("colParticular").Value?.ToString()
        txtAmount.Text = row.Cells("colAmount").Value?.ToString()
        txtNotes.Text = row.Cells("colNotes").Value?.ToString()
    End Sub

    ' =========================================================
    '  REMOVE SELECTED ROW (grid only)
    ' =========================================================
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Click a row to select it, then press Remove.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        dgvItems.Rows.Remove(dgvItems.SelectedRows(0))
        RecalcTotals()
    End Sub

    ' =========================================================
    '  SAVE AND PRINT — inserts NEW voucher
    ' =========================================================
    Private Sub btnSaveAndPrint_Click(sender As Object, e As EventArgs) Handles btnSaveAndPrint.Click
        If Not ValidateHeader() Then Return

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim tran As SqlTransaction = con.BeginTransaction()
            Try
                Dim cmdExp As New SqlCommand(
                    "INSERT INTO Expenses (VoucherNo, ExpenseDate, Name, Details, PaymentMode) " &
                    "OUTPUT INSERTED.ExpenseID " &
                    "VALUES (@vno, @dt, @nm, @det, @pm)", con, tran)
                cmdExp.Parameters.AddWithValue("@vno", txtVoucherNo.Text.Trim())
                cmdExp.Parameters.AddWithValue("@dt", dtpDate.Value.Date)
                cmdExp.Parameters.AddWithValue("@nm", txtName.Text.Trim())
                cmdExp.Parameters.AddWithValue("@det", txtDetails.Text.Trim())
                cmdExp.Parameters.AddWithValue("@pm", cmbPaymentMode.SelectedItem.ToString())

                Dim newID As Integer = CInt(cmdExp.ExecuteScalar())

                For Each row As DataGridViewRow In dgvItems.Rows
                    InsertItem(newID, row, con, tran)
                Next

                tran.Commit()
                currentExpenseID = newID
                MessageBox.Show("Expense saved successfully!", "Saved",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                RecalcTotals()
                DoPrint()

            Catch ex As Exception
                tran.Rollback()
                Throw
            End Try
        Catch ex As Exception
            MessageBox.Show("Error saving: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  UPDATE — updates existing voucher loaded from ListofVouchers
    ' =========================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If currentExpenseID = 0 Then
            MessageBox.Show("No voucher loaded. Use Get Data to load a voucher first.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ValidateHeader() Then Return

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim tran As SqlTransaction = con.BeginTransaction()
            Try
                ' Update header
                Dim cmdH As New SqlCommand(
                    "UPDATE Expenses SET VoucherNo=@vno, ExpenseDate=@dt, Name=@nm, " &
                    "Details=@det, PaymentMode=@pm WHERE ExpenseID=@id", con, tran)
                cmdH.Parameters.AddWithValue("@vno", txtVoucherNo.Text.Trim())
                cmdH.Parameters.AddWithValue("@dt", dtpDate.Value.Date)
                cmdH.Parameters.AddWithValue("@nm", txtName.Text.Trim())
                cmdH.Parameters.AddWithValue("@det", txtDetails.Text.Trim())
                cmdH.Parameters.AddWithValue("@pm", cmbPaymentMode.SelectedItem.ToString())
                cmdH.Parameters.AddWithValue("@id", currentExpenseID)
                cmdH.ExecuteNonQuery()

                ' Delete old items then re-insert all from grid
                Dim cmdDel As New SqlCommand(
                    "DELETE FROM ExpenseItems WHERE ExpenseID = @id", con, tran)
                cmdDel.Parameters.AddWithValue("@id", currentExpenseID)
                cmdDel.ExecuteNonQuery()

                For Each row As DataGridViewRow In dgvItems.Rows
                    InsertItem(currentExpenseID, row, con, tran)
                Next

                tran.Commit()
                MessageBox.Show("Voucher updated successfully!", "Updated",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                RecalcTotals()

            Catch ex As Exception
                tran.Rollback()
                Throw
            End Try
        Catch ex As Exception
            MessageBox.Show("Error updating: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  DELETE — deletes loaded voucher entirely
    ' =========================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If currentExpenseID = 0 Then
            MessageBox.Show("No voucher loaded. Use Get Data to load a voucher first.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Delete voucher " & txtVoucherNo.Text & " and all its items?",
                           "Confirm Delete", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.No Then Return

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim tran As SqlTransaction = con.BeginTransaction()
            Try
                Dim cmdI As New SqlCommand(
                    "DELETE FROM ExpenseItems WHERE ExpenseID = @id", con, tran)
                cmdI.Parameters.AddWithValue("@id", currentExpenseID)
                cmdI.ExecuteNonQuery()

                Dim cmdE As New SqlCommand(
                    "DELETE FROM Expenses WHERE ExpenseID = @id", con, tran)
                cmdE.Parameters.AddWithValue("@id", currentExpenseID)
                cmdE.ExecuteNonQuery()

                tran.Commit()
                MessageBox.Show("Voucher deleted successfully!", "Deleted",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                tran.Rollback()
                Throw
            End Try
        Catch ex As Exception
            MessageBox.Show("Error deleting: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try

        ClearAll()
    End Sub

    ' =========================================================
    '  PRINT BUTTON — print whatever is currently in the grid
    ' =========================================================
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvItems.Rows.Count = 0 Then
            MessageBox.Show("No items to print.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        DoPrint()
    End Sub

    ' =========================================================
    '  NEW — clear everything
    ' =========================================================
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearAll()
    End Sub

    ' =========================================================
    '  HELPER — clear all fields
    ' =========================================================
    Private Sub ClearAll()
        currentExpenseID = 0
        txtVoucherNo.Clear()
        dtpDate.Value = Date.Today
        txtName.Clear()
        txtDetails.Clear()
        cmbPaymentMode.SelectedIndex = -1
        cmbParticulars.SelectedIndex = -1
        cmbParticulars.Text = ""
        txtAmount.Clear()
        txtNotes.Clear()
        dgvItems.Rows.Clear()
        txtSubTotal.Text = "0.00"
        txtGrandTotal.Text = "0.00"
        GenerateVoucherNo()
        txtName.Focus()
    End Sub

    ' =========================================================
    '  HELPER — validate header before save/update
    ' =========================================================
    Private Function ValidateHeader() As Boolean
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a Name.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus() : Return False
        End If
        If cmbPaymentMode.SelectedIndex < 0 Then
            MessageBox.Show("Please select a Payment Mode.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbPaymentMode.Focus() : Return False
        End If
        If dgvItems.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one item.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' =========================================================
    '  HELPER — insert one item row
    ' =========================================================
    Private Sub InsertItem(expenseID As Integer, row As DataGridViewRow,
                           con As SqlConnection, tran As SqlTransaction)
        Dim cmd As New SqlCommand(
            "INSERT INTO ExpenseItems (ExpenseID, Particular, Amount, Notes) " &
            "VALUES (@eid, @part, @amt, @notes)", con, tran)
        cmd.Parameters.AddWithValue("@eid", expenseID)
        cmd.Parameters.AddWithValue("@part", row.Cells("colParticular").Value?.ToString())
        cmd.Parameters.AddWithValue("@amt", CDec(row.Cells("colAmount").Value))
        cmd.Parameters.AddWithValue("@notes", If(row.Cells("colNotes").Value?.ToString(), ""))
        cmd.ExecuteNonQuery()
    End Sub

    ' =========================================================
    '  HELPER — show print dialog and print
    ' =========================================================
    Private Sub DoPrint()
        PreparePrintData()
        Dim preview As New PrintPreviewDialog()
        preview.Document = printDoc
        preview.WindowState = FormWindowState.Maximized
        preview.ShowDialog()
    End Sub

    ' =========================================================
    '  PREPARE PRINT DATA
    ' =========================================================
    Private Sub PreparePrintData()
        printVoucherNo = txtVoucherNo.Text
        printDate = dtpDate.Value.ToShortDateString()
        printName = txtName.Text.Trim()
        printDetails = txtDetails.Text.Trim()
        printPayMode = cmbPaymentMode.SelectedItem?.ToString()

        printData.Clear()
        For Each row As DataGridViewRow In dgvItems.Rows
            printData.Add(New String() {
                row.Cells("colParticular").Value?.ToString(),
                row.Cells("colAmount").Value?.ToString(),
                row.Cells("colNotes").Value?.ToString()
            })
        Next
    End Sub

    ' =========================================================
    '  PRINT PAGE
    ' =========================================================
    Private Sub PrintDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim leftM As Integer = e.MarginBounds.Left
        Dim rightM As Integer = e.MarginBounds.Right
        Dim pageW As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top
        Dim lineH As Integer = 22

        Dim titleFont As New Font("Arial", 14, FontStyle.Bold)
        Dim boldFont As New Font("Arial", 10, FontStyle.Bold)
        Dim normalFont As New Font("Arial", 9)

        ' ── TITLE ──────────────────────────────────────────────
        Dim centerX As Integer = leftM + (pageW / 2)
        Dim titleSize As SizeF = g.MeasureString("EXPENSE VOUCHER", titleFont)
        g.DrawString("EXPENSE VOUCHER", titleFont, Brushes.Black,
                 centerX - (titleSize.Width / 2), y)
        y += 35
        g.DrawLine(Pens.Black, leftM, y, rightM, y) : y += 8

        ' ── HEADER FIELDS ──────────────────────────────────────
        g.DrawString("Voucher No : " & printVoucherNo, boldFont, Brushes.Black, leftM, y)
        g.DrawString("Date : " & printDate, boldFont, Brushes.Black, rightM - 180, y) : y += lineH
        g.DrawString("Name          : " & printName, normalFont, Brushes.Black, leftM, y) : y += lineH
        g.DrawString("Details         : " & printDetails, normalFont, Brushes.Black, leftM, y) : y += lineH
        g.DrawString("Payment Mode : " & printPayMode, normalFont, Brushes.Black, leftM, y)
        y += lineH + 5

        g.DrawLine(Pens.Black, leftM, y, rightM, y) : y += 8

        ' ── COLUMN HEADERS ─────────────────────────────────────
        '  Fixed pixel positions for 3 columns
        Dim col1X As Integer = leftM               ' Particular  (left)
        Dim col2X As Integer = leftM + 320         ' Amount      (mid-right)
        Dim col3X As Integer = leftM + 420         ' Notes       (far right)

        g.DrawString("Particular", boldFont, Brushes.Black, col1X, y)
        g.DrawString("Amount", boldFont, Brushes.Black, col2X, y)
        g.DrawString("Notes", boldFont, Brushes.Black, col3X, y)
        y += lineH
        g.DrawLine(Pens.Black, leftM, y, rightM, y) : y += 5

        ' ── ITEM ROWS ──────────────────────────────────────────
        Dim total As Decimal = 0
        For Each row As String() In printData
            g.DrawString(row(0), normalFont, Brushes.Black, col1X, y)   ' Particular
            g.DrawString(row(1), normalFont, Brushes.Black, col2X, y)   ' Amount
            g.DrawString(row(2), normalFont, Brushes.Black, col3X, y)   ' Notes

            Dim amt As Decimal
            If Decimal.TryParse(row(1),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.CurrentCulture, amt) Then
                total += amt
            End If
            y += lineH
        Next

        ' ── TOTALS (right-aligned) ─────────────────────────────
        y += 8
        g.DrawLine(Pens.Black, leftM, y, rightM, y) : y += 8

        Dim labelX As Integer = rightM - 220   ' "SUB TOTAL :" label start
        Dim valueX As Integer = rightM - 80    ' value start  (right-aligned)

        ' Right-align the numeric values
        Dim subTotalStr As String = total.ToString("N2")
        Dim grandTotalStr As String = total.ToString("N2")

        Dim subW As SizeF = g.MeasureString(subTotalStr, boldFont)
        Dim grandW As SizeF = g.MeasureString(grandTotalStr, boldFont)

        g.DrawString("SUB TOTAL :", boldFont, Brushes.Black, labelX, y)
        g.DrawString(subTotalStr, boldFont, Brushes.Black, rightM - subW.Width, y)
        y += lineH

        g.DrawString("GRAND TOTAL :", boldFont, Brushes.Black, labelX, y)
        g.DrawString(grandTotalStr, boldFont, Brushes.Black, rightM - grandW.Width, y)
        y += lineH + 15

        ' ── SIGNATURE (below Grand Total, right side) ──────────
        Dim sigLabelX As Integer = rightM - 220
        g.DrawString("Authorized Signature :", normalFont, Brushes.Black, sigLabelX, y)
        y += lineH + 5
        g.DrawLine(Pens.Black, sigLabelX, y, rightM, y)   ' signature underline

        e.HasMorePages = False
    End Sub


    '----------------------------------------------------------------------------------------------------------



    ' =========================================================
    '  EXPENSE REPORT — shared print variables for reports
    ' =========================================================
    Private reportData As New DataTable()
    Private reportTitle As String = ""
    Private printDocReport As New PrintDocument()
    Private reportFont As New Font("Arial", 9)
    Private reportBoldFont As New Font("Arial", 10, FontStyle.Bold)
    Private reportTitleFont As New Font("Arial", 13, FontStyle.Bold)
    Private reportPrintRowIndex As Integer = 0

    ' =========================================================
    '  FORM LOAD — also wire up report print doc
    ' =========================================================
    ' ⚠️ Add this line inside your existing VoucherExpenceForm_Load:
    '    AddHandler printDocReport.PrintPage, AddressOf PrintDocReport_PrintPage
    '    printDocReport.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
    '    printDocReport.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

    ' =========================================================
    '  VIEW REPORT — all expenses in date range
    ' =========================================================
    Private Sub btnViewReport_Click(sender As Object, e As EventArgs) Handles btnViewReport.Click
        Dim fromDate As Date = dtpFrom.Value.Date
        Dim toDate As Date = dtpTo.Value.Date

        If fromDate > toDate Then
            MessageBox.Show("'From' date cannot be later than 'To' date.", "Date Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim sql As String =
                "SELECT e.VoucherNo, e.ExpenseDate, e.Name, e.Details, e.PaymentMode, " &
                "       i.Particular, i.Amount, i.Notes " &
                "FROM Expenses e " &
                "INNER JOIN ExpenseItems i ON e.ExpenseID = i.ExpenseID " &
                "WHERE CAST(e.ExpenseDate AS DATE) BETWEEN @from AND @to " &
                "ORDER BY e.ExpenseDate, e.VoucherNo, i.ItemID"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@from", fromDate)
            cmd.Parameters.AddWithValue("@to", toDate)

            Dim da As New SqlDataAdapter(cmd)
            reportData = New DataTable()
            da.Fill(reportData)

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            con.Close()
        End Try

        If reportData.Rows.Count = 0 Then
            MessageBox.Show("No expense records found for the selected date range.",
                            "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        reportTitle = "EXPENSE REPORT  |  " &
                      dtpFrom.Value.ToShortDateString() & " to " &
                      dtpTo.Value.ToShortDateString()

        reportPrintRowIndex = 0
        Dim preview As New PrintPreviewDialog()
        preview.Document = printDocReport
        preview.WindowState = FormWindowState.Maximized
        preview.ShowDialog()
    End Sub

    ' =========================================================
    '  VIEW REPORT WITH PARTICULARS — filtered by particular
    ' =========================================================
    Private Sub btnViewReportWithParticulars_Click(sender As Object, e As EventArgs) Handles btnViewReportWithParticulars.Click

        ' ⚠️ Change cmbReportParticular to whatever your combo is actually named
        If String.IsNullOrWhiteSpace(cmbParticulars.Text) Then
            MessageBox.Show("Please select a Particular first before viewing the report.",
                            "Select Particular", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim fromDate As Date = dtpFrom.Value.Date
        Dim toDate As Date = dtpTo.Value.Date

        If fromDate > toDate Then
            MessageBox.Show("'From' date cannot be later than 'To' date.", "Date Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim sql As String =
                "SELECT e.VoucherNo, e.ExpenseDate, e.Name, e.Details, e.PaymentMode, " &
                "       i.Particular, i.Amount, i.Notes " &
                "FROM Expenses e " &
                "INNER JOIN ExpenseItems i ON e.ExpenseID = i.ExpenseID " &
                "WHERE CAST(e.ExpenseDate AS DATE) BETWEEN @from AND @to " &
                "  AND i.Particular = @particular " &
                "ORDER BY e.ExpenseDate, e.VoucherNo, i.ItemID"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@from", fromDate)
            cmd.Parameters.AddWithValue("@to", toDate)
            cmd.Parameters.AddWithValue("@particular", cmbParticulars.Text.Trim())

            Dim da As New SqlDataAdapter(cmd)
            reportData = New DataTable()
            da.Fill(reportData)

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            con.Close()
        End Try

        If reportData.Rows.Count = 0 Then
            MessageBox.Show("No expense records found for '" & cmbParticulars.Text &
                            "' in the selected date range.",
                            "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        reportTitle = "EXPENSE REPORT — " & cmbParticulars.Text.ToUpper() &
                      "  |  " & dtpFrom.Value.ToShortDateString() &
                      " to " & dtpTo.Value.ToShortDateString()

        reportPrintRowIndex = 0
        Dim preview As New PrintPreviewDialog()
        preview.Document = printDocReport
        preview.WindowState = FormWindowState.Maximized
        preview.ShowDialog()
    End Sub

    ' =========================================================
    '  REPORT PRINT PAGE — handles multi-page automatically
    ' =========================================================
    Private Sub PrintDocReport_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim leftM As Integer = e.MarginBounds.Left
        Dim rightM As Integer = e.MarginBounds.Right
        Dim bottomM As Integer = e.MarginBounds.Bottom
        Dim pageW As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top
        Dim lineH As Integer = 20

        ' ── Column X positions ──────────────────────────────────
        Dim cVoucher As Integer = leftM           ' Voucher No
        Dim colDate As Integer = leftM + 80         ' Date
        Dim cName As Integer = leftM + 165        ' Name
        Dim cParticular As Integer = leftM + 270  ' Particular
        Dim cAmount As Integer = leftM + 390      ' Amount
        Dim cNotes As Integer = leftM + 480       ' Notes
        Dim cPayMode As Integer = leftM + 590     ' Payment Mode

        ' ── TITLE (first page only) ─────────────────────────────
        If reportPrintRowIndex = 0 Then
            Dim titleSize As SizeF = g.MeasureString(reportTitle, reportTitleFont)
            g.DrawString(reportTitle, reportTitleFont, Brushes.Black,
                         leftM + (pageW - titleSize.Width) / 2, y)
            y += 30
            g.DrawLine(New Pen(Color.Black, 2), leftM, y, rightM, y)
            y += 8
        End If

        ' ── Column headers ──────────────────────────────────────
        g.FillRectangle(Brushes.LightGray, leftM, y, pageW, lineH)
        g.DrawString("Voucher No", reportBoldFont, Brushes.Black, cVoucher, y + 2)
        g.DrawString("Date", reportBoldFont, Brushes.Black, colDate, y + 2)
        g.DrawString("Name", reportBoldFont, Brushes.Black, cName, y + 2)
        g.DrawString("Particular", reportBoldFont, Brushes.Black, cParticular, y + 2)
        g.DrawString("Amount", reportBoldFont, Brushes.Black, cAmount, y + 2)
        g.DrawString("Notes", reportBoldFont, Brushes.Black, cNotes, y + 2)
        g.DrawString("Pay Mode", reportBoldFont, Brushes.Black, cPayMode, y + 2)
        y += lineH
        g.DrawLine(Pens.Black, leftM, y, rightM, y)
        y += 4

        ' ── Data rows ───────────────────────────────────────────
        Dim runningTotal As Decimal = 0
        Dim rowBrush As Brush
        Dim rowCount As Integer = 0

        While reportPrintRowIndex < reportData.Rows.Count
            ' Stop if near bottom — leave space for total + page number
            If y + lineH > bottomM - 40 Then
                ' Draw partial total for this page
                g.DrawLine(Pens.Black, leftM, y + 2, rightM, y + 2)
                y += 6
                g.DrawString("Continued on next page...", reportFont,
                             Brushes.Gray, leftM, y)
                e.HasMorePages = True
                Return
            End If

            Dim dr As DataRow = reportData.Rows(reportPrintRowIndex)

            ' Alternating row background
            rowBrush = If(rowCount Mod 2 = 0, Brushes.White, Brushes.AliceBlue)
            g.FillRectangle(rowBrush, leftM, y, pageW, lineH - 1)

            Dim voucherNo As String = dr("VoucherNo").ToString()
            Dim expDate As String = CDate(dr("ExpenseDate")).ToShortDateString()
            Dim name As String = dr("Name").ToString()
            Dim particular As String = dr("Particular").ToString()
            Dim amountStr As String = CDec(dr("Amount")).ToString("N2")
            Dim notes As String = dr("Notes").ToString()
            Dim payMode As String = dr("PaymentMode").ToString()

            g.DrawString(voucherNo, reportFont, Brushes.Black, cVoucher, y + 2)
            g.DrawString(expDate, reportFont, Brushes.Black, colDate, y + 2)
            g.DrawString(name, reportFont, Brushes.Black, cName, y + 2)
            g.DrawString(particular, reportFont, Brushes.Black, cParticular, y + 2)
            g.DrawString(amountStr, reportFont, Brushes.Black, cAmount, y + 2)
            g.DrawString(notes, reportFont, Brushes.Black, cNotes, y + 2)
            g.DrawString(payMode, reportFont, Brushes.Black, cPayMode, y + 2)

            Dim amt As Decimal
            If Decimal.TryParse(dr("Amount").ToString(),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, amt) Then
                runningTotal += amt
            End If

            y += lineH
            reportPrintRowIndex += 1
            rowCount += 1
        End While

        ' ── Grand Total (last page) ──────────────────────────────
        y += 4
        g.DrawLine(New Pen(Color.Black, 1.5), leftM, y, rightM, y)
        y += 6

        ' Recalculate full total on last page
        Dim grandTotal As Decimal = 0
        For Each dr As DataRow In reportData.Rows
            Dim amt As Decimal
            If Decimal.TryParse(dr("Amount").ToString(),
                                System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, amt) Then
                grandTotal += amt
            End If
        Next

        Dim totalStr As String = grandTotal.ToString("N2")
        Dim totalW As SizeF = g.MeasureString(totalStr, reportBoldFont)

        g.DrawString("GRAND TOTAL :", reportBoldFont, Brushes.Black, rightM - 220, y)
        g.DrawString(totalStr, reportBoldFont, Brushes.Black, rightM - totalW.Width, y)
        y += lineH + 10

        ' ── Signature line ───────────────────────────────────────
        g.DrawString("Authorized Signature :", reportFont, Brushes.Black, rightM - 220, y)
        y += lineH
        g.DrawLine(Pens.Black, rightM - 220, y, rightM, y)

        ' ── Page number ─────────────────────────────────────────
        Dim pageNumStr As String = "Page 1"
        Dim pageNumSize As SizeF = g.MeasureString(pageNumStr, reportFont)
        g.DrawString(pageNumStr, reportFont, Brushes.Gray,
                     leftM + (pageW - pageNumSize.Width) / 2, bottomM - 15)

        e.HasMorePages = False
        reportPrintRowIndex = 0  ' reset for next print call
    End Sub



End Class