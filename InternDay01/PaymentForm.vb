Imports System.Data.SqlClient

'save payment and update supplier balance
Public Class PaymentForm
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            con.Open()

            Dim supplierID As Integer = Convert.ToInt32(txtSupplierID.Text)
            Dim paymentAmount As Double = Convert.ToDouble(txtAmount.Text)

            ' 🔥 STEP 1: GET CURRENT BALANCE FIRST
            Dim getBalQuery As String = "SELECT ISNULL(Balance,0) FROM Suppliers WHERE SupplierID=@id"
            Dim cmdGet As New SqlCommand(getBalQuery, con)
            cmdGet.Parameters.AddWithValue("@id", supplierID)

            Dim currentBalance As Double = Convert.ToDouble(cmdGet.ExecuteScalar())

            ' 🔥 STEP 2: CHECK BEFORE INSERT
            Dim newBalance As Double = currentBalance - paymentAmount

            If newBalance < 0 Then
                MessageBox.Show("Payment exceeds balance!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                con.Close()
                Exit Sub
            End If

            ' 🔥 STEP 3: INSERT PAYMENT (ONLY IF VALID)
            Dim insertQuery As String = "
    INSERT INTO SupplierPayments (TransactionNo, SupplierID, PaymentDate, Amount, PaymentMode, Remarks)
    VALUES (@tno, @sid, @date, @amt, @mode, @remarks)"

            Dim cmdInsert As New SqlCommand(insertQuery, con)
            cmdInsert.Parameters.AddWithValue("@tno", txtTransactionNo.Text)
            cmdInsert.Parameters.AddWithValue("@sid", supplierID)
            cmdInsert.Parameters.AddWithValue("@date", dtpTransactionDate.Value.ToString("yyyy-MM-dd"))
            cmdInsert.Parameters.AddWithValue("@amt", paymentAmount)
            cmdInsert.Parameters.AddWithValue("@mode", comPaymentMode.Text)
            cmdInsert.Parameters.AddWithValue("@remarks", RichTextBoxRemarks.Text)

            cmdInsert.ExecuteNonQuery()

            ' 🔥 STEP 4: UPDATE BALANCE
            Dim updateQuery As String = "UPDATE Suppliers SET Balance=@bal WHERE SupplierID=@id"
            Dim cmdUpdate As New SqlCommand(updateQuery, con)
            cmdUpdate.Parameters.AddWithValue("@bal", newBalance)
            cmdUpdate.Parameters.AddWithValue("@id", supplierID)

            cmdUpdate.ExecuteNonQuery()

            txtBalance.Text = newBalance.ToString("N2")

            MessageBox.Show("Payment Saved Successfully!")

            con.Close()

            clearall()
            GenerateTransactionNo()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub

    'load suppliers to text box
    Private Sub btnSuppliers_Click(sender As Object, e As EventArgs) Handles btnSuppliers.Click
        Dim f As New SupplierForm

        If f.ShowDialog() = DialogResult.OK Then
            txtSupplierID.Text = f.SelectedSupplierID
            txtSupplierName.Text = f.SelectedSupplierName
            txtAddress.Text = f.SelectedAddress
            txtContactNo.Text = f.SelectedPhone

            '🔥 LOAD BALANCE
            txtBalance.Text = GetSupplierBalance(f.SelectedSupplierID).ToString("N2")
        End If
    End Sub

    'get supplier balance
    Private Function GetSupplierBalance(supplierID As Integer) As Double
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim cmd As New SqlCommand("SELECT ISNULL(Balance,0) FROM Suppliers WHERE SupplierID=@id", con)
            cmd.Parameters.AddWithValue("@id", supplierID)

            Dim bal As Double = Convert.ToDouble(cmd.ExecuteScalar())

            con.Close()
            Return bal

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            Return 0
        End Try
    End Function


    'auto generate transaction number

    Private Sub GenerateTransactionNo()
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim query As String = "
        SELECT ISNULL(MAX(CAST(REPLACE(TransactionNo, 'T-', '') AS INT)), 0) + 1 
        FROM SupplierPayments"

            Dim cmd As New SqlCommand(query, con)
            Dim nextNo As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            txtTransactionNo.Text = "T-" & nextNo.ToString("0000")

            con.Close()

        Catch ex As Exception
            MessageBox.Show("Transaction No Error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    'Form Load
    Private Sub PaymentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GenerateTransactionNo()
    End Sub


    'New Transaction button
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        clearall()
        GenerateTransactionNo()
    End Sub


    'clear all fields
    Private Sub clearall()
        txtSupplierID.Clear()
        txtSupplierName.Clear()
        txtAddress.Clear()
        txtContactNo.Clear()
        txtBalance.Clear()

        txtAmount.Clear()

        comPaymentMode.SelectedIndex = -1
        RichTextBoxRemarks.Clear()

        dtpTransactionDate.Value = DateTime.Now
    End Sub


    'get data from payment list form

    Private OldPaymentAmount As Double = 0

    Private SelectedPaymentID As Integer
    Private Sub btnGetData_Click(sender As Object, e As EventArgs) Handles btnGetData.Click
        Dim f As New PaymentListForm

        If f.ShowDialog() = DialogResult.OK Then
            Dim row As DataGridViewRow = f.SelectedRow

            ' 🔥 PAYMENT INFO
            txtTransactionNo.Text = row.Cells("TransactionNo").Value.ToString()
            txtAmount.Text = row.Cells("Amount").Value.ToString()
            dtpTransactionDate.Value = Convert.ToDateTime(row.Cells("PaymentDate").Value)
            comPaymentMode.Text = row.Cells("PaymentMode").Value.ToString()
            RichTextBoxRemarks.Text = row.Cells("Remarks").Value?.ToString()

            OldPaymentAmount = Convert.ToDouble(row.Cells("Amount").Value)

            ' 🔥 SUPPLIER INFO
            txtSupplierID.Text = row.Cells("SupplierID").Value.ToString()
            txtSupplierName.Text = row.Cells("SupplierName").Value.ToString()
            txtAddress.Text = row.Cells("Address").Value.ToString()
            txtContactNo.Text = row.Cells("Phone").Value.ToString()

            ' 🔥 LOAD BALANCE
            txtBalance.Text = GetSupplierBalance(Convert.ToInt32(txtSupplierID.Text)).ToString("N2")
            SelectedPaymentID = Convert.ToInt32(row.Cells("PaymentID").Value)
        End If
    End Sub


    '



    'Update Button - update payment and adjust balance accordingly
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If SelectedPaymentID = 0 Then
            MessageBox.Show("No payment selected!")
            Exit Sub
        End If

        Try
            con.Open()

            Dim supplierID As Integer = Convert.ToInt32(txtSupplierID.Text)
            Dim newAmount As Double = Convert.ToDouble(txtAmount.Text)

            ' 🔥 GET CURRENT BALANCE
            Dim cmdGet As New SqlCommand("SELECT ISNULL(Balance,0) FROM Suppliers WHERE SupplierID=@id", con)
            cmdGet.Parameters.AddWithValue("@id", supplierID)
            Dim currentBalance As Double = Convert.ToDouble(cmdGet.ExecuteScalar())

            ' 🔥 CORRECT CALCULATION
            Dim newBalance As Double = currentBalance + OldPaymentAmount - newAmount

            If newBalance < 0 Then
                MessageBox.Show("Invalid update! Balance will go negative.")
                con.Close()
                Exit Sub
            End If

            ' 🔥 UPDATE PAYMENT TABLE
            Dim updatePayment As New SqlCommand("
        UPDATE SupplierPayments 
        SET PaymentDate=@date, Amount=@amt, PaymentMode=@mode, Remarks=@remarks
        WHERE PaymentID=@id", con)

            updatePayment.Parameters.AddWithValue("@date", dtpTransactionDate.Value)
            updatePayment.Parameters.AddWithValue("@amt", newAmount)
            updatePayment.Parameters.AddWithValue("@mode", comPaymentMode.Text)
            updatePayment.Parameters.AddWithValue("@remarks", RichTextBoxRemarks.Text)
            updatePayment.Parameters.AddWithValue("@id", SelectedPaymentID)

            updatePayment.ExecuteNonQuery()

            ' 🔥 UPDATE BALANCE
            Dim updateBal As New SqlCommand("UPDATE Suppliers SET Balance=@bal WHERE SupplierID=@id", con)
            updateBal.Parameters.AddWithValue("@bal", newBalance)
            updateBal.Parameters.AddWithValue("@id", supplierID)
            updateBal.ExecuteNonQuery()

            txtBalance.Text = newBalance.ToString("N2")

            MessageBox.Show("Updated Successfully!")

            con.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try
    End Sub


    'Delete Button - delete payment and adjust balance accordingly
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If SelectedPaymentID = 0 Then
            MessageBox.Show("No payment selected!")
            Exit Sub
        End If

        Dim confirm = MessageBox.Show("Delete this payment?", "Confirm", MessageBoxButtons.YesNo)

        If confirm <> DialogResult.Yes Then Exit Sub

        Try
            con.Open()

            Dim supplierID As Integer = Convert.ToInt32(txtSupplierID.Text)

            ' 🔥 GET CURRENT BALANCE
            Dim cmdGet As New SqlCommand("SELECT ISNULL(Balance,0) FROM Suppliers WHERE SupplierID=@id", con)
            cmdGet.Parameters.AddWithValue("@id", supplierID)
            Dim currentBalance As Double = Convert.ToDouble(cmdGet.ExecuteScalar())

            ' 🔥 RESTORE BALANCE
            Dim newBalance As Double = currentBalance + OldPaymentAmount

            ' 🔥 DELETE PAYMENT
            Dim cmdDelete As New SqlCommand("DELETE FROM SupplierPayments WHERE PaymentID=@id", con)
            cmdDelete.Parameters.AddWithValue("@id", SelectedPaymentID)
            cmdDelete.ExecuteNonQuery()

            ' 🔥 UPDATE BALANCE
            Dim cmdUpdate As New SqlCommand("UPDATE Suppliers SET Balance=@bal WHERE SupplierID=@id", con)
            cmdUpdate.Parameters.AddWithValue("@bal", newBalance)
            cmdUpdate.Parameters.AddWithValue("@id", supplierID)
            cmdUpdate.ExecuteNonQuery()

            MessageBox.Show("Deleted Successfully!")

            con.Close()

            clearall()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            con.Close()
        End Try

    End Sub
End Class