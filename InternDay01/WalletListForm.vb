Imports System.Data.SqlClient

Public Class WalletListForm

    Public SelectedWalletName As String = ""

    Private Sub WalletListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "List of Wallets"
        LoadWalletButtons()
    End Sub

    Private Sub LoadWalletButtons()
        flpWallets.Controls.Clear()
        Try
            Dim sda As New SqlDataAdapter("SELECT WalletTypeID, WalletType FROM WalletTypes ORDER BY WalletType", con)
            Dim dt As New DataTable
            sda.Fill(dt)

            For Each row As DataRow In dt.Rows
                Dim walletName As String = row("WalletType").ToString() '

                Dim btn As New Button()
                btn.Text = walletName
                btn.Width = 150
                btn.Height = 60
                btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                btn.BackColor = Color.SteelBlue
                btn.ForeColor = Color.White
                btn.FlatStyle = FlatStyle.Flat
                btn.Tag = walletName

                AddHandler btn.Click, Sub(s, ev)
                                          Dim b As Button = CType(s, Button)
                                          SelectedWalletName = b.Tag.ToString()
                                          Me.DialogResult = DialogResult.OK
                                          Me.Close()
                                      End Sub

                flpWallets.Controls.Add(btn)
            Next

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No wallet types found. Please add wallets in Back Office → Wallet.",
                                "No Wallets", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading wallets: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class