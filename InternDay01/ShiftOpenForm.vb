Imports System.Data.SqlClient

Public Class ShiftOpenForm

    Public IsOpened As Boolean = False
    Private _user As String

    Public Sub New(user As String)
        InitializeComponent()
        _user = user
    End Sub

    Private Sub ShiftOpenForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Auto-fill all details

        lblTillDetails.Text = Environment.MachineName          ' PC name = Till ID
        lblOpenDate.Text = DateTime.Now.ToString("dd/MM/yyyy")
        lblUserID.Text = _user

        ' Auto-generate next Open ID (next ShiftID)
        Try
            Dim cmd As New SqlCommand("SELECT ISNULL(MAX(ShiftID),0) + 1 FROM Shifts", con)
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            lblOpenID.Text = cmd.ExecuteScalar().ToString()
            con.Close()
        Catch ex As Exception
            lblOpenID.Text = "?"
        End Try

        txtAmount.Text = "0.00"
        txtAmount.Focus()
        txtAmount.SelectAll()
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        ' Validate amount
        Dim amt As Decimal
        If Not Decimal.TryParse(txtAmount.Text, amt) OrElse amt < 0 Then
            MessageBox.Show("Please enter a valid opening amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmount.Focus()
            Return
        End If

        Try
            Dim cmd As New SqlCommand("
                INSERT INTO Shifts (UserID, OpenTime, OpenAmount, TillDetails, IsClosed)
                VALUES (@u, GETDATE(), @amt, @till, 0)", con)

            cmd.Parameters.AddWithValue("@u", _user)
            cmd.Parameters.AddWithValue("@amt", amt)
            cmd.Parameters.AddWithValue("@till", Environment.MachineName)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

            IsOpened = True
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error opening shift: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        IsOpened = False
        Me.Close()
    End Sub

    ' Only allow numbers and decimal point
    Private Sub txtAmount_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmount.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> Chr(8) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If
    End Sub

End Class