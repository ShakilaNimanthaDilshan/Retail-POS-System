Imports System.Data.SqlClient
Imports System.Drawing.Printing

' ================================================================
' PurchaseOrderEntry.vb
' ================================================================
' DESIGNER SETUP INSTRUCTIONS:
' -----------------------------------------------------------------
' Form Name   : PurchaseOrderEntryForm
' Form Size   : 900 x 650  (or maximize)
' -----------------------------------------------------------------
' Controls to add in Designer:
'
' == LEFT PANEL - Purchase Order Info GroupBox ==
'   Label "PO No:"          txtPONo       (TextBox, ReadOnly=True)
'   Label "PO Date:"        dtpPODate     (DateTimePicker, Format=Short)
'   Label "Tax Type:"       cmbTaxType    (ComboBox)
'
' == MIDDLE PANEL - Supplier Info GroupBox ==
'   Label "Supplier ID:"    txtSupplierID  (TextBox, ReadOnly=True)
'   Label "Supplier Name:"  txtSupName     (TextBox, ReadOnly=True)
'   Label "Address:"        txtSupAddress  (TextBox, ReadOnly=True)
'   Label "City:"           txtSupCity     (TextBox, ReadOnly=True)
'   Label "Contact No:"     txtSupContact  (TextBox, ReadOnly=True)
'   Label "Balance:"        txtSupBalance  (TextBox, ReadOnly=True)
'   Button "..."            btnPickSupplier
'
' == RIGHT PANEL - Action Buttons ==
'   Button "New"            btnNew         BackColor=DodgerBlue
'   Button "Save"           btnSave        BackColor=Green
'   Button "Get Data"       btnGetData     BackColor=DarkOrange
'   Button "Delete"         btnDeletePO    BackColor=Red
'   Button "Print"          btnPrint       BackColor=Purple
'
' == PRODUCT INFO GroupBox ==
'   ComboBox                cmbProduct
'   Button "+"              btnAddProduct  (green, small)
'   Label "Quantity:"       txtQty         (TextBox)
'   Label "Price/Unit:"     txtPrice       (TextBox)
'   Label "VAT %:"          txtVATPercent  (TextBox)
'   Label "VAT:"            txtVAT         (TextBox, ReadOnly=True)
'   Label "Total Amount:"   txtTotal       (TextBox, ReadOnly=True)
'   Button "Add"            btnAdd         BackColor=Green
'   Button "Remove"         btnRemove      BackColor=Red
'   Button "Clear"          btnClearItem   BackColor=Gray
'
' == GRID ==
'   DataGridView            dgvItems
'   (Columns auto-generated from code)
'
' == TOTALS (bottom right) ==
'   Label + TextBox         txtSubTotal    (ReadOnly)
'   Label + TextBox         txtVATTotal    (ReadOnly)
'   Label + TextBox         txtGrandTotal  (ReadOnly)
'
' == TERMS ==
'   Label "Terms:"          txtTerms       (RichTextBox or TextBox Multiline)
' ================================================================

Public Class PurchaseOrderEntryForm

    ' Holds the POID of a loaded PO (0 = new)
    Private currentPOID As Integer = 0
    Private currentPONo As String = ""

    ' For print
    Private printLines As New List(Of String)

    ' -------------------------------------------------------
    ' FORM LOAD
    ' -------------------------------------------------------
    Private Sub PurchaseOrderEntryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tax type dropdown
        cmbTaxType.Items.Clear()
        cmbTaxType.Items.Add("Exclusive")
        cmbTaxType.Items.Add("Inclusive")
        cmbTaxType.SelectedIndex = 0

        ' Date
        dtpPODate.Value = DateTime.Today

        ' Setup grid columns
        SetupGrid()

        ' Load products into dropdown
        LoadProducts()

        ' Generate new PO number
        GeneratePONo()

        ' Disable Delete & Print until a saved PO is loaded
        btnDeletePO.Enabled = False
        btnPrint.Enabled = False
    End Sub

    ' -------------------------------------------------------
    ' GRID SETUP
    ' -------------------------------------------------------
    Private Sub SetupGrid()
        dgvItems.Columns.Clear()
        dgvItems.AllowUserToAddRows = False
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvItems.ReadOnly = True
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        dgvItems.Columns.Add("ProductID", "ProductID")
        dgvItems.Columns("ProductID").Visible = False

        dgvItems.Columns.Add("ProductName", "Product Name")
        dgvItems.Columns.Add("Qty", "Qty")
        dgvItems.Columns.Add("PricePerUnit", "Price/Unit")
        dgvItems.Columns.Add("VATPercent", "VAT %")
        dgvItems.Columns.Add("VAT", "VAT")
        dgvItems.Columns.Add("TotalAmount", "Total Amount")

        ' Column widths
        dgvItems.Columns("ProductName").FillWeight = 35
        dgvItems.Columns("Qty").FillWeight = 10
        dgvItems.Columns("PricePerUnit").FillWeight = 15
        dgvItems.Columns("VATPercent").FillWeight = 10
        dgvItems.Columns("VAT").FillWeight = 15
        dgvItems.Columns("TotalAmount").FillWeight = 15
    End Sub

    ' -------------------------------------------------------
    ' GENERATE PO NUMBER
    ' -------------------------------------------------------
    Private Sub GeneratePONo()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("SELECT TOP 1 PONo FROM PurchaseOrders ORDER BY POID DESC", con)
            Dim lastNo As Object = cmd.ExecuteScalar()
            con.Close()

            If lastNo Is Nothing OrElse lastNo Is DBNull.Value Then
                currentPONo = "PO-0001"
            Else
                Dim num As Integer = Integer.Parse(lastNo.ToString().Replace("PO-", "")) + 1
                currentPONo = "PO-" & num.ToString("D4")
            End If
            txtPONo.Text = currentPONo
        Catch ex As Exception
            MessageBox.Show("PO No generation error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' LOAD PRODUCTS INTO COMBOBOX
    ' -------------------------------------------------------
    Private Sub LoadProducts()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim sda As New SqlDataAdapter("SELECT ProductID, ProductName FROM Products ORDER BY ProductName", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            con.Close()

            cmbProduct.DataSource = Nothing
            cmbProduct.DataSource = dt
            cmbProduct.DisplayMember = "ProductName"
            cmbProduct.ValueMember = "ProductID"
            cmbProduct.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Load products error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' PRODUCT SELECTED - Auto fill price & VAT
    ' -------------------------------------------------------
    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged

        If cmbProduct.SelectedIndex < 0 Then Exit Sub

        If TypeOf cmbProduct.SelectedValue Is DataRowView Then Exit Sub
        If cmbProduct.SelectedValue Is Nothing Then Exit Sub

        Try
            Dim productID As Integer = Convert.ToInt32(cmbProduct.SelectedValue)
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("SELECT PurchaseCost, TaxCommodity FROM Products WHERE ProductID=@id", con)
            cmd.Parameters.AddWithValue("@id", productID)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                txtPrice.Text = dr("PurchaseCost").ToString("0.00")
                ' Try to match VAT from tax commodity name
                Dim taxName As String = dr("TaxCommodity").ToString()
                txtVATPercent.Text = ExtractVATPercent(taxName).ToString("0.00")
            End If
            dr.Close()
            con.Close()

            ' Move cursor to qty
            txtPrice.Focus()
            CalculateItemTotal()
        Catch ex As Exception
            MessageBox.Show("Product load error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' Helper: extract VAT % from tax name stored in products
    Private Function ExtractVATPercent(taxName As String) As Double
        ' Try to get actual rate from Taxes table
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("SELECT Rate FROM Taxes WHERE TaxName=@name", con)
            cmd.Parameters.AddWithValue("@name", taxName)
            Dim result As Object = cmd.ExecuteScalar()
            con.Close()
            If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                Return CDbl(result)
            End If
        Catch
            If con.State = ConnectionState.Open Then con.Close()
        End Try
        Return 0
    End Function

    ' -------------------------------------------------------
    ' CALCULATE ITEM TOTAL
    ' -------------------------------------------------------
    Private Sub CalculateItemTotal()
        Dim qty As Double = Val(txtPrice.Text)
        Dim price As Double = Val(txtPrice.Text)
        Dim vatPct As Double = Val(txtVATPercent.Text)

        Dim subtotal As Double = qty * price
        Dim vat As Double = subtotal * vatPct / 100
        Dim total As Double = subtotal + vat

        txtVAT.Text = vat.ToString("0.00")
        txtTotal.Text = total.ToString("0.00")
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        CalculateItemTotal()
    End Sub
    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        CalculateItemTotal()
    End Sub
    Private Sub txtVATPercent_TextChanged(sender As Object, e As EventArgs) Handles txtVATPercent.TextChanged
        CalculateItemTotal()
    End Sub

    ' -------------------------------------------------------
    ' ADD ITEM TO GRID
    ' -------------------------------------------------------
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If cmbProduct.SelectedIndex < 0 Then
            MessageBox.Show("Please select a product!")
            Exit Sub
        End If
        If Val(txtPrice.Text) <= 0 Then
            MessageBox.Show("Enter a valid quantity!")
            Exit Sub
        End If
        If Val(txtPrice.Text) <= 0 Then
            MessageBox.Show("Enter a valid price!")
            Exit Sub
        End If

        Dim row As Integer = dgvItems.Rows.Add()
        dgvItems.Rows(row).Cells("ProductID").Value = cmbProduct.SelectedValue
        dgvItems.Rows(row).Cells("ProductName").Value = cmbProduct.Text
        dgvItems.Rows(row).Cells("Qty").Value = Val(txtPrice.Text).ToString("0.00")
        dgvItems.Rows(row).Cells("PricePerUnit").Value = Val(txtPrice.Text).ToString("0.00")
        dgvItems.Rows(row).Cells("VATPercent").Value = Val(txtVATPercent.Text).ToString("0.00")
        dgvItems.Rows(row).Cells("VAT").Value = Val(txtVAT.Text).ToString("0.00")
        dgvItems.Rows(row).Cells("TotalAmount").Value = Val(txtTotal.Text).ToString("0.00")

        CalculateTotals()
        ClearProductInfo()
    End Sub

    ' -------------------------------------------------------
    ' REMOVE SELECTED ROW FROM GRID
    ' -------------------------------------------------------
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvItems.CurrentRow IsNot Nothing Then
            dgvItems.Rows.Remove(dgvItems.CurrentRow)
            CalculateTotals()
        Else
            MessageBox.Show("Select a row to remove!")
        End If
    End Sub

    ' -------------------------------------------------------
    ' CLEAR PRODUCT INFO SECTION
    ' -------------------------------------------------------
    Private Sub btnClearItem_Click(sender As Object, e As EventArgs) Handles btnClearItem.Click
        ClearProductInfo()
    End Sub

    Private Sub ClearProductInfo()
        cmbProduct.SelectedIndex = -1
        txtPrice.Text = ""
        txtPrice.Text = "0.00"
        txtVATPercent.Text = "0.00"
        txtVAT.Text = "0.00"
        txtTotal.Text = "0.00"
    End Sub

    ' -------------------------------------------------------
    ' CALCULATE GRID TOTALS
    ' -------------------------------------------------------
    Private Sub CalculateTotals()
        Dim subTotal As Double = 0
        Dim totalVAT As Double = 0

        For Each row As DataGridViewRow In dgvItems.Rows
            subTotal += Val(row.Cells("TotalAmount").Value)
            totalVAT += Val(row.Cells("VAT").Value)
        Next

        Dim grandTotal As Double = subTotal

        txtSubTotal.Text = subTotal.ToString("0.00")
        txtVATTotal.Text = totalVAT.ToString("0.00")
        txtGrandTotal.Text = grandTotal.ToString("0.00")
    End Sub

    ' -------------------------------------------------------
    ' CLICK ON GRID ROW - LOAD TO PRODUCT INFO FOR EDIT
    ' -------------------------------------------------------
    Private Sub dgvItems_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvItems.CellClick
        If e.RowIndex < 0 Then Exit Sub
        Dim row As DataGridViewRow = dgvItems.Rows(e.RowIndex)

        ' Find product in combo
        For i As Integer = 0 To cmbProduct.Items.Count - 1
            Dim dr As DataRowView = CType(cmbProduct.Items(i), DataRowView)
            If dr("ProductID").ToString() = row.Cells("ProductID").Value.ToString() Then
                cmbProduct.SelectedIndex = i
                Exit For
            End If
        Next

        txtPrice.Text = row.Cells("Qty").Value.ToString()
        txtPrice.Text = row.Cells("PricePerUnit").Value.ToString()
        txtVATPercent.Text = row.Cells("VATPercent").Value.ToString()
        txtVAT.Text = row.Cells("VAT").Value.ToString()
        txtTotal.Text = row.Cells("TotalAmount").Value.ToString()
    End Sub

    ' -------------------------------------------------------
    ' PICK SUPPLIER (3-dots button)
    ' -------------------------------------------------------
    Private Sub btnPickSupplier_Click(sender As Object, e As EventArgs) Handles btnPickSupplier.Click
        Dim f As New SupplierForm
        If f.ShowDialog() = DialogResult.OK Then
            txtSupplierID.Text = f.SelectedSupplierID.ToString()
            txtSupName.Text = f.SelectedSupplierName
            txtSupAddress.Text = f.SelectedAddress
            txtSupContact.Text = f.SelectedPhone
            ' Load balance from DB
            LoadSupplierBalance(f.SelectedSupplierID)
        End If
    End Sub

    Private Sub LoadSupplierBalance(supplierID As Integer)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            Dim cmd As New SqlCommand("SELECT Balance FROM Suppliers WHERE SupplierID=@id", con)
            cmd.Parameters.AddWithValue("@id", supplierID)
            Dim bal As Object = cmd.ExecuteScalar()
            con.Close()
            txtSupBalance.Text = If(bal IsNot Nothing AndAlso bal IsNot DBNull.Value, CDbl(bal).ToString("0.00"), "0.00")
        Catch ex As Exception
            MessageBox.Show("Balance load error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' ADD NEW PRODUCT (+ button)
    ' -------------------------------------------------------
    Private Sub btnAddProduct_Click(sender As Object, e As EventArgs) Handles btnAddProduct.Click
        Dim f As New Form1
        f.ShowDialog()
        LoadProducts() ' Refresh dropdown
    End Sub

    ' -------------------------------------------------------
    ' NEW BUTTON - Clear everything
    ' -------------------------------------------------------
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearAllForm()
    End Sub

    Private Sub ClearAllForm()
        currentPOID = 0
        GeneratePONo()
        dtpPODate.Value = DateTime.Today
        cmbTaxType.SelectedIndex = 0

        txtSupplierID.Text = ""
        txtSupName.Text = ""
        txtSupAddress.Text = ""
        txtSupCity.Text = ""
        txtSupContact.Text = ""
        txtSupBalance.Text = "0.00"
        txtTerms.Text = ""

        dgvItems.Rows.Clear()
        txtSubTotal.Text = "0.00"
        txtVATTotal.Text = "0.00"
        txtGrandTotal.Text = "0.00"

        ClearProductInfo()

        btnDeletePO.Enabled = False
        btnPrint.Enabled = False
    End Sub

    ' -------------------------------------------------------
    ' SAVE BUTTON
    ' -------------------------------------------------------
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtSupplierID.Text = "" Then
            MessageBox.Show("Please select a supplier!")
            Exit Sub
        End If
        If dgvItems.Rows.Count = 0 Then
            MessageBox.Show("Please add at least one product!")
            Exit Sub
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            If currentPOID = 0 Then
                ' === INSERT ===
                Dim cmd As New SqlCommand(
                    "INSERT INTO PurchaseOrders (PONo, PODate, TaxType, SupplierID, SupplierName, Address, City, ContactNo, Balance, TermsAndConditions, SubTotal, VAT, GrandTotal) " &
                    "VALUES (@pono, @date, @tax, @sid, @sname, @addr, @city, @contact, @bal, @terms, @sub, @vat, @grand); SELECT SCOPE_IDENTITY()", con)

                cmd.Parameters.AddWithValue("@pono", txtPONo.Text)
                cmd.Parameters.AddWithValue("@date", dtpPODate.Value.Date)
                cmd.Parameters.AddWithValue("@tax", cmbTaxType.Text)
                cmd.Parameters.AddWithValue("@sid", CInt(txtSupplierID.Text))
                cmd.Parameters.AddWithValue("@sname", txtSupName.Text)
                cmd.Parameters.AddWithValue("@addr", txtSupAddress.Text)
                cmd.Parameters.AddWithValue("@city", txtSupCity.Text)
                cmd.Parameters.AddWithValue("@contact", txtSupContact.Text)
                cmd.Parameters.AddWithValue("@bal", Val(txtSupBalance.Text))
                cmd.Parameters.AddWithValue("@terms", txtTerms.Text)
                cmd.Parameters.AddWithValue("@sub", Val(txtSubTotal.Text))
                cmd.Parameters.AddWithValue("@vat", Val(txtVATTotal.Text))
                cmd.Parameters.AddWithValue("@grand", Val(txtGrandTotal.Text))

                currentPOID = CInt(cmd.ExecuteScalar())

                ' Insert items
                For Each row As DataGridViewRow In dgvItems.Rows
                    Dim cmdItem As New SqlCommand(
                        "INSERT INTO PurchaseOrderItems (POID, ProductID, ProductName, Quantity, PricePerUnit, VATPercent, VAT, TotalAmount) " &
                        "VALUES (@poid, @pid, @pname, @qty, @price, @vatp, @vat, @total)", con)
                    cmdItem.Parameters.AddWithValue("@poid", currentPOID)
                    cmdItem.Parameters.AddWithValue("@pid", row.Cells("ProductID").Value)
                    cmdItem.Parameters.AddWithValue("@pname", row.Cells("ProductName").Value)
                    cmdItem.Parameters.AddWithValue("@qty", Val(row.Cells("Qty").Value))
                    cmdItem.Parameters.AddWithValue("@price", Val(row.Cells("PricePerUnit").Value))
                    cmdItem.Parameters.AddWithValue("@vatp", Val(row.Cells("VATPercent").Value))
                    cmdItem.Parameters.AddWithValue("@vat", Val(row.Cells("VAT").Value))
                    cmdItem.Parameters.AddWithValue("@total", Val(row.Cells("TotalAmount").Value))
                    cmdItem.ExecuteNonQuery()
                Next

                con.Close()
                MessageBox.Show("Purchase Order Saved Successfully!")
                btnDeletePO.Enabled = True
                btnPrint.Enabled = True

            Else
                ' === UPDATE ===
                Dim cmd As New SqlCommand(
                    "UPDATE PurchaseOrders SET PODate=@date, TaxType=@tax, SupplierID=@sid, SupplierName=@sname, " &
                    "Address=@addr, City=@city, ContactNo=@contact, Balance=@bal, TermsAndConditions=@terms, " &
                    "SubTotal=@sub, VAT=@vat, GrandTotal=@grand WHERE POID=@poid", con)

                cmd.Parameters.AddWithValue("@date", dtpPODate.Value.Date)
                cmd.Parameters.AddWithValue("@tax", cmbTaxType.Text)
                cmd.Parameters.AddWithValue("@sid", CInt(txtSupplierID.Text))
                cmd.Parameters.AddWithValue("@sname", txtSupName.Text)
                cmd.Parameters.AddWithValue("@addr", txtSupAddress.Text)
                cmd.Parameters.AddWithValue("@city", txtSupCity.Text)
                cmd.Parameters.AddWithValue("@contact", txtSupContact.Text)
                cmd.Parameters.AddWithValue("@bal", Val(txtSupBalance.Text))
                cmd.Parameters.AddWithValue("@terms", txtTerms.Text)
                cmd.Parameters.AddWithValue("@sub", Val(txtSubTotal.Text))
                cmd.Parameters.AddWithValue("@vat", Val(txtVATTotal.Text))
                cmd.Parameters.AddWithValue("@grand", Val(txtGrandTotal.Text))
                cmd.Parameters.AddWithValue("@poid", currentPOID)
                cmd.ExecuteNonQuery()

                ' Delete old items and re-insert
                Dim cmdDel As New SqlCommand("DELETE FROM PurchaseOrderItems WHERE POID=@poid", con)
                cmdDel.Parameters.AddWithValue("@poid", currentPOID)
                cmdDel.ExecuteNonQuery()

                For Each row As DataGridViewRow In dgvItems.Rows
                    Dim cmdItem As New SqlCommand(
                        "INSERT INTO PurchaseOrderItems (POID, ProductID, ProductName, Quantity, PricePerUnit, VATPercent, VAT, TotalAmount) " &
                        "VALUES (@poid, @pid, @pname, @qty, @price, @vatp, @vat, @total)", con)
                    cmdItem.Parameters.AddWithValue("@poid", currentPOID)
                    cmdItem.Parameters.AddWithValue("@pid", row.Cells("ProductID").Value)
                    cmdItem.Parameters.AddWithValue("@pname", row.Cells("ProductName").Value)
                    cmdItem.Parameters.AddWithValue("@qty", Val(row.Cells("Qty").Value))
                    cmdItem.Parameters.AddWithValue("@price", Val(row.Cells("PricePerUnit").Value))
                    cmdItem.Parameters.AddWithValue("@vatp", Val(row.Cells("VATPercent").Value))
                    cmdItem.Parameters.AddWithValue("@vat", Val(row.Cells("VAT").Value))
                    cmdItem.Parameters.AddWithValue("@total", Val(row.Cells("TotalAmount").Value))
                    cmdItem.ExecuteNonQuery()
                Next

                con.Close()
                MessageBox.Show("Purchase Order Updated Successfully!")
            End If

        Catch ex As Exception
            MessageBox.Show("Save error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' GET DATA BUTTON - Open PO List
    ' -------------------------------------------------------
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim f As New PurchaseOrderListForm
        If f.ShowDialog() = DialogResult.OK Then
            LoadPOToForm(f.SelectedPOID)
        End If
    End Sub

    ' -------------------------------------------------------
    ' LOAD A SAVED PO INTO THE FORM
    ' -------------------------------------------------------
    Public Sub LoadPOToForm(poid As Integer)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Load header
            Dim cmd As New SqlCommand("SELECT * FROM PurchaseOrders WHERE POID=@id", con)
            cmd.Parameters.AddWithValue("@id", poid)
            Dim dr As SqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then
                currentPOID = poid
                txtPONo.Text = dr("PONo").ToString()
                dtpPODate.Value = CDate(dr("PODate"))
                cmbTaxType.Text = dr("TaxType").ToString()
                txtSupplierID.Text = dr("SupplierID").ToString()
                txtSupName.Text = dr("SupplierName").ToString()
                txtSupAddress.Text = dr("Address").ToString()
                txtSupCity.Text = dr("City").ToString()
                txtSupContact.Text = dr("ContactNo").ToString()
                txtSupBalance.Text = CDbl(dr("Balance")).ToString("0.00")
                txtTerms.Text = dr("TermsAndConditions").ToString()
                txtSubTotal.Text = CDbl(dr("SubTotal")).ToString("0.00")
                txtVATTotal.Text = CDbl(dr("VAT")).ToString("0.00")
                txtGrandTotal.Text = CDbl(dr("GrandTotal")).ToString("0.00")
            End If
            dr.Close()

            ' Load items
            dgvItems.Rows.Clear()
            Dim cmdItems As New SqlCommand("SELECT * FROM PurchaseOrderItems WHERE POID=@id", con)
            cmdItems.Parameters.AddWithValue("@id", poid)
            Dim drItems As SqlDataReader = cmdItems.ExecuteReader()

            While drItems.Read()
                Dim row As Integer = dgvItems.Rows.Add()
                dgvItems.Rows(row).Cells("ProductID").Value = drItems("ProductID")
                dgvItems.Rows(row).Cells("ProductName").Value = drItems("ProductName").ToString()
                dgvItems.Rows(row).Cells("Qty").Value = CDbl(drItems("Quantity")).ToString("0.00")
                dgvItems.Rows(row).Cells("PricePerUnit").Value = CDbl(drItems("PricePerUnit")).ToString("0.00")
                dgvItems.Rows(row).Cells("VATPercent").Value = CDbl(drItems("VATPercent")).ToString("0.00")
                dgvItems.Rows(row).Cells("VAT").Value = CDbl(drItems("VAT")).ToString("0.00")
                dgvItems.Rows(row).Cells("TotalAmount").Value = CDbl(drItems("TotalAmount")).ToString("0.00")
            End While
            drItems.Close()
            con.Close()

            btnDeletePO.Enabled = True
            btnPrint.Enabled = True

        Catch ex As Exception
            MessageBox.Show("Load PO error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' DELETE PO
    ' -------------------------------------------------------
    Private Sub btnDeletePO_Click(sender As Object, e As EventArgs) Handles btnDeletePO.Click
        If currentPOID = 0 Then
            MessageBox.Show("No purchase order loaded!")
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to delete PO: " & txtPONo.Text & "?",
                           "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()
                ' Delete items first (FK constraint)
                Dim cmdItems As New SqlCommand("DELETE FROM PurchaseOrderItems WHERE POID=@id", con)
                cmdItems.Parameters.AddWithValue("@id", currentPOID)
                cmdItems.ExecuteNonQuery()

                Dim cmdPO As New SqlCommand("DELETE FROM PurchaseOrders WHERE POID=@id", con)
                cmdPO.Parameters.AddWithValue("@id", currentPOID)
                cmdPO.ExecuteNonQuery()
                con.Close()

                MessageBox.Show("Purchase Order Deleted Successfully!")
                ClearAllForm()

            Catch ex As Exception
                MessageBox.Show("Delete error: " & ex.Message)
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    ' -------------------------------------------------------
    ' PRINT BUTTON - A4 Print using PrintDocument
    ' -------------------------------------------------------
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If currentPOID = 0 Then
            MessageBox.Show("Please save or load a Purchase Order first!")
            Exit Sub
        End If

        Dim printer As New PurchaseOrderPrinter()
        printer.LoadData(currentPOID)
        printer.ShowPrint()
    End Sub


End Class