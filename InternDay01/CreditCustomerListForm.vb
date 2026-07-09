Imports System.Data.SqlClient

Public Class CreditCustomerListForm

    Public SelectedCustomerID As String = ""
    Public SelectedCustomerName As String = ""
    Public SelectedContactNo As String = ""
    Public SelectedBalance As Decimal = 0

    Private custTable As New DataTable()

    Private Sub CreditCustomerListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Credit Customers List"
        SetupGrid()
        LoadAll()
    End Sub

    Private Sub SetupGrid()
        dgvList.AllowUserToAddRows = False
        dgvList.ReadOnly = True
        dgvList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvList.RowHeadersVisible = False
        dgvList.BackgroundColor = Color.White
        dgvList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
        dgvList.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvList.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvList.EnableHeadersVisualStyles = False
    End Sub

    Private Sub LoadAll()
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT CustomerID, CustomerName, Address, ContactNo, IsActive, RegisteredDate,
                        Balance
                 FROM vw_CreditCustomerBalance
                 WHERE IsActive = 1
                 ORDER BY CustomerName", con)
            custTable = New DataTable()
            sda.Fill(custTable)
            dgvList.DataSource = custTable
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    ' ── AUTO SEARCH ──────────────────────────────
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim f As String = txtSearch.Text.Trim().Replace("'", "''")
        If f = "" Then
            custTable.DefaultView.RowFilter = ""
        Else
            custTable.DefaultView.RowFilter =
                "CustomerName LIKE '%" & f & "%' OR ContactNo LIKE '%" & f & "%'"
        End If
    End Sub

    ' ── RESET ────────────────────────────────────
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Clear()
        custTable.DefaultView.RowFilter = ""
    End Sub

    ' ── ROW DOUBLE-CLICK → SELECT ─────────────────
    Private Sub dgvList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvList.CellDoubleClick
        If e.RowIndex < 0 Then Return
        SelectRow(e.RowIndex)
    End Sub

    Private Sub dgvList_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvList.CellClick
        If e.RowIndex < 0 Then Return

        Dim row = custTable.Rows(e.RowIndex)

        SelectedCustomerID = row("CustomerID").ToString()
        SelectedCustomerName = row("CustomerName").ToString()
        SelectedContactNo = row("ContactNo").ToString()
        SelectedBalance = CDec(row("Balance"))

        ' 🔥 THIS IS THE KEY
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub SelectRow(idx As Integer)
        Dim row = custTable.Rows(idx)
        SelectedCustomerID = row("CustomerID").ToString()
        SelectedCustomerName = row("CustomerName").ToString()
        SelectedContactNo = row("ContactNo").ToString()
        SelectedBalance = CDec(row("Balance"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub



End Class