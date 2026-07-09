Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing

' ================================================================
' PurchaseOrderPrinter.vb
' ================================================================
' This is a CLASS (not a form).
' Add it as a new Class file in your project: PurchaseOrderPrinter.vb
'
' It draws a professional A4 purchase order matching Image 9:
'   - Company logo area (top left)
'   - Company name & address (top center)
'   - "Purchase Order" label + PO No / Date / Tax (top right)
'   - Supplier section
'   - Product table with columns:
'       Product Code | Product Name | Quantity | Unit Price | VAT Amount | Total Amount
'   - Totals box (Sub Total / VAT / Grand Total)
' ================================================================

Public Class PurchaseOrderPrinter

    ' --- Data holders ---
    Private poNo As String = ""
    Private poDate As String = ""
    Private taxType As String = ""
    Private supplierName As String = ""
    Private supplierAddr As String = ""
    Private supplierCity As String = ""
    Private supplierContact As String = ""
    Private supplierVAT As String = ""
    Private termsText As String = ""
    Private subTotal As Double = 0
    Private vatTotal As Double = 0
    Private grandTotal As Double = 0

    ' Company info (loaded from ShopSettings or hardcoded fallback)
    Private companyName As String = ""
    Private companyAddr As String = ""
    Private companyCity As String = ""
    Private companyContact As String = ""
    Private companyEmail As String = ""

    ' Line items
    Private itemList As New List(Of POPrintItem)

    Private Class POPrintItem
        Public productCode As String = ""
        Public productName As String = ""
        Public quantity As Double = 0
        Public unitPrice As Double = 0
        Public vatAmount As Double = 0
        Public totalAmount As Double = 0
    End Class

    ' -------------------------------------------------------
    ' LOAD DATA FROM DATABASE
    ' -------------------------------------------------------
    Public Sub LoadData(poid As Integer)
        Try
            If con.State = ConnectionState.Open Then con.Close()
            con.Open()

            ' Load PO header
            Dim cmd As New SqlCommand("SELECT * FROM PurchaseOrders WHERE POID=@id", con)
            cmd.Parameters.AddWithValue("@id", poid)
            Dim dr As SqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                poNo = dr("PONo").ToString()
                poDate = CDate(dr("PODate")).ToString("dd/MM/yyyy")
                taxType = dr("TaxType").ToString()
                supplierName = dr("SupplierName").ToString()
                supplierAddr = dr("Address").ToString()
                supplierCity = dr("City").ToString()
                supplierContact = dr("ContactNo").ToString()
                termsText = dr("TermsAndConditions").ToString()
                subTotal = CDbl(dr("SubTotal"))
                vatTotal = CDbl(dr("VAT"))
                grandTotal = CDbl(dr("GrandTotal"))
            End If
            dr.Close()

            ' Load items with product code
            Dim cmdItems As New SqlCommand(
                "SELECT i.ProductName, i.Quantity, i.PricePerUnit, i.VAT, i.TotalAmount, " &
                "ISNULL(p.ProductCode,'') AS ProductCode " &
                "FROM PurchaseOrderItems i " &
                "LEFT JOIN Products p ON p.ProductID = i.ProductID " &
                "WHERE i.POID=@id", con)
            cmdItems.Parameters.AddWithValue("@id", poid)
            Dim drItems As SqlDataReader = cmdItems.ExecuteReader()
            itemList.Clear()
            While drItems.Read()
                Dim item As New POPrintItem()
                item.productCode = drItems("ProductCode").ToString()
                item.productName = drItems("ProductName").ToString()
                item.quantity = CDbl(drItems("Quantity"))
                item.unitPrice = CDbl(drItems("PricePerUnit"))
                item.vatAmount = CDbl(drItems("VAT"))
                item.totalAmount = CDbl(drItems("TotalAmount"))
                itemList.Add(item)
            End While
            drItems.Close()

            ' Load company info from ShopSettings
            Try
                Dim cmdCo As New SqlCommand("SELECT TOP 1 * FROM ShopSettings", con)
                Dim drCo As SqlDataReader = cmdCo.ExecuteReader()
                If drCo.Read() Then
                    companyName = drCo("ShopName").ToString()
                    companyAddr = drCo("Address").ToString()
                    companyCity = drCo("City").ToString()
                    companyContact = drCo("ContactNo").ToString()
                    companyEmail = If(drCo.GetSchemaTable().Rows.Cast(Of DataRow)().Any(Function(r) r("ColumnName").ToString() = "Email"),
                                    drCo("Email").ToString(), "")
                End If
                drCo.Close()
            Catch
                ' fallback if ShopSettings doesn't have these columns
                companyName = "YOUR COMPANY NAME"
                companyAddr = "Address Line"
                companyCity = "City"
                companyContact = ""
                companyEmail = ""
            End Try

            con.Close()

        Catch ex As Exception
            MessageBox.Show("Printer load error: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' -------------------------------------------------------
    ' SHOW PRINT PREVIEW DIALOG
    ' -------------------------------------------------------
    Public Sub ShowPrint()
        Dim pd As New PrintDocument()
        pd.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169) ' A4 in 1/100 inch
        pd.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

        AddHandler pd.PrintPage, AddressOf PrintPage

        Dim ppd As New PrintPreviewDialog()
        ppd.Document = pd
        ppd.Width = 900
        ppd.Height = 700
        ppd.Text = "Purchase Order - " & poNo
        ppd.ShowDialog()
    End Sub

    ' -------------------------------------------------------
    ' DRAW THE PAGE
    ' -------------------------------------------------------
    Private Sub PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim pageWidth As Integer = e.PageBounds.Width - 100  ' effective width with margins
        Dim x As Integer = 50   ' left margin
        Dim y As Integer = 30   ' top start

        ' ---- COLORS ----
        Dim headerBlue As New SolidBrush(Color.FromArgb(0, 70, 127))
        Dim lightBlue As New SolidBrush(Color.FromArgb(0, 112, 192))
        Dim supplierBlue As New SolidBrush(Color.FromArgb(31, 73, 125))
        Dim tableHeaderBrush As New SolidBrush(Color.White)
        Dim blackBrush As New SolidBrush(Color.Black)
        Dim darkGrayBrush As New SolidBrush(Color.FromArgb(64, 64, 64))
        Dim borderPen As New Pen(Color.FromArgb(180, 180, 180), 0.5F)
        Dim thickBorderPen As New Pen(Color.FromArgb(0, 70, 127), 1.5F)

        ' ---- FONTS ----
        Dim fontBig As New Font("Arial", 14, FontStyle.Bold)
        Dim fontMed As New Font("Arial", 9, FontStyle.Bold)
        Dim fontSmall As New Font("Arial", 8)
        Dim fontSmallBold As New Font("Arial", 8, FontStyle.Bold)
        Dim fontTitle As New Font("Arial", 18, FontStyle.Bold)
        Dim fontLabel As New Font("Arial", 7, FontStyle.Regular)

        ' ==============================================================
        ' TOP SECTION: Logo area | Company Info | PO Label
        ' ==============================================================
        Dim logoBox As New Rectangle(x, y, 80, 80)
        g.DrawRectangle(Pens.LightGray, logoBox)
        g.DrawString("LOGO", New Font("Arial", 10, FontStyle.Bold), Brushes.Gray,
                     New RectangleF(logoBox.X, logoBox.Y + 28, 80, 20),
                     New StringFormat() With {.Alignment = StringAlignment.Center})

        ' Company name & info (center-left)
        Dim compX As Integer = x + 90
        g.DrawString(companyName, fontTitle, headerBlue,
                     New RectangleF(compX, y, pageWidth - 250, 30))
        g.DrawString(companyAddr, fontSmall, darkGrayBrush, compX, y + 34)
        g.DrawString(companyCity, fontSmall, darkGrayBrush, compX, y + 48)
        If companyContact <> "" Then
            g.DrawString("Contact No  " & companyContact, fontSmall, darkGrayBrush, compX, y + 62)
        End If
        If companyEmail <> "" Then
            g.DrawString("Email          " & companyEmail, fontSmall, darkGrayBrush, compX, y + 76)
        End If

        ' Purchase Order label box (top right)
        Dim poLabelX As Integer = x + pageWidth - 170
        Dim poLabelRect As New Rectangle(poLabelX, y, 160, 26)
        g.FillRectangle(lightBlue, poLabelRect)
        g.DrawString("Purchase Order", fontMed, tableHeaderBrush,
                     New RectangleF(poLabelX, y + 4, 160, 20),
                     New StringFormat() With {.Alignment = StringAlignment.Center})

        g.DrawString("PO No. " & poNo, fontSmallBold, blackBrush, poLabelX, y + 32)
        g.DrawString("Date    " & poDate, fontSmallBold, blackBrush, poLabelX, y + 46)
        g.DrawString("Tax :    " & taxType, fontSmallBold, blackBrush, poLabelX, y + 60)

        y += 100

        ' Divider line
        g.DrawLine(thickBorderPen, x, y, x + pageWidth, y)
        y += 10

        ' ==============================================================
        ' SUPPLIER SECTION
        ' ==============================================================
        Dim supLabelRect As New Rectangle(x, y, 120, 20)
        g.FillRectangle(supplierBlue, supLabelRect)
        g.DrawString("Supplier", fontSmallBold, tableHeaderBrush,
                     New RectangleF(x + 4, y + 3, 120, 16))
        g.DrawLine(thickBorderPen, x + 120, y + 10, x + pageWidth, y + 10)

        y += 26
        g.DrawString(supplierName, fontSmallBold, blackBrush, x, y)
        y += 14
        g.DrawString(supplierAddr, fontSmall, darkGrayBrush, x, y)
        y += 14
        g.DrawString(supplierCity, fontSmall, darkGrayBrush, x, y)
        y += 14
        g.DrawString("Contact No.  " & supplierContact, fontSmall, darkGrayBrush, x, y)
        y += 14
        g.DrawString("TRN/VAT No.  " & supplierVAT, fontSmall, darkGrayBrush, x, y)
        y += 20

        ' ==============================================================
        ' PRODUCTS TABLE HEADER
        ' ==============================================================
        ' Column widths (proportional, total = pageWidth)
        Dim colW() As Integer = {80, 200, 80, 90, 90, 90}
        Dim colHeaders() As String = {"Product Code", "Product Name", "Quantity", "Unit Price", "VAT Amount", "Total Amount"}
        Dim colAlign() As StringAlignment = {StringAlignment.Near, StringAlignment.Near,
                                              StringAlignment.Far, StringAlignment.Far,
                                              StringAlignment.Far, StringAlignment.Far}

        ' Header row
        Dim tableHeaderRect As New Rectangle(x, y, pageWidth, 20)
        g.FillRectangle(headerBlue, tableHeaderRect)

        Dim cx As Integer = x
        For i As Integer = 0 To colHeaders.Length - 1
            Dim sf As New StringFormat()
            sf.Alignment = colAlign(i)
            sf.LineAlignment = StringAlignment.Center
            Dim pad As Integer = If(colAlign(i) = StringAlignment.Far, -4, 4)
            g.DrawString(colHeaders(i), fontSmallBold, tableHeaderBrush,
                         New RectangleF(cx + 4, y, colW(i) - 8, 20), sf)
            cx += colW(i)
        Next
        y += 20

        ' ==============================================================
        ' PRODUCT ROWS
        ' ==============================================================
        Dim rowHeight As Integer = 18
        Dim altBrush As New SolidBrush(Color.FromArgb(242, 242, 242))

        For rowIdx As Integer = 0 To itemList.Count - 1
            Dim item As POPrintItem = itemList(rowIdx)
            If rowIdx Mod 2 = 0 Then
                g.FillRectangle(Brushes.White, New Rectangle(x, y, pageWidth, rowHeight))
            Else
                g.FillRectangle(altBrush, New Rectangle(x, y, pageWidth, rowHeight))
            End If
            g.DrawLine(borderPen, x, y, x + pageWidth, y)

            cx = x
            Dim rowVals() As String = {
                item.productCode,
                item.productName,
                item.quantity.ToString("0.00") & " KG",
                item.unitPrice.ToString("N2"),
                item.vatAmount.ToString("N2"),
                item.totalAmount.ToString("N2")
            }

            For i As Integer = 0 To rowVals.Length - 1
                Dim sf As New StringFormat()
                sf.Alignment = colAlign(i)
                sf.LineAlignment = StringAlignment.Center
                g.DrawString(rowVals(i), fontSmall, blackBrush,
                             New RectangleF(cx + 4, y, colW(i) - 8, rowHeight), sf)
                cx += colW(i)
            Next
            y += rowHeight
        Next

        ' Bottom border of table
        g.DrawLine(borderPen, x, y, x + pageWidth, y)
        y += 15

        ' ==============================================================
        ' TOTALS BOX (right aligned, like Image 9)
        ' ==============================================================
        Dim totalsX As Integer = x + pageWidth - 220
        Dim totalsW As Integer = 220
        Dim totalRowH As Integer = 20

        ' Sub Total
        DrawTotalRow(g, totalsX, y, totalsW, totalRowH, "Sub Total :", subTotal.ToString("N2"), fontSmallBold, fontSmall, borderPen, blackBrush)
        y += totalRowH

        ' VAT
        DrawTotalRow(g, totalsX, y, totalsW, totalRowH, "VAT :", vatTotal.ToString("N2"), fontSmallBold, fontSmall, borderPen, blackBrush)
        y += totalRowH

        ' Grand Total (bold)
        DrawTotalRow(g, totalsX, y, totalsW, totalRowH, "Grand Total :", grandTotal.ToString("N2"), fontMed, fontMed, borderPen, blackBrush)
        y += totalRowH + 5
        g.DrawRectangle(thickBorderPen, totalsX, y - totalRowH * 3 - 5, totalsW, totalRowH * 3 + 5)

        ' Clean up
        headerBlue.Dispose()
        lightBlue.Dispose()
        supplierBlue.Dispose()
        tableHeaderBrush.Dispose()
        blackBrush.Dispose()
        darkGrayBrush.Dispose()
        borderPen.Dispose()
        thickBorderPen.Dispose()
        altBrush.Dispose()

        e.HasMorePages = False
    End Sub

    Private Sub DrawTotalRow(g As Graphics, x As Integer, y As Integer, w As Integer, h As Integer,
                              label As String, value As String,
                              labelFont As Font, valueFont As Font,
                              pen As Pen, brush As Brush)
        Dim labelW As Integer = 110
        Dim valueW As Integer = w - labelW

        ' Label
        Dim sfRight As New StringFormat()
        sfRight.Alignment = StringAlignment.Far
        sfRight.LineAlignment = StringAlignment.Center
        g.DrawString(label, labelFont, brush, New RectangleF(x, y, labelW - 4, h), sfRight)

        ' Value
        g.DrawString(value, valueFont, brush, New RectangleF(x + labelW + 4, y, valueW - 8, h), sfRight)
        g.DrawLine(pen, x + labelW, y, x + labelW, y + h)
        g.DrawLine(pen, x, y, x + w, y)
    End Sub

End Class