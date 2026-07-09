Imports System.Data.SqlClient

Public Class WalletTypeForm

    Private selectedWalletID As Integer = 0

    Private Sub WalletTypeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadWallets()
        SetButtonState(False)
    End Sub

    ' ── Load all wallets from DB into ListBox ──
    Private Sub LoadWallets()
        lstWallets.Items.Clear()
        Try
            Dim sda As New SqlDataAdapter("SELECT WalletTypeID, WalletType FROM WalletTypes ORDER BY WalletType", con)
            Dim dt As New DataTable
            sda.Fill(dt)
            For Each row As DataRow In dt.Rows
                lstWallets.Items.Add(New WalletItem(CInt(row("WalletTypeID")), row("WalletType").ToString()))
            Next
        Catch ex As Exception
            MessageBox.Show("Error loading wallets: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── When a wallet is clicked in the list ──
    Private Sub lstWallets_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstWallets.SelectedIndexChanged
        If lstWallets.SelectedItem IsNot Nothing Then
            Dim item As WalletItem = CType(lstWallets.SelectedItem, WalletItem)
            selectedWalletID = item.ID
            txtWalletType.Text = item.Name
            SetButtonState(True)
        End If
    End Sub

    ' ── NEW: Clear textbox, deselect ──
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        txtWalletType.Clear()
        txtWalletType.Focus()
        lstWallets.ClearSelected()
        selectedWalletID = 0
        SetButtonState(False)
    End Sub

    ' ── SAVE: Insert new wallet ──
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtWalletType.Text.Trim() = "" Then
            MessageBox.Show("Please enter a wallet type name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim cmd As New SqlCommand("INSERT INTO WalletTypes (WalletType) VALUES (@wt)", con)
            cmd.Parameters.AddWithValue("@wt", txtWalletType.Text.Trim())
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Wallet saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtWalletType.Clear()
            LoadWallets()
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving wallet: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── UPDATE: Update selected wallet ──
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedWalletID = 0 Then
            MessageBox.Show("Please select a wallet from the list to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtWalletType.Text.Trim() = "" Then
            MessageBox.Show("Please enter a wallet type name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Dim cmd As New SqlCommand("UPDATE WalletTypes SET WalletType = @wt WHERE WalletTypeID = @id", con)
            cmd.Parameters.AddWithValue("@wt", txtWalletType.Text.Trim())
            cmd.Parameters.AddWithValue("@id", selectedWalletID)
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Wallet updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtWalletType.Clear()
            selectedWalletID = 0
            LoadWallets()
            SetButtonState(False)
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error updating wallet: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ── DELETE: Delete selected wallet ──
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedWalletID = 0 Then
            MessageBox.Show("Please select a wallet from the list to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim confirm = MessageBox.Show("Are you sure you want to delete this wallet type?",
                                      "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            Try
                Dim cmd As New SqlCommand("DELETE FROM WalletTypes WHERE WalletTypeID = @id", con)
                cmd.Parameters.AddWithValue("@id", selectedWalletID)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
                MessageBox.Show("Wallet deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtWalletType.Clear()
                selectedWalletID = 0
                LoadWallets()
                SetButtonState(False)
            Catch ex As Exception
                If con.State = ConnectionState.Open Then con.Close()
                MessageBox.Show("Error deleting wallet: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' ── Show/hide Update and Delete based on selection ──
    Private Sub SetButtonState(isSelected As Boolean)
        btnUpdate.Enabled = isSelected
        btnDelete.Enabled = isSelected
    End Sub

    ' ── Helper class to hold ID + Name in ListBox ──
    Private Class WalletItem
        Public ID As Integer
        Public Name As String
        Public Sub New(id As Integer, name As String)
            Me.ID = id
            Me.Name = name
        End Sub
        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class

End Class