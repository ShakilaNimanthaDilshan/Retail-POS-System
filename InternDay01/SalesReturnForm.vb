Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class SalesReturnForm

    ' ── TOP grid — items from selected invoice (for making NEW return)
    Private invoiceTable As New DataTable()

    ' ── BOTTOM grid — return items
    '    In NEW mode: items being built up to save
    '    In VIEW mode: items loaded from a past return record
    Private returnTable As New DataTable()

    ' ── State
    Private _loadedReturnID As Integer = 0
    Private _isViewMode As Boolean = False

    ' ── DB returned qty cache (keyed by SaleItemID)
    Private _dbReturnedQty As New Dictionary(Of Integer, Decimal)

    ' ══════════════════════════════════════════════
    '  FORM LOAD
    ' ══════════════════════════════════════════════
    Private Sub SalesReturnForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupInvoiceGrid()
        SetupReturnGrid()
        GenerateReturnNo()
        dtpDate.Value = DateTime.Today
        btnRemove.Enabled = False
        btnDelete.Enabled = False
        txtInvoiceNo.Focus()
    End Sub

    ' ══════════════════════════════════════════════
    '  GENERATE RETURN NO
    ' ══════════════════════════════════════════════
    Private Sub GenerateReturnNo()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT ISNULL(MAX(ReturnID),0)+1 FROM SalesReturns", con)
            Dim nextID As Integer = CInt(cmd.ExecuteScalar())
            con.Close()
            txtReturnNo.Text = "SR-" & nextID.ToString("D4")
        Catch
            txtReturnNo.Text = "SR-0001"
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  GRID SETUP — TOP (invoice items for new return)
    ' ══════════════════════════════════════════════
    Private Sub SetupInvoiceGrid()
        invoiceTable.Columns.Add("SaleItemID", GetType(Integer))
        invoiceTable.Columns.Add("ProductID", GetType(Integer))
        invoiceTable.Columns.Add("Product Code", GetType(String))
        invoiceTable.Columns.Add("Product Name", GetType(String))
        invoiceTable.Columns.Add("Barcode", GetType(String))
        invoiceTable.Columns.Add("Mfg Date", GetType(String))
        invoiceTable.Columns.Add("Expiry Date", GetType(String))
        invoiceTable.Columns.Add("Quantity", GetType(Decimal))
        invoiceTable.Columns.Add("Sales Unit", GetType(String))
        invoiceTable.Columns.Add("Sales Rate", GetType(Decimal))
        invoiceTable.Columns.Add("Discount %", GetType(Decimal))
        invoiceTable.Columns.Add("Discount", GetType(Decimal))
        invoiceTable.Columns.Add("VAT", GetType(Decimal))

        dgvInvoiceItems.DataSource = invoiceTable
        dgvInvoiceItems.Columns("SaleItemID").Visible = False
        dgvInvoiceItems.Columns("ProductID").Visible = False
        StyleGrid(dgvInvoiceItems)
    End Sub

    ' ══════════════════════════════════════════════
    '  GRID SETUP — BOTTOM (return items)
    ' ══════════════════════════════════════════════
    Private Sub SetupReturnGrid()
        returnTable.Columns.Add("SaleItemID", GetType(Integer))
        returnTable.Columns.Add("ProductID", GetType(Integer))
        returnTable.Columns.Add("Product Code", GetType(String))
        returnTable.Columns.Add("Product Name", GetType(String))
        returnTable.Columns.Add("Barcode", GetType(String))
        returnTable.Columns.Add("Mfg Date", GetType(String))
        returnTable.Columns.Add("Expiry Date", GetType(String))
        returnTable.Columns.Add("Quantity", GetType(Decimal))
        returnTable.Columns.Add("Return Qty", GetType(Decimal))
        returnTable.Columns.Add("Sales Unit", GetType(String))
        returnTable.Columns.Add("Sales Rate", GetType(Decimal))
        returnTable.Columns.Add("Discount %", GetType(Decimal))
        returnTable.Columns.Add("Discount", GetType(Decimal))
        returnTable.Columns.Add("VAT", GetType(Decimal))

        dgvReturnItems.DataSource = returnTable
        dgvReturnItems.Columns("SaleItemID").Visible = False
        dgvReturnItems.Columns("ProductID").Visible = False
        StyleGrid(dgvReturnItems)
        UpdateReturnTotals()
    End Sub

    Private Sub StyleGrid(dgv As DataGridView)
        dgv.RowHeadersVisible = False
        dgv.AllowUserToAddRows = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.GridColor = Color.LightGray
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgv.EnableHeadersVisualStyles = False
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
    End Sub

    ' ══════════════════════════════════════════════
    '  REMAINING QTY — only used in NEW mode for top grid colors
    ' ══════════════════════════════════════════════
    Private Function GetRemainingQty(saleItemID As Integer,
                                     originalQty As Decimal) As Decimal
        Dim dbReturned As Decimal = 0
        If _dbReturnedQty.ContainsKey(saleItemID) Then
            dbReturned = _dbReturnedQty(saleItemID)
        End If

        Dim sessionReturned As Decimal = 0
        For Each r As DataRow In returnTable.Rows
            If CInt(r("SaleItemID")) = saleItemID Then
                sessionReturned += CDec(r("Return Qty"))
            End If
        Next

        Return originalQty - dbReturned - sessionReturned
    End Function

    ' ══════════════════════════════════════════════
    '  LOAD DB ALREADY-RETURNED QTYS FOR AN INVOICE
    ' ══════════════════════════════════════════════
    Private Sub LoadDbReturnedQtys(saleID As Integer)
        _dbReturnedQty.Clear()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("
                SELECT ri.SaleItemID,
                       ISNULL(SUM(ri.ReturnQty), 0) AS TotalReturned
                FROM SalesReturnItems ri
                INNER JOIN SalesReturns r  ON ri.ReturnID  = r.ReturnID
                INNER JOIN SaleItems si    ON ri.SaleItemID = si.SaleItemID
                WHERE si.SaleID = @sid
                GROUP BY ri.SaleItemID", con)
            cmd.Parameters.AddWithValue("@sid", saleID)
            Dim rdr = cmd.ExecuteReader()
            While rdr.Read()
                _dbReturnedQty(CInt(rdr("SaleItemID"))) = CDec(rdr("TotalReturned"))
            End While
            rdr.Close()
            con.Close()
        Catch
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  COLOR TOP GRID ROWS (NEW mode only)
    '  Red    = fully returned
    '  Orange = partially returned
    '  White  = not yet returned
    ' ══════════════════════════════════════════════
    Private Sub ApplyReturnRowColors()
        For Each dgvRow As DataGridViewRow In dgvInvoiceItems.Rows
            If dgvRow.Index >= invoiceTable.Rows.Count Then Continue For

            Dim dr As DataRow = invoiceTable.Rows(dgvRow.Index)
            Dim siID As Integer = CInt(dr("SaleItemID"))
            Dim origQty As Decimal = CDec(dr("Quantity"))
            Dim remaining As Decimal = GetRemainingQty(siID, origQty)

            If remaining <= 0 Then
                dgvRow.DefaultCellStyle.BackColor = Color.FromArgb(220, 80, 80)
                dgvRow.DefaultCellStyle.ForeColor = Color.White
                dgvRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 60, 60)
                dgvRow.DefaultCellStyle.SelectionForeColor = Color.White
            ElseIf remaining < origQty Then
                dgvRow.DefaultCellStyle.BackColor = Color.FromArgb(255, 165, 0)
                dgvRow.DefaultCellStyle.ForeColor = Color.White
                dgvRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 140, 0)
                dgvRow.DefaultCellStyle.SelectionForeColor = Color.White
            Else
                dgvRow.DefaultCellStyle.BackColor = Color.White
                dgvRow.DefaultCellStyle.ForeColor = Color.Black
                dgvRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 144, 255)
                dgvRow.DefaultCellStyle.SelectionForeColor = Color.White
            End If
        Next
    End Sub

    ' ══════════════════════════════════════════════
    '  THREE-DOT BUTTON → SALES LIST → LOAD INTO TOP GRID
    ' ══════════════════════════════════════════════
    Private Sub btnBrowseInvoice_Click(sender As Object, e As EventArgs) _
        Handles btnBrowseInvoice.Click

        ' Cannot browse invoice while in view mode
        If _isViewMode Then
            MessageBox.Show("Press New first to start a new return.",
                            "View Mode", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim frm As New SalesListForm()
        frm.SelectionMode = True
        frm.ShowDialog()

        If frm.SelectedSaleID > 0 Then
            txtInvoiceNo.Text = frm.SelectedSaleID.ToString()
            LoadInvoiceIntoTopGrid(frm.SelectedSaleID)
        End If
    End Sub

    ' ══════════════════════════════════════════════
    '  SCAN INVOICE BUTTON
    ' ══════════════════════════════════════════════
    Private Sub btnScanInvoice_Click(sender As Object, e As EventArgs) _
        Handles btnScanInvoice.Click
        If _isViewMode Then Return
        txtInvoiceNo.Focus()
        txtInvoiceNo.SelectAll()
    End Sub

    ' ══════════════════════════════════════════════
    '  INVOICE NO — ENTER KEY → LOAD TOP GRID
    ' ══════════════════════════════════════════════
    Private Sub txtInvoiceNo_KeyDown(sender As Object, e As KeyEventArgs) _
        Handles txtInvoiceNo.KeyDown
        If _isViewMode Then Return
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Dim sid As Integer = 0
            If Integer.TryParse(txtInvoiceNo.Text.Trim(), sid) AndAlso sid > 0 Then
                LoadInvoiceIntoTopGrid(sid)
            Else
                MessageBox.Show("Please enter a valid Sale ID.", "Invalid",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    ' ══════════════════════════════════════════════
    '  LOAD SALE INTO TOP GRID (NEW return mode)
    ' ══════════════════════════════════════════════
    Private Sub LoadInvoiceIntoTopGrid(saleID As Integer)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim chk As New SqlCommand(
                "SELECT COUNT(1) FROM Sales WHERE SaleID=@id", con)
            chk.Parameters.AddWithValue("@id", saleID)
            If CInt(chk.ExecuteScalar()) = 0 Then
                con.Close()
                MessageBox.Show("Invoice not found!", "Not Found",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Load invoice date
            Dim cmdDate As New SqlCommand(
                "SELECT SaleDate FROM Sales WHERE SaleID=@id", con)
            cmdDate.Parameters.AddWithValue("@id", saleID)
            Dim saleDate As Object = cmdDate.ExecuteScalar()
            If saleDate IsNot Nothing AndAlso saleDate IsNot DBNull.Value Then
                dtpInvoiceDate.Value = CDate(saleDate)
            End If

            ' Load sale items
            Dim query As String = "
                SELECT
                    si.SaleItemID,
                    si.ProductID,
                    p.ProductName,
                    ISNULL(p.Barcode,   '')  AS Barcode,
                    ISNULL(p.SalesUnit, '')  AS SalesUnit,
                    si.Qty,
                    si.Rate,
                    ISNULL(si.Discount, 0)   AS Discount,
                    0                         AS VAT
                FROM SaleItems si
                INNER JOIN Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID = @id
                ORDER BY si.SaleItemID"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@id", saleID)
            Dim sda As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            sda.Fill(dt)
            con.Close()

            ' Load DB returned qtys BEFORE building grid
            LoadDbReturnedQtys(saleID)

            invoiceTable.Clear()
            For Each row As DataRow In dt.Rows
                Dim nr = invoiceTable.NewRow()
                nr("SaleItemID") = CInt(row("SaleItemID"))
                nr("ProductID") = CInt(row("ProductID"))
                nr("Product Code") = row("ProductID").ToString()
                nr("Product Name") = row("ProductName").ToString()
                nr("Barcode") = row("Barcode").ToString()
                nr("Mfg Date") = ""
                nr("Expiry Date") = ""
                nr("Quantity") = CDec(row("Qty"))
                nr("Sales Unit") = row("SalesUnit").ToString()
                nr("Sales Rate") = CDec(row("Rate"))
                nr("Discount %") = CDec(row("Discount"))
                nr("Discount") = CDec(row("Qty")) * CDec(row("Rate")) *
                                     CDec(row("Discount")) / 100
                nr("VAT") = CDec(row("VAT"))
                invoiceTable.Rows.Add(nr)
            Next

            ClearProductInfo()
            ApplyReturnRowColors()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error loading invoice: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  TOP GRID ROW CLICK → FILL PRODUCT INFO FIELDS
    ' ══════════════════════════════════════════════
    Private Sub dgvInvoiceItems_CellClick(sender As Object,
                                          e As DataGridViewCellEventArgs) _
        Handles dgvInvoiceItems.CellClick

        If e.RowIndex < 0 Then Return
        If _isViewMode Then Return  ' top grid is disabled in view mode

        Dim dr As DataRow = invoiceTable.Rows(e.RowIndex)
        Dim siID As Integer = CInt(dr("SaleItemID"))
        Dim origQty As Decimal = CDec(dr("Quantity"))
        Dim remaining As Decimal = GetRemainingQty(siID, origQty)

        If remaining <= 0 Then
            MessageBox.Show("This item has already been fully returned.",
                            "Fully Returned", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dgvInvoiceItems.ClearSelection()
            ClearProductInfo()
            Return
        End If

        txtProductCode.Text = dr("Product Code").ToString()
        txtProductName.Text = dr("Product Name").ToString()
        txtBarcode.Text = dr("Barcode").ToString()
        txtMfgDate.Text = dr("Mfg Date").ToString()
        txtExpiryDate.Text = dr("Expiry Date").ToString()
        txtQty.Text = origQty.ToString("0.##")
        txtSalesUnit.Text = dr("Sales Unit").ToString()
        txtSalesRate.Text = CDec(dr("Sales Rate")).ToString("N2")
        txtDiscountPct.Text = CDec(dr("Discount %")).ToString("N2")
        txtDiscount.Text = CDec(dr("Discount")).ToString("N2")
        txtVAT.Text = CDec(dr("VAT")).ToString("N2")
        lblMaxReturn.Text = "Max: " & remaining.ToString("0.##")

        txtReturnQty.Clear()
        txtReturnQty.Focus()
    End Sub

    ' ══════════════════════════════════════════════
    '  ADD BUTTON → ADD TO BOTTOM GRID (NEW mode only)
    ' ══════════════════════════════════════════════
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If _isViewMode Then Return

        If txtProductCode.Text = "" Then
            MessageBox.Show("Please select an item from the invoice grid first.",
                            "No Item", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim returnQty As Decimal = 0
        If Not Decimal.TryParse(txtReturnQty.Text.Trim(), returnQty) OrElse returnQty <= 0 Then
            MessageBox.Show("Please enter a valid Return Quantity.",
                            "Invalid Qty", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtReturnQty.Focus()
            Return
        End If

        If dgvInvoiceItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item from the invoice grid.",
                            "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim invRow As DataRow = invoiceTable.Rows(dgvInvoiceItems.SelectedRows(0).Index)
        Dim siID As Integer = CInt(invRow("SaleItemID"))
        Dim origQty As Decimal = CDec(invRow("Quantity"))
        Dim remaining As Decimal = GetRemainingQty(siID, origQty)

        If returnQty > remaining Then
            MessageBox.Show("Cannot return more than available!" & vbNewLine &
                            "Max returnable: " & remaining.ToString("0.##"),
                            "Exceeds Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtReturnQty.Focus()
            Return
        End If

        Dim rate As Decimal = CDec(invRow("Sales Rate"))
        Dim discPct As Decimal = CDec(invRow("Discount %"))

        Dim nr = returnTable.NewRow()
        nr("SaleItemID") = siID
        nr("ProductID") = CInt(invRow("ProductID"))
        nr("Product Code") = invRow("Product Code").ToString()
        nr("Product Name") = invRow("Product Name").ToString()
        nr("Barcode") = invRow("Barcode").ToString()
        nr("Mfg Date") = invRow("Mfg Date").ToString()
        nr("Expiry Date") = invRow("Expiry Date").ToString()
        nr("Quantity") = origQty
        nr("Return Qty") = returnQty
        nr("Sales Unit") = invRow("Sales Unit").ToString()
        nr("Sales Rate") = rate
        nr("Discount %") = discPct
        nr("Discount") = returnQty * rate * discPct / 100
        nr("VAT") = CDec(invRow("VAT"))
        returnTable.Rows.Add(nr)

        ApplyReturnRowColors()
        UpdateReturnTotals()
        ClearProductInfo()
        btnRemove.Enabled = True
    End Sub

    ' ══════════════════════════════════════════════
    '  BOTTOM GRID CLICK → ENABLE REMOVE (NEW mode)
    ' ══════════════════════════════════════════════
    Private Sub dgvReturnItems_CellClick(sender As Object,
                                         e As DataGridViewCellEventArgs) _
        Handles dgvReturnItems.CellClick
        If _isViewMode Then Return
        btnRemove.Enabled = (e.RowIndex >= 0 AndAlso returnTable.Rows.Count > 0)
    End Sub

    ' ══════════════════════════════════════════════
    '  REMOVE FROM BOTTOM GRID (NEW mode only)
    ' ══════════════════════════════════════════════
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If _isViewMode Then Return
        If dgvReturnItems.SelectedRows.Count > 0 Then
            returnTable.Rows.RemoveAt(dgvReturnItems.SelectedRows(0).Index)
            ApplyReturnRowColors()
            UpdateReturnTotals()
            btnRemove.Enabled = returnTable.Rows.Count > 0
            ClearProductInfo()
        End If
    End Sub

    ' ══════════════════════════════════════════════
    '  UPDATE TOTALS
    ' ══════════════════════════════════════════════
    Private Sub UpdateReturnTotals()
        Dim subTotal As Decimal = 0
        Dim totalVAT As Decimal = 0
        For Each row As DataRow In returnTable.Rows
            Dim rate As Decimal = CDec(row("Sales Rate"))
            Dim qty As Decimal = CDec(row("Return Qty"))
            Dim discPct As Decimal = CDec(row("Discount %"))
            subTotal += qty * rate * (1 - discPct / 100)
            totalVAT += CDec(row("VAT"))
        Next
        lblSubTotal.Text = subTotal.ToString("N2")
        lblVAT.Text = totalVAT.ToString("N2")
        lblGrandTotal.Text = (subTotal + totalVAT).ToString("N2")
    End Sub

    ' ══════════════════════════════════════════════
    '  SAVE (NEW mode only)
    ' ══════════════════════════════════════════════
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If _isViewMode Then Return

        If returnTable.Rows.Count = 0 Then
            MessageBox.Show("Please add items to return first.", "Empty",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtInvoiceNo.Text.Trim() = "" Then
            MessageBox.Show("Please enter or select an Invoice No.", "No Invoice",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim saleIDParam As Object = DBNull.Value
            Dim parsedSaleID As Integer = 0
            If Integer.TryParse(txtInvoiceNo.Text.Trim(), parsedSaleID) AndAlso
               parsedSaleID > 0 Then
                saleIDParam = parsedSaleID
            End If

            ' Insert return header
            Dim cmdH As New SqlCommand("
                INSERT INTO SalesReturns (ReturnNo, ReturnDate, SaleID, InvoiceNo)
                OUTPUT INSERTED.ReturnID
                VALUES (@rno, @rdate, @sid, @inv)", con)
            cmdH.Parameters.AddWithValue("@rno", txtReturnNo.Text)
            cmdH.Parameters.AddWithValue("@rdate", dtpDate.Value)
            cmdH.Parameters.AddWithValue("@sid", saleIDParam)
            cmdH.Parameters.AddWithValue("@inv", txtInvoiceNo.Text)
            Dim newReturnID As Integer = CInt(cmdH.ExecuteScalar())

            ' Insert line items + update stock
            For Each row As DataRow In returnTable.Rows
                Dim rate As Decimal = CDec(row("Sales Rate"))
                Dim rqty As Decimal = CDec(row("Return Qty"))
                Dim discPct As Decimal = CDec(row("Discount %"))
                Dim total As Decimal = rqty * rate * (1 - discPct / 100)

                Dim cmdI As New SqlCommand("
                    INSERT INTO SalesReturnItems
                        (ReturnID, SaleItemID, ProductID, ProductName, Barcode,
                         Qty, ReturnQty, SalesRate, DiscountPct, Total)
                    VALUES
                        (@rid,@siid,@pid,@pname,@bc,
                         @qty,@rqty,@rate,@disc,@total)", con)
                cmdI.Parameters.AddWithValue("@rid", newReturnID)
                cmdI.Parameters.AddWithValue("@siid", CInt(row("SaleItemID")))
                cmdI.Parameters.AddWithValue("@pid", CInt(row("ProductID")))
                cmdI.Parameters.AddWithValue("@pname", row("Product Name").ToString())
                cmdI.Parameters.AddWithValue("@bc", row("Barcode").ToString())
                cmdI.Parameters.AddWithValue("@qty", CDec(row("Quantity")))
                cmdI.Parameters.AddWithValue("@rqty", rqty)
                cmdI.Parameters.AddWithValue("@rate", rate)
                cmdI.Parameters.AddWithValue("@disc", discPct)
                cmdI.Parameters.AddWithValue("@total", total)
                cmdI.ExecuteNonQuery()

                ' INCREASE stock — product returned to store
                Dim cmdStock As New SqlCommand("
                    INSERT INTO StockAdjustments
                        (ProductID, AdjQty, Reason, AdjDate)
                    VALUES (@pid, @adj, @reason, GETDATE())", con)
                cmdStock.Parameters.AddWithValue("@pid", CInt(row("ProductID")))
                cmdStock.Parameters.AddWithValue("@adj", rqty)
                cmdStock.Parameters.AddWithValue("@reason",
                    "Sales Return - " & txtReturnNo.Text)
                cmdStock.ExecuteNonQuery()
            Next

            con.Close()

            MessageBox.Show("Sales Return saved!" & vbNewLine &
                            "Return No: " & txtReturnNo.Text,
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearAll()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  DELETE — only works when a past record is loaded (VIEW mode)
    '  Removes the return record AND reverses stock (reduces it back)
    ' ══════════════════════════════════════════════
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _loadedReturnID = 0 Then
            MessageBox.Show("No return record loaded to delete.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Delete Return No: " & txtReturnNo.Text & "?" & vbNewLine &
                           "This will REDUCE stock back (reverse the return).",
                           "Confirm Delete", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.No Then Return

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Get all return items so we can reverse stock
            Dim sda As New SqlDataAdapter(New SqlCommand(
                "SELECT ProductID, ReturnQty FROM SalesReturnItems WHERE ReturnID=@id",
                con))
            sda.SelectCommand.Parameters.AddWithValue("@id", _loadedReturnID)
            Dim dt As New DataTable
            sda.Fill(dt)

            ' REDUCE stock — reverse the return
            For Each row As DataRow In dt.Rows
                Dim cmdStock As New SqlCommand("
                    INSERT INTO StockAdjustments
                        (ProductID, AdjQty, Reason, AdjDate)
                    VALUES (@pid, @adj, @reason, GETDATE())", con)
                cmdStock.Parameters.AddWithValue("@pid",
                    CInt(row("ProductID")))
                cmdStock.Parameters.AddWithValue("@adj",
                    -CDec(row("ReturnQty")))   ' NEGATIVE = reduce stock
                cmdStock.Parameters.AddWithValue("@reason",
                    "Return Deleted - " & txtReturnNo.Text)
                cmdStock.ExecuteNonQuery()
            Next

            ' Delete items then header
            Dim cmdDI As New SqlCommand(
                "DELETE FROM SalesReturnItems WHERE ReturnID=@id", con)
            cmdDI.Parameters.AddWithValue("@id", _loadedReturnID)
            cmdDI.ExecuteNonQuery()

            Dim cmdDH As New SqlCommand(
                "DELETE FROM SalesReturns WHERE ReturnID=@id", con)
            cmdDH.Parameters.AddWithValue("@id", _loadedReturnID)
            cmdDH.ExecuteNonQuery()

            con.Close()

            MessageBox.Show("Return deleted. Stock has been reduced back.",
                            "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearAll()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error deleting: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  NEW BUTTON
    ' ══════════════════════════════════════════════
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearAll()
    End Sub

    Private Sub ClearAll()
        _loadedReturnID = 0
        _isViewMode = False
        _dbReturnedQty.Clear()
        GenerateReturnNo()
        dtpDate.Value = DateTime.Today
        txtInvoiceNo.Text = ""
        dtpInvoiceDate.Value = DateTime.Today
        invoiceTable.Clear()
        returnTable.Clear()
        ClearProductInfo()
        UpdateReturnTotals()
        btnRemove.Enabled = False
        btnDelete.Enabled = False
        txtInvoiceNo.Focus()
    End Sub

    Private Sub ClearProductInfo()
        txtProductCode.Text = ""
        txtProductName.Text = ""
        txtBarcode.Text = ""
        txtMfgDate.Text = ""
        txtExpiryDate.Text = ""
        txtQty.Text = ""
        txtSalesUnit.Text = ""
        txtSalesRate.Text = ""
        txtDiscountPct.Text = ""
        txtDiscount.Text = ""
        txtVAT.Text = ""
        txtReturnQty.Text = ""
        lblMaxReturn.Text = "Max: -"
    End Sub

    ' ══════════════════════════════════════════════
    '  GET DATA BUTTON → OPEN RECORDS FORM
    '  Row click there returns a ReturnID
    '  → Load ONLY into bottom grid (view mode)
    '  → Top grid stays EMPTY
    ' ══════════════════════════════════════════════
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim frm As New SalesReturnRecordsForm()
        frm.ShowDialog()

        If frm.SelectedReturnID > 0 Then
            LoadReturnRecordIntoBottomGridOnly(frm.SelectedReturnID)
        End If
    End Sub

    ' ══════════════════════════════════════════════
    '  LOAD PAST RETURN → BOTTOM GRID ONLY
    '  Top grid stays clear.
    '  VIEW MODE is set so Add/Remove/Save are all blocked.
    '  Only Delete button is enabled.
    ' ══════════════════════════════════════════════
    Private Sub LoadReturnRecordIntoBottomGridOnly(returnID As Integer)
        _loadedReturnID = returnID
        _isViewMode = True

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Load return header info
            Dim cmdH As New SqlCommand("
                SELECT ReturnNo, ReturnDate, InvoiceNo
                FROM SalesReturns WHERE ReturnID=@id", con)
            cmdH.Parameters.AddWithValue("@id", returnID)
            Dim rdr = cmdH.ExecuteReader()
            If rdr.Read() Then
                txtReturnNo.Text = rdr("ReturnNo").ToString()
                dtpDate.Value = CDate(rdr("ReturnDate"))
                txtInvoiceNo.Text = rdr("InvoiceNo").ToString()
            End If
            rdr.Close()

            ' Load return line items into BOTTOM GRID ONLY
            Dim cmdI As New SqlCommand("
                SELECT SaleItemID, ProductID, ProductName, Barcode,
                       Qty, ReturnQty, SalesRate, DiscountPct, Total
                FROM SalesReturnItems
                WHERE ReturnID = @id
                ORDER BY ReturnItemID", con)
            cmdI.Parameters.AddWithValue("@id", returnID)
            Dim sda As New SqlDataAdapter(cmdI)
            Dim dt As New DataTable
            sda.Fill(dt)
            con.Close()

            ' Clear top grid — not needed for view mode
            invoiceTable.Clear()

            ' Fill bottom grid
            returnTable.Clear()
            For Each row As DataRow In dt.Rows
                Dim nr = returnTable.NewRow()
                nr("SaleItemID") = CInt(row("SaleItemID"))
                nr("ProductID") = CInt(row("ProductID"))
                nr("Product Code") = row("ProductID").ToString()
                nr("Product Name") = row("ProductName").ToString()
                nr("Barcode") = row("Barcode").ToString()
                nr("Mfg Date") = ""
                nr("Expiry Date") = ""
                nr("Quantity") = CDec(row("Qty"))
                nr("Return Qty") = CDec(row("ReturnQty"))
                nr("Sales Unit") = ""
                nr("Sales Rate") = CDec(row("SalesRate"))
                nr("Discount %") = CDec(row("DiscountPct"))
                nr("Discount") = CDec(row("Qty")) * CDec(row("SalesRate")) *
                                     CDec(row("DiscountPct")) / 100
                nr("VAT") = 0
                returnTable.Rows.Add(nr)
            Next

            UpdateReturnTotals()

            ' VIEW MODE — only Delete is active
            btnDelete.Enabled = True
            btnRemove.Enabled = False
            ClearProductInfo()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error loading return record: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════
    '  PRINT A4
    ' ══════════════════════════════════════════════
    Private Sub btnPrintA4_Click(sender As Object, e As EventArgs) Handles btnPrintA4.Click
        If returnTable.Rows.Count = 0 Then
            MessageBox.Show("Nothing to print.", "Empty",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        pdReturn.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
        pdReturn.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
        ppdReturn.Document = pdReturn
        ppdReturn.ShowDialog()
    End Sub

    Private Sub pdReturn_PrintPage(sender As Object, e As PrintPageEventArgs) _
        Handles pdReturn.PrintPage

        Dim g = e.Graphics
        Dim titleFont As New Font("Arial", 14, FontStyle.Bold)
        Dim headerFont As New Font("Arial", 9, FontStyle.Bold)
        Dim bodyFont As New Font("Arial", 9)
        Dim left As Integer = e.MarginBounds.Left
        Dim right As Integer = e.MarginBounds.Right
        Dim pageW As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top

        Dim title As String = "SALES RETURN"
        Dim titleW As SizeF = g.MeasureString(title, titleFont)
        g.DrawString(title, titleFont, Brushes.Black,
                     left + (pageW - titleW.Width) / 2, y)
        y += 30

        g.DrawString("Return No  : " & txtReturnNo.Text,
                     bodyFont, Brushes.Black, left, y)
        g.DrawString("Date       : " & dtpDate.Value.ToString("yyyy-MM-dd"),
                     bodyFont, Brushes.Black, left + 300, y)
        y += 20
        g.DrawString("Invoice No : " & txtInvoiceNo.Text,
                     bodyFont, Brushes.Black, left, y)
        y += 30

        Dim c1 = left, c2 = left + 180, c3 = left + 310,
            c4 = left + 370, c5 = left + 445, c6 = left + 530

        g.DrawString("Product", headerFont, Brushes.Black, c1, y)
        g.DrawString("Barcode", headerFont, Brushes.Black, c2, y)
        g.DrawString("Qty", headerFont, Brushes.Black, c3, y)
        g.DrawString("Ret.Qty", headerFont, Brushes.Black, c4, y)
        g.DrawString("Rate", headerFont, Brushes.Black, c5, y)
        g.DrawString("Total", headerFont, Brushes.Black, c6, y)
        y += 18
        g.DrawLine(Pens.Black, left, y, right, y)
        y += 8

        Dim grandTotal As Decimal = 0
        For Each row As DataRow In returnTable.Rows
            Dim rate As Decimal = CDec(row("Sales Rate"))
            Dim rqty As Decimal = CDec(row("Return Qty"))
            Dim discPct As Decimal = CDec(row("Discount %"))
            Dim lineTotal As Decimal = rqty * rate * (1 - discPct / 100)
            grandTotal += lineTotal

            g.DrawString(row("Product Name").ToString(),
                         bodyFont, Brushes.Black, c1, y)
            g.DrawString(row("Barcode").ToString(),
                         bodyFont, Brushes.Black, c2, y)
            g.DrawString(CDec(row("Quantity")).ToString("0.##"),
                         bodyFont, Brushes.Black, c3, y)
            g.DrawString(rqty.ToString("0.##"),
                         bodyFont, Brushes.Black, c4, y)
            g.DrawString(rate.ToString("N2"),
                         bodyFont, Brushes.Black, c5, y)
            g.DrawString(lineTotal.ToString("N2"),
                         bodyFont, Brushes.Black, c6, y)
            y += 20

            If y > e.MarginBounds.Bottom - 80 Then
                e.HasMorePages = True
                Return
            End If
        Next

        y += 8
        g.DrawLine(Pens.Black, left, y, right, y)
        y += 15
        g.DrawString("Grand Total: " & grandTotal.ToString("N2"),
                     headerFont, Brushes.Black, c5, y)
    End Sub

End Class