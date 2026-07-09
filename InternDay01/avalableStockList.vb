Imports System.Data.SqlClient

Public Class avalableStockList

    ' ─────────────────────────────────────────────
    '  SELECTED PRODUCT ID (set on row click)
    ' ─────────────────────────────────────────────
    Private selectedProductID As Integer = 0

    ' ─────────────────────────────────────────────
    '  CALCULATE TOTALS
    '  Uses the live RetailCost value from the grid
    '  (which reflects any in-session updates)
    ' ─────────────────────────────────────────────
    Private Sub CalculateTotals()
        Dim totalQty As Integer = 0
        Dim totalSaleValue As Decimal = 0
        Dim totalCostValue As Decimal = 0
        Dim totalProfit As Decimal = 0

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.Cells("AvailableQty").Value IsNot Nothing Then
                Dim qty As Integer = Convert.ToInt32(row.Cells("AvailableQty").Value)
                Dim retail As Decimal = 0
                Dim cost As Decimal = 0

                If Not IsDBNull(row.Cells("RetailCost").Value) Then
                    retail = Convert.ToDecimal(row.Cells("RetailCost").Value)
                End If
                If Not IsDBNull(row.Cells("PurchaseCost").Value) Then
                    cost = Convert.ToDecimal(row.Cells("PurchaseCost").Value)
                End If

                totalQty += qty
                totalSaleValue += qty * retail
                totalCostValue += qty * cost
            End If
        Next

        totalProfit = totalSaleValue - totalCostValue
        txtTotalQty.Text = totalQty.ToString()
        txtSaleValue.Text = totalSaleValue.ToString("0.00")
        txtCostValue.Text = totalCostValue.ToString("0.00")
        txtProfit.Text = totalProfit.ToString("0.00")
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD STOCK — subquery style + StockAdjustments
    ' ─────────────────────────────────────────────
    Public Sub LoadStock(Optional name As String = "",
                         Optional barcode As String = "",
                         Optional category As String = "",
                         Optional supplier As String = "")
        Try
            con.Open()

            Dim query As String = "
SELECT
    p.ProductID,
    p.ProductName,
    p.Category,
    p.Barcode,
    p.RetailCost,
    p.PurchaseCost,
    p.SalesUnit,
    (
        SELECT TOP 1 s2.SupplierName
        FROM PurchaseItems pi2
        INNER JOIN Purchases pu2 ON pi2.PurchaseID = pu2.PurchaseID
        INNER JOIN Suppliers s2  ON pu2.SupplierID = s2.SupplierID
        WHERE pi2.ProductID = p.ProductID
        ORDER BY pu2.PurchaseID DESC
    ) AS SupplierName,
    (
        SELECT ISNULL(SUM(pi3.Quantity), 0)
        FROM PurchaseItems pi3
        WHERE pi3.ProductID = p.ProductID
    )
    -
    (
        SELECT ISNULL(SUM(pri.Qty), 0)
        FROM PurchaseReturnItems pri
        WHERE pri.ProductID = p.ProductID
    )
    +
    (
        SELECT ISNULL(SUM(sa.AdjQty), 0)
        FROM StockAdjustments sa
        WHERE sa.ProductID = p.ProductID
    ) AS AvailableQty
FROM Products p
WHERE EXISTS (
    SELECT 1 FROM PurchaseItems pi4 WHERE pi4.ProductID = p.ProductID
)"

            If name <> "" Then
                query &= " AND p.ProductName LIKE '%" & name & "%'"
            End If
            If barcode <> "" Then
                query &= " AND p.Barcode LIKE '%" & barcode & "%'"
            End If
            If category <> "" Then
                query &= " AND p.Category LIKE '%" & category & "%'"
            End If
            If supplier <> "" Then
                query &= " AND (
                    SELECT TOP 1 s3.SupplierName
                    FROM PurchaseItems pi5
                    INNER JOIN Purchases pu5 ON pi5.PurchaseID = pu5.PurchaseID
                    INNER JOIN Suppliers s3  ON pu5.SupplierID = s3.SupplierID
                    WHERE pi5.ProductID = p.ProductID
                    ORDER BY pu5.PurchaseID DESC
                ) = '" & supplier & "'"
            End If

            Dim cmd As New SqlCommand(query, con)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt
            con.Close()

            ' Hide ProductID — needed for update but not shown to user
            If DataGridView1.Columns.Contains("ProductID") Then
                DataGridView1.Columns("ProductID").Visible = False
            End If

            CalculateTotals()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  GRID ROW CLICK
    '  → fills edit fields (no ProductCode)
    '  → auto-selects the supplier in cmbSupplier
    ' ─────────────────────────────────────────────
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        ' Store ProductID for the update operation
        If row.Cells("ProductID").Value IsNot Nothing AndAlso
           Not IsDBNull(row.Cells("ProductID").Value) Then
            selectedProductID = Convert.ToInt32(row.Cells("ProductID").Value)
        End If

        ' Fill the read-only info fields (no ProductCode)
        txtEditProductName.Text = row.Cells("ProductName").Value?.ToString()

        Dim supplierName As String = If(row.Cells("SupplierName").Value IsNot Nothing,
                                        row.Cells("SupplierName").Value.ToString(), "")
        txtEditSupplier.Text = supplierName

        ' Auto-select this supplier in the search combobox
        If supplierName <> "" Then
            Dim idx As Integer = cmbSupplier.FindStringExact(supplierName)
            If idx >= 0 Then
                cmbSupplier.SelectedIndex = idx
            End If
        End If

        txtEditCurrentQty.Text = row.Cells("AvailableQty").Value?.ToString()

        ' Load current retail cost
        If Not IsDBNull(row.Cells("RetailCost").Value) Then
            txtEditCurrentRetailCost.Text = Convert.ToDecimal(row.Cells("RetailCost").Value).ToString("0.00")
        Else
            txtEditCurrentRetailCost.Text = "0.00"
        End If

        ' Clear input fields ready for user entry
        txtEditNewQty.Clear()
        txtEditNewRetailCost.Clear()
        txtEditReason.Clear()
        txtEditNewQty.Focus()
    End Sub

    ' ─────────────────────────────────────────────
    '  UPDATE BUTTON
    '  1. Calculates qty difference → inserts StockAdjustment
    '  2. If retail cost changed → updates Products.RetailCost
    '     and stores NewRetailCost in StockAdjustments
    '  3. Reloads grid → recalculates totals
    ' ─────────────────────────────────────────────
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        ' ── Validation ──────────────────────────────────────────────────
        If selectedProductID = 0 Then
            MessageBox.Show("Please click a row in the grid first to select a product.",
                            "No Product Selected",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtEditNewQty.Text.Trim() = "" OrElse Not IsNumeric(txtEditNewQty.Text.Trim()) Then
            MessageBox.Show("Please enter a valid new quantity.",
                            "Invalid Quantity",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim currentQty As Integer = Convert.ToInt32(txtEditCurrentQty.Text)
        Dim newQty As Integer = Convert.ToInt32(txtEditNewQty.Text.Trim())

        If newQty < 0 Then
            MessageBox.Show("Quantity cannot be negative.",
                            "Invalid Quantity",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        '--------------------------------------------------------------------------------------------------




        ' ── Retail cost handling ─────────────────────────────────────────
        Dim currentRetail As Decimal = Convert.ToDecimal(txtEditCurrentRetailCost.Text)
        Dim newRetail As Decimal = currentRetail        ' default: no change
        Dim retailChanged As Boolean = False

        If txtEditNewRetailCost.Text.Trim() <> "" Then
            If Not IsNumeric(txtEditNewRetailCost.Text.Trim()) Then
                MessageBox.Show("Please enter a valid new retail cost.",
                                "Invalid Retail Cost",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            newRetail = Convert.ToDecimal(txtEditNewRetailCost.Text.Trim())
            If newRetail < 0 Then
                MessageBox.Show("Retail cost cannot be negative.",
                                "Invalid Retail Cost",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If newRetail <> currentRetail Then
                retailChanged = True
            End If
        End If

        ' adjQty: positive = added, negative = reduced
        Dim adjQty As Integer = newQty - currentQty

        ' Require at least a qty change OR a retail cost change
        If adjQty = 0 AndAlso Not retailChanged Then
            MessageBox.Show("New quantity and retail cost are the same as current values. No update needed.",
                            "No Change",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim reason As String = txtEditReason.Text.Trim()
        If reason = "" Then reason = "Manual stock adjustment"

        ' ── Save to DB ───────────────────────────────────────────────────
        Try
            con.Open()

            ' 1. Insert StockAdjustment row
            '    NewRetailCost is stored only when it actually changed;
            '    otherwise NULL so reports can detect "no price change".

            ' 🔴 ALWAYS get real old cost from DB
            Dim oldRetailFromDB As Decimal

            Dim cmdGet As New SqlCommand("SELECT RetailCost FROM Products WHERE ProductID=@pid", con)
            cmdGet.Parameters.AddWithValue("@pid", selectedProductID)

            oldRetailFromDB = Convert.ToDecimal(cmdGet.ExecuteScalar())



            Dim insertSql As String =
    "INSERT INTO StockAdjustments 
    (ProductID, AdjQty, Reason, AdjDate, OldRetailCost, NewRetailCost)
     VALUES (@pid, @adj, @reason, GETDATE(), @oldRetail, @newRetail)"

            Dim cmd As New SqlCommand(insertSql, con)
            cmd.Parameters.AddWithValue("@pid", selectedProductID)
            cmd.Parameters.AddWithValue("@adj", adjQty)
            cmd.Parameters.AddWithValue("@reason", reason)
            cmd.Parameters.AddWithValue("@oldRetail", oldRetailFromDB)

            If retailChanged Then
                cmd.Parameters.AddWithValue("@newRetail", newRetail)
            Else
                cmd.Parameters.AddWithValue("@newRetail", DBNull.Value)
            End If

            cmd.ExecuteNonQuery()

            ' 2. If retail cost changed, update Products table
            If retailChanged Then
                Dim updateRetail As New SqlCommand(
                    "UPDATE Products SET RetailCost = @newRetail WHERE ProductID = @pid", con)
                updateRetail.Parameters.AddWithValue("@newRetail", newRetail)
                updateRetail.Parameters.AddWithValue("@pid", selectedProductID)
                updateRetail.ExecuteNonQuery()
            End If

            con.Close()

            ' ── Success message ──────────────────────────────────────────
            Dim changeText As String = If(adjQty > 0,
                                          "+" & adjQty & " (stock added)",
                                          If(adjQty < 0,
                                             adjQty.ToString() & " (stock reduced)",
                                             "No qty change"))

            Dim retailMsg As String = If(retailChanged,
                                         Environment.NewLine &
                                         "Old Retail : " & currentRetail.ToString("0.00") &
                                         Environment.NewLine &
                                         "New Retail : " & newRetail.ToString("0.00"),
                                         "")

            MessageBox.Show("Stock updated successfully!" &
                            Environment.NewLine & Environment.NewLine &
                            "Product  : " & txtEditProductName.Text &
                            Environment.NewLine &
                            "Previous Qty : " & currentQty &
                            Environment.NewLine &
                            "New Qty      : " & newQty &
                            Environment.NewLine &
                            "Change       : " & changeText &
                            retailMsg,
                            "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' ── Clear edit panel ─────────────────────────────────────────
            ClearEditFields()

            ' ── Reload grid so totals refresh with new retail cost ────────
            LoadStock(txtProductName.Text, txtBarcode.Text,
                      cmbCategory.Text, cmbSupplier.Text)

        Catch ex As Exception
            MessageBox.Show("Error saving adjustment: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  CLEAR EDIT FIELDS HELPER
    ' ─────────────────────────────────────────────
    Private Sub ClearEditFields()
        txtEditProductName.Text = ""
        txtEditSupplier.Text = ""
        txtEditCurrentQty.Text = ""
        txtEditNewQty.Text = ""
        txtEditCurrentRetailCost.Text = ""
        txtEditNewRetailCost.Text = ""
        txtEditReason.Text = ""
        selectedProductID = 0
    End Sub

    ' ─────────────────────────────────────────────
    '  RESET BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtProductName.Clear()
        txtBarcode.Clear()
        cmbCategory.SelectedIndex = -1
        cmbSupplier.SelectedIndex = -1
        DataGridView1.DataSource = Nothing
        DataGridView1.Rows.Clear()
        txtTotalQty.Text = ""
        txtSaleValue.Text = ""
        txtCostValue.Text = ""
        txtProfit.Text = ""
        ClearEditFields()
    End Sub

    ' ─────────────────────────────────────────────
    '  SHOW ALL
    ' ─────────────────────────────────────────────
    Private Sub btnShowAll_Click(sender As Object, e As EventArgs) Handles btnShowAll.Click
        LoadStock()
    End Sub

    ' ─────────────────────────────────────────────
    '  AUTO SEARCH HANDLERS
    ' ─────────────────────────────────────────────
    Private Sub txtProductName_TextChanged(sender As Object, e As EventArgs) Handles txtProductName.TextChanged
        LoadStock(txtProductName.Text, txtBarcode.Text, cmbCategory.Text)
    End Sub

    Private Sub txtBarcode_TextChanged(sender As Object, e As EventArgs) Handles txtBarcode.TextChanged
        LoadStock(txtProductName.Text, txtBarcode.Text, cmbCategory.Text)
    End Sub

    Private Sub cmbCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCategory.SelectedIndexChanged
        LoadStock(txtProductName.Text, txtBarcode.Text, cmbCategory.Text)
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        LoadStock(txtProductName.Text, txtBarcode.Text,
                  cmbCategory.Text, cmbSupplier.Text)
    End Sub

    ' ─────────────────────────────────────────────
    '  GET DATA BUTTON — opens the Updates log form
    ' ─────────────────────────────────────────────
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim frm As New AvailableStockListUpdates()
        frm.ShowDialog()
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD SUPPLIERS
    ' ─────────────────────────────────────────────
    Private Sub LoadSuppliers()
        Try
            con.Open()
            Dim cmd As New SqlCommand("SELECT SupplierName FROM Suppliers ORDER BY SupplierName", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            cmbSupplier.Items.Clear()
            While dr.Read()
                If Not IsDBNull(dr("SupplierName")) Then
                    cmbSupplier.Items.Add(dr("SupplierName").ToString())
                End If
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD CATEGORIES
    ' ─────────────────────────────────────────────
    Private Sub LoadCategories()
        Try
            con.Open()
            Dim cmd As New SqlCommand("SELECT DISTINCT Category FROM Products ORDER BY Category", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            cmbCategory.Items.Clear()
            While dr.Read()
                If Not IsDBNull(dr("Category")) Then
                    cmbCategory.Items.Add(dr("Category").ToString())
                End If
            End While
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  FORM LOAD
    ' ─────────────────────────────────────────────
    Private Sub avalableStockList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
        LoadCategories()
    End Sub

    ' ─────────────────────────────────────────────
    '  PRINT PAGE
    ' ─────────────────────────────────────────────
    Private Sub pdStock_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles pdStock.PrintPage
        Dim g = e.Graphics
        Dim titleFont As New Font("Arial", 16, FontStyle.Bold)
        Dim headerFont As New Font("Arial", 10, FontStyle.Bold)
        Dim bodyFont As New Font("Arial", 10)
        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim rightMargin As Integer = e.MarginBounds.Right
        Dim pageWidth As Integer = e.MarginBounds.Width
        Dim y As Integer = e.MarginBounds.Top

        g.DrawString("My Shop Name", titleFont, Brushes.Black,
                     leftMargin + (pageWidth / 2) - 100, y)
        y += 30
        g.DrawString("Available Stock Report", headerFont, Brushes.Black,
                     leftMargin + (pageWidth / 2) - 90, y)
        y += 25
        g.DrawString("Date: " & DateTime.Now.ToString("yyyy-MM-dd"),
                     bodyFont, Brushes.Black, leftMargin, y)
        y += 30

        Dim colProduct As Integer = leftMargin
        Dim colSupplier As Integer = leftMargin + 200
        Dim colQty As Integer = leftMargin + 400
        Dim colCost As Integer = leftMargin + 500
        Dim colRetail As Integer = leftMargin + 620

        g.DrawString("Product", headerFont, Brushes.Black, colProduct, y)
        g.DrawString("Supplier", headerFont, Brushes.Black, colSupplier, y)
        g.DrawString("Qty", headerFont, Brushes.Black, colQty, y)
        g.DrawString("Cost", headerFont, Brushes.Black, colCost, y)
        g.DrawString("Retail", headerFont, Brushes.Black, colRetail, y)
        y += 20
        g.DrawLine(Pens.Black, leftMargin, y, rightMargin, y)
        y += 10

        Dim totalQty As Integer = 0
        Dim totalCost As Decimal = 0
        Dim totalSale As Decimal = 0

        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow Then
                Dim product As String = row.Cells("ProductName").Value.ToString()
                Dim supplierVal As String = If(row.Cells("SupplierName").Value IsNot Nothing,
                                               row.Cells("SupplierName").Value.ToString(), "")
                Dim qty As Integer = Convert.ToInt32(row.Cells("AvailableQty").Value)
                Dim cost As Decimal = 0
                Dim retail As Decimal = 0

                If Not IsDBNull(row.Cells("PurchaseCost").Value) Then
                    cost = Convert.ToDecimal(row.Cells("PurchaseCost").Value)
                End If
                If Not IsDBNull(row.Cells("RetailCost").Value) Then
                    retail = Convert.ToDecimal(row.Cells("RetailCost").Value)
                End If

                g.DrawString(product, bodyFont, Brushes.Black, colProduct, y)
                g.DrawString(supplierVal, bodyFont, Brushes.Black, colSupplier, y)
                g.DrawString(qty.ToString(), bodyFont, Brushes.Black, colQty, y)
                g.DrawString(cost.ToString("0.00"), bodyFont, Brushes.Black, colCost, y)
                g.DrawString(retail.ToString("0.00"), bodyFont, Brushes.Black, colRetail, y)
                y += 20

                totalQty += qty
                totalCost += qty * cost
                totalSale += qty * retail

                If y > e.MarginBounds.Bottom - 100 Then
                    e.HasMorePages = True
                    Return
                End If
            End If
        Next

        y += 10
        g.DrawLine(Pens.Black, leftMargin, y, rightMargin, y)
        y += 20
        g.DrawString("Total Qty: " & totalQty, headerFont, Brushes.Black, leftMargin, y)
        y += 20
        g.DrawString("Total Cost: " & totalCost.ToString("0.00"), headerFont, Brushes.Black, leftMargin, y)
        y += 20
        g.DrawString("Total Sale: " & totalSale.ToString("0.00"), headerFont, Brushes.Black, leftMargin, y)
        y += 20
        g.DrawString("Profit: " & (totalSale - totalCost).ToString("0.00"), headerFont, Brushes.Black, leftMargin, y)
    End Sub

    Private Sub btnPrintStockA4_Click(sender As Object, e As EventArgs) Handles btnPrintStockA4.Click
        pdStock.DefaultPageSettings.PaperSize = New Printing.PaperSize("A4", 827, 1169)
        pdStock.DefaultPageSettings.Margins = New Printing.Margins(50, 50, 50, 50)
        ppdStock.Document = pdStock
        ppdStock.ShowDialog()
    End Sub

End Class