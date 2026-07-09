Imports System.Data.SqlClient

Public Class Form1
    'Dim con As New SqlConnection("Data Source=localhost\SQLEXPRESS;Initial Catalog=InternDay01DB;User ID=sa;Password=kaddyjimmy;TrustServerCertificate=True")

    'Form Load
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbActivePriceList.Items.Add("Yes")
        cmbActivePriceList.Items.Add("No")

        cmbActivePriceList.SelectedIndex = 1

        GenerateProductCode()
        ClearForm()

        'When form load automatically update and delete buttons disable
        btnUpdate.Enabled = False
        btnDelete.Enabled = False

        SetButtonState()
        LoadCategory()
        LoadTax()
        LoadSalesUnit()
        LoadPurchaseUnit()
    End Sub

    'change the colors of the update delete buttons when it is disabled
    Private Sub SetButtonState()

        'UPDATE BUTTON
        If btnUpdate.Enabled Then
            btnUpdate.BackColor = Color.Green
            btnUpdate.ForeColor = Color.White
        Else
            btnUpdate.BackColor = Color.LightGray
            btnUpdate.ForeColor = Color.DarkGray
        End If

        'DELETE BUTTON
        If btnDelete.Enabled Then
            btnDelete.BackColor = Color.Red
            btnDelete.ForeColor = Color.White
        Else
            btnDelete.BackColor = Color.LightGray
            btnDelete.ForeColor = Color.DarkGray
        End If

    End Sub

    'Auto Product Code
    Private Sub GenerateProductCode()
        txtProductCode.Text = "P" & DateTime.Now.Ticks.ToString().Substring(10)
    End Sub

    'To keep 0.00 format in cost fields----------------------------------------------------------------


    '+ button add new items

    Dim f As New CategoryForm
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        f.TableName = "Categories"
        f.ColumnName = "Name"
        f.ShowDialog()
    End Sub

    'tax form + button
    Dim t As New TaxForm
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        t.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        f.TableName = "PurchaseUnits"
        f.ColumnName = "Name"
        f.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        f.TableName = "SalesUnits"
        f.ColumnName = "Name"
        f.ShowDialog()
    End Sub

    'Save Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        con.Open()
        Dim query As String = "INSERT INTO Products(ProductCode, Alias, ProductName, Category, BrandName, TaxCommodity, Barcode, PurchaseUnit, PurchaseCost, SalesUnit, RetailCost, WholesaleCost, ReorderPoint, Color, Size, Margin, MarginPercent, ActivePriceList, Supplier) VALUES(@code, @name, @alias, @cat, @brand, @tax, @barcode, @punit, @pcost, @sunit, @rcost, @wcost, @reorder, @color, @size, @margin, @marginp, @active, @supplier)"
        Dim cmd As New SqlCommand(query, con)

        cmd.Parameters.AddWithValue("@code", txtProductCode.Text)
        cmd.Parameters.AddWithValue("@name", txtAlias.Text)
        cmd.Parameters.AddWithValue("@alias", txtProductName.Text)
        cmd.Parameters.AddWithValue("@cat", cmbCategory.Text)
        cmd.Parameters.AddWithValue("@brand", txtBrandName.Text)
        cmd.Parameters.AddWithValue("@tax", cmbTax.Text)
        cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text)
        cmd.Parameters.AddWithValue("@punit", cmbPurchaseUnit.Text)
        cmd.Parameters.AddWithValue("@pcost", Val(txtPurchaseCost.Text))
        cmd.Parameters.AddWithValue("@sunit", cmbSalesUnit.Text)
        cmd.Parameters.AddWithValue("@rcost", Val(txtRetailCost.Text))
        cmd.Parameters.AddWithValue("@wcost", Val(txtWholesaleCost.Text))
        cmd.Parameters.AddWithValue("@reorder", Val(txtReorderPoint.Text))
        cmd.Parameters.AddWithValue("@color", txtColor.Text)
        cmd.Parameters.AddWithValue("@size", txtSize.Text)
        cmd.Parameters.AddWithValue("@margin", Val(txtMargin.Text))
        cmd.Parameters.AddWithValue("@marginp", Val(txtMargin.Text))
        cmd.Parameters.AddWithValue("@active", cmbActivePriceList.Text)
        cmd.Parameters.AddWithValue("@supplier", cmbSupplier.Text)

        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Produt Saved Successfully")
        ClearForm()
        GenerateProductCode()
    End Sub

    Private Sub ClearForm()
        txtProductCode.Clear()
        txtAlias.Clear()
        txtProductName.Clear()
        txtBrandName.Clear()
        txtBarcode.Clear()
        txtPurchaseCost.Text = "0.00"
        txtRetailCost.Text = "0.00"
        txtWholesaleCost.Text = "0.00"
        txtReorderPoint.Clear()
        txtColor.Clear()
        txtSize.Clear()
        TextOriginalMargin.Text = "0.00"
        txtMargin.Text = "0.00"

        cmbCategory.SelectedIndex = -1
        cmbTax.SelectedIndex = -1
        cmbPurchaseUnit.SelectedIndex = -1
        cmbSalesUnit.SelectedIndex = -1
        cmbSupplier.SelectedIndex = -1

        GenerateProductCode()
    End Sub

    'calculate the profit margin
    Private Sub CalculateMargin()
        Dim purchase As Double = Val(txtPurchaseCost.Text)
        Dim retail As Double = Val(txtRetailCost.Text)

        If purchase > 0 Then
            Dim margin As Double = retail - purchase
            Dim marginPercent As Double = (margin / purchase) * 100

            TextOriginalMargin.Text = margin.ToString("0.00")
            txtMargin.Text = marginPercent.ToString("0.00")
        Else
            TextOriginalMargin.Text = "0.00"
            txtMargin.Text = "0.00"
        End If
    End Sub

    'auto get the calculated margines to text fields
    Private Sub txtRetailCost_TextChanged(sender As Object, e As EventArgs) Handles txtRetailCost.TextChanged
        CalculateMargin()
    End Sub

    Private Sub txtPurchaseCost_TextChanged(sender As Object, e As EventArgs) Handles txtPurchaseCost.TextChanged
        CalculateMargin()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New SupplierForm

        If f.ShowDialog() = DialogResult.OK Then
            cmbSupplier.Text = f.SelectedSupplierName
        End If
    End Sub

    'Get product data button
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim f As New ProductListForm

        If f.ShowDialog() = DialogResult.OK Then
            LoadProductToForm(f.SelectedRow)
        End If
    End Sub

    Private selectedProductID As Integer



    'Load data in to text boxes once the row clicked
    Private Sub LoadProductToForm(row As DataGridViewRow)
        selectedProductID = row.Cells("ProductID").Value

        txtProductCode.Text = row.Cells("ProductCode").Value.ToString()
        txtAlias.Text = row.Cells("ProductName").Value.ToString()
        txtProductName.Text = row.Cells("Alias").Value.ToString()
        cmbCategory.Text = row.Cells("Category").Value.ToString()
        txtBrandName.Text = row.Cells("BrandName").Value.ToString()
        cmbTax.Text = row.Cells("TaxCommodity").Value.ToString()
        txtBarcode.Text = row.Cells("Barcode").Value.ToString()
        cmbPurchaseUnit.Text = row.Cells("PurchaseUnit").Value.ToString()
        txtPurchaseCost.Text = row.Cells("PurchaseCost").Value.ToString()
        cmbSalesUnit.Text = row.Cells("SalesUnit").Value.ToString()
        txtRetailCost.Text = row.Cells("RetailCost").Value.ToString()
        txtWholesaleCost.Text = row.Cells("WholesaleCost").Value.ToString()
        txtReorderPoint.Text = row.Cells("ReorderPoint").Value.ToString()
        txtColor.Text = row.Cells("Color").Value.ToString()
        txtSize.Text = row.Cells("Size").Value.ToString()
        TextOriginalMargin.Text = row.Cells("Margin").Value.ToString()
        txtMargin.Text = row.Cells("MarginPercent").Value.ToString()
        cmbActivePriceList.Text = row.Cells("ActivePriceList").Value.ToString()
        cmbSupplier.Text = row.Cells("Supplier").Value.ToString()

        'Make enable update and delete buttons once click update
        btnUpdate.Enabled = True
        btnDelete.Enabled = True

        'change color of delete and update buttons when products loads to fields
        SetButtonState()

    End Sub

    'Product Update button
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
            con.Open()

            Dim query As String = "UPDATE Products SET 
        ProductName=@name, Alias=@alias, Category=@cat, BrandName=@brand,
        TaxCommodity=@tax, Barcode=@barcode, PurchaseUnit=@punit,
        PurchaseCost=@pcost, SalesUnit=@sunit, RetailCost=@rcost,
        WholesaleCost=@wcost, ReorderPoint=@reorder, Color=@color,
        Size=@size, Margin=@margin, MarginPercent=@marginp,
        ActivePriceList=@active, Supplier=@supplier
        WHERE ProductID=@id"

            Dim cmd As New SqlCommand(query, con)

            cmd.Parameters.AddWithValue("@id", selectedProductID)
            cmd.Parameters.AddWithValue("@name", txtAlias.Text)
            cmd.Parameters.AddWithValue("@alias", txtProductName.Text)
            cmd.Parameters.AddWithValue("@cat", cmbCategory.Text)
            cmd.Parameters.AddWithValue("@brand", txtBrandName.Text)
            cmd.Parameters.AddWithValue("@tax", cmbTax.Text)
            cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text)
            cmd.Parameters.AddWithValue("@punit", cmbPurchaseUnit.Text)
            cmd.Parameters.AddWithValue("@pcost", Val(txtPurchaseCost.Text))
            cmd.Parameters.AddWithValue("@sunit", cmbSalesUnit.Text)
            cmd.Parameters.AddWithValue("@rcost", Val(txtRetailCost.Text))
            cmd.Parameters.AddWithValue("@wcost", Val(txtWholesaleCost.Text))
            cmd.Parameters.AddWithValue("@reorder", Val(txtReorderPoint.Text))
            cmd.Parameters.AddWithValue("@color", txtColor.Text)
            cmd.Parameters.AddWithValue("@size", txtSize.Text)
            cmd.Parameters.AddWithValue("@margin", Val(TextOriginalMargin.Text))
            cmd.Parameters.AddWithValue("@marginp", Val(txtMargin.Text))
            cmd.Parameters.AddWithValue("@active", cmbActivePriceList.Text)
            cmd.Parameters.AddWithValue("@supplier", cmbSupplier.Text)

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Product Updated Successfully!")
            ClearForm()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    'Product delete button
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MessageBox.Show("Are you sure to delete?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()

                Dim cmd As New SqlCommand("DELETE FROM Products WHERE ProductID=@id", con)
                cmd.Parameters.AddWithValue("@id", selectedProductID)

                cmd.ExecuteNonQuery()
                con.Close()

                MessageBox.Show("Product Deleted Successfully!")

                'clear form after deleting and make update and delete buttons disable
                ClearForm()
                btnUpdate.Enabled = False
                btnDelete.Enabled = False

                SetButtonState()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    'load data from category table to the dropdown list when form loads
    Private Sub LoadCategory()
        Dim sda As New SqlDataAdapter("SELECT Name FROM Categories", con)
        Dim dt As New DataTable
        sda.Fill(dt)

        cmbCategory.Items.Clear()

        For Each row As DataRow In dt.Rows
            cmbCategory.Items.Add(row("Name").ToString())
        Next
    End Sub

    Private Sub LoadPurchaseUnit()
        Dim sda As New SqlDataAdapter("SELECT Name FROM PurchaseUnits", con)
        Dim dt As New DataTable
        sda.Fill(dt)

        cmbPurchaseUnit.Items.Clear()

        For Each row As DataRow In dt.Rows
            cmbPurchaseUnit.Items.Add(row("Name").ToString())
        Next
    End Sub

    Private Sub LoadSalesUnit()
        Dim sda As New SqlDataAdapter("SELECT Name FROM SalesUnits", con)
        Dim dt As New DataTable
        sda.Fill(dt)

        cmbSalesUnit.Items.Clear()

        For Each row As DataRow In dt.Rows
            cmbSalesUnit.Items.Add(row("Name").ToString())
        Next
    End Sub



    'Load tax data from db to dropdown when for loads

    Private Sub LoadTax()
        Try
            Dim query As String = "SELECT TaxName FROM Taxes"
            Dim sda As New SqlDataAdapter(query, con)
            Dim dt As New DataTable
            sda.Fill(dt)

            cmbTax.Items.Clear()

            For Each row As DataRow In dt.Rows
                cmbTax.Items.Add(row("TaxName").ToString())
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


End Class
