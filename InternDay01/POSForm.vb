Imports System.Data.SqlClient
Imports System.Drawing.Imaging
Imports System.IO

Public Class POSForm

    Public CurrentShiftID As Integer
    Private CurrentHoldID As Integer = 0

    Private _selectedSalesmanID As String = ""
    Private _selectedSalesmanName As String = ""

    ' ── Customer Info
    Private _selectedCustomerID As String = ""
    Private _selectedCustomerName As String = ""
    Private _selectedCustomerContact As String = ""
    Private _selectedCustomerAddress As String = ""

    ' ── Bill Discount (applied to whole bill)
    Private _billDiscountPercent As Decimal = 0

    Private Sub LoadCurrentShift()
        Try
            Dim cmd As New SqlCommand("
                SELECT TOP 1 ShiftID 
                FROM Shifts 
                WHERE IsClosed = 0 
                ORDER BY ShiftID DESC", con)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim result As Object = cmd.ExecuteScalar()
            con.Close()

            CurrentShiftID = If(result IsNot Nothing AndAlso result IsNot DBNull.Value, CInt(result), 0)
        Catch ex As Exception
            MessageBox.Show("Could not load shift: " & ex.Message)
        End Try
    End Sub

    Private billTable As New DataTable()

    Private Sub POSForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupBillGrid()
        LoadCategories()
        UpdateTotal()
        LoadCurrentShift()
        txtBarcode.Focus()
        lblCustomerName.Text = "Walk-in Customer"
        txtBillDiscount.Text = "0"
    End Sub



    ' ──────────────────────────────────────────────
    '  BILL GRID SETUP
    ' ──────────────────────────────────────────────
    Private Sub SetupBillGrid()
        billTable.Columns.Add("ProductID", GetType(Integer))
        billTable.Columns.Add("Item Name", GetType(String))
        billTable.Columns.Add("Barcode", GetType(String))
        billTable.Columns.Add("Qty", GetType(Decimal))
        billTable.Columns.Add("Rate", GetType(Decimal))
        billTable.Columns.Add("Discount %", GetType(Decimal))
        billTable.Columns.Add("Total", GetType(Decimal))

        dgvBill.DataSource = billTable
        dgvBill.Columns("ProductID").Visible = False

        ' All read-only — editing via numpad popup
        For Each col As DataGridViewColumn In dgvBill.Columns
            col.ReadOnly = True
        Next

        dgvBill.Columns("Rate").DefaultCellStyle.Format = "N2"
        dgvBill.Columns("Total").DefaultCellStyle.Format = "N2"
        dgvBill.Columns("Discount %").DefaultCellStyle.Format = "N2"

        dgvBill.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBill.RowHeadersVisible = False
        dgvBill.AllowUserToAddRows = False
        dgvBill.BackgroundColor = Color.White
        dgvBill.BorderStyle = BorderStyle.None
        dgvBill.GridColor = Color.LightGray
        dgvBill.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvBill.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvBill.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvBill.EnableHeadersVisualStyles = False
    End Sub

    ' ──────────────────────────────────────────────
    '  NUMPAD POPUP ON CELL CLICK
    ' ──────────────────────────────────────────────
    Private Sub dgvBill_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBill.CellClick
        If e.RowIndex < 0 Then Return

        Dim colName As String = dgvBill.Columns(e.ColumnIndex).Name
        If colName <> "Qty" AndAlso colName <> "Rate" AndAlso colName <> "Discount %" Then Return

        Dim row = billTable.Rows(e.RowIndex)
        Dim currentVal As Decimal = CDec(row(colName))

        ' Open numpad — allow mode change so user can switch between Qty/Rate/Discount
        Dim frm As New NumpadForm(currentVal, colName, True)
        frm.ShowDialog()

        If Not frm.Cancelled Then
            Dim newMode As String = frm.SelectedMode
            Dim newVal As Decimal = frm.EnteredValue

            ' Validate
            If newMode = "Qty" Then
                Dim pid As Integer = CInt(row("ProductID"))
                Dim stock As Decimal = GetAvailableStock(pid)
                If newVal <= 0 Then newVal = 1
                If newVal > stock Then
                    MessageBox.Show("Not enough stock! Available: " & stock, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    newVal = stock
                End If
                row("Qty") = newVal
            ElseIf newMode = "Rate" Then
                If newVal < 0 Then newVal = 0
                row("Rate") = newVal
            ElseIf newMode = "Discount %" Then
                If newVal < 0 Then newVal = 0
                If newVal > 100 Then newVal = 100
                row("Discount %") = newVal
            End If

            RecalcRow(row)
            UpdateTotal()
        End If
    End Sub

    ' ──────────────────────────────────────────────
    '  BILL DISCOUNT (Whole Bill)
    ' ──────────────────────────────────────────────
    Private Sub txtBillDiscount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBillDiscount.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtBillDiscount_TextChanged(sender As Object, e As EventArgs) Handles txtBillDiscount.TextChanged
        Decimal.TryParse(txtBillDiscount.Text, _billDiscountPercent)
        If _billDiscountPercent < 0 Then _billDiscountPercent = 0
        If _billDiscountPercent > 100 Then _billDiscountPercent = 100
        UpdateTotal()
    End Sub

    ' ──────────────────────────────────────────────
    '  CUSTOMER SELECTION
    ' ──────────────────────────────────────────────
    Private Sub btnSelectCustomer_Click(sender As Object, e As EventArgs) Handles btnSelectCustomer.Click
        Dim frm As New CustomerListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK AndAlso frm.SelectedCustomerID <> "" Then
            _selectedCustomerID = frm.SelectedCustomerID
            _selectedCustomerName = frm.SelectedCustomerName
            _selectedCustomerContact = frm.SelectedContactNo
            _selectedCustomerAddress = frm.SelectedAddress
            lblCustomerName.Text = _selectedCustomerName
        End If
    End Sub

    ' ──────────────────────────────────────────────
    '  BARCODE / ITEM NAME — ENTER KEY HANDLER
    ' ──────────────────────────────────────────────
    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            Dim searchText As String = txtBarcode.Text.Trim()
            If searchText = "" Then Return

            Dim exactRow = FindByExactBarcode(searchText)

            If exactRow IsNot Nothing Then
                AddProductToBill(
                    CInt(exactRow("ProductID")),
                    exactRow("ProductName").ToString(),
                    CDec(exactRow("RetailCost")),
                    CDec(exactRow("Stock"))
                )
                txtBarcode.Clear()
            Else
                Dim frm As New FindItemsForm(searchText)
                frm.ShowDialog()

                If frm.SelectedProductID > 0 Then
                    AddProductToBill(
                        frm.SelectedProductID,
                        frm.SelectedProductName,
                        frm.SelectedPrice,
                        frm.SelectedStock
                    )
                End If

                txtBarcode.Clear()
                txtBarcode.Focus()
            End If
        End If
    End Sub

    Private Function FindByExactBarcode(barcode As String) As DataRow
        Try
            Dim sda As New SqlDataAdapter("
                SELECT 
                    p.ProductID,
                    p.ProductName,
                    ISNULL(p.RetailCost, 0) AS RetailCost,
                    (SELECT ISNULL(SUM(pi.Quantity),0) FROM PurchaseItems pi WHERE pi.ProductID = p.ProductID) -
                    (SELECT ISNULL(SUM(pri.Qty),0)     FROM PurchaseReturnItems pri WHERE pri.ProductID = p.ProductID) +
                    (SELECT ISNULL(SUM(sa.AdjQty),0)   FROM StockAdjustments sa WHERE sa.ProductID = p.ProductID)
                        AS Stock
                FROM Products p
                WHERE p.Barcode = @barcode", con)
            sda.SelectCommand.Parameters.AddWithValue("@barcode", barcode)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count = 1 Then Return dt.Rows(0)
        Catch
        End Try
        Return Nothing
    End Function

    ' ──────────────────────────────────────────────
    '  SHARED ADD TO BILL
    ' ──────────────────────────────────────────────
    Private Sub AddProductToBill(pid As Integer, pname As String, price As Decimal, stock As Decimal)
        If stock <= 0 Then
            MessageBox.Show("Out of stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each row As DataRow In billTable.Rows
            If CInt(row("ProductID")) = pid Then
                If CDec(row("Qty")) >= stock Then
                    MessageBox.Show("Not enough stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                row("Qty") = CDec(row("Qty")) + 1
                RecalcRow(row)
                UpdateTotal()
                Return
            End If
        Next

        Dim newRow = billTable.NewRow()
        newRow("ProductID") = pid
        newRow("Item Name") = pname
        newRow("Barcode") = GetBarcode(pid)
        newRow("Qty") = 1
        newRow("Rate") = price
        newRow("Discount %") = 0
        newRow("Total") = price
        billTable.Rows.Add(newRow)
        UpdateTotal()
    End Sub

    ' ──────────────────────────────────────────────
    '  LOAD CATEGORIES & PRODUCTS
    ' ──────────────────────────────────────────────
    Private Sub LoadCategories()
        flpCategories.Controls.Clear()
        Try
            Dim sda As New SqlDataAdapter("SELECT DISTINCT Category FROM Products WHERE Category IS NOT NULL ORDER BY Category", con)
            Dim dt As New DataTable
            sda.Fill(dt)

            For Each row As DataRow In dt.Rows
                Dim catName As String = row("Category").ToString()
                Dim btn As New Button()
                btn.Text = catName
                btn.Width = flpCategories.Width - 10
                btn.Height = 50
                btn.BackColor = Color.FromArgb(30, 144, 255)
                btn.ForeColor = Color.White
                btn.FlatStyle = FlatStyle.Flat
                btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                btn.Tag = catName
                btn.Cursor = Cursors.Hand
                AddHandler btn.Click, AddressOf CategoryBtn_Click
                flpCategories.Controls.Add(btn)
            Next
        Catch ex As Exception
            MessageBox.Show("Error loading categories: " & ex.Message)
        End Try
    End Sub

    Private Sub CategoryBtn_Click(sender As Object, e As EventArgs)
        For Each ctrl As Control In flpCategories.Controls
            If TypeOf ctrl Is Button Then
                CType(ctrl, Button).BackColor = Color.FromArgb(30, 144, 255)
            End If
        Next
        Dim btn = CType(sender, Button)
        btn.BackColor = Color.FromArgb(0, 100, 200)
        LoadProducts(btn.Tag.ToString())
    End Sub

    Private Sub LoadProducts(category As String)
        flpProducts.Controls.Clear()
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT p.ProductID, p.ProductName, p.RetailCost, " &
                "(SELECT ISNULL(SUM(pi.Quantity),0) FROM PurchaseItems pi WHERE pi.ProductID = p.ProductID) - " &
                "(SELECT ISNULL(SUM(pri.Qty),0) FROM PurchaseReturnItems pri WHERE pri.ProductID = p.ProductID) + " &
                "(SELECT ISNULL(SUM(sa.AdjQty),0) FROM StockAdjustments sa WHERE sa.ProductID = p.ProductID) AS Stock " &
                "FROM Products p WHERE p.Category = @cat", con)
            sda.SelectCommand.Parameters.AddWithValue("@cat", category)
            Dim dt As New DataTable
            sda.Fill(dt)

            For Each row As DataRow In dt.Rows
                Dim pid As Integer = Convert.ToInt32(row("ProductID"))
                Dim pname As String = row("ProductName").ToString()
                Dim price As Decimal = If(IsDBNull(row("RetailCost")), 0, Convert.ToDecimal(row("RetailCost")))
                Dim stock As Decimal = Convert.ToDecimal(row("Stock"))

                Dim btn As New Button()
                btn.Text = pname & vbCrLf & price.ToString("N2") & vbCrLf & "Stock: " & stock
                btn.Width = 140
                btn.Height = 70
                btn.FlatStyle = FlatStyle.Flat
                btn.Font = New Font("Segoe UI", 9)
                btn.Tag = New Object() {pid, pname, price, stock}
                btn.Cursor = Cursors.Hand

                If stock <= 0 Then
                    btn.BackColor = Color.Red
                    btn.ForeColor = Color.White
                Else
                    btn.BackColor = Color.FromArgb(224, 247, 250)
                    btn.ForeColor = Color.Black
                End If

                AddHandler btn.Click, AddressOf ProductBtn_Click
                flpProducts.Controls.Add(btn)
            Next
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub

    Private Sub ProductBtn_Click(sender As Object, e As EventArgs)
        Dim btn = CType(sender, Button)
        Dim info = CType(btn.Tag, Object())
        AddProductToBill(CInt(info(0)), info(1).ToString(), CDec(info(2)), CDec(info(3)))
    End Sub

    ' ──────────────────────────────────────────────
    '  HELPERS
    ' ──────────────────────────────────────────────
    Private Function GetBarcode(pid As Integer) As String
        Try
            Dim sda As New SqlDataAdapter("SELECT Barcode FROM Products WHERE ProductID = @id", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", pid)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)("Barcode")) Then
                Return dt.Rows(0)("Barcode").ToString()
            End If
        Catch
        End Try
        Return ""
    End Function

    Private Sub RecalcRow(row As DataRow)
        Dim qty As Decimal = CDec(row("Qty"))
        Dim rate As Decimal = CDec(row("Rate"))
        Dim disc As Decimal = CDec(row("Discount %"))
        row("Total") = qty * rate * (1 - disc / 100)
    End Sub

    Public Function GetSubTotal() As Decimal
        Dim total As Decimal = 0
        For Each row As DataRow In billTable.Rows
            total += CDec(row("Total"))
        Next
        Return total
    End Function

    Public Function GetGrandTotal() As Decimal
        Dim sub1 As Decimal = GetSubTotal()
        Return sub1 * (1 - _billDiscountPercent / 100)
    End Function

    Private Sub UpdateTotal()
        Dim sub1 As Decimal = GetSubTotal()
        Dim grand As Decimal = GetGrandTotal()
        lblSubTotal.Text = "Sub Total: " & sub1.ToString("N2")
        lblBillDiscountAmt.Text = "Bill Discount: " & (sub1 - grand).ToString("N2")
        lblTotal.Text = "Total:  " & grand.ToString("N2")
        btnPay.Enabled = billTable.Rows.Count > 0
    End Sub

    ' ──────────────────────────────────────────────
    '  PAY BUTTON
    ' ──────────────────────────────────────────────
    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Dim frm As New SalePaymentForm(GetGrandTotal(), billTable)
        frm.CurrentShiftID = Me.CurrentShiftID
        frm.BillDiscountPercent = _billDiscountPercent
        frm.CustomerID = _selectedCustomerID
        frm.CustomerName = If(_selectedCustomerName = "", "Walk-in Customer", _selectedCustomerName)
        frm.CustomerContact = _selectedCustomerContact
        frm.CustomerAddress = _selectedCustomerAddress
        frm.SalesmanID = _selectedSalesmanID
        frm.SalesmanName = _selectedSalesmanName
        frm.ShowDialog()

        If frm.SaleCompleted Then

            If CurrentHoldID > 0 Then
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()

                Dim cmd As New SqlCommand("
        UPDATE HeldTransactions 
        SET IsLoaded = 1 
        WHERE HoldID = @id", con)

                cmd.Parameters.AddWithValue("@id", CurrentHoldID)
                cmd.ExecuteNonQuery()

                con.Close()

                CurrentHoldID = 0
            End If

            billTable.Clear()
            _billDiscountPercent = 0
            txtBillDiscount.Text = "0"
            _selectedCustomerID = ""
            _selectedCustomerName = ""
            _selectedCustomerContact = ""
            _selectedCustomerAddress = ""
            lblCustomerName.Text = "Walk-in Customer"

            _selectedSalesmanID = ""
            _selectedSalesmanName = ""
            lblSalesmanName.Text = "Not Selected"


            UpdateTotal()
            flpProducts.Controls.Clear()
            LoadCategories()
            txtBarcode.Focus()
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvBill.SelectedRows.Count > 0 Then
            billTable.Rows.RemoveAt(dgvBill.SelectedRows(0).Index)
            UpdateTotal()
        End If
    End Sub

    Private Sub btnNewTrans_Click(sender As Object, e As EventArgs) Handles btnNewTrans.Click

        If billTable.Rows.Count = 0 Then
            Me.BeginInvoke(Sub()
                               txtBarcode.Focus()
                               txtBarcode.SelectAll()
                           End Sub)
            Return
        End If

        If MessageBox.Show("Clear all items from bill?", "Confirm",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            billTable.Clear()
            UpdateTotal()

            Me.BeginInvoke(Sub()
                               txtBarcode.Focus()
                               txtBarcode.SelectAll()
                           End Sub)
        End If

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        If billTable.Rows.Count > 0 Then
            If MessageBox.Show("There are items in the bill. Close anyway?", "Confirm",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then Return
        End If

        ' Open Login form again
        Dim login As New LoginForm()
        login.Show()

        Me.Close()
    End Sub

    Private Function GetAvailableStock(pid As Integer) As Decimal
        Try
            Dim sda As New SqlDataAdapter("
                SELECT
                (SELECT ISNULL(SUM(pi.Quantity),0) FROM PurchaseItems pi WHERE pi.ProductID = @id) -
                (SELECT ISNULL(SUM(pri.Qty),0) FROM PurchaseReturnItems pri WHERE pri.ProductID = @id) +
                (SELECT ISNULL(SUM(sa.AdjQty),0) FROM StockAdjustments sa WHERE sa.ProductID = @id)", con)
            sda.SelectCommand.Parameters.AddWithValue("@id", pid)
            Dim dt As New DataTable
            sda.Fill(dt)
            If dt.Rows.Count > 0 Then Return Convert.ToDecimal(dt.Rows(0)(0))
        Catch
        End Try
        Return 0
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New SalesListForm()
        frm.ShowDialog()
    End Sub

    Private Sub btnCloseShift_Click(sender As Object, e As EventArgs) Handles btnCloseShift.Click
        Dim frm As New ShiftCloseForm(CurrentShiftID)
        frm.ShowDialog()
        Me.Close()
        If Me.Owner IsNot Nothing Then Me.Owner.Show()
    End Sub

    Private Sub btnProduct_Click(sender As Object, e As EventArgs) Handles btnProduct.Click
        Dim productForm As New Form1()
        productForm.ShowDialog()
    End Sub

    Private Sub btnFindItem_Click(sender As Object, e As EventArgs) Handles btnFindItem.Click
        Dim FIF As New FindItemsForm("")
        FIF.ShowDialog()
    End Sub

    Private Sub btnBackOffice_Click(sender As Object, e As EventArgs) Handles btnBackOffice.Click

        ' Open Back Office
        Dim BO As New MainForm()

        ' Show it BEFORE closing POS
        BO.Show()

        ' Close POS
        Me.Close()

    End Sub


    Private Sub POSForm_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F10 Then
            e.SuppressKeyPress = True
            btnHoldTrans_Click(Nothing, Nothing)

        ElseIf e.KeyCode = Keys.F11 Then
            e.SuppressKeyPress = True
            btnLoadTrans_Click(Nothing, Nothing)
        End If
    End Sub


    Private Sub btnHoldTrans_Click(sender As Object, e As EventArgs) Handles btnHoldTrans.Click
        If billTable.Rows.Count = 0 Then
            MessageBox.Show("No items in bill to hold.", "Hold Transaction",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If



        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' ── 1. Insert header
            Dim cmdHeader As New SqlCommand("
            INSERT INTO HeldTransactions 
                (ShiftID, TillID, OperatorID, CustomerID, CustomerName, BillDiscount)
            OUTPUT INSERTED.HoldID
            VALUES 
                (@ShiftID, @TillID, @OperatorID, @CustID, @CustName, @BillDisc)", con)

            cmdHeader.Parameters.AddWithValue("@ShiftID", CurrentShiftID)
            cmdHeader.Parameters.AddWithValue("@TillID", SystemInformation.ComputerName)
            cmdHeader.Parameters.AddWithValue("@OperatorID", Environment.UserName)
            cmdHeader.Parameters.AddWithValue("@CustID", If(_selectedCustomerID = "", DBNull.Value, CObj(_selectedCustomerID)))
            cmdHeader.Parameters.AddWithValue("@CustName", If(_selectedCustomerName = "", "Walk-in Customer", _selectedCustomerName))
            cmdHeader.Parameters.AddWithValue("@BillDisc", _billDiscountPercent)


            Dim newHoldID As Integer = CInt(cmdHeader.ExecuteScalar())

            ' ── 2. Insert each line item
            For Each row As DataRow In billTable.Rows
                Dim cmdItem As New SqlCommand("
                INSERT INTO HeldTransactionItems
                    (HoldID, ProductID, ItemName, Barcode, Qty, Rate, DiscountPct, Total)
                VALUES
                    (@HoldID, @PID, @Name, @Barcode, @Qty, @Rate, @Disc, @Total)", con)

                cmdItem.Parameters.AddWithValue("@HoldID", newHoldID)
                cmdItem.Parameters.AddWithValue("@PID", CInt(row("ProductID")))
                cmdItem.Parameters.AddWithValue("@Name", row("Item Name").ToString())
                cmdItem.Parameters.AddWithValue("@Barcode", row("Barcode").ToString())
                cmdItem.Parameters.AddWithValue("@Qty", CDec(row("Qty")))
                cmdItem.Parameters.AddWithValue("@Rate", CDec(row("Rate")))
                cmdItem.Parameters.AddWithValue("@Disc", CDec(row("Discount %")))
                cmdItem.Parameters.AddWithValue("@Total", CDec(row("Total")))
                cmdItem.ExecuteNonQuery()
            Next

            con.Close()

            ' ── 3. Clear the current bill
            billTable.Clear()
            _billDiscountPercent = 0
            txtBillDiscount.Text = "0"
            _selectedCustomerID = ""
            _selectedCustomerName = ""
            _selectedCustomerContact = ""
            _selectedCustomerAddress = ""
            lblCustomerName.Text = "Walk-in Customer"
            UpdateTotal()
            txtBarcode.Focus()

            MessageBox.Show("Transaction held successfully! Hold ID: " & newHoldID,
                            "Hold Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error holding transaction: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub btnLoadTrans_Click(sender As Object, e As EventArgs) Handles btnLoadTrans.Click

        ' Warn if current bill has items
        If billTable.Rows.Count > 0 Then
            Dim result = MessageBox.Show(
                "Current bill has items. Hold it first, or clear it before loading?",
                "Load Transaction",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question)

            If result = DialogResult.Cancel Then Return
            If result = DialogResult.Yes Then
                ' Auto-hold current bill silently before loading
                btnHoldTrans_Click(Nothing, Nothing)
            ElseIf result = DialogResult.No Then
                billTable.Clear()
                UpdateTotal()
            End If
        End If

        ' Open the Hold Bills form
        Dim frm As New HoldBillsForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK AndAlso frm.SelectedHoldID > 0 Then
            LoadHeldTransaction(frm.SelectedHoldID)
        End If
    End Sub





    Private Sub LoadHeldTransaction(holdID As Integer)

        CurrentHoldID = holdID

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' ── 1. Load header
            Dim cmdH As New SqlCommand("
            SELECT CustomerID, CustomerName, BillDiscount 
            FROM HeldTransactions 
            WHERE HoldID = @id", con)
            cmdH.Parameters.AddWithValue("@id", holdID)

            Dim rdr = cmdH.ExecuteReader()
            If rdr.Read() Then
                _selectedCustomerID = If(IsDBNull(rdr("CustomerID")), "", rdr("CustomerID").ToString())
                _selectedCustomerName = rdr("CustomerName").ToString()
                _billDiscountPercent = CDec(rdr("BillDiscount"))
                txtBillDiscount.Text = _billDiscountPercent.ToString()
                lblCustomerName.Text = If(_selectedCustomerName = "", "Walk-in Customer", _selectedCustomerName)
            End If
            rdr.Close()

            ' ── 2. Load items
            Dim cmdI As New SqlCommand("
            SELECT ProductID, ItemName, Barcode, Qty, Rate, DiscountPct, Total
            FROM HeldTransactionItems
            WHERE HoldID = @id", con)
            cmdI.Parameters.AddWithValue("@id", holdID)

            billTable.Clear()
            Dim rdrI = cmdI.ExecuteReader()
            While rdrI.Read()
                Dim newRow = billTable.NewRow()
                newRow("ProductID") = CInt(rdrI("ProductID"))
                newRow("Item Name") = rdrI("ItemName").ToString()
                newRow("Barcode") = rdrI("Barcode").ToString()
                newRow("Qty") = CDec(rdrI("Qty"))
                newRow("Rate") = CDec(rdrI("Rate"))
                newRow("Discount %") = CDec(rdrI("DiscountPct"))
                newRow("Total") = CDec(rdrI("Total"))
                billTable.Rows.Add(newRow)
            End While
            rdrI.Close()


            con.Close()
            UpdateTotal()
            txtBarcode.Focus()



        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error loading transaction: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm As New PrintBillForm()
        frm.ShowDialog()
    End Sub


    Private Sub btnSalesReturn_Click(sender As Object, e As EventArgs) Handles btnSalesReturn.Click
        Dim frm As New SalesReturnForm()
        frm.ShowDialog()
    End Sub

    Private Sub btnSalesMan_Click(sender As Object, e As EventArgs) Handles btnSalesMan.Click
        Dim frm As New SalesmanListForm()
        frm.ShowDialog()

        If frm.DialogResult = DialogResult.OK AndAlso frm.SelectedSalesmanID <> "" Then
            _selectedSalesmanID = frm.SelectedSalesmanID
            _selectedSalesmanName = frm.SelectedSalesmanName

            ' 🔥 SHOW ON UI
            lblSalesmanName.Text = _selectedSalesmanName
        End If
    End Sub

    Private Sub btnCreditCustomer_Click(sender As Object, e As EventArgs) Handles btnCreditCustomer.Click
        Dim frm As New CreditCustomerHubForm()
        frm.ShowDialog()
    End Sub
End Class