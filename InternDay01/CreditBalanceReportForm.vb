Imports System.Data.SqlClient
Imports System.Drawing.Printing

Public Class CreditBalanceReportForm

    ' ── Passed in from CustomerLedgerForm ──
    Public Property ShopName As String = ""
    Public Property ShopAddr As String = ""
    Public Property ShopPhone As String = ""

    Private balanceTable As New DataTable()
    Private _printPageRows As List(Of DataRow)
    Private _currentPrintRow As Integer = 0
    Const ROWS_PER_PAGE As Integer = 35

    ' ═══════════════════════════════════════════════════════════
    '  FORM LOAD — draw preview
    ' ═══════════════════════════════════════════════════════════
    Private Sub CreditBalanceReportForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Credit Customers Balance Report — Preview"
        Me.Size = New Size(750, 700)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' If shop details not passed in, fetch from DB
        If ShopName = "" Then ShopName = GetShopSetting("ShopName", "MY SHOP")
        If ShopAddr = "" Then ShopAddr = GetShopSetting("Address", "")
        If ShopPhone = "" Then ShopPhone = GetShopSetting("ContactNo", "")

        LoadBalanceData()
        DrawPreview()
    End Sub

    ' ─────────────────────────────────────────────
    Private Sub LoadBalanceData()
        Try
            Dim sda As New SqlDataAdapter(
                    "SELECT CustomerID, CustomerName, ContactNo, CreditLimit, Balance
                     FROM   vw_CreditCustomerBalance
                     WHERE  IsActive = 1
                     ORDER  BY CustomerName", con)
            balanceTable = New DataTable()
            sda.Fill(balanceTable)
        Catch ex As Exception
            MessageBox.Show("Error loading balance data: " & ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  Draw into the preview panel
    ' ─────────────────────────────────────────────
    Private Sub DrawPreview()
        ' Create a Bitmap the size of the panel
        Dim bmp As New Bitmap(pnlPreview.Width, Math.Max(pnlPreview.Height, 900))
        Dim g As Graphics = Graphics.FromImage(bmp)
        g.Clear(Color.White)

        RenderReport(g, bmp.Width)

        g.Dispose()

        ' Show in a PictureBox inside the panel (create if needed)
        Dim pb As PictureBox = Nothing
        For Each ctrl As Control In pnlPreview.Controls
            If TypeOf ctrl Is PictureBox Then
                pb = CType(ctrl, PictureBox)
                Exit For
            End If
        Next
        If pb Is Nothing Then
            pb = New PictureBox()
            pb.Dock = DockStyle.Fill
            pb.SizeMode = PictureBoxSizeMode.AutoSize
            pnlPreview.Controls.Add(pb)
            pnlPreview.AutoScroll = True
        End If
        pb.Image = bmp
    End Sub

    ' ─────────────────────────────────────────────
    '  Core render — used for both preview and print
    ' ─────────────────────────────────────────────
    Private Sub RenderReport(g As Graphics, pageWidth As Integer)
        Dim reportWidth As Integer = 650 ' width of your report content
        Dim x As Integer = (pageWidth - reportWidth) \ 2
        Dim y As Integer = 30
        Dim lh As Integer = 22
        Dim col1 As Integer = x
        Dim col2 As Integer = x + 90
        Dim col3 As Integer = x + 290
        Dim col4 As Integer = x + 400
        Dim col5 As Integer = x + 530

        Dim fTitle As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim fSub As New Font("Segoe UI", 9)
        Dim fHeader As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim fNormal As New Font("Segoe UI", 9)
        Dim fBold As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fSmall As New Font("Segoe UI", 8)

        ' ── Title block ──
        g.DrawString(ShopName, fTitle, Brushes.DarkBlue, col1, y) : y += 26
        If ShopAddr <> "" Then
            g.DrawString(ShopAddr, fSub, Brushes.Gray, col1, y) : y += 18
        End If
        If ShopPhone <> "" Then
            g.DrawString("Tel: " & ShopPhone, fSub, Brushes.Gray, col1, y) : y += 18
        End If

        y += 8
        Dim titleLine As String = "Credit Customers Balance Report"
        g.DrawString(titleLine, fHeader, Brushes.Black, col1, y) : y += 20
        g.DrawString("Date: " & DateTime.Now.ToString("dd/MM/yyyy   HH:mm tt"),
                         fSmall, Brushes.Gray, col1, y) : y += 20

        g.DrawLine(New Pen(Color.DarkBlue, 1.5F), col1, y, pageWidth - 50, y) : y += 10

        ' ── Column headers ──
        g.FillRectangle(New SolidBrush(Color.FromArgb(30, 100, 180)),
                            col1 - 5, y, pageWidth - 90, lh + 4)
        g.DrawString("Cust ID", fBold, Brushes.White, col1, y + 3)
        g.DrawString("Customer Name", fBold, Brushes.White, col2, y + 3)
        g.DrawString("Contact No.", fBold, Brushes.White, col3, y + 3)
        g.DrawString("Credit Limit", fBold, Brushes.White, col4, y + 3)
        g.DrawString("Balance", fBold, Brushes.White, col5, y + 3)
        y += lh + 6

        ' ── Rows ──
        Dim grandTotal As Decimal = 0
        Dim alternate As Boolean = False

        For Each row As DataRow In balanceTable.Rows
            If alternate Then
                g.FillRectangle(New SolidBrush(Color.FromArgb(240, 248, 255)),
                                    col1 - 5, y, pageWidth - 90, lh)
            End If
            alternate = Not alternate

            Dim bal As Decimal = CDec(row("Balance"))
            grandTotal += bal

            Dim balStr As String = bal.ToString("N2") & If(bal > 0, " DR", " CR")
            Dim balBrush As Brush = If(bal > 0, Brushes.Red, Brushes.DarkGreen)

            g.DrawString(row("CustomerID").ToString(), fNormal, Brushes.Black, col1, y + 2)
            g.DrawString(row("CustomerName").ToString(), fNormal, Brushes.Black, col2, y + 2)
            g.DrawString(row("ContactNo").ToString(), fNormal, Brushes.Black, col3, y + 2)
            g.DrawString(CDec(row("CreditLimit")).ToString("N2"),
                                                             fNormal, Brushes.Black, col4, y + 2)
            g.DrawString(balStr, fBold, balBrush, col5, y + 2)
            y += lh
        Next

        ' ── Footer totals ──
        g.DrawLine(New Pen(Color.Gray, 0.5F), col1, y, pageWidth - 50, y) : y += 6
        Dim totStr As String = "Total Outstanding: " & grandTotal.ToString("N2") & " DR"
        Dim totBrush As Brush = If(grandTotal > 0, Brushes.Red, Brushes.DarkGreen)
        g.DrawString(totStr, fBold, totBrush, col5 - 160, y) : y += lh
        g.DrawLine(New Pen(Color.DarkBlue, 1.0F), col1, y, pageWidth - 50, y)
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  PRINT
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        _currentPrintRow = 0
        Dim pd As New PrintDocument()
        ' A4 landscape for wide table
        pd.DefaultPageSettings.Landscape = True
        AddHandler pd.PrintPage, AddressOf PrintBalancePage

        Dim dlg As New PrintDialog()
        dlg.Document = pd
        If dlg.ShowDialog() = DialogResult.OK Then
            pd.Print()
        End If
    End Sub

    Private Sub PrintBalancePage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        RenderReportPrint(g, e.PageBounds.Width, e.PageBounds.Height, e)
    End Sub

    Private Sub RenderReportPrint(g As Graphics, pageW As Integer, pageH As Integer,
                                      e As PrintPageEventArgs)
        Dim reportWidth As Integer = 700
        Dim x As Integer = (pageW - reportWidth) \ 2
        Dim y As Integer = 20
        Dim lh As Integer = 20
        Dim col1 As Integer = x
        Dim col2 As Integer = x + 80
        Dim col3 As Integer = x + 260
        Dim col4 As Integer = x + 380
        Dim col5 As Integer = x + 490

        Dim fTitle As New Font("Segoe UI", 12, FontStyle.Bold)
        Dim fSub As New Font("Segoe UI", 8)
        Dim fHeader As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fNormal As New Font("Segoe UI", 8)
        Dim fBold As New Font("Segoe UI", 8, FontStyle.Bold)

        ' Only print header on first page
        If _currentPrintRow = 0 Then
            g.DrawString(ShopName, fTitle, Brushes.DarkBlue, col1, y) : y += 22
            If ShopAddr <> "" Then g.DrawString(ShopAddr, fSub, Brushes.Gray, col1, y) : y += 16
            If ShopPhone <> "" Then g.DrawString("Tel: " & ShopPhone, fSub, Brushes.Gray, col1, y) : y += 16
            y += 4
            g.DrawString("Credit Customers Balance Report", fHeader, Brushes.Black, col1, y) : y += 16
            g.DrawString("Printed: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                             fSub, Brushes.Gray, col1, y) : y += 16
            g.DrawLine(New Pen(Color.DarkBlue, 1.5F), col1, y, pageW - 40, y) : y += 8

            ' Column headers
            g.FillRectangle(New SolidBrush(Color.FromArgb(30, 100, 180)),
                                col1 - 5, y, pageW - 75, lh + 2)
            g.DrawString("Cust ID", fBold, Brushes.White, col1, y + 2)
            g.DrawString("Customer Name", fBold, Brushes.White, col2, y + 2)
            g.DrawString("Contact No.", fBold, Brushes.White, col3, y + 2)
            g.DrawString("Credit Limit", fBold, Brushes.White, col4, y + 2)
            g.DrawString("Balance", fBold, Brushes.White, col5, y + 2)
            y += lh + 4
        Else
            y = 20
        End If

        ' ── Print rows for this page ──
        Dim rowsPrinted As Integer = 0
        Dim grandTotal As Decimal = 0

        ' Always compute grand total from all rows
        For Each row As DataRow In balanceTable.Rows
            grandTotal += CDec(row("Balance"))
        Next

        Dim alternate As Boolean = (_currentPrintRow Mod 2 = 0)
        Do While _currentPrintRow < balanceTable.Rows.Count
            Dim row As DataRow = balanceTable.Rows(_currentPrintRow)

            If y + lh > pageH - 80 Then   ' leave room for footer
                e.HasMorePages = True
                Return
            End If

            If alternate Then
                g.FillRectangle(New SolidBrush(Color.FromArgb(240, 248, 255)),
                                    col1 - 5, y, pageW - 75, lh)
            End If
            alternate = Not alternate

            Dim bal As Decimal = CDec(row("Balance"))
            Dim balStr As String = bal.ToString("N2") & If(bal > 0, " DR", " CR")
            Dim balBrush As Brush = If(bal > 0, Brushes.Red, Brushes.DarkGreen)

            g.DrawString(row("CustomerID").ToString(), fNormal, Brushes.Black, col1, y + 2)
            g.DrawString(row("CustomerName").ToString(), fNormal, Brushes.Black, col2, y + 2)
            g.DrawString(row("ContactNo").ToString(), fNormal, Brushes.Black, col3, y + 2)
            g.DrawString(CDec(row("CreditLimit")).ToString("N2"), fNormal, Brushes.Black, col4, y + 2)
            g.DrawString(balStr, fBold, balBrush, col5, y + 2)

            y += lh
            rowsPrinted += 1
            _currentPrintRow += 1
        Loop

        ' ── Print footer only on last page ──
        y += 6
        g.DrawLine(New Pen(Color.Gray, 0.5F), col1, y, pageW - 40, y) : y += 6
        Dim totStr As String = "Total Outstanding: " & grandTotal.ToString("N2") & " DR"
        Dim totBrush As Brush = If(grandTotal > 0, Brushes.Red, Brushes.DarkGreen)
        g.DrawString(totStr, fBold, totBrush, col5 - 140, y) : y += lh
        g.DrawLine(New Pen(Color.DarkBlue, 1.0F), col1, y, pageW - 40, y)

        e.HasMorePages = False
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  CLOSE
    ' ═══════════════════════════════════════════════════════════
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    ' ═══════════════════════════════════════════════════════════
    '  HELPER — read shop settings from DB (not hardcoded)
    ' ═══════════════════════════════════════════════════════════
    Private Function GetShopSetting(columnName As String,
                                        Optional defaultVal As String = "") As String
        Try
            Dim sda As New SqlDataAdapter(
                    "SELECT TOP 1 " & columnName & " FROM ShopSettings", con)
            Dim dt As New DataTable() : sda.Fill(dt)
            If dt.Rows.Count > 0 AndAlso Not IsDBNull(dt.Rows(0)(0)) Then
                Return dt.Rows(0)(0).ToString().Trim()
            End If
        Catch
        End Try
        Return defaultVal
    End Function


End Class