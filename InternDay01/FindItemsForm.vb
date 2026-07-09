Imports System.Data.SqlClient

Public Class FindItemsForm

    ' Values returned to POSForm after selection
    Public SelectedProductID As Integer = 0
    Public SelectedProductName As String = ""
    Public SelectedPrice As Decimal = 0
    Public SelectedStock As Decimal = 0

    Private _initialSearch As String
    Private _itemsTable As New DataTable()

    Public Sub New(initialSearch As String)
        InitializeComponent()
        _initialSearch = initialSearch
    End Sub

    Private Sub FindItemsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        txtSearch.Text = _initialSearch
        SearchItems(_initialSearch)
        txtSearch.Focus()
        txtSearch.SelectAll()

        If dgvItems.Rows.Count > 0 Then
            dgvItems.Rows(0).Selected = True
            dgvItems.CurrentCell = dgvItems.Rows(0).Cells(0)
        End If

        Me.KeyPreview = True
    End Sub

    'keydown on search box: down arrow moves to grid
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown

        If dgvItems.Rows.Count = 0 Then Return

        If e.KeyCode = Keys.Down Then
            dgvItems.Focus()
            dgvItems.CurrentCell = dgvItems.Rows(0).Cells(0)
            e.SuppressKeyPress = True
        End If

    End Sub

    ' ──────────────────────────────────────────────
    '  GRID SETUP
    ' ──────────────────────────────────────────────
    Private Sub SetupGrid()
        dgvItems.AutoGenerateColumns = False
        dgvItems.Columns.Clear()

        dgvItems.MultiSelect = False
        dgvItems.StandardTab = True
        dgvItems.TabStop = True

        Dim cols As Object()() = {
    New Object() {"colID", "Product ID", "ProductID", 80, ""},
    New Object() {"colName", "Product Name", "ProductName", 220, ""},
    New Object() {"colBarcode", "Barcode", "Barcode", 110, ""},
    New Object() {"colRate", "Retail Rate", "RetailCost", 110, "N2"},
    New Object() {"colWhole", "Wholesale Rate", "WholesaleCost", 110, "N2"},
    New Object() {"colUnit", "Sales Unit", "SalesUnit", 90, ""},
    New Object() {"colStock", "Available Qty", "Stock", 100, "N2"},
    New Object() {"colPurch", "Purchase Rate", "PurchaseCost", 110, "N2"}
}

        For Each c As Object() In cols
            Dim col As New DataGridViewTextBoxColumn()
            col.Name = c(0).ToString()
            col.HeaderText = c(1).ToString()
            col.DataPropertyName = c(2).ToString()
            col.Width = CInt(c(3))
            If c(4).ToString() <> "" Then
                col.DefaultCellStyle.Format = c(4).ToString()
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            dgvItems.Columns.Add(col)
        Next

        ' Grid style
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvItems.RowHeadersVisible = False
        dgvItems.AllowUserToAddRows = False
        dgvItems.ReadOnly = True
        dgvItems.BackgroundColor = Color.White
        dgvItems.BorderStyle = BorderStyle.None
        dgvItems.GridColor = Color.LightGray
        dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvItems.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvItems.EnableHeadersVisualStyles = False
        dgvItems.RowTemplate.Height = 28
        dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 255)

        AddHandler dgvItems.DataBindingComplete, AddressOf ColorOutOfStockRows
    End Sub

    Private Sub ColorOutOfStockRows(sender As Object, e As EventArgs)
        For Each row As DataGridViewRow In dgvItems.Rows
            If row.DataBoundItem IsNot Nothing Then
                Dim dr As DataRow = CType(row.DataBoundItem, DataRowView).Row
                If CDec(dr("Stock")) <= 0 Then
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 210, 210)
                    row.DefaultCellStyle.ForeColor = Color.DarkRed
                End If
            End If
        Next
    End Sub

    ' ──────────────────────────────────────────────
    '  SEARCH
    ' ──────────────────────────────────────────────
    Private Sub SearchItems(searchText As String)
        If searchText.Trim() = "" Then
            dgvItems.DataSource = Nothing
            lblCount.Text = "0 item(s)"
            Return
        End If
        Try
            _itemsTable = New DataTable()

            Dim sda As New SqlDataAdapter("
                SELECT 
                    p.ProductID,
                    p.ProductName,
                    ISNULL(p.Barcode, '')           AS Barcode,
                    ISNULL(p.RetailCost, 0)         AS RetailCost,
                    ISNULL(p.WholesaleCost, 0)      AS WholesaleCost,
                    ISNULL(p.SalesUnit, 'PCS')      AS SalesUnit,
                    ISNULL(p.PurchaseCost, 0)       AS PurchaseCost,
                    (SELECT ISNULL(SUM(pi.Quantity),0) FROM PurchaseItems pi WHERE pi.ProductID = p.ProductID) -
                    (SELECT ISNULL(SUM(pri.Qty),0) FROM PurchaseReturnItems pri WHERE pri.ProductID = p.ProductID) +
                    (SELECT ISNULL(SUM(sa.AdjQty),0) FROM StockAdjustments sa WHERE sa.ProductID = p.ProductID)
                        AS Stock
                FROM Products p
                WHERE p.ProductName LIKE @search
                   OR p.Barcode     LIKE @search
                ORDER BY p.ProductName", con)

            sda.SelectCommand.Parameters.AddWithValue("@search", "%" & searchText.Trim() & "%")
            sda.Fill(_itemsTable)

            dgvItems.DataSource = _itemsTable
            lblCount.Text = _itemsTable.Rows.Count & " item(s) found"

        Catch ex As Exception
            MessageBox.Show("Search error: " & ex.Message)
        End Try
    End Sub


    'auto search as user types
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        SearchItems(txtSearch.Text)
    End Sub

    ' ──────────────────────────────────────────────
    '  SELECTION
    ' ──────────────────────────────────────────────

    Private Sub dgvItems_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvItems.CellClick
        If e.RowIndex >= 0 Then
            SelectCurrentRow()
        End If
    End Sub


    Private Sub dgvItems_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvItems.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SelectCurrentRow()
        End If

        ' Move focus back to search
        If e.KeyCode = Keys.Escape Then
            txtSearch.Focus()
        End If

    End Sub

    Private Sub SelectCurrentRow()
        If dgvItems.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item first.", "No Selection",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim rowIndex As Integer = dgvItems.SelectedRows(0).Index
        Dim dr As DataRow = _itemsTable.Rows(rowIndex)

        Dim stock As Decimal = CDec(dr("Stock"))
        If stock <= 0 Then
            MessageBox.Show("This item is out of stock!", "Out of Stock",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        SelectedProductID = CInt(dr("ProductID"))
        SelectedProductName = dr("ProductName").ToString()
        SelectedPrice = CDec(dr("RetailCost"))
        SelectedStock = stock

        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        SelectedProductID = 0
        Me.Close()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Text = ""
        SearchItems("") ' show all

        txtSearch.Focus()
    End Sub
End Class