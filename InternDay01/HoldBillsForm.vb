Imports System.Data.SqlClient

Public Class HoldBillsForm

    Public SelectedHoldID As Integer = 0

    Private holdsTable As New DataTable()

    Private Sub HoldBillsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadHolds()
    End Sub

    Private Sub SetupGrid()
        dgvHolds.DataSource = holdsTable
        dgvHolds.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHolds.ReadOnly = True
        dgvHolds.AllowUserToAddRows = False
        dgvHolds.RowHeadersVisible = False
        dgvHolds.MultiSelect = False
        dgvHolds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvHolds.BackgroundColor = Color.White
        dgvHolds.BorderStyle = BorderStyle.None
        dgvHolds.GridColor = Color.LightGray
        dgvHolds.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvHolds.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvHolds.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvHolds.EnableHeadersVisualStyles = False
    End Sub

    Private Sub LoadHolds()
        holdsTable.Clear()
        holdsTable.Columns.Clear()

        Try
            Dim sda As New SqlDataAdapter("
                SELECT 
                    h.HoldID,
                    h.HoldDate        AS [Date],
                    h.CustomerName    AS [Customer],
                    h.BillDiscount    AS [Bill Disc %],
                    COUNT(i.HoldItemID) AS [Items],
                    SUM(i.Total)      AS [Sub Total],
                    h.TillID          AS [Till ID],
                    h.OperatorID      AS [Operator]
                FROM HeldTransactions h
                LEFT JOIN HeldTransactionItems i ON h.HoldID = i.HoldID
                WHERE h.IsLoaded = 0
                GROUP BY h.HoldID, h.HoldDate, h.CustomerName, 
                         h.BillDiscount, h.TillID, h.OperatorID
                ORDER BY h.HoldDate DESC", con)

            sda.Fill(holdsTable)
            dgvHolds.DataSource = holdsTable

            ' Hide HoldID column from user but keep for reference
            If dgvHolds.Columns.Contains("HoldID") Then
                dgvHolds.Columns("HoldID").Visible = False
            End If

            dgvHolds.Columns("Sub Total").DefaultCellStyle.Format = "N2"
            dgvHolds.Columns("Bill Disc %").DefaultCellStyle.Format = "N2"

            lblCount.Text = "Held Transactions: " & holdsTable.Rows.Count

        Catch ex As Exception
            MessageBox.Show("Error loading held transactions: " & ex.Message)
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvHolds.SelectedRows.Count = 0 Then Return

        Dim holdID As Integer = CInt(dgvHolds.SelectedRows(0).Cells("HoldID").Value)

        If MessageBox.Show("Delete this held transaction permanently?", "Delete Hold",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()
                ' Items delete automatically due to CASCADE
                Dim cmd As New SqlCommand("DELETE FROM HeldTransactions WHERE HoldID = @id", con)
                cmd.Parameters.AddWithValue("@id", holdID)
                cmd.ExecuteNonQuery()
                con.Close()
                LoadHolds()
            Catch ex As Exception
                If con.State = ConnectionState.Open Then con.Close()
                MessageBox.Show("Error deleting hold: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub dgvHolds_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHolds.CellClick

        If e.RowIndex < 0 Then Exit Sub

        SelectedHoldID = CInt(dgvHolds.Rows(e.RowIndex).Cells("HoldID").Value)

        Me.DialogResult = DialogResult.OK
        Me.Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class