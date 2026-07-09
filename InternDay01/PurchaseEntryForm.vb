Imports System.Data.SqlClient

Public Class PurchaseEntryForm
    Private dtCart As New DataTable()
    Private SelectedProductID As Integer
    Public SelectedPurchaseID As Integer
    Private SelectedItemID As Integer
    Private selectedRowIndex As Integer = -1
    Private isViewingFromDB As Boolean = False

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New SupplierForm
        If f.ShowDialog() = DialogResult.OK Then
            txtSupplierID.Text = f.SelectedSupplierID
            txtSupplierName.Text = f.SelectedSupplierName
            txtAddress.Text = f.SelectedAddress
            txtContactNo.Text = f.SelectedPhone
            txtEmail.Text = f.SelectedEmail
            txtBalance.Text = GetSupplierBalance(f.SelectedSupplierID).ToString("N2")
        End If
    End Sub

    Private Sub txtProductName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtProductName.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim f As New ProductListForm
            f.txtSearchName.Text = txtProductName.Text
            If f.ShowDialog() = DialogResult.OK Then
                txtProductName.Text = f.SelectedRow.Cells("ProductName").Value.ToString()
                txtPurchasePrice.Text = f.SelectedRow.Cells("PurchaseCost").Value.ToString()
                txtRetailPrice.Text = f.SelectedRow.Cells("RetailCost").Value.ToString()
                SelectedProductID = f.SelectedProductID
            End If
        End If
    End Sub

    Dim form1 As New Form1
    Private Sub btnaddNewProduct_Click(sender As Object, e As EventArgs) Handles btnaddNewProduct.Click
        form1.ShowDialog()
    End Sub

    '=============================================
    ' SAVE - saves to Purchases + PurchaseItems
    '=============================================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtSupplierID.Text = "" Then
            MessageBox.Show("Please select a supplier!")
            Exit Sub
        End If

        If txtInvoiceNo.Text = "" Then
            MessageBox.Show("Please enter Invoice Number!")
            Exit Sub
        End If

        If dtCart.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one product!")
            Exit Sub
        End If

        Try
            con.Open()
            Dim purchaseID As Integer
            Dim totalAmount As Double = Convert.ToDouble(txtTotalAmount.Text.Replace(",", ""))

            If SelectedPurchaseID = 0 Then
                ' NEW PURCHASE
                Dim purchaseQuery As String = "
                INSERT INTO Purchases (SupplierID, InvoiceNo, InvoiceDate, TotalAmount) 
                OUTPUT INSERTED.PurchaseID 
                VALUES (@sid, @invno, @invdate, @total)"

                Dim cmdPurchase As New SqlCommand(purchaseQuery, con)
                cmdPurchase.Parameters.AddWithValue("@sid", txtSupplierID.Text)
                cmdPurchase.Parameters.AddWithValue("@invno", txtInvoiceNo.Text)
                cmdPurchase.Parameters.AddWithValue("@invdate", dtpInvoiceDate.Value.ToString("yyyy-MM-dd"))
                cmdPurchase.Parameters.AddWithValue("@total", totalAmount)
                purchaseID = cmdPurchase.ExecuteScalar()

            Else
                ' EXISTING PURCHASE - update header info too
                purchaseID = SelectedPurchaseID

                Dim deleteQuery As String = "DELETE FROM PurchaseItems WHERE PurchaseID=@pid"
                Dim cmdDelete As New SqlCommand(deleteQuery, con)
                cmdDelete.Parameters.AddWithValue("@pid", purchaseID)
                cmdDelete.ExecuteNonQuery()

                Dim updateQuery As String = "
                UPDATE Purchases 
                SET InvoiceNo=@invno, InvoiceDate=@invdate, TotalAmount=@total 
                WHERE PurchaseID=@pid"
                Dim cmdUpdate As New SqlCommand(updateQuery, con)
                cmdUpdate.Parameters.AddWithValue("@invno", txtInvoiceNo.Text)
                cmdUpdate.Parameters.AddWithValue("@invdate", dtpInvoiceDate.Value.ToString("yyyy-MM-dd"))
                cmdUpdate.Parameters.AddWithValue("@total", totalAmount)
                cmdUpdate.Parameters.AddWithValue("@pid", purchaseID)
                cmdUpdate.ExecuteNonQuery()
            End If

            ' INSERT ALL ITEMS
            For Each row As DataRow In dtCart.Rows
                Dim qty As Double = Convert.ToDouble(row("Quantity"))
                Dim price As Double = Convert.ToDouble(row("Price"))
                Dim rowTotal As Double = qty * price

                Dim itemQuery As String = "
                INSERT INTO PurchaseItems (PurchaseID, ProductID, Quantity, Price, Total, BarcodeQty, StorageType) 
                VALUES (@pid, @product, @qty, @price, @total, @barcode, @storage)"

                Dim cmdItem As New SqlCommand(itemQuery, con)
                cmdItem.Parameters.AddWithValue("@pid", purchaseID)
                cmdItem.Parameters.AddWithValue("@product", row("ProductID"))
                cmdItem.Parameters.AddWithValue("@qty", qty)
                cmdItem.Parameters.AddWithValue("@price", price)
                cmdItem.Parameters.AddWithValue("@total", rowTotal)
                cmdItem.Parameters.AddWithValue("@barcode", row("BarcodeQty"))
                cmdItem.Parameters.AddWithValue("@storage", row("StorageType"))
                cmdItem.ExecuteNonQuery()


            Next

            MessageBox.Show("Saved Successfully!")


            ' UPDATE SUPPLIER BALANCE AFTER SAVE
            Dim supplierID As Integer = Convert.ToInt32(txtSupplierID.Text)
            Dim purchaseTotal As Double = Convert.ToDouble(txtTotalAmount.Text.Replace(",", ""))

            Dim getBalQuery As String = "SELECT ISNULL(Balance, 0) FROM Suppliers WHERE SupplierID=@id"
            Dim cmdGetBal As New SqlCommand(getBalQuery, con)
            cmdGetBal.Parameters.AddWithValue("@id", supplierID)
            Dim currentBalance As Double = Convert.ToDouble(cmdGetBal.ExecuteScalar())

            Dim newBalance As Double = currentBalance + purchaseTotal

            Dim updateBalQuery As String = "UPDATE Suppliers SET Balance=@bal WHERE SupplierID=@id"
            Dim cmdUpdateBal As New SqlCommand(updateBalQuery, con)
            cmdUpdateBal.Parameters.AddWithValue("@bal", newBalance)
            cmdUpdateBal.Parameters.AddWithValue("@id", supplierID)
            cmdUpdateBal.ExecuteNonQuery()

            txtBalance.Text = newBalance.ToString("N2")



            con.Close()

            dtCart.Rows.Clear()
            SelectedPurchaseID = 0
            isViewingFromDB = False
            txtTotalAmount.Text = "0.00"
            txtInvoiceNo.Clear()

            'autogenerate invoice number for next entry after saving current purchase
            GenerateInvoiceNo()
            cmbStorageType.SelectedIndex = 0   ' default select

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    '=============================================
    ' GET DATA - load existing purchase from DB
    '=============================================
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim f As New PurchaseListForm
        If f.ShowDialog() = DialogResult.OK Then
            Dim row As DataGridViewRow = f.SelectedRow

            ' Fill Supplier Info
            txtSupplierID.Text = row.Cells("SupplierID").Value.ToString()
            txtSupplierName.Text = row.Cells("SupplierName").Value.ToString()

            ' Fill Invoice Info
            txtInvoiceNo.Text = row.Cells("InvoiceNo").Value?.ToString()

            ' Fill Date
            If row.Cells("InvoiceDate").Value IsNot Nothing AndAlso
           Not IsDBNull(row.Cells("InvoiceDate").Value) Then
                dtpInvoiceDate.Value = Convert.ToDateTime(row.Cells("InvoiceDate").Value)
            End If

            ' Fill Total Amount
            If row.Cells("TotalAmount").Value IsNot Nothing AndAlso
           Not IsDBNull(row.Cells("TotalAmount").Value) Then
                txtTotalAmount.Text = Convert.ToDouble(row.Cells("TotalAmount").Value).ToString("N2")
            Else
                txtTotalAmount.Text = "0.00"
            End If

            ' Store selected PurchaseID
            SelectedPurchaseID = Convert.ToInt32(row.Cells("PurchaseID").Value)

            isViewingFromDB = True

            ' Load purchase items into grid
            LoadPurchaseItemsToGrid(SelectedPurchaseID)
        End If
    End Sub

    '=============================================
    ' LOAD ITEMS + TOTAL from DB into grid
    '=============================================
    Public Sub LoadPurchaseItemsToGrid(purchaseID As Integer)
        Try
            con.Open()

            ' Load items into grid
            Dim query As String = "
                SELECT 
                    pi.ID,
                    pi.ProductID,
                    pr.ProductName,
                    pi.Quantity,
                    pi.Price,
                    pi.BarcodeQty,
                    pi.StorageType,
                    pi.Total
                FROM PurchaseItems pi
                INNER JOIN Products pr ON pi.ProductID = pr.ProductID
                WHERE pi.PurchaseID = @pid"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@pid", purchaseID)
            Dim dt As New DataTable
            Dim sda As New SqlDataAdapter(cmd)
            sda.Fill(dt)
            dgvPurchases.DataSource = dt

            ' Load TotalAmount from Purchases table
            Dim totalQuery As String = "SELECT TotalAmount FROM Purchases WHERE PurchaseID=@pid"
            Dim cmdTotal As New SqlCommand(totalQuery, con)
            cmdTotal.Parameters.AddWithValue("@pid", purchaseID)
            Dim savedTotal As Object = cmdTotal.ExecuteScalar()

            If savedTotal IsNot Nothing AndAlso Not IsDBNull(savedTotal) Then
                txtTotalAmount.Text = Convert.ToDouble(savedTotal).ToString("N2")
            Else
                txtTotalAmount.Text = "0.00"
            End If

            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    '=============================================
    ' CELL CLICK - fill fields from grid row
    '=============================================
    Private Sub dgvPurchases_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPurchases.CellClick
        If e.RowIndex >= 0 Then
            selectedRowIndex = e.RowIndex
            Dim row As DataGridViewRow = dgvPurchases.Rows(e.RowIndex)

            txtProductName.Text = row.Cells("ProductName").Value?.ToString()
            txtQuantity.Text = row.Cells("Quantity").Value?.ToString()
            txtPurchasePrice.Text = row.Cells("Price").Value?.ToString()
            txtBarcodeQty.Text = row.Cells("BarcodeQty").Value?.ToString()
            cmbStorageType.Text = row.Cells("StorageType").Value?.ToString()

            If row.Cells("ProductID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("ProductID").Value) Then
                SelectedProductID = Convert.ToInt32(row.Cells("ProductID").Value)
            End If

            If row.Cells("ID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("ID").Value) Then
                Dim idVal As Object = row.Cells("ID").Value
                If idVal.ToString() = "0" OrElse idVal.ToString() = "" Then
                    SelectedItemID = 0
                Else
                    SelectedItemID = Convert.ToInt32(idVal)
                End If
            Else
                SelectedItemID = 0
            End If
        End If
    End Sub

    '=============================================
    ' DELETE - entire purchase from DB OR cart row
    '=============================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If isViewingFromDB Then
            If SelectedPurchaseID = 0 Then
                MessageBox.Show("No purchase selected to delete!")
                Exit Sub
            End If

            Dim confirm As DialogResult = MessageBox.Show(
                "Are you sure you want to delete this ENTIRE purchase and all its items?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If confirm <> DialogResult.Yes Then Exit Sub

            Try
                con.Open()

                Dim deleteItems As String = "DELETE FROM PurchaseItems WHERE PurchaseID=@pid"
                Dim cmdItems As New SqlCommand(deleteItems, con)
                cmdItems.Parameters.AddWithValue("@pid", SelectedPurchaseID)
                cmdItems.ExecuteNonQuery()

                Dim deletePurchase As String = "DELETE FROM Purchases WHERE PurchaseID=@pid"
                Dim cmdPurchase As New SqlCommand(deletePurchase, con)
                cmdPurchase.Parameters.AddWithValue("@pid", SelectedPurchaseID)
                cmdPurchase.ExecuteNonQuery()

                MessageBox.Show("Purchase Deleted Successfully!")
                con.Close()

                clearall()
                dtCart.Rows.Clear()
                dgvPurchases.DataSource = dtCart

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try

        Else
            If selectedRowIndex < 0 Then
                MessageBox.Show("Select a row to delete!")
                Exit Sub
            End If

            dtCart.Rows.RemoveAt(selectedRowIndex)
            MessageBox.Show("Item Removed from cart!")
            selectedRowIndex = -1
            SelectedItemID = 0
            clearProcutInfoTextFields()
            CalculateTotal()
        End If
    End Sub

    '=============================================
    ' UPDATE - update DB record
    '=============================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If SelectedPurchaseID = 0 Then
            MessageBox.Show("No purchase selected!")
            Exit Sub
        End If

        If SelectedItemID = 0 Then
            MessageBox.Show("Please click a row from the grid to select an item!")
            Exit Sub
        End If

        If txtQuantity.Text = "" Then
            MessageBox.Show("Please enter quantity!")
            Exit Sub
        End If

        Try
            con.Open()

            Dim qty As Double = Convert.ToDouble(txtQuantity.Text)
            Dim price As Double = Convert.ToDouble(txtPurchasePrice.Text)
            Dim rowTotal As Double = qty * price

            ' Step 1: Update the item row
            Dim query As String = "
            UPDATE PurchaseItems 
            SET Quantity=@qty, Price=@price, Total=@total, BarcodeQty=@barcode, StorageType=@storage
            WHERE ID=@id"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@qty", qty)
            cmd.Parameters.AddWithValue("@price", price)
            cmd.Parameters.AddWithValue("@total", rowTotal)
            cmd.Parameters.AddWithValue("@id", SelectedItemID)
            cmd.Parameters.AddWithValue("@barcode", txtBarcodeQty.Text)
            cmd.Parameters.AddWithValue("@storage", cmbStorageType.Text)
            cmd.ExecuteNonQuery()

            ' Step 2: Recalculate TotalAmount in Purchases table
            Dim recalcQuery As String = "
            UPDATE Purchases 
            SET TotalAmount = (SELECT SUM(Total) FROM PurchaseItems WHERE PurchaseID=@pid)
            WHERE PurchaseID=@pid"

            Dim cmdRecalc As New SqlCommand(recalcQuery, con)
            cmdRecalc.Parameters.AddWithValue("@pid", SelectedPurchaseID)
            cmdRecalc.ExecuteNonQuery()

            MessageBox.Show("Updated Successfully!")
            con.Close()

            ' Step 3: Reload grid and total
            LoadPurchaseItemsToGrid(SelectedPurchaseID)

            ' Step 4: Clear fields after update
            clearProcutInfoTextFields()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    '=============================================
    ' ADD - add item to cart
    '=============================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If SelectedProductID = 0 Then
            MessageBox.Show("Select a product!")
            Exit Sub
        End If
        If txtQuantity.Text = "" Then
            MessageBox.Show("Enter quantity!")
            Exit Sub
        End If

        Dim qty As Double = Convert.ToDouble(txtQuantity.Text)
        Dim price As Double = Convert.ToDouble(txtPurchasePrice.Text)
        Dim total As Double = qty * price

        dtCart.Rows.Add(0, SelectedProductID, txtProductName.Text, qty, txtBarcodeQty.Text, cmbStorageType.Text, price, total)

        txtProductName.Clear()
        txtPurchasePrice.Clear()
        txtRetailPrice.Clear()
        txtQuantity.Clear()
        SelectedProductID = 0
        txtProductName.Focus()
        selectedRowIndex = -1

        CalculateTotal()
    End Sub

    '=============================================
    ' CART DELETE button (near Add button)
    '=============================================
    Private Sub btndgvDelete_Click(sender As Object, e As EventArgs) Handles btndgvDelete.Click

        If isViewingFromDB Then
            ' 🔥 DELETE SINGLE ITEM FROM DATABASE
            If SelectedItemID = 0 Then
                MessageBox.Show("Please click a row from the grid first!", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim confirm As DialogResult = MessageBox.Show(
            "Are you sure you want to delete this item?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

            If confirm <> DialogResult.Yes Then Exit Sub

            Try
                con.Open()

                ' Step 1: Delete the single item
                Dim deleteQuery As String = "DELETE FROM PurchaseItems WHERE ID=@id"
                Dim cmdDelete As New SqlCommand(deleteQuery, con)
                cmdDelete.Parameters.AddWithValue("@id", SelectedItemID)
                cmdDelete.ExecuteNonQuery()

                ' Step 2: Recalculate TotalAmount in Purchases table
                Dim recalcQuery As String = "
                UPDATE Purchases 
                SET TotalAmount = (SELECT ISNULL(SUM(Total), 0) FROM PurchaseItems WHERE PurchaseID=@pid)
                WHERE PurchaseID=@pid"
                Dim cmdRecalc As New SqlCommand(recalcQuery, con)
                cmdRecalc.Parameters.AddWithValue("@pid", SelectedPurchaseID)
                cmdRecalc.ExecuteNonQuery()

                MessageBox.Show("Item Deleted Successfully!")
                con.Close()

                ' Step 3: Reset selection
                SelectedItemID = 0
                selectedRowIndex = -1

                ' Step 4: Reload grid and total textbox
                LoadPurchaseItemsToGrid(SelectedPurchaseID)
                clearProcutInfoTextFields()

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try

        Else
            ' 🔥 DELETE FROM CART (not saved yet)
            If selectedRowIndex < 0 Then
                MessageBox.Show("Select a row to delete!")
                Exit Sub
            End If

            dtCart.Rows.RemoveAt(selectedRowIndex)
            MessageBox.Show("Item Deleted!")
            selectedRowIndex = -1
            SelectedItemID = 0
            clearProcutInfoTextFields()
            CalculateTotal()
        End If

    End Sub

    '=============================================
    ' CART UPDATE button (near Add button)
    '=============================================
    Private Sub btndgvUpdate_Click(sender As Object, e As EventArgs) Handles btndgvUpdate.Click
        If isViewingFromDB Then
            MessageBox.Show("You are viewing saved data. Use the main Update button to update this item.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        If selectedRowIndex < 0 Then
            MessageBox.Show("Select a row to update!")
            Exit Sub
        End If

        Dim qty As Double = Convert.ToDouble(txtQuantity.Text)
        Dim price As Double = Convert.ToDouble(txtPurchasePrice.Text)
        Dim total As Double = qty * price

        dtCart.Rows(selectedRowIndex)("ProductID") = SelectedProductID
        dtCart.Rows(selectedRowIndex)("ProductName") = txtProductName.Text
        dtCart.Rows(selectedRowIndex)("Quantity") = qty
        dtCart.Rows(selectedRowIndex)("Price") = price
        dtCart.Rows(selectedRowIndex)("Total") = total
        dtCart.Rows(selectedRowIndex)("BarcodeQty") = txtBarcodeQty.Text
        dtCart.Rows(selectedRowIndex)("StorageType") = cmbStorageType.Text

        MessageBox.Show("Item Updated!")
        selectedRowIndex = -1
        CalculateTotal()
    End Sub

    '=============================================
    ' CALCULATE TOTAL from cart
    '=============================================
    Private Sub CalculateTotal()
        Dim total As Double = 0

        For Each row As DataRow In dtCart.Rows
            Dim val As Double

            If Double.TryParse(row("Total").ToString(), val) Then
                total += val
            End If
        Next

        txtTotalAmount.Text = total.ToString("N2")
    End Sub

    '=============================================
    ' CLEAR ALL
    '=============================================
    Private Sub clearall()
        txtSupplierID.Clear()
        txtSupplierName.Clear()
        txtAddress.Clear()
        txtContactNo.Clear()
        txtEmail.Clear()
        txtProductName.Clear()
        txtPurchasePrice.Clear()
        txtRetailPrice.Clear()
        txtQuantity.Clear()
        txtTotalAmount.Text = "0.00"
        SelectedProductID = 0
        SelectedPurchaseID = 0
        SelectedItemID = 0
        selectedRowIndex = -1
        isViewingFromDB = False
        txtBalance.Clear()
        txtBarcodeQty.Clear()
        cmbStorageType.SelectedIndex = -1
    End Sub

    Private Sub clearProcutInfoTextFields()
        txtProductName.Clear()
        txtPurchasePrice.Clear()
        txtRetailPrice.Clear()
        txtQuantity.Clear()
        SelectedProductID = 0
        selectedRowIndex = -1
        txtProductName.Focus()
        txtBarcodeQty.Clear()
        cmbStorageType.SelectedIndex = -1
    End Sub

    '=============================================
    ' NEW BUTTON
    '=============================================
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        If con.State = ConnectionState.Open Then con.Close()

        clearall()
        dtCart.Rows.Clear()
        dgvPurchases.DataSource = dtCart

        GenerateInvoiceNo()   ' called LAST so nothing clears it after

        cmbStorageType.SelectedIndex = 0   ' default select
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        clearProcutInfoTextFields()
    End Sub

    '=============================================
    ' FORM LOAD
    '=============================================
    Private Sub PurchaseEntryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🔥 Only add columns if dtCart is empty (prevents duplicate column error on reopen)
        If dtCart.Columns.Count = 0 Then
            dtCart.Columns.Add("ID")
            dtCart.Columns.Add("ProductID")
            dtCart.Columns.Add("ProductName")
            dtCart.Columns.Add("Quantity")
            dtCart.Columns.Add("BarcodeQty")
            dtCart.Columns.Add("StorageType")
            dtCart.Columns.Add("Price")
            dtCart.Columns.Add("Total")

        End If

        dtCart.Rows.Clear()  ' 🔥 Always clear rows on fresh open
        dgvPurchases.DataSource = dtCart
        txtTotalAmount.Text = "0.00"
        txtTotalAmount.ReadOnly = True

        cmbStorageType.SelectedIndex = 0   ' default select

        'invoice number auto generate when form loads

        GenerateInvoiceNo()
    End Sub

    'auto generate invoice number

    Private Sub GenerateInvoiceNo()
        Try
            ' Close connection if somehow still open
            If con.State = ConnectionState.Open Then con.Close()

            con.Open()

            Dim query As String = "
            SELECT ISNULL(MAX(CAST(REPLACE(InvoiceNo, 'INV-', '') AS INT)), 0) + 1 
            FROM Purchases"

            Dim cmd As New SqlCommand(query, con)
            Dim nextNo As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            txtInvoiceNo.Text = "INV-" & nextNo.ToString("0000")

            con.Close()

        Catch ex As Exception
            MessageBox.Show("Invoice No Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    'to get supplier balance

    Private Function GetSupplierBalance(supplierID As String) As Double
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("SELECT ISNULL(Balance, 0) FROM Suppliers WHERE SupplierID=@id", con)
            cmd.Parameters.AddWithValue("@id", supplierID)
            Dim bal As Double = Convert.ToDouble(cmd.ExecuteScalar())
            con.Close()
            Return bal
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            Return 0
        End Try
    End Function


    'print button to print invoice
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' 🔥 A4 SETTINGS
        pdPurchase.DefaultPageSettings.PaperSize = New Printing.PaperSize("A4", 827, 1169)
        pdPurchase.DefaultPageSettings.Margins = New Printing.Margins(50, 50, 50, 50)

        ppdPurchase.Document = pdPurchase
        ppdPurchase.ShowDialog()
    End Sub

    Private Sub pdPurchase_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles pdPurchase.PrintPage
        Dim g = e.Graphics

        ' Fonts
        Dim titleFont As New Font("Arial", 16, FontStyle.Bold)
        Dim headerFont As New Font("Arial", 10, FontStyle.Bold)
        Dim bodyFont As New Font("Arial", 10)

        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim rightMargin As Integer = e.MarginBounds.Right
        Dim y As Integer = e.MarginBounds.Top
        Dim pageWidth As Integer = e.MarginBounds.Width

        ' GET SHOP + SUPPLIER details
        Dim data = GetPrintDetails(txtSupplierID.Text)

        Dim shopName As String = data.Item1
        Dim shopAddress As String = data.Item2
        Dim shopContact As String = data.Item3
        Dim supplierContact As String = data.Item4
        Dim supplierAddress As String = data.Item5

        ' CENTERED SHOP NAME
        Dim shopNameSize As SizeF = g.MeasureString(shopName, titleFont)
        Dim shopNameX As Single = leftMargin + (pageWidth / 2) - (shopNameSize.Width / 2)
        g.DrawString(shopName, titleFont, Brushes.Black, shopNameX, y)
        y += 30

        ' CENTERED SHOP ADDRESS
        Dim shopAddressSize As SizeF = g.MeasureString(shopAddress, bodyFont)
        Dim shopAddressX As Single = leftMargin + (pageWidth / 2) - (shopAddressSize.Width / 2)
        g.DrawString(shopAddress, bodyFont, Brushes.Black, shopAddressX, y)
        y += 20

        ' CENTERED SHOP CONTACT
        Dim shopContactSize As SizeF = g.MeasureString(shopContact, bodyFont)
        Dim shopContactX As Single = leftMargin + (pageWidth / 2) - (shopContactSize.Width / 2)
        g.DrawString(shopContact, bodyFont, Brushes.Black, shopContactX, y)
        y += 25

        ' TITLE - centered
        Dim titleText As String = "Purchase Invoice"
        Dim titleSize As SizeF = g.MeasureString(titleText, headerFont)
        Dim titleX As Single = leftMargin + (pageWidth / 2) - (titleSize.Width / 2)
        g.DrawString(titleText, headerFont, Brushes.Black, titleX, y)
        y += 30

        ' SUPPLIER INFO (LEFT)
        g.DrawString("Supplier: " & txtSupplierName.Text, bodyFont, Brushes.Black, leftMargin, y)
        g.DrawString("Invoice No: " & txtInvoiceNo.Text, bodyFont, Brushes.Black, rightMargin - 250, y)
        y += 20

        g.DrawString("Contact: " & supplierContact, bodyFont, Brushes.Black, leftMargin, y)
        g.DrawString("Date: " & dtpInvoiceDate.Value.ToString("yyyy-MM-dd"), bodyFont, Brushes.Black, rightMargin - 250, y)
        y += 20

        g.DrawString("Address: " & supplierAddress, bodyFont, Brushes.Black, leftMargin, y)
        y += 25

        ' LINE
        g.DrawLine(Pens.Black, leftMargin, y, rightMargin, y)
        y += 10

        ' TABLE HEADERS
        Dim colProduct As Integer = leftMargin + 0
        Dim colQty As Integer = leftMargin + 250
        Dim colPrice As Integer = leftMargin + 350
        Dim colBarcode As Integer = leftMargin + 450
        Dim colStorage As Integer = leftMargin + 550
        Dim colTotal As Integer = leftMargin + 650

        g.DrawString("Product", headerFont, Brushes.Black, colProduct, y)
        g.DrawString("Qty", headerFont, Brushes.Black, colQty, y)
        g.DrawString("Price", headerFont, Brushes.Black, colPrice, y)
        g.DrawString("BarcodeQty", headerFont, Brushes.Black, colBarcode, y)
        g.DrawString("Storage", headerFont, Brushes.Black, colStorage, y)
        g.DrawString("Total", headerFont, Brushes.Black, colTotal, y)

        y += 20
        g.DrawLine(Pens.Black, leftMargin, y, rightMargin, y)
        y += 10

        ' LOOP GRID DATA
        Dim grandTotal As Decimal = 0

        For Each row As DataGridViewRow In dgvPurchases.Rows
            If Not row.IsNewRow Then
                Dim product = row.Cells("ProductName").Value.ToString()
                Dim qty = row.Cells("Quantity").Value.ToString()
                Dim price = row.Cells("Price").Value.ToString()
                Dim barcode = row.Cells("BarcodeQty").Value.ToString()
                Dim storage = row.Cells("StorageType").Value.ToString()
                Dim total = row.Cells("Total").Value.ToString()

                g.DrawString(product, bodyFont, Brushes.Black, colProduct, y)
                g.DrawString(qty, bodyFont, Brushes.Black, colQty, y)
                g.DrawString(price, bodyFont, Brushes.Black, colPrice, y)
                g.DrawString(barcode, bodyFont, Brushes.Black, colBarcode, y)
                g.DrawString(storage, bodyFont, Brushes.Black, colStorage, y)
                g.DrawString(total, bodyFont, Brushes.Black, colTotal, y)

                y += 20
                grandTotal += Convert.ToDecimal(total)

                ' PAGE BREAK
                If y > e.MarginBounds.Bottom - 100 Then
                    e.HasMorePages = True
                    Return
                End If
            End If
        Next

        ' LINE
        y += 10
        g.DrawLine(Pens.Black, leftMargin, y, rightMargin, y)
        y += 15

        ' GRAND TOTAL - RIGHT ALIGNED
        Dim grandTotalText As String = "Grand Total: " & grandTotal.ToString("0.00")
        Dim grandTotalSize As SizeF = g.MeasureString(grandTotalText, headerFont)
        Dim grandTotalX As Single = rightMargin - grandTotalSize.Width
        g.DrawString(grandTotalText, headerFont, Brushes.Black, grandTotalX, y)

    End Sub

    Private Function GetPrintDetails(supplierID As String) As (String, String, String, String, String)

        Dim shopName As String = ""
        Dim shopAddress As String = ""
        Dim shopContact As String = ""
        Dim supplierContact As String = ""
        Dim supplierAddress As String = ""

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' GET SHOP Name, Address, Contact from ShopSettings
            Dim cmdShop As New SqlCommand("SELECT TOP 1 ShopName, Address, Contact FROM ShopSettings", con)
            Dim drShop As SqlDataReader = cmdShop.ExecuteReader()
            If drShop.Read() Then
                shopName = If(IsDBNull(drShop("ShopName")), "My Shop", drShop("ShopName").ToString())
                shopAddress = If(IsDBNull(drShop("Address")), "", drShop("Address").ToString())
                shopContact = If(IsDBNull(drShop("Contact")), "", drShop("Contact").ToString())
            End If
            drShop.Close()   ' ✅ MUST close reader before running next query on same connection

            ' GET Supplier Contact and Address
            Dim cmdSup As New SqlCommand("SELECT Phone, Address FROM Suppliers WHERE SupplierID=@id", con)
            cmdSup.Parameters.AddWithValue("@id", supplierID)
            Dim drSup As SqlDataReader = cmdSup.ExecuteReader()
            If drSup.Read() Then
                supplierContact = If(IsDBNull(drSup("Phone")), "", drSup("Phone").ToString())
                supplierAddress = If(IsDBNull(drSup("Address")), "", drSup("Address").ToString())
            End If
            drSup.Close()   ' ✅ Always close readers

            con.Close()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            ' ✅ Removed hardcoded "My Shop" fallback - show empty instead so you notice errors
            MessageBox.Show("Print details error: " & ex.Message)
        End Try

        Return (shopName, shopAddress, shopContact, supplierContact, supplierAddress)

    End Function
End Class