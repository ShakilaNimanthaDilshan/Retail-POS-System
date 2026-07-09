Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class PurchaseReturnForm

    Dim selectedPurchaseID As Integer = 0
    Dim selectedProductID As Integer = 0
    Dim pd As New PrintDocument
    Dim ppd As New PrintPreviewDialog

    Private Sub PurchaseReturnForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupReturnItemsGrid()
        txtPRNo.Text = GeneratePRNo()
        dtpDate.Value = DateTime.Today
        AddHandler pd.PrintPage, AddressOf PrintDocument_PrintPage
    End Sub

    ' ─────────────────────────────────────────────
    '  HELPER - Safe Open/Close
    ' ─────────────────────────────────────────────
    Private Sub OpenCon()
        If con.State = ConnectionState.Closed Then con.Open()
    End Sub

    Private Sub CloseCon()
        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    ' ─────────────────────────────────────────────
    '  HELPER - Refresh stock form if open
    ' ─────────────────────────────────────────────
    Private Sub RefreshStockForm()
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is avalableStockList Then
                Dim stockForm As avalableStockList = CType(frm, avalableStockList)
                stockForm.LoadStock()
                Exit For
            End If
        Next
    End Sub

    ' ─────────────────────────────────────────────
    '  HELPER - Refresh PurchaseEntryForm if open
    ' ─────────────────────────────────────────────
    Private Sub RefreshPurchaseEntryForm()
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is PurchaseEntryForm Then
                Dim pef As PurchaseEntryForm = CType(frm, PurchaseEntryForm)
                ' If it is currently viewing the same purchase, reload it
                If pef.SelectedPurchaseID = selectedPurchaseID Then
                    pef.LoadPurchaseItemsToGrid(selectedPurchaseID)
                End If
                Exit For
            End If
        Next
    End Sub

    ' ─────────────────────────────────────────────
    '  GENERATE PR NUMBER
    ' ─────────────────────────────────────────────
    Private Function GeneratePRNo() As String
        Dim prNo As String = "PR001"
        Try
            OpenCon()
            Dim cmd As New SqlCommand("SELECT TOP 1 PRNo FROM PurchaseReturn ORDER BY PRID DESC", con)
            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                Dim lastNum As Integer = Integer.Parse(result.ToString().Replace("PR", ""))
                prNo = "PR" & (lastNum + 1).ToString("D3")
            End If
        Catch ex As Exception
            MessageBox.Show("Error generating PR No: " & ex.Message)
        Finally
            CloseCon()
        End Try
        Return prNo
    End Function

    ' ─────────────────────────────────────────────
    '  SETUP BOTTOM GRID
    ' ─────────────────────────────────────────────
    Private Sub SetupReturnItemsGrid()
        dgvReturnItems.Columns.Clear()
        dgvReturnItems.Columns.Add("ProductID", "ProductID")
        dgvReturnItems.Columns("ProductID").Visible = False
        dgvReturnItems.Columns.Add("ProductCode", "Product Code")
        dgvReturnItems.Columns.Add("ProductName", "Product Name")
        dgvReturnItems.Columns.Add("Barcode", "Barcode")
        dgvReturnItems.Columns.Add("ReturnQty", "Return Qty")
        dgvReturnItems.Columns.Add("Price", "Price")
        dgvReturnItems.Columns.Add("Total", "Total")
        dgvReturnItems.Columns.Add("MfgDate", "Mfg Date")
        dgvReturnItems.Columns.Add("ExpDate", "Exp Date")
        dgvReturnItems.AllowUserToAddRows = False
    End Sub

    ' ─────────────────────────────────────────────
    '  OPEN PURCHASE LIST
    ' ─────────────────────────────────────────────
    Private Sub btnOpenPurchaseList_Click(sender As Object, e As EventArgs) Handles btnOpenPurchaseList.Click
        Dim PLF As New PurchaseListForm
        PLF.ShowDialog()
        If PLF.SelectedPurchaseID > 0 Then
            selectedPurchaseID = PLF.SelectedPurchaseID
            LoadPurchaseDetails(selectedPurchaseID)
        End If
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD PURCHASE HEADER + ITEMS (remaining qty)
    ' ─────────────────────────────────────────────
    Private Sub LoadPurchaseDetails(purchaseID As Integer)
        Try
            OpenCon()

            Dim cmdHeader As New SqlCommand(
                "SELECT p.InvoiceNo, p.InvoiceDate, p.SupplierID, s.SupplierName
                 FROM Purchases p
                 LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                 WHERE p.PurchaseID = @pid", con)
            cmdHeader.Parameters.AddWithValue("@pid", purchaseID)

            Dim dr As SqlDataReader = cmdHeader.ExecuteReader()
            If dr.Read() Then
                txtInvoiceNo.Text = dr("InvoiceNo").ToString()
                dtpInvoiceDate.Value = If(IsDBNull(dr("InvoiceDate")), DateTime.Today, CDate(dr("InvoiceDate")))
                txtSupplierID.Text = dr("SupplierID").ToString()
                txtSupplierName.Text = dr("SupplierName").ToString()
            End If
            dr.Close()

            Dim cmdItems As New SqlCommand(
                "SELECT
                     pi.ID,
                     pr.ProductCode,
                     pr.ProductName,
                     pr.Barcode,
                     pi.StorageType,
                     pi.Quantity - ISNULL(ret.ReturnedQty, 0) AS Quantity,
                     pi.Price,
                     (pi.Quantity - ISNULL(ret.ReturnedQty, 0)) * pi.Price AS Total,
                     pi.ProductID
                 FROM PurchaseItems pi
                 INNER JOIN Products pr ON pi.ProductID = pr.ProductID
                 LEFT JOIN (
                     SELECT ProductID, PurchaseID, SUM(Qty) AS ReturnedQty
                     FROM PurchaseReturnItems
                     WHERE PurchaseID IS NOT NULL
                     GROUP BY ProductID, PurchaseID
                 ) ret ON pi.ProductID = ret.ProductID
                       AND pi.PurchaseID = ret.PurchaseID
                 WHERE pi.PurchaseID = @pid", con)
            cmdItems.Parameters.AddWithValue("@pid", purchaseID)

            Dim da As New SqlDataAdapter(cmdItems)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvPurchaseItems.DataSource = dt

            If dgvPurchaseItems.Columns.Contains("ID") Then
                dgvPurchaseItems.Columns("ID").Visible = False
            End If
            If dgvPurchaseItems.Columns.Contains("ProductID") Then
                dgvPurchaseItems.Columns("ProductID").Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading purchase details: " & ex.Message)
        Finally
            CloseCon()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  TOP GRID ROW CLICK → FILL PRODUCT INFO
    ' ─────────────────────────────────────────────
    Private Sub dgvPurchaseItems_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPurchaseItems.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvPurchaseItems.Rows(e.RowIndex)

        selectedProductID = CInt(If(row.Cells("ProductID").Value IsNot Nothing, row.Cells("ProductID").Value, 0))
        txtProductCode.Text = row.Cells("ProductCode").Value?.ToString()
        txtProductName.Text = row.Cells("ProductName").Value?.ToString()
        txtBarcode.Text = row.Cells("Barcode").Value?.ToString()
        txtStorageType.Text = row.Cells("StorageType").Value?.ToString()
        txtQuantity.Text = row.Cells("Quantity").Value?.ToString()
        txtPricePerUnit.Text = row.Cells("Price").Value?.ToString()

        txtReturnQty.Clear()
        txtReturnQty.Focus()
    End Sub

    ' ─────────────────────────────────────────────
    '  ADD BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtMfgDate.Text <> "" AndAlso Not IsValidDate(txtMfgDate.Text) Then
            MessageBox.Show("Invalid Manufacturing Date")
            Return
        End If

        If txtExpDate.Text <> "" AndAlso Not IsValidDate(txtExpDate.Text) Then
            MessageBox.Show("Invalid Expiry Date")
            Return
        End If

        If selectedProductID = 0 Then
            MessageBox.Show("Please select a product from the list above.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtReturnQty.Text) OrElse Not IsNumeric(txtReturnQty.Text) Then
            MessageBox.Show("Please enter a valid return quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim returnQty As Integer = CInt(txtReturnQty.Text)
        Dim availableQty As Integer = CInt(If(txtQuantity.Text = "", "0", txtQuantity.Text))

        If returnQty <= 0 Then
            MessageBox.Show("Return quantity must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If returnQty > availableQty Then
            MessageBox.Show("Return quantity cannot exceed remaining quantity (" & availableQty & ").", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each row As DataGridViewRow In dgvReturnItems.Rows
            If CInt(row.Cells("ProductID").Value) = selectedProductID Then
                MessageBox.Show("This product is already added. Remove it first to change the quantity.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        Next

        Dim price As Decimal = CDec(If(txtPricePerUnit.Text = "", "0", txtPricePerUnit.Text))
        Dim total As Decimal = price * returnQty

        dgvReturnItems.Rows.Add(
            selectedProductID,
            txtProductCode.Text,
            txtProductName.Text,
            txtBarcode.Text,
            returnQty,
            price,
            total,
            txtMfgDate.Text,
            txtExpDate.Text
        )

        CalculateTotals()
    End Sub

    Private Function IsValidDate(input As String) As Boolean
        Dim temp As Date
        Return Date.TryParse(input, temp)
    End Function

    ' ─────────────────────────────────────────────
    '  REMOVE BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvReturnItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row to remove.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        dgvReturnItems.Rows.Remove(dgvReturnItems.SelectedRows(0))
        CalculateTotals()
    End Sub

    ' ─────────────────────────────────────────────
    '  CALCULATE TOTALS
    ' ─────────────────────────────────────────────
    Private Function GetReturnSubTotal() As Decimal
        Dim subTotal As Decimal = 0
        For Each row As DataGridViewRow In dgvReturnItems.Rows
            If row.Cells("Total").Value IsNot Nothing Then
                subTotal += CDec(row.Cells("Total").Value)
            End If
        Next
        Return subTotal
    End Function

    Private Sub CalculateTotals()
        ' You can display subtotal in a label/textbox here if needed
        ' e.g. lblSubTotal.Text = GetReturnSubTotal().ToString("0.00")
    End Sub

    ' ─────────────────────────────────────────────
    '  SAVE BUTTON
    '  → Saves return
    '  → Reduces Purchases.TotalAmount
    '  → Reduces Suppliers.Balance
    ' ─────────────────────────────────────────────
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If selectedPurchaseID = 0 Then
            MessageBox.Show("Please select a purchase invoice first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If dgvReturnItems.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one item to return.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim subTotal As Decimal = GetReturnSubTotal()
        Dim grandTotal As Decimal = subTotal

        Try
            OpenCon()
            Dim transaction As SqlTransaction = con.BeginTransaction()

            Try
                ' ── 1. Insert PurchaseReturn header ──────────────────────
                Dim cmdReturn As New SqlCommand(
                    "INSERT INTO PurchaseReturn (PRNo, Date, SupplierID, InvoiceNo, SubTotal, Discount, VAT, GrandTotal)
                     VALUES (@prno, @date, @sid, @invno, @sub, @disc, @vat, @grand);
                     SELECT SCOPE_IDENTITY();", con, transaction)

                cmdReturn.Parameters.AddWithValue("@prno", txtPRNo.Text)
                cmdReturn.Parameters.AddWithValue("@date", dtpDate.Value.Date)
                cmdReturn.Parameters.AddWithValue("@sid", CInt(txtSupplierID.Text))
                cmdReturn.Parameters.AddWithValue("@invno", txtInvoiceNo.Text)
                cmdReturn.Parameters.AddWithValue("@sub", subTotal)
                cmdReturn.Parameters.AddWithValue("@disc", 0)
                cmdReturn.Parameters.AddWithValue("@vat", 0)
                cmdReturn.Parameters.AddWithValue("@grand", grandTotal)

                Dim newPRID As Integer = CInt(cmdReturn.ExecuteScalar())

                ' ── 2. Insert PurchaseReturnItems ────────────────────────
                For Each row As DataGridViewRow In dgvReturnItems.Rows
                    Dim cmdItem As New SqlCommand(
                        "INSERT INTO PurchaseReturnItems
                             (PRID, ProductID, Qty, Price, Total, MfgDate, ExpDate, PurchaseID)
                         VALUES
                             (@prid, @pid, @qty, @price, @total, @mfg, @exp, @purchaseID)", con, transaction)

                    cmdItem.Parameters.AddWithValue("@prid", newPRID)
                    cmdItem.Parameters.AddWithValue("@pid", CInt(row.Cells("ProductID").Value))
                    cmdItem.Parameters.AddWithValue("@qty", CInt(row.Cells("ReturnQty").Value))
                    cmdItem.Parameters.AddWithValue("@price", CDec(row.Cells("Price").Value))
                    cmdItem.Parameters.AddWithValue("@total", CDec(row.Cells("Total").Value))

                    Dim mfgDate As Object = If(row.Cells("MfgDate").Value?.ToString() = "", DBNull.Value, CType(CDate(row.Cells("MfgDate").Value), Object))
                    Dim expDate As Object = If(row.Cells("ExpDate").Value?.ToString() = "", DBNull.Value, CType(CDate(row.Cells("ExpDate").Value), Object))

                    cmdItem.Parameters.AddWithValue("@mfg", mfgDate)
                    cmdItem.Parameters.AddWithValue("@exp", expDate)
                    cmdItem.Parameters.AddWithValue("@purchaseID", selectedPurchaseID)
                    cmdItem.ExecuteNonQuery()
                Next

                ' ── 3. Reduce Purchases.TotalAmount by return grand total ─
                Dim cmdUpdatePurchase As New SqlCommand(
                    "UPDATE Purchases
                     SET TotalAmount = TotalAmount - @returnTotal
                     WHERE PurchaseID = @pid", con, transaction)
                cmdUpdatePurchase.Parameters.AddWithValue("@returnTotal", grandTotal)
                cmdUpdatePurchase.Parameters.AddWithValue("@pid", selectedPurchaseID)
                cmdUpdatePurchase.ExecuteNonQuery()

                ' ── 4. Reduce Suppliers.Balance by return grand total ─────
                Dim cmdUpdateSupplier As New SqlCommand(
                    "UPDATE Suppliers
                     SET Balance = Balance - @returnTotal
                     WHERE SupplierID = @sid", con, transaction)
                cmdUpdateSupplier.Parameters.AddWithValue("@returnTotal", grandTotal)
                cmdUpdateSupplier.Parameters.AddWithValue("@sid", CInt(txtSupplierID.Text))
                cmdUpdateSupplier.ExecuteNonQuery()

                transaction.Commit()

                ' ── 5. Refresh open forms ─────────────────────────────────
                RefreshStockForm()
                RefreshPurchaseEntryForm()

                MessageBox.Show("Purchase Return saved successfully!" &
                                Environment.NewLine & "Return Total: " & grandTotal.ToString("0.00") &
                                Environment.NewLine & "Purchase amount and supplier balance have been reduced.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearForm()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Error saving. Rolled back: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseCon()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  NEW BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearForm()
    End Sub

    ' ─────────────────────────────────────────────
    '  DELETE BUTTON
    '  → Deletes return
    '  → Restores Purchases.TotalAmount
    '  → Restores Suppliers.Balance
    ' ─────────────────────────────────────────────
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If String.IsNullOrWhiteSpace(txtPRNo.Text) Then
            MessageBox.Show("No Purchase Return selected to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this return?" &
                           Environment.NewLine & "This will RESTORE the purchase amount and supplier balance.",
                           "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return

        Try
            OpenCon()
            Dim transaction As SqlTransaction = con.BeginTransaction()
            Try
                ' ── Get PRID and GrandTotal ───────────────────────────────
                Dim cmdGetInfo As New SqlCommand(
                    "SELECT PRID, GrandTotal, SupplierID FROM PurchaseReturn WHERE PRNo = @prno",
                    con, transaction)
                cmdGetInfo.Parameters.AddWithValue("@prno", txtPRNo.Text)
                Dim dr As SqlDataReader = cmdGetInfo.ExecuteReader()

                Dim prid As Integer = 0
                Dim returnTotal As Decimal = 0
                Dim supplierID As Integer = 0
                Dim returnPurchaseID As Integer = 0

                If dr.Read() Then
                    prid = CInt(dr("PRID"))
                    returnTotal = CDec(dr("GrandTotal"))
                    supplierID = CInt(dr("SupplierID"))
                End If
                dr.Close()

                If prid = 0 Then
                    MessageBox.Show("Record not found in database.", "Info")
                    transaction.Rollback()
                    Return
                End If

                ' ── Get PurchaseID from items (to restore TotalAmount) ────
                Dim cmdGetPurchaseID As New SqlCommand(
                    "SELECT TOP 1 PurchaseID FROM PurchaseReturnItems WHERE PRID = @prid AND PurchaseID IS NOT NULL",
                    con, transaction)
                cmdGetPurchaseID.Parameters.AddWithValue("@prid", prid)
                Dim pidObj As Object = cmdGetPurchaseID.ExecuteScalar()
                If pidObj IsNot Nothing AndAlso pidObj IsNot DBNull.Value Then
                    returnPurchaseID = CInt(pidObj)
                End If

                ' ── Delete return items ───────────────────────────────────
                Dim cmdDelItems As New SqlCommand(
                    "DELETE FROM PurchaseReturnItems WHERE PRID = @prid", con, transaction)
                cmdDelItems.Parameters.AddWithValue("@prid", prid)
                cmdDelItems.ExecuteNonQuery()

                ' ── Delete return header ──────────────────────────────────
                Dim cmdDel As New SqlCommand(
                    "DELETE FROM PurchaseReturn WHERE PRID = @prid", con, transaction)
                cmdDel.Parameters.AddWithValue("@prid", prid)
                cmdDel.ExecuteNonQuery()

                ' ── Restore Purchases.TotalAmount ─────────────────────────
                If returnPurchaseID > 0 Then
                    Dim cmdRestorePurchase As New SqlCommand(
                        "UPDATE Purchases
                         SET TotalAmount = TotalAmount + @returnTotal
                         WHERE PurchaseID = @pid", con, transaction)
                    cmdRestorePurchase.Parameters.AddWithValue("@returnTotal", returnTotal)
                    cmdRestorePurchase.Parameters.AddWithValue("@pid", returnPurchaseID)
                    cmdRestorePurchase.ExecuteNonQuery()
                End If

                ' ── Restore Suppliers.Balance ─────────────────────────────
                If supplierID > 0 Then
                    Dim cmdRestoreSupplier As New SqlCommand(
                        "UPDATE Suppliers
                         SET Balance = Balance + @returnTotal
                         WHERE SupplierID = @sid", con, transaction)
                    cmdRestoreSupplier.Parameters.AddWithValue("@returnTotal", returnTotal)
                    cmdRestoreSupplier.Parameters.AddWithValue("@sid", supplierID)
                    cmdRestoreSupplier.ExecuteNonQuery()
                End If

                transaction.Commit()

                ' ── Refresh open forms ────────────────────────────────────
                RefreshStockForm()

                MessageBox.Show("Purchase Return deleted." &
                                Environment.NewLine & "Purchase amount and supplier balance have been restored.",
                                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearForm()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Delete failed: " & ex.Message)
            End Try

        Catch ex As Exception
            MessageBox.Show("Connection error: " & ex.Message)
        Finally
            CloseCon()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  GET DATA BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim frm As New PurchaseReturnListForm()
        If frm.ShowDialog() = DialogResult.OK Then
            LoadReturnData(frm.SelectedPRID)
        End If
    End Sub

    Private Sub LoadReturnData(prid As Integer)
        Try
            OpenCon()

            Dim cmdHeader As New SqlCommand(
                "SELECT pr.*, s.SupplierName
                 FROM PurchaseReturn pr
                 LEFT JOIN Suppliers s ON pr.SupplierID = s.SupplierID
                 WHERE pr.PRID = @id", con)
            cmdHeader.Parameters.AddWithValue("@id", prid)

            Dim dr As SqlDataReader = cmdHeader.ExecuteReader()
            If dr.Read() Then
                txtPRNo.Text = dr("PRNo").ToString()
                dtpDate.Value = CDate(dr("Date"))
                txtInvoiceNo.Text = dr("InvoiceNo").ToString()
                txtSupplierID.Text = dr("SupplierID").ToString()
                txtSupplierName.Text = dr("SupplierName").ToString()
            End If
            dr.Close()

            Dim cmdItems As New SqlCommand(
                "SELECT ri.*, p.ProductCode, p.ProductName, p.Barcode
                 FROM PurchaseReturnItems ri
                 INNER JOIN Products p ON ri.ProductID = p.ProductID
                 WHERE ri.PRID = @id", con)
            cmdItems.Parameters.AddWithValue("@id", prid)

            Dim da As New SqlDataAdapter(cmdItems)
            Dim dt As New DataTable()
            da.Fill(dt)

            dgvReturnItems.Rows.Clear()
            For Each row As DataRow In dt.Rows
                dgvReturnItems.Rows.Add(
                    row("ProductID"),
                    row("ProductCode"),
                    row("ProductName"),
                    row("Barcode"),
                    row("Qty"),
                    row("Price"),
                    row("Total"),
                    If(IsDBNull(row("MfgDate")), "", CDate(row("MfgDate")).ToString("yyyy-MM-dd")),
                    If(IsDBNull(row("ExpDate")), "", CDate(row("ExpDate")).ToString("yyyy-MM-dd"))
                )
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseCon()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  PRINT BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        pd.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
        pd.DefaultPageSettings.Landscape = True
        pd.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
        ppd.Document = pd
        ppd.ShowDialog()
    End Sub

    ' ─────────────────────────────────────────────
    '  CLEAR FORM
    ' ─────────────────────────────────────────────
    Private Sub ClearForm()
        txtPRNo.Text = GeneratePRNo()
        dtpDate.Value = DateTime.Today
        txtInvoiceNo.Clear()
        dtpInvoiceDate.Value = DateTime.Today
        txtSupplierID.Clear()
        txtSupplierName.Clear()
        txtTaxType.Clear()
        txtProductCode.Clear()
        txtProductName.Clear()
        txtBarcode.Clear()
        txtStorageType.Clear()
        txtWareHouse.Clear()
        txtQuantity.Clear()
        txtPricePerUnit.Clear()
        txtSalesRate.Clear()
        txtReturnQty.Clear()
        dgvPurchaseItems.DataSource = Nothing
        dgvReturnItems.Rows.Clear()
        selectedPurchaseID = 0
        selectedProductID = 0
    End Sub

    ' ─────────────────────────────────────────────
    '  PRINT PAGE
    ' ─────────────────────────────────────────────
    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim titleFont As New Font("Arial", 16, FontStyle.Bold)
        Dim headerFont As New Font("Arial", 10, FontStyle.Bold)
        Dim normalFont As New Font("Arial", 10)
        Dim y As Integer = 40

        g.DrawString("YOUR SHOP NAME", titleFont, Brushes.Black, 300, y)
        y += 30
        g.DrawString("Purchase Return Invoice", headerFont, Brushes.Black, 320, y)
        y += 30

        g.DrawString("PR No: " & txtPRNo.Text, normalFont, Brushes.Black, 50, y)
        g.DrawString("Date: " & dtpDate.Value.ToString("yyyy-MM-dd"), normalFont, Brushes.Black, 500, y)
        y += 20
        g.DrawString("Invoice No: " & txtInvoiceNo.Text, normalFont, Brushes.Black, 50, y)
        y += 20
        g.DrawString("Supplier: " & txtSupplierName.Text, normalFont, Brushes.Black, 50, y)
        y += 30

        Dim x As Integer = 50
        Dim colWidths() As Integer = {60, 100, 120, 100, 80, 80, 100, 100, 100}
        Dim headers() As String = {"ID", "Code", "Name", "Barcode", "Qty", "Price", "Total", "Mfg", "Exp"}

        For i As Integer = 0 To headers.Length - 1
            g.DrawRectangle(Pens.Black, x, y, colWidths(i), 25)
            g.DrawString(headers(i), headerFont, Brushes.Black, x + 3, y + 5)
            x += colWidths(i)
        Next
        y += 25

        Dim grandTotal As Decimal = 0
        For Each row As DataGridViewRow In dgvReturnItems.Rows
            If row.IsNewRow Then Continue For
            x = 50
            Dim values() As String = {
                row.Cells("ProductID").Value?.ToString(),
                row.Cells("ProductCode").Value?.ToString(),
                row.Cells("ProductName").Value?.ToString(),
                row.Cells("Barcode").Value?.ToString(),
                row.Cells("ReturnQty").Value?.ToString(),
                row.Cells("Price").Value?.ToString(),
                row.Cells("Total").Value?.ToString(),
                row.Cells("MfgDate").Value?.ToString(),
                row.Cells("ExpDate").Value?.ToString()
            }
            If row.Cells("Total").Value IsNot Nothing Then
                grandTotal += CDec(row.Cells("Total").Value)
            End If
            For i As Integer = 0 To values.Length - 1
                g.DrawRectangle(Pens.Black, x, y, colWidths(i), 25)
                Dim fmt As New StringFormat()
                If i >= 4 AndAlso i <= 6 Then
                    fmt.Alignment = StringAlignment.Far
                    g.DrawString(values(i), normalFont, Brushes.Black, New RectangleF(x, y, colWidths(i) - 5, 25), fmt)
                Else
                    g.DrawString(values(i), normalFont, Brushes.Black, x + 3, y + 5)
                End If
                x += colWidths(i)
            Next
            y += 25
        Next

        y += 20
        g.DrawString("Grand Total: " & grandTotal.ToString("0.00"), headerFont, Brushes.Black, 500, y)
    End Sub

End Class