Imports System.Data.SqlClient

' ================================================================
' MainForm.vb  (UPDATED)
' ================================================================
' Changes from original:
'   - Added PurchaseOrderEntryForm instantiation
'   - btnPurchaseOrder_Click wired to open it
'   - All other buttons unchanged
' ================================================================

Public Class MainForm
    Dim PEF As New PurchaseEntryForm
    Dim f As New Form1
    Dim fpayment As New PaymentForm
    Dim AR As New AccountingReports
    Dim PRF As New PurchaseReturnForm
    Dim VEF As New VoucherExpenceForm
    Dim POF As New PurchaseOrderEntryForm   ' <-- NEW

    Private Sub btnProductMaster_Click(sender As Object, e As EventArgs) Handles btnProductMaster.Click
        f.ShowDialog()
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        PEF.ShowDialog()
    End Sub

    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        fpayment.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        AR.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        PRF.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        VEF.ShowDialog()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        RegisterForm.ShowDialog()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim frm As New SalesmanEntryForm()
        frm.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim frm As New CompanyMasterForm()
        frm.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim frm As New WalletTypeForm()
        frm.ShowDialog()
    End Sub

    ' ============================================================
    ' PURCHASE ORDER BUTTON  <-- NEW
    ' Wire this to your "Purchase Order" button on the MainForm
    ' In Designer: set this as the Click handler of btnPurchaseOrder
    ' ============================================================
    Private Sub btnPurchaseOrder_Click(sender As Object, e As EventArgs) Handles btnPurchaseOrder.Click
        POF = New PurchaseOrderEntryForm()   ' Create fresh instance each time
        POF.ShowDialog()
    End Sub

End Class