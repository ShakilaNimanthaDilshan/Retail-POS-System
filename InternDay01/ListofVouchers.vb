Imports System.Data.SqlClient
Imports System.IO

Public Class ListofVouchers

    ' Holds the ExpenseID selected by the caller (VoucherExpenceForm reads this)
    Public SelectedExpenseID As Integer = 0

    ' =========================================================
    '  FORM LOAD — default load today's vouchers
    ' =========================================================
    Private Sub ListofVouchers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadVoucherNosCombo()
        ' Default date range = today
        dtpFrom.Value = Date.Today
        dtpTo.Value = Date.Today
        LoadVouchers()
    End Sub

    ' =========================================================
    '  GRID SETUP
    ' =========================================================
    Private Sub SetupGrid()
        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("colExpenseID", "Voucher ID")
        DataGridView1.Columns.Add("colVoucherNo", "Voucher No")
        DataGridView1.Columns.Add("colDate", "Voucher Date")
        DataGridView1.Columns.Add("colName", "Name")
        DataGridView1.Columns.Add("colDetails", "Details")
        DataGridView1.Columns.Add("colPayMode", "Payment Mode")
        DataGridView1.Columns.Add("colSubTotal", "Sub Total")

        DataGridView1.Columns("colExpenseID").Visible = False
        DataGridView1.Columns("colVoucherNo").Width = 100
        DataGridView1.Columns("colDate").Width = 100
        DataGridView1.Columns("colName").Width = 120
        DataGridView1.Columns("colDetails").Width = 150
        DataGridView1.Columns("colPayMode").Width = 100
        DataGridView1.Columns("colSubTotal").Width = 100
        DataGridView1.Columns("colSubTotal").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.ReadOnly = True
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ' =========================================================
    '  LOAD VOUCHER NOs INTO COMBO (only what's in grid / DB)
    ' =========================================================
    Private Sub LoadVoucherNosCombo()
        cmbVoucherNo.Items.Clear()
        cmbVoucherNo.Items.Add("")   ' blank = all
        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "SELECT VoucherNo FROM Expenses ORDER BY VoucherNo", con)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                cmbVoucherNo.Items.Add(dr("VoucherNo").ToString())
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading voucher nos: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  LOAD VOUCHERS INTO GRID
    ' =========================================================
    Private Sub LoadVouchers(Optional voucherNo As String = "",
                              Optional fromDate As Date = Nothing,
                              Optional toDate As Date = Nothing)

        DataGridView1.Rows.Clear()

        ' Default to today if not supplied
        If fromDate = Nothing Then fromDate = Date.Today
        If toDate = Nothing Then toDate = Date.Today

        Try
            con.Open()
            Dim sql As String =
                "SELECT e.ExpenseID, e.VoucherNo, e.ExpenseDate, e.Name, e.Details, e.PaymentMode, " &
                "       ISNULL((SELECT SUM(Amount) FROM ExpenseItems WHERE ExpenseID = e.ExpenseID), 0) AS SubTotal " &
                "FROM Expenses e " &
                "WHERE e.ExpenseDate BETWEEN @fd AND @td "

            If voucherNo <> "" Then
                sql &= "AND e.VoucherNo = @vno "
            End If
            sql &= "ORDER BY e.ExpenseDate, e.VoucherNo"

            Dim cmd As New SqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@fd", fromDate.Date)
            cmd.Parameters.AddWithValue("@td", toDate.Date)
            If voucherNo <> "" Then
                cmd.Parameters.AddWithValue("@vno", voucherNo)
            End If

            Dim dr As SqlDataReader = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(
                    dr("ExpenseID").ToString(),
                    dr("VoucherNo").ToString(),
                    CDate(dr("ExpenseDate")).ToShortDateString(),
                    dr("Name").ToString(),
                    dr("Details").ToString(),
                    dr("PaymentMode").ToString(),
                    CDec(dr("SubTotal")).ToString("N2")
                )
            End While
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading vouchers: " & ex.Message,
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            con.Close()
        End Try
    End Sub

    ' =========================================================
    '  SEARCH BUTTON
    ' =========================================================
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim vno As String = ""
        If cmbVoucherNo.SelectedItem IsNot Nothing Then
            vno = cmbVoucherNo.SelectedItem.ToString()
        End If
        LoadVouchers(vno, dtpFrom.Value, dtpTo.Value)
    End Sub

    ' =========================================================
    '  RESET BUTTON — clear filters, show today
    ' =========================================================
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        cmbVoucherNo.SelectedIndex = 0
        dtpFrom.Value = Date.Today
        dtpTo.Value = Date.Today
        LoadVouchers()
    End Sub

    ' =========================================================
    '  EXPORT EXCEL
    ' =========================================================
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("No data to export.", "Info",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel Files (*.csv)|*.csv"
        sfd.FileName = "Vouchers_" & Date.Today.ToString("yyyyMMdd")
        If sfd.ShowDialog() <> DialogResult.OK Then Return

        Try
            Using sw As New StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)
                ' Header row
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In DataGridView1.Columns
                    If col.Visible Then headers.Add("""" & col.HeaderText & """")
                Next
                sw.WriteLine(String.Join(",", headers))

                ' Data rows
                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim cells As New List(Of String)
                    For Each col As DataGridViewColumn In DataGridView1.Columns
                        If col.Visible Then
                            Dim val As String = row.Cells(col.Index).Value?.ToString().Replace("""", """""")
                            cells.Add("""" & val & """")
                        End If
                    Next
                    sw.WriteLine(String.Join(",", cells))
                Next
            End Using

            MessageBox.Show("Exported successfully!" & vbCrLf & sfd.FileName,
                            "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Open in default app (Excel)
            Process.Start(sfd.FileName)

        Catch ex As Exception
            MessageBox.Show("Export error: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================
    '  ROW CLICK — pass ExpenseID back to VoucherExpenceForm
    ' =========================================================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        SelectedExpenseID = CInt(DataGridView1.Rows(e.RowIndex).Cells("colExpenseID").Value)

        ' Tell the owner form to load this voucher
        If Me.Owner IsNot Nothing AndAlso TypeOf Me.Owner Is VoucherExpenceForm Then
            CType(Me.Owner, VoucherExpenceForm).LoadVoucherByID(SelectedExpenseID)
            Me.Close()
        End If
    End Sub

End Class