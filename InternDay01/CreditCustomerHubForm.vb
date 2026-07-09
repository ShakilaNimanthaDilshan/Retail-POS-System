Public Class CreditCustomerHubForm

    Private Sub CreditCustomerHubForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Credit Customer Module"
        Me.Size = New Size(420, 320)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Location = New Point((Screen.PrimaryScreen.WorkingArea.Width - Me.Width) \ 2,
                        (Screen.PrimaryScreen.WorkingArea.Height - Me.Height) \ 2)
        Me.BackColor = Color.FromArgb(240, 248, 255)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False

        Dim lbl As New Label()
        lbl.Text = "Select an option"
        lbl.Font = New Font("Segoe UI", 13, FontStyle.Bold)
        lbl.ForeColor = Color.FromArgb(30, 80, 160)
        lbl.AutoSize = True
        lbl.Location = New Point(120, 20)
        Me.Controls.Add(lbl)

        Dim btnCC As New Button()
        btnCC.Text = "Credit Customer Registration"
        btnCC.Size = New Size(340, 50)
        btnCC.Location = New Point(35, 60)
        btnCC.BackColor = Color.FromArgb(30, 144, 255)
        btnCC.ForeColor = Color.White
        btnCC.FlatStyle = FlatStyle.Flat
        btnCC.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnCC.Cursor = Cursors.Hand
        AddHandler btnCC.Click, Sub(s, ev)
                                    Dim f As New CreditCustomerForm()
                                    f.ShowDialog()
                                End Sub
        Me.Controls.Add(btnCC)

        Dim btnRE As New Button()
        btnRE.Text = "Receipt Entry"
        btnRE.Size = New Size(340, 50)
        btnRE.Location = New Point(35, 120)
        btnRE.BackColor = Color.FromArgb(30, 144, 255)
        btnRE.ForeColor = Color.White
        btnRE.FlatStyle = FlatStyle.Flat
        btnRE.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnRE.Cursor = Cursors.Hand
        AddHandler btnRE.Click, Sub(s, ev)
                                    Dim f As New ReceiptEntryForm()
                                    f.ShowDialog()
                                End Sub
        Me.Controls.Add(btnRE)

        Dim btnLedger As New Button()
        btnLedger.Text = "Customer Ledger"
        btnLedger.Size = New Size(340, 50)
        btnCC.Location = New Point(35, 70)
        btnRE.Location = New Point(35, 130)
        btnLedger.Location = New Point(35, 190)
        btnLedger.BackColor = Color.FromArgb(30, 144, 255)
        btnLedger.ForeColor = Color.White
        btnLedger.FlatStyle = FlatStyle.Flat
        btnLedger.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnLedger.Cursor = Cursors.Hand
        AddHandler btnLedger.Click, Sub(s, ev)
                                        Dim f As New CustomerLedgerForm()
                                        f.ShowDialog()
                                    End Sub
        Me.Controls.Add(btnLedger)
    End Sub

End Class