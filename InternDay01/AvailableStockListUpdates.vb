Imports System.Data.SqlClient

Public Class AvailableStockListUpdates

    ' ─────────────────────────────────────────────
    '  FORM LOAD — show today's adjustments
    ' ─────────────────────────────────────────────
    Private Sub AvailableStockListUpdates_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set date pickers to today
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today

        ' Load today's data immediately
        LoadUpdates()
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD UPDATES
    '  Joins StockAdjustments → Products → Suppliers
    '  Filters by date range and optional product name
    ' ─────────────────────────────────────────────
    Private Sub LoadUpdates(Optional productName As String = "")
        Try
            con.Open()

            ' We need the OLD retail cost. Since we store NewRetailCost in the
            ' adjustment row, the "old" retail cost at the time of that adjustment
            ' is whatever RetailCost was before — we can approximate it as the
            ' PREVIOUS adjustment's NewRetailCost, or if none, the current
            ' Products.RetailCost (for rows where NewRetailCost IS NULL, the
            ' retail price did not change so current = old for display).
            '
            ' Simplest readable approach: show current RetailCost as "Old Retail"
            ' when no price change occurred (NewRetailCost IS NULL), and show
            ' the stored NewRetailCost as "New Retail" when a change was recorded.

            Dim query As String = "
SELECT
    sa.AdjID,
    p.ProductName,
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
        SELECT ISNULL(SUM(sa2.AdjQty), 0)
        FROM StockAdjustments sa2
        WHERE sa2.ProductID = p.ProductID
          AND sa2.AdjDate < sa.AdjDate
    ) AS OldQty,
    (
        SELECT ISNULL(SUM(pi3b.Quantity), 0)
        FROM PurchaseItems pi3b
        WHERE pi3b.ProductID = p.ProductID
    )
    -
    (
        SELECT ISNULL(SUM(prib.Qty), 0)
        FROM PurchaseReturnItems prib
        WHERE prib.ProductID = p.ProductID
    )
    +
    (
        SELECT ISNULL(SUM(sa3.AdjQty), 0)
        FROM StockAdjustments sa3
        WHERE sa3.ProductID = p.ProductID
          AND sa3.AdjDate <= sa.AdjDate
    ) AS NewQty,
    ISNULL(sa.OldRetailCost, p.RetailCost) AS OldRetailCost,
ISNULL(sa.NewRetailCost, p.RetailCost) AS NewRetailCost,
    ISNULL(sa.NewRetailCost, p.RetailCost) AS NewRetailCost,
    sa.AdjQty,
    sa.Reason,
    sa.AdjDate
FROM StockAdjustments sa
INNER JOIN Products p ON sa.ProductID = p.ProductID
WHERE CAST(sa.AdjDate AS DATE) >= @fromDate
  AND CAST(sa.AdjDate AS DATE) <= @toDate"

            If productName <> "" Then
                query &= " AND p.ProductName LIKE '%" & productName & "%'"
            End If

            query &= " ORDER BY sa.AdjDate DESC"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@fromDate", dtpFrom.Value.Date)
            cmd.Parameters.AddWithValue("@toDate", dtpTo.Value.Date)

            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt
            con.Close()

            ' Hide technical columns not needed by user
            If DataGridView1.Columns.Contains("AdjID") Then
                DataGridView1.Columns("AdjID").Visible = False
            End If
            If DataGridView1.Columns.Contains("AdjQty") Then
                DataGridView1.Columns("AdjQty").Visible = False
            End If

            ' Friendly column headers
            If DataGridView1.Columns.Contains("ProductName") Then
                DataGridView1.Columns("ProductName").HeaderText = "Product Name"
            End If
            If DataGridView1.Columns.Contains("SupplierName") Then
                DataGridView1.Columns("SupplierName").HeaderText = "Supplier"
            End If
            If DataGridView1.Columns.Contains("OldQty") Then
                DataGridView1.Columns("OldQty").HeaderText = "Old Qty"
            End If
            If DataGridView1.Columns.Contains("NewQty") Then
                DataGridView1.Columns("NewQty").HeaderText = "New Qty"
            End If
            If DataGridView1.Columns.Contains("OldRetailCost") Then
                DataGridView1.Columns("OldRetailCost").HeaderText = "Old Retail Cost"
            End If
            If DataGridView1.Columns.Contains("NewRetailCost") Then
                DataGridView1.Columns("NewRetailCost").HeaderText = "New Retail Cost"
            End If
            If DataGridView1.Columns.Contains("Reason") Then
                DataGridView1.Columns("Reason").HeaderText = "Reason"
            End If
            If DataGridView1.Columns.Contains("AdjDate") Then
                DataGridView1.Columns("AdjDate").HeaderText = "Adjusted On"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  SEARCH BUTTON
    ' ─────────────────────────────────────────────
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If dtpFrom.Value.Date > dtpTo.Value.Date Then
            MessageBox.Show("'From' date cannot be later than 'To' date.",
                            "Invalid Date Range",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        LoadUpdates(txtProductName.Text.Trim())
    End Sub

    ' ─────────────────────────────────────────────
    '  OPTIONAL: live filter as user types
    ' ─────────────────────────────────────────────
    Private Sub txtProductName_TextChanged(sender As Object, e As EventArgs) Handles txtProductName.TextChanged
        ' Only auto-search if user has typed 3+ chars or cleared the box
        If txtProductName.Text.Trim().Length >= 3 OrElse txtProductName.Text.Trim() = "" Then
            LoadUpdates(txtProductName.Text.Trim())
        End If
    End Sub

End Class