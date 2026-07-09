<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class POSForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.flpCategories = New System.Windows.Forms.FlowLayoutPanel()
        Me.flpProducts = New System.Windows.Forms.FlowLayoutPanel()
        Me.dgvBill = New System.Windows.Forms.DataGridView()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.btnNewTrans = New System.Windows.Forms.Button()
        Me.btnPay = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnCloseShift = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtBarcode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtBillDiscount = New System.Windows.Forms.TextBox()
        Me.btnSelectCustomer = New System.Windows.Forms.Button()
        Me.lblCustomerName = New System.Windows.Forms.Label()
        Me.lblSubTotal = New System.Windows.Forms.Label()
        Me.lblBillDiscountAmt = New System.Windows.Forms.Label()
        Me.btnProduct = New System.Windows.Forms.Button()
        Me.btnFindItem = New System.Windows.Forms.Button()
        Me.btnBackOffice = New System.Windows.Forms.Button()
        Me.btnHoldTrans = New System.Windows.Forms.Button()
        Me.btnLoadTrans = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnSalesReturn = New System.Windows.Forms.Button()
        Me.btnSalesMan = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblSalesmanName = New System.Windows.Forms.Label()
        Me.btnCreditCustomer = New System.Windows.Forms.Button()
        CType(Me.dgvBill, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'flpCategories
        '
        Me.flpCategories.AutoScroll = True
        Me.flpCategories.Location = New System.Drawing.Point(12, 135)
        Me.flpCategories.Name = "flpCategories"
        Me.flpCategories.Size = New System.Drawing.Size(221, 566)
        Me.flpCategories.TabIndex = 0
        '
        'flpProducts
        '
        Me.flpProducts.AutoScroll = True
        Me.flpProducts.Location = New System.Drawing.Point(239, 135)
        Me.flpProducts.Name = "flpProducts"
        Me.flpProducts.Size = New System.Drawing.Size(537, 566)
        Me.flpProducts.TabIndex = 1
        '
        'dgvBill
        '
        Me.dgvBill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBill.BackgroundColor = System.Drawing.Color.White
        Me.dgvBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBill.Location = New System.Drawing.Point(788, 204)
        Me.dgvBill.Name = "dgvBill"
        Me.dgvBill.Size = New System.Drawing.Size(570, 304)
        Me.dgvBill.TabIndex = 2
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(782, 654)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(70, 32)
        Me.lblTotal.TabIndex = 3
        Me.lblTotal.Text = "Total"
        '
        'btnRemove
        '
        Me.btnRemove.BackColor = System.Drawing.Color.Blue
        Me.btnRemove.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.Location = New System.Drawing.Point(1074, 155)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(139, 43)
        Me.btnRemove.TabIndex = 4
        Me.btnRemove.Text = "Remove"
        Me.btnRemove.UseVisualStyleBackColor = False
        '
        'btnNewTrans
        '
        Me.btnNewTrans.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNewTrans.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewTrans.ForeColor = System.Drawing.Color.White
        Me.btnNewTrans.Location = New System.Drawing.Point(12, 10)
        Me.btnNewTrans.Name = "btnNewTrans"
        Me.btnNewTrans.Size = New System.Drawing.Size(72, 41)
        Me.btnNewTrans.TabIndex = 5
        Me.btnNewTrans.Text = "New Trans"
        Me.btnNewTrans.UseVisualStyleBackColor = False
        '
        'btnPay
        '
        Me.btnPay.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPay.Font = New System.Drawing.Font("Microsoft Tai Le", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPay.ForeColor = System.Drawing.Color.White
        Me.btnPay.Location = New System.Drawing.Point(1210, 624)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(148, 62)
        Me.btnPay.TabIndex = 7
        Me.btnPay.Text = "Pay"
        Me.btnPay.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Blue
        Me.Button1.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.White
        Me.Button1.Location = New System.Drawing.Point(1148, 10)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(139, 43)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "Get Sales Data"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnCloseShift
        '
        Me.btnCloseShift.BackColor = System.Drawing.Color.Blue
        Me.btnCloseShift.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseShift.ForeColor = System.Drawing.Color.White
        Me.btnCloseShift.Location = New System.Drawing.Point(1003, 10)
        Me.btnCloseShift.Name = "btnCloseShift"
        Me.btnCloseShift.Size = New System.Drawing.Size(139, 43)
        Me.btnCloseShift.TabIndex = 9
        Me.btnCloseShift.Text = "Shift Close"
        Me.btnCloseShift.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(784, 135)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(164, 21)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Barcode/Item Name"
        '
        'txtBarcode
        '
        Me.txtBarcode.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarcode.Location = New System.Drawing.Point(788, 159)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(280, 35)
        Me.txtBarcode.TabIndex = 11
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(784, 521)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(107, 21)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Bill Discount"
        '
        'txtBillDiscount
        '
        Me.txtBillDiscount.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBillDiscount.Location = New System.Drawing.Point(788, 545)
        Me.txtBillDiscount.Name = "txtBillDiscount"
        Me.txtBillDiscount.Size = New System.Drawing.Size(174, 35)
        Me.txtBillDiscount.TabIndex = 14
        '
        'btnSelectCustomer
        '
        Me.btnSelectCustomer.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSelectCustomer.Location = New System.Drawing.Point(1245, 97)
        Me.btnSelectCustomer.Name = "btnSelectCustomer"
        Me.btnSelectCustomer.Size = New System.Drawing.Size(103, 35)
        Me.btnSelectCustomer.TabIndex = 16
        Me.btnSelectCustomer.Text = "Select Customer"
        Me.btnSelectCustomer.UseVisualStyleBackColor = False
        '
        'lblCustomerName
        '
        Me.lblCustomerName.AutoSize = True
        Me.lblCustomerName.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCustomerName.Location = New System.Drawing.Point(1215, 73)
        Me.lblCustomerName.Name = "lblCustomerName"
        Me.lblCustomerName.Size = New System.Drawing.Size(133, 21)
        Me.lblCustomerName.TabIndex = 13
        Me.lblCustomerName.Text = "Customer Name"
        '
        'lblSubTotal
        '
        Me.lblSubTotal.AutoSize = True
        Me.lblSubTotal.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubTotal.Location = New System.Drawing.Point(784, 592)
        Me.lblSubTotal.Name = "lblSubTotal"
        Me.lblSubTotal.Size = New System.Drawing.Size(82, 21)
        Me.lblSubTotal.TabIndex = 17
        Me.lblSubTotal.Text = "Sub Total"
        '
        'lblBillDiscountAmt
        '
        Me.lblBillDiscountAmt.AutoSize = True
        Me.lblBillDiscountAmt.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBillDiscountAmt.Location = New System.Drawing.Point(784, 624)
        Me.lblBillDiscountAmt.Name = "lblBillDiscountAmt"
        Me.lblBillDiscountAmt.Size = New System.Drawing.Size(143, 21)
        Me.lblBillDiscountAmt.TabIndex = 18
        Me.lblBillDiscountAmt.Text = "Bill Discount Amt"
        '
        'btnProduct
        '
        Me.btnProduct.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnProduct.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProduct.ForeColor = System.Drawing.Color.White
        Me.btnProduct.Location = New System.Drawing.Point(90, 10)
        Me.btnProduct.Name = "btnProduct"
        Me.btnProduct.Size = New System.Drawing.Size(72, 41)
        Me.btnProduct.TabIndex = 19
        Me.btnProduct.Text = "Product"
        Me.btnProduct.UseVisualStyleBackColor = False
        '
        'btnFindItem
        '
        Me.btnFindItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnFindItem.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFindItem.ForeColor = System.Drawing.Color.White
        Me.btnFindItem.Location = New System.Drawing.Point(168, 10)
        Me.btnFindItem.Name = "btnFindItem"
        Me.btnFindItem.Size = New System.Drawing.Size(72, 41)
        Me.btnFindItem.TabIndex = 20
        Me.btnFindItem.Text = "Find Item"
        Me.btnFindItem.UseVisualStyleBackColor = False
        '
        'btnBackOffice
        '
        Me.btnBackOffice.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnBackOffice.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackOffice.ForeColor = System.Drawing.Color.White
        Me.btnBackOffice.Location = New System.Drawing.Point(246, 10)
        Me.btnBackOffice.Name = "btnBackOffice"
        Me.btnBackOffice.Size = New System.Drawing.Size(72, 41)
        Me.btnBackOffice.TabIndex = 21
        Me.btnBackOffice.Text = "Back Office"
        Me.btnBackOffice.UseVisualStyleBackColor = False
        '
        'btnHoldTrans
        '
        Me.btnHoldTrans.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnHoldTrans.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHoldTrans.ForeColor = System.Drawing.Color.White
        Me.btnHoldTrans.Location = New System.Drawing.Point(324, 10)
        Me.btnHoldTrans.Name = "btnHoldTrans"
        Me.btnHoldTrans.Size = New System.Drawing.Size(72, 41)
        Me.btnHoldTrans.TabIndex = 22
        Me.btnHoldTrans.Text = "Hold Trans/F10"
        Me.btnHoldTrans.UseVisualStyleBackColor = False
        '
        'btnLoadTrans
        '
        Me.btnLoadTrans.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnLoadTrans.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoadTrans.ForeColor = System.Drawing.Color.White
        Me.btnLoadTrans.Location = New System.Drawing.Point(402, 10)
        Me.btnLoadTrans.Name = "btnLoadTrans"
        Me.btnLoadTrans.Size = New System.Drawing.Size(72, 41)
        Me.btnLoadTrans.TabIndex = 23
        Me.btnLoadTrans.Text = "Load Trans/F11"
        Me.btnLoadTrans.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button2.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.White
        Me.Button2.Location = New System.Drawing.Point(480, 10)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(72, 41)
        Me.Button2.TabIndex = 24
        Me.Button2.Text = "Bill Print"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Image = Global.InternDay01.My.Resources.Resources.icons8_power_off_48
        Me.btnClose.Location = New System.Drawing.Point(1293, 12)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(65, 56)
        Me.btnClose.TabIndex = 6
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnSalesReturn
        '
        Me.btnSalesReturn.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSalesReturn.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesReturn.ForeColor = System.Drawing.Color.White
        Me.btnSalesReturn.Location = New System.Drawing.Point(558, 10)
        Me.btnSalesReturn.Name = "btnSalesReturn"
        Me.btnSalesReturn.Size = New System.Drawing.Size(72, 41)
        Me.btnSalesReturn.TabIndex = 25
        Me.btnSalesReturn.Text = "Sales Return"
        Me.btnSalesReturn.UseVisualStyleBackColor = False
        '
        'btnSalesMan
        '
        Me.btnSalesMan.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSalesMan.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalesMan.ForeColor = System.Drawing.Color.White
        Me.btnSalesMan.Location = New System.Drawing.Point(636, 12)
        Me.btnSalesMan.Name = "btnSalesMan"
        Me.btnSalesMan.Size = New System.Drawing.Size(72, 41)
        Me.btnSalesMan.TabIndex = 26
        Me.btnSalesMan.Text = "Salesman"
        Me.btnSalesMan.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(999, 643)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(137, 21)
        Me.Label2.TabIndex = 27
        Me.Label2.Text = "Salesman Name:"
        '
        'lblSalesmanName
        '
        Me.lblSalesmanName.AutoSize = True
        Me.lblSalesmanName.Font = New System.Drawing.Font("Microsoft Tai Le", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSalesmanName.Location = New System.Drawing.Point(999, 665)
        Me.lblSalesmanName.Name = "lblSalesmanName"
        Me.lblSalesmanName.Size = New System.Drawing.Size(108, 21)
        Me.lblSalesmanName.TabIndex = 28
        Me.lblSalesmanName.Text = "Not Selected"
        '
        'btnCreditCustomer
        '
        Me.btnCreditCustomer.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnCreditCustomer.Font = New System.Drawing.Font("Microsoft Tai Le", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer.ForeColor = System.Drawing.Color.White
        Me.btnCreditCustomer.Location = New System.Drawing.Point(12, 64)
        Me.btnCreditCustomer.Name = "btnCreditCustomer"
        Me.btnCreditCustomer.Size = New System.Drawing.Size(72, 41)
        Me.btnCreditCustomer.TabIndex = 29
        Me.btnCreditCustomer.Text = "Credit Customer"
        Me.btnCreditCustomer.UseVisualStyleBackColor = False
        '
        'POSForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SkyBlue
        Me.ClientSize = New System.Drawing.Size(1370, 713)
        Me.Controls.Add(Me.btnCreditCustomer)
        Me.Controls.Add(Me.lblSalesmanName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnSalesMan)
        Me.Controls.Add(Me.btnSalesReturn)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btnLoadTrans)
        Me.Controls.Add(Me.btnHoldTrans)
        Me.Controls.Add(Me.btnBackOffice)
        Me.Controls.Add(Me.btnFindItem)
        Me.Controls.Add(Me.btnProduct)
        Me.Controls.Add(Me.lblBillDiscountAmt)
        Me.Controls.Add(Me.lblSubTotal)
        Me.Controls.Add(Me.btnSelectCustomer)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtBillDiscount)
        Me.Controls.Add(Me.lblCustomerName)
        Me.Controls.Add(Me.txtBarcode)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnCloseShift)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnPay)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnNewTrans)
        Me.Controls.Add(Me.btnRemove)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.dgvBill)
        Me.Controls.Add(Me.flpProducts)
        Me.Controls.Add(Me.flpCategories)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "POSForm"
        Me.Text = "POSForm"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgvBill, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents flpCategories As FlowLayoutPanel
    Friend WithEvents flpProducts As FlowLayoutPanel
    Friend WithEvents dgvBill As DataGridView
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnNewTrans As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnPay As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btnCloseShift As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtBarcode As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtBillDiscount As TextBox
    Friend WithEvents btnSelectCustomer As Button
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents lblSubTotal As Label
    Friend WithEvents lblBillDiscountAmt As Label
    Friend WithEvents btnProduct As Button
    Friend WithEvents btnFindItem As Button
    Friend WithEvents btnBackOffice As Button
    Friend WithEvents btnHoldTrans As Button
    Friend WithEvents btnLoadTrans As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents btnSalesReturn As Button
    Friend WithEvents btnSalesMan As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents lblSalesmanName As Label
    Friend WithEvents btnCreditCustomer As Button
End Class
