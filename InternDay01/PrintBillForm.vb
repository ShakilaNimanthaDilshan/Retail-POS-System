Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing

Public Class PrintBillForm

    Public InvoiceNo As String

    Private SaleTable As New DataTable()
    Private WithEvents pd As New PrintDocument()

    ' ─────────────────────────────
    ' LOAD FORM
    ' ─────────────────────────────
    Private Sub PrintBillForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLastSaleID()
    End Sub

    ' ─────────────────────────────
    ' LOAD LAST SALE ID
    ' ─────────────────────────────
    Private Sub LoadLastSaleID()
        Try
            Dim cmd As New SqlCommand("SELECT TOP 1 SaleID FROM Sales ORDER BY SaleID DESC", con)

            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            Dim result = cmd.ExecuteScalar()
            con.Close()

            If result IsNot Nothing Then
                txtSaleID.Text = result.ToString()
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading last Sale ID: " & ex.Message)
        End Try
    End Sub

    ' ─────────────────────────────
    ' LOAD SALE DATA
    ' ─────────────────────────────
    Private Function LoadSaleData(saleID As Integer) As Boolean
        Try
            Dim sda As New SqlDataAdapter("
    SELECT 
        p.ProductName,
        si.Qty,
        si.Rate,
        si.Total
    FROM SaleItems si
    INNER JOIN Products p ON si.ProductID = p.ProductID
    WHERE si.SaleID = @id", con)

            sda.SelectCommand.Parameters.AddWithValue("@id", saleID)

            SaleTable.Clear()
            sda.Fill(SaleTable)

            Return SaleTable.Rows.Count > 0

        Catch ex As Exception
            MessageBox.Show("Error loading sale: " & ex.Message)
            Return False
        End Try
    End Function

    ' ─────────────────────────────
    ' PRINT BUTTON
    ' ─────────────────────────────
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        If txtSaleID.Text = "" Then
            MessageBox.Show("Enter Sale ID")
            Return
        End If

        Dim saleID As Integer = CInt(txtSaleID.Text)

        If Not LoadSaleData(saleID) Then
            MessageBox.Show("Sale not found!")
            Return
        End If

        pd.DefaultPageSettings.PaperSize = New PaperSize("80mm", 280, 600)
        pd.Print()
    End Sub

    ' ─────────────────────────────
    ' PRINT LOGIC (80mm)
    ' ─────────────────────────────
    Private Sub pd_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pd.PrintPage

        Dim g = e.Graphics
        Dim font As New Font("Consolas", 9)
        Dim boldFont As New Font("Consolas", 10, FontStyle.Bold)
        Dim y As Integer = 10

        ' ───────── HEADER ─────────
        g.DrawString("***** MY SHOP *****", boldFont, Brushes.Black, 10, y)
        y += 25

        g.DrawString("Sale ID: " & txtSaleID.Text, font, Brushes.Black, 10, y)
        y += 20

        ' Load header data
        Dim header = GetSaleHeader(CInt(txtSaleID.Text))

        If header IsNot Nothing Then
            g.DrawString("Invoice: " & header("InvoiceNo").ToString(), font, Brushes.Black, 10, y)
            y += 20

            g.DrawString("Date: " & Convert.ToDateTime(header("SaleDate")).ToString("dd-MM-yyyy HH:mm"), font, Brushes.Black, 10, y)
            y += 20

            g.DrawString("Customer: " & header("CustomerName").ToString(), font, Brushes.Black, 10, y)
            y += 20
        End If

        g.DrawString("--------------------------------", font, Brushes.Black, 10, y)
        y += 20

        ' ───────── ITEMS ─────────
        Dim total As Decimal = 0

        For Each row As DataRow In SaleTable.Rows

            Dim name As String = row("ProductName").ToString()
            Dim qty As Decimal = CDec(row("Qty"))
            Dim rate As Decimal = CDec(row("Rate"))
            Dim lineTotal As Decimal = CDec(row("Total"))

            ' Item Name
            g.DrawString(name, font, Brushes.Black, 10, y)
            y += 15

            ' Qty x Rate = Total
            g.DrawString(qty & " x " & rate.ToString("N2") & " = " & lineTotal.ToString("N2"), font, Brushes.Black, 10, y)
            y += 20

            total += lineTotal
        Next

        ' ───────── FOOTER ─────────
        g.DrawString("--------------------------------", font, Brushes.Black, 10, y)
        y += 20

        g.DrawString("TOTAL: " & total.ToString("N2"), boldFont, Brushes.Black, 10, y)
        y += 30

        g.DrawString("Thank You!", font, Brushes.Black, 10, y)

    End Sub

    ' ─────────────────────────────
    ' OPEN SALES DATA
    ' ─────────────────────────────
    Private Sub btnSalesData_Click(sender As Object, e As EventArgs) Handles btnSalesData.Click
        Dim frm As New SalesListForm()
        frm.ShowDialog()
    End Sub

    ' ─────────────────────────────
    ' CLOSE
    ' ─────────────────────────────
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Function GetSaleHeader(saleID As Integer) As DataRow
        Try
            Dim sda As New SqlDataAdapter("
            SELECT InvoiceNo, SaleDate, CustomerName 
            FROM Sales 
            WHERE SaleID = @id", con)

            sda.SelectCommand.Parameters.AddWithValue("@id", saleID)

            Dim dt As New DataTable
            sda.Fill(dt)

            If dt.Rows.Count > 0 Then
                Return dt.Rows(0)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        Return Nothing
    End Function


End Class