Imports System.Data.SqlClient

Public Class LoginForm
    Private Sub DoLogin()

        If txtPIN.Text = "" Then
            MessageBox.Show("Enter PIN")
            Return
        End If

        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' 🔥 FIX: include UserID also
            Dim cmd As New SqlCommand("
        SELECT UserID, UserType, Name 
        FROM Users 
        WHERE PIN = @pin AND IsActive = 1", con)

            cmd.Parameters.AddWithValue("@pin", txtPIN.Text)

            Dim dr As SqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then

                Dim role As String = dr("UserType").ToString()
                Dim userName As String = dr("Name").ToString()

                ' ── STORE GLOBALLY so MenuForm and ShiftCloseForm can use it
                LoggedInUser = userName
                LoggedInPIN = txtPIN.Text   ' save the PIN that was just typed

                dr.Close()
                con.Close()

                If role = "Admin" Then
                    Dim frm As New MenuForm()
                    frm.Owner = Me
                    Me.Hide()
                    frm.Show()

                ElseIf role = "Cashier" Then

                    ' Check if this cashier already has an open shift
                    Dim cmdShift As New SqlCommand("
            SELECT TOP 1 ShiftID 
            FROM Shifts 
            WHERE UserID = @u AND IsClosed = 0
            ORDER BY ShiftID DESC", con)
                    cmdShift.Parameters.AddWithValue("@u", userName)

                    If con.State = ConnectionState.Open Then con.Close()
                    con.Open()
                    Dim shiftResult As Object = cmdShift.ExecuteScalar()
                    con.Close()

                    If shiftResult Is Nothing OrElse shiftResult Is DBNull.Value Then
                        ' No open shift → show ShiftOpenForm
                        Dim frmOpen As New ShiftOpenForm(userName)
                        frmOpen.ShowDialog()

                        If frmOpen.IsOpened Then
                            Dim pos As New POSForm()
                            pos.Owner = Me
                            Me.Hide()
                            pos.Show()
                        End If
                    Else
                        ' Already has open shift → go straight to POS
                        Dim pos As New POSForm()
                        pos.Owner = Me
                        Me.Hide()
                        pos.Show()
                    End If

                Else
                    MessageBox.Show("Unknown role.")
                End If

            Else
                MessageBox.Show("Wrong PIN or Inactive User")
                txtPIN.Clear()
                txtPIN.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            con.Close()
        End Try

    End Sub


    '✅ Press ENTER to login
    Private Sub txtPIN_TextChanged(sender As Object, e As EventArgs) Handles txtPIN.TextChanged

        ' Only allow numbers
        If Not IsNumeric(txtPIN.Text) Then
            txtPIN.Clear()
            Return
        End If

        ' Auto login when 4 digits entered
        If txtPIN.Text.Length = 4 Then
            DoLogin()
        End If

        'txtPIN.UseSystemPasswordChar = True
        txtPIN.UseSystemPasswordChar = True

        'Prevent typing more than 4 digits:
        txtPIN.MaxLength = 4
    End Sub

    'Only allow numbers
    Private Sub txtPIN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPIN.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

    'Clear PIN when logout:
    Private Sub LoginForm_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        txtPIN.Clear()
        txtPIN.Focus()
    End Sub

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy")
        lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub


    'Insert Numbers into PIN textbox
    Private Sub AddNumber(num As String)
        If txtPIN.Text.Length < 4 Then
            txtPIN.Text &= num
        End If
    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        AddNumber("1")
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        AddNumber("2")
    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        AddNumber("3")
    End Sub

    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        AddNumber("4")
    End Sub

    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        AddNumber("5")
    End Sub

    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        AddNumber("6")
    End Sub

    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        AddNumber("7")
    End Sub

    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        AddNumber("8")
    End Sub

    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        AddNumber("9")
    End Sub

    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        AddNumber("0")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPIN.Clear()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If txtPIN.Text.Length > 0 Then
            txtPIN.Text = txtPIN.Text.Substring(0, txtPIN.Text.Length - 1)
        End If
    End Sub
End Class