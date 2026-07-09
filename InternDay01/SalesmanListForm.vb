Imports System.Data.SqlClient
Imports System.IO

Public Class SalesmanListForm

    Public SelectedSalesmanID As String = ""
    Public SelectedSalesmanName As String = ""

    Private Sub SalesmanListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupGrid()
        LoadSalesmans("")
    End Sub

    Private Sub SetupGrid()
        dgvSalesmans.AutoGenerateColumns = False
        dgvSalesmans.Columns.Clear()

        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colID", .HeaderText = "Salesman ID", .DataPropertyName = "SalesmanID", .Width = 90})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colName", .HeaderText = "Salesman Name", .DataPropertyName = "SalesmanName", .Width = 160})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colAddress", .HeaderText = "Address", .DataPropertyName = "Address", .Width = 140})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colCity", .HeaderText = "City", .DataPropertyName = "City", .Width = 100})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colState", .HeaderText = "State", .DataPropertyName = "State", .Width = 80})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colPostal", .HeaderText = "Postal Code", .DataPropertyName = "PostalCode", .Width = 80})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colContact", .HeaderText = "Contact No", .DataPropertyName = "ContactNo", .Width = 110})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colEmail", .HeaderText = "Email ID", .DataPropertyName = "EmailID", .Width = 150})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colComm", .HeaderText = "Commission %", .DataPropertyName = "CommissionPct", .Width = 90})
        dgvSalesmans.Columns.Add(New DataGridViewTextBoxColumn() With {
            .Name = "colRemarks", .HeaderText = "Remarks", .DataPropertyName = "Remarks", .Width = 120})

        ' Photo column
        Dim photoCol As New DataGridViewImageColumn()
        photoCol.Name = "colPhoto"
        photoCol.HeaderText = "Photo"
        photoCol.Width = 60
        photoCol.ImageLayout = DataGridViewImageCellLayout.Zoom
        dgvSalesmans.Columns.Add(photoCol)

        dgvSalesmans.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSalesmans.ReadOnly = True
        dgvSalesmans.AllowUserToAddRows = False
        dgvSalesmans.RowHeadersVisible = False
        dgvSalesmans.BackgroundColor = Color.White
        dgvSalesmans.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 90, 160)
        dgvSalesmans.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvSalesmans.EnableHeadersVisualStyles = False
        dgvSalesmans.RowTemplate.Height = 50
    End Sub

    Private Sub LoadSalesmans(searchText As String)
        Try
            Dim sql As String = "
                SELECT SalesmanID, SalesmanName, Address, City, State, 
                       PostalCode, ContactNo, EmailID, CommissionPct, Remarks, Photo
                FROM Salesmans
                WHERE (@Search = '' 
                    OR SalesmanName LIKE '%' + @Search + '%'
                    OR City         LIKE '%' + @Search + '%'
                    OR ContactNo    LIKE '%' + @Search + '%')
                ORDER BY SalesmanID"

            Dim sda As New SqlDataAdapter(sql, con)
            sda.SelectCommand.Parameters.AddWithValue("@Search", searchText.Trim())
            Dim dt As New DataTable()
            sda.Fill(dt)

            dgvSalesmans.Rows.Clear()

            For Each row As DataRow In dt.Rows
                Dim rowIndex As Integer = dgvSalesmans.Rows.Add()
                Dim dgvRow = dgvSalesmans.Rows(rowIndex)

                dgvRow.Cells("colID").Value = row("SalesmanID").ToString()
                dgvRow.Cells("colName").Value = row("SalesmanName").ToString()
                dgvRow.Cells("colAddress").Value = row("Address").ToString()
                dgvRow.Cells("colCity").Value = row("City").ToString()
                dgvRow.Cells("colState").Value = row("State").ToString()
                dgvRow.Cells("colPostal").Value = row("PostalCode").ToString()
                dgvRow.Cells("colContact").Value = row("ContactNo").ToString()
                dgvRow.Cells("colEmail").Value = row("EmailID").ToString()
                dgvRow.Cells("colComm").Value = row("CommissionPct").ToString()
                dgvRow.Cells("colRemarks").Value = row("Remarks").ToString()

                If Not IsDBNull(row("Photo")) Then
                    Dim photoBytes As Byte() = CType(row("Photo"), Byte())
                    Using ms As New MemoryStream(photoBytes)
                        dgvRow.Cells("colPhoto").Value = Image.FromStream(ms)
                    End Using
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error loading salesmans: " & ex.Message)
        End Try
    End Sub

    ' Single search box — search on every keystroke
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadSalesmans(txtSearch.Text)
    End Sub

    ' Row click — load details into Entry Form OR return to POS
    Private Sub dgvSalesmans_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSalesmans.CellClick
        If e.RowIndex < 0 Then Return

        SelectedSalesmanID = dgvSalesmans.Rows(e.RowIndex).Cells("colID").Value.ToString()
        SelectedSalesmanName = dgvSalesmans.Rows(e.RowIndex).Cells("colName").Value.ToString()

        ' If opened from SalesmanEntryForm (Owner is SalesmanEntryForm)
        If TypeOf Me.Owner Is SalesmanEntryForm Then
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Return
        End If

        ' If opened from POSForm — just return OK
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtSearch.Text = ""
        LoadSalesmans("")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class