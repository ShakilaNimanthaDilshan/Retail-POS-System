Imports System.Data.SqlClient

Public Class MenuForm
    Private Sub btnBackOffice_Click(sender As Object, e As EventArgs) Handles btnBackOffice.Click
        Dim frm As New MainForm()
        frm.Owner = Me.Owner ' IMPORTANT for logout
        Me.Hide()
        frm.Show()
    End Sub

    Private Sub btnPOS_Click(sender As Object, e As EventArgs) Handles btnPOS.Click
        ' Check if there is already an open shift
        Dim cmdShift As New SqlCommand("
        SELECT TOP 1 ShiftID 
        FROM Shifts 
        WHERE IsClosed = 0
        ORDER BY ShiftID DESC", con)

        If con.State = ConnectionState.Open Then con.Close()
        con.Open()
        Dim shiftResult As Object = cmdShift.ExecuteScalar()
        con.Close()

        If shiftResult Is Nothing OrElse shiftResult Is DBNull.Value Then
            ' ── No open shift → show ShiftOpenForm with logged-in admin name
            Dim frmOpen As New ShiftOpenForm(LoggedInUser)
            frmOpen.ShowDialog()

            If frmOpen.IsOpened Then
                Dim pos As New POSForm()
                pos.Owner = Me.Owner   ' LoginForm stays as root owner
                Me.Hide()
                pos.Show()
            End If
        Else
            ' ── Shift already open → go straight to POS
            Dim pos As New POSForm()
            pos.Owner = Me.Owner
            Me.Hide()
            pos.Show()
        End If
    End Sub

    Private Sub btnClockOut_Click(sender As Object, e As EventArgs) Handles btnClockOut.Click
        MessageBox.Show("Clocked Out")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Application.Exit()
    End Sub
End Class