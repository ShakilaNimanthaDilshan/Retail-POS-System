Public Class NumpadForm

    Public EnteredValue As Decimal = 0
    Public Cancelled As Boolean = True
    Public SelectedMode As String = "Qty"  ' "Qty", "Rate", "Discount %"
    Private isFirstInput As Boolean = True

    ' Pass in mode options and current value
    Public Sub New(currentValue As Decimal, mode As String, Optional allowModeChange As Boolean = False)
        isFirstInput = True
        InitializeComponent()
        txtDisplay.Text = currentValue.ToString("N2")
        SelectedMode = mode
        cmbMode.SelectedItem = mode
        cmbMode.Enabled = allowModeChange
        If Not allowModeChange Then
            cmbMode.Visible = False
            lblTitle.Text = "ENTER " & mode.ToUpper()
        Else
            cmbMode.Visible = True
            lblTitle.Text = "Change Details"
        End If
    End Sub

    Private Sub AppendChar(c As String)

        ' 👉 FIRST INPUT = CLEAR OLD VALUE
        If isFirstInput Then
            txtDisplay.Text = ""
            isFirstInput = False
        End If

        ' Prevent multiple decimals
        If c = "." AndAlso txtDisplay.Text.Contains(".") Then Return

        txtDisplay.Text &= c

    End Sub

    'keyboard input handling
    Private Sub txtDisplay_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDisplay.KeyPress

        ' Allow only numbers + dot + backspace
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
            Return
        End If

        ' FIRST INPUT FROM KEYBOARD
        If isFirstInput AndAlso Char.IsDigit(e.KeyChar) Then
            txtDisplay.Text = ""
            isFirstInput = False
        End If

    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        AppendChar("1")
    End Sub
    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        AppendChar("2")
    End Sub
    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        AppendChar("3")
    End Sub
    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        AppendChar("4")
    End Sub
    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        AppendChar("5")
    End Sub
    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        AppendChar("6")
    End Sub
    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        AppendChar("7")
    End Sub
    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        AppendChar("8")
    End Sub
    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        AppendChar("9")
    End Sub
    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        AppendChar("0")
    End Sub
    Private Sub btn00_Click(sender As Object, e As EventArgs) Handles btn00.Click
        AppendChar("00")
    End Sub
    Private Sub btnDot_Click(sender As Object, e As EventArgs) Handles btnDot.Click
        If Not txtDisplay.Text.Contains(".") Then AppendChar(".")
    End Sub
    Private Sub btnCE_Click(sender As Object, e As EventArgs) Handles btnCE.Click
        txtDisplay.Text = "0"
        isFirstInput = True
    End Sub
    Private Sub btnESC_Click(sender As Object, e As EventArgs) Handles btnESC.Click
        Cancelled = True
        Me.Close()
    End Sub
    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        Dim val As Decimal

        If Decimal.TryParse(txtDisplay.Text, val) Then
            EnteredValue = val

            If cmbMode.SelectedItem IsNot Nothing Then
                SelectedMode = cmbMode.SelectedItem.ToString()
            End If

            Cancelled = False
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("Invalid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub cmbMode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbMode.SelectedIndexChanged
        SelectedMode = cmbMode.SelectedItem.ToString()
        lblTitle.Text = "ENTER " & SelectedMode.ToUpper()
    End Sub

End Class