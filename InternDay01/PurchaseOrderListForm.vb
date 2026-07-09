Imports System.Data.SqlClient

' ================================================================
' PurchaseOrderListForm.vb
' ================================================================
' DESIGNER SETUP INSTRUCTIONS:
' -----------------------------------------------------------------
' Form Name   : PurchaseOrderListForm
' Form Size   : 950 x 550
' StartPosition: CenterParent
' -----------------------------------------------------------------
' Controls:
'   Label "Search By Supplier Name:"  txtSearchSupplier  (TextBox)
'   Label "From:"     dtpFrom   (DateTimePicker, Format=Short)
'   Label "To:"       dtpTo     (DateTimePicker, Format=Short)
'   Button "Get Data" btnGetData  BackColor=DodgerBlue
'   Button "Reset"    btnReset    BackColor=Gray
'   Button "Export Excel" btnExcel  BackColor=Green
'   DataGridView      dgvPO       (ReadOnly, FullRowSelect)
'   Button "Select"   btnSelect   BackColor=Green
'   Button "Delete"   btnDeleteSelected  BackColor=Red
' ================================================================

Public Class PurchaseOrderListForm

    Public SelectedPOID As Integer = 0

    Private Sub PurchaseOrderListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFrom.Value = DateTime.Today.AddMonths(-1)
        dtpTo.Value = DateTime.Today

        SetupGrid()
        LoadPOs()
    End Sub

    Private Sub SetupGrid()
        dgvPO.Columns.Clear()
        dgvPO.AllowUserToAddRows = False
        dgvPO.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPO.ReadOnly = True
        dgvPO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Hidden POID
        Dim colID As New DataGridViewTextBoxColumn()
        colID.Name = "POID"
        colID.HeaderText = "POID"
        colID.Visible = False
        dgvPO.Columns.Add(colID)

        Dim cols() As String = {"PONo", "Date", "SupplierID", "Supplier Name", "Address", "City", "Contact No", "Terms & Conditions", "Sub Total", "VAT", "Grand Total"}
        For Each c As String In cols
            Dim col As New DataGridViewTextBoxColumn()
            col.Name = c.Replace(" ", "")
            col.HeaderText = c
            dgvPO.Columns.Add(col)
        Next
    End Sub

    Private Sub LoadPOs(Optional searchSupplier As String = "", Optional fromDate As Date = Nothing, Optional toDate As Date = Nothing)
        Try
            If fromDate = Nothing Then fromDate = DateTime.Today.AddMonths(-1)
            If toDate = Nothing Then toDate = DateTime.Today

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "SELECT POID, PONo, PODate, SupplierID, SupplierName, Address, City, ContactNo, TermsAndConditions, SubTotal, VAT, GrandTotal " &
                                  "FROM PurchaseOrders WHERE PODate BETWEEN @from AND @to "

            If searchSupplier <> "" Then
                query &= "AND SupplierName LIKE @sup "
            End If
            query &= "ORDER BY POID DESC"

            Dim cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@from", fromDate.Date)
            cmd.Parameters.AddWithValue("@to", toDate.Date)
            If searchSupplier <> "" Then
                cmd.Parameters.AddWithValue("@sup", "%" & searchSupplier & "%")
            End If

            Dim sda As New SqlDataAdapter(cmd)
            Dim dt As New DataTable
            sda.Fill(dt)
            con.Close()

            dgvPO.Rows.Clear()
            For Each dr As DataRow In dt.Rows
                Dim row As Integer = dgvPO.Rows.Add()
                dgvPO.Rows(row).Cells("POID").Value = dr("POID")
                dgvPO.Rows(row).Cells("PONo").Value = dr("PONo").ToString()
                dgvPO.Rows(row).Cells("Date").Value = CDate(dr("PODate")).ToString("dd/MM/yyyy")
                dgvPO.Rows(row).Cells("SupplierID").Value = dr("SupplierID").ToString()
                dgvPO.Rows(row).Cells("SupplierName").Value = dr("SupplierName").ToString()
                dgvPO.Rows(row).Cells("Address").Value = dr("Address").ToString()
                dgvPO.Rows(row).Cells("City").Value = dr("City").ToString()
                dgvPO.Rows(row).Cells("ContactNo").Value = dr("ContactNo").ToString()
                dgvPO.Rows(row).Cells("Terms&Conditions").Value = dr("TermsAndConditions").ToString()
                dgvPO.Rows(row).Cells("SubTotal").Value = CDbl(dr("SubTotal")).ToString("0.00")
                dgvPO.Rows(row).Cells("VAT").Value = CDbl(dr("VAT")).ToString("0.00")
                dgvPO.Rows(row).Cells("GrandTotal").Value = CDbl(dr("GrandTotal")).ToString("0.00")
            Next

        Catch ex As Exception
            MessageBox.Show("Load error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' GET DATA button
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        LoadPOs(txtSearchSupplier.Text.Trim(), dtpFrom.Value, dtpTo.Value)
    End Sub

    ' RESET button
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearchSupplier.Text = ""
        dtpFrom.Value = DateTime.Today.AddMonths(-1)
        dtpTo.Value = DateTime.Today
        LoadPOs()
    End Sub

    ' Double-click or Select button to open
    Private Sub dgvPO_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPO.CellDoubleClick
        SelectPO()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        SelectPO()
    End Sub

    Private Sub SelectPO()
        If dgvPO.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a row first!")
            Exit Sub
        End If
        SelectedPOID = CInt(dgvPO.CurrentRow.Cells("POID").Value)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    ' DELETE SELECTED PO
    Private Sub btnDeleteSelected_Click(sender As Object, e As EventArgs) Handles btnDeleteSelected.Click
        If dgvPO.CurrentRow Is Nothing Then
            MessageBox.Show("Select a row to delete!")
            Exit Sub
        End If

        Dim poid As Integer = CInt(dgvPO.CurrentRow.Cells("POID").Value)
        Dim pono As String = dgvPO.CurrentRow.Cells("PONo").Value.ToString()

        If MessageBox.Show("Delete Purchase Order: " & pono & "?",
                           "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                If con.State = ConnectionState.Open Then con.Close()
                con.Open()
                Dim cmdItems As New SqlCommand("DELETE FROM PurchaseOrderItems WHERE POID=@id", con)
                cmdItems.Parameters.AddWithValue("@id", poid)
                cmdItems.ExecuteNonQuery()

                Dim cmdPO As New SqlCommand("DELETE FROM PurchaseOrders WHERE POID=@id", con)
                cmdPO.Parameters.AddWithValue("@id", poid)
                cmdPO.ExecuteNonQuery()
                con.Close()

                MessageBox.Show("Deleted Successfully!")
                LoadPOs(txtSearchSupplier.Text.Trim(), dtpFrom.Value, dtpTo.Value)
            Catch ex As Exception
                MessageBox.Show("Delete error: " & ex.Message)
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    ' EXPORT TO EXCEL (CSV method - no extra DLL needed)
    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Try
            Dim sfd As New SaveFileDialog()
            sfd.Filter = "CSV File|*.csv"
            sfd.FileName = "PurchaseOrders_" & DateTime.Now.ToString("yyyyMMdd_HHmmss")

            If sfd.ShowDialog() = DialogResult.OK Then
                Dim sb As New System.Text.StringBuilder()

                ' Header row
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvPO.Columns
                    If col.Visible Then headers.Add(col.HeaderText)
                Next
                sb.AppendLine(String.Join(",", headers))

                ' Data rows
                For Each row As DataGridViewRow In dgvPO.Rows
                    Dim cells As New List(Of String)
                    For Each col As DataGridViewColumn In dgvPO.Columns
                        If col.Visible Then
                            Dim cellVal As String = ""

                            If row.Cells(col.Index).Value IsNot Nothing Then
                                cellVal = row.Cells(col.Index).Value.ToString()
                            End If
                            ' Escape commas
                            If cellVal.Contains(",") Then cellVal = """" & cellVal & """"
                            cells.Add(cellVal)
                        End If
                    Next
                    sb.AppendLine(String.Join(",", cells))
                Next

                IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("Exported successfully to: " & sfd.FileName)
            End If
        Catch ex As Exception
            MessageBox.Show("Export error: " & ex.Message)
        End Try
    End Sub

End Class