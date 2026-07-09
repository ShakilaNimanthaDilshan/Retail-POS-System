<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalePaymentForm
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCheque = New System.Windows.Forms.Button()
        Me.btnDebitCard = New System.Windows.Forms.Button()
        Me.btnWallet = New System.Windows.Forms.Button()
        Me.btnCreditCustomer = New System.Windows.Forms.Button()
        Me.btnLoyaltyCard = New System.Windows.Forms.Button()
        Me.btnCash = New System.Windows.Forms.Button()
        Me.lblGrandTotal = New System.Windows.Forms.Label()
        Me.lblEnteredAmount = New System.Windows.Forms.Label()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.lblTotalPaid = New System.Windows.Forms.Label()
        Me.btn1 = New System.Windows.Forms.Button()
        Me.btn10 = New System.Windows.Forms.Button()
        Me.btn3 = New System.Windows.Forms.Button()
        Me.btn2 = New System.Windows.Forms.Button()
        Me.btn5 = New System.Windows.Forms.Button()
        Me.btn6 = New System.Windows.Forms.Button()
        Me.btn20 = New System.Windows.Forms.Button()
        Me.btn4 = New System.Windows.Forms.Button()
        Me.btn8 = New System.Windows.Forms.Button()
        Me.btn9 = New System.Windows.Forms.Button()
        Me.btn50 = New System.Windows.Forms.Button()
        Me.btn7 = New System.Windows.Forms.Button()
        Me.btnDot = New System.Windows.Forms.Button()
        Me.btn0 = New System.Windows.Forms.Button()
        Me.btn100 = New System.Windows.Forms.Button()
        Me.btnCE = New System.Windows.Forms.Button()
        Me.dgvPayments = New System.Windows.Forms.DataGridView()
        Me.btnCompleteSale = New System.Windows.Forms.Button()
        Me.btnClearAmount = New System.Windows.Forms.Button()
        Me.btnRemovePayment = New System.Windows.Forms.Button()
        Me.btnClosePayment = New System.Windows.Forms.Button()
        Me.lblCreditCustomerName = New System.Windows.Forms.Label()
        Me.lblCreditCustomerBalance = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtRoundOff = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnCheque)
        Me.Panel1.Controls.Add(Me.btnDebitCard)
        Me.Panel1.Controls.Add(Me.btnWallet)
        Me.Panel1.Controls.Add(Me.btnCreditCustomer)
        Me.Panel1.Controls.Add(Me.btnLoyaltyCard)
        Me.Panel1.Controls.Add(Me.btnCash)
        Me.Panel1.Location = New System.Drawing.Point(12, 38)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(169, 313)
        Me.Panel1.TabIndex = 0
        '
        'btnCheque
        '
        Me.btnCheque.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCheque.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCheque.ForeColor = System.Drawing.Color.White
        Me.btnCheque.Location = New System.Drawing.Point(14, 62)
        Me.btnCheque.Name = "btnCheque"
        Me.btnCheque.Size = New System.Drawing.Size(140, 40)
        Me.btnCheque.TabIndex = 6
        Me.btnCheque.Text = "Cheque"
        Me.btnCheque.UseVisualStyleBackColor = False
        '
        'btnDebitCard
        '
        Me.btnDebitCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnDebitCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDebitCard.ForeColor = System.Drawing.Color.White
        Me.btnDebitCard.Location = New System.Drawing.Point(14, 108)
        Me.btnDebitCard.Name = "btnDebitCard"
        Me.btnDebitCard.Size = New System.Drawing.Size(140, 40)
        Me.btnDebitCard.TabIndex = 5
        Me.btnDebitCard.Text = "DebitCard"
        Me.btnDebitCard.UseVisualStyleBackColor = False
        '
        'btnWallet
        '
        Me.btnWallet.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnWallet.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWallet.ForeColor = System.Drawing.Color.White
        Me.btnWallet.Location = New System.Drawing.Point(14, 154)
        Me.btnWallet.Name = "btnWallet"
        Me.btnWallet.Size = New System.Drawing.Size(140, 40)
        Me.btnWallet.TabIndex = 4
        Me.btnWallet.Text = "Wallet"
        Me.btnWallet.UseVisualStyleBackColor = False
        '
        'btnCreditCustomer
        '
        Me.btnCreditCustomer.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCreditCustomer.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreditCustomer.ForeColor = System.Drawing.Color.White
        Me.btnCreditCustomer.Location = New System.Drawing.Point(14, 201)
        Me.btnCreditCustomer.Name = "btnCreditCustomer"
        Me.btnCreditCustomer.Size = New System.Drawing.Size(140, 40)
        Me.btnCreditCustomer.TabIndex = 3
        Me.btnCreditCustomer.Text = "Credit Customer"
        Me.btnCreditCustomer.UseVisualStyleBackColor = False
        '
        'btnLoyaltyCard
        '
        Me.btnLoyaltyCard.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnLoyaltyCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoyaltyCard.ForeColor = System.Drawing.Color.White
        Me.btnLoyaltyCard.Location = New System.Drawing.Point(14, 251)
        Me.btnLoyaltyCard.Name = "btnLoyaltyCard"
        Me.btnLoyaltyCard.Size = New System.Drawing.Size(140, 40)
        Me.btnLoyaltyCard.TabIndex = 2
        Me.btnLoyaltyCard.Text = "Loyalty Card"
        Me.btnLoyaltyCard.UseVisualStyleBackColor = False
        '
        'btnCash
        '
        Me.btnCash.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash.ForeColor = System.Drawing.Color.White
        Me.btnCash.Location = New System.Drawing.Point(14, 16)
        Me.btnCash.Name = "btnCash"
        Me.btnCash.Size = New System.Drawing.Size(140, 40)
        Me.btnCash.TabIndex = 0
        Me.btnCash.Text = "Cash"
        Me.btnCash.UseVisualStyleBackColor = False
        '
        'lblGrandTotal
        '
        Me.lblGrandTotal.AutoSize = True
        Me.lblGrandTotal.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrandTotal.Location = New System.Drawing.Point(204, 38)
        Me.lblGrandTotal.Name = "lblGrandTotal"
        Me.lblGrandTotal.Size = New System.Drawing.Size(131, 27)
        Me.lblGrandTotal.TabIndex = 1
        Me.lblGrandTotal.Text = "Grand Total"
        '
        'lblEnteredAmount
        '
        Me.lblEnteredAmount.AutoSize = True
        Me.lblEnteredAmount.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEnteredAmount.Location = New System.Drawing.Point(204, 150)
        Me.lblEnteredAmount.Name = "lblEnteredAmount"
        Me.lblEnteredAmount.Size = New System.Drawing.Size(177, 27)
        Me.lblEnteredAmount.TabIndex = 2
        Me.lblEnteredAmount.Text = "Entered Amount"
        '
        'lblChange
        '
        Me.lblChange.AutoSize = True
        Me.lblChange.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChange.Location = New System.Drawing.Point(204, 113)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(88, 27)
        Me.lblChange.TabIndex = 3
        Me.lblChange.Text = "Change"
        '
        'lblTotalPaid
        '
        Me.lblTotalPaid.AutoSize = True
        Me.lblTotalPaid.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPaid.Location = New System.Drawing.Point(204, 79)
        Me.lblTotalPaid.Name = "lblTotalPaid"
        Me.lblTotalPaid.Size = New System.Drawing.Size(114, 27)
        Me.lblTotalPaid.TabIndex = 4
        Me.lblTotalPaid.Text = "Total Paid"
        '
        'btn1
        '
        Me.btn1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn1.ForeColor = System.Drawing.Color.White
        Me.btn1.Location = New System.Drawing.Point(629, 15)
        Me.btn1.Name = "btn1"
        Me.btn1.Size = New System.Drawing.Size(100, 50)
        Me.btn1.TabIndex = 5
        Me.btn1.Text = "1"
        Me.btn1.UseVisualStyleBackColor = False
        '
        'btn10
        '
        Me.btn10.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn10.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn10.ForeColor = System.Drawing.Color.White
        Me.btn10.Location = New System.Drawing.Point(947, 15)
        Me.btn10.Name = "btn10"
        Me.btn10.Size = New System.Drawing.Size(100, 50)
        Me.btn10.TabIndex = 6
        Me.btn10.Text = "10"
        Me.btn10.UseVisualStyleBackColor = False
        '
        'btn3
        '
        Me.btn3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn3.ForeColor = System.Drawing.Color.White
        Me.btn3.Location = New System.Drawing.Point(841, 15)
        Me.btn3.Name = "btn3"
        Me.btn3.Size = New System.Drawing.Size(100, 50)
        Me.btn3.TabIndex = 7
        Me.btn3.Text = "3"
        Me.btn3.UseVisualStyleBackColor = False
        '
        'btn2
        '
        Me.btn2.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn2.ForeColor = System.Drawing.Color.White
        Me.btn2.Location = New System.Drawing.Point(735, 15)
        Me.btn2.Name = "btn2"
        Me.btn2.Size = New System.Drawing.Size(100, 50)
        Me.btn2.TabIndex = 8
        Me.btn2.Text = "2"
        Me.btn2.UseVisualStyleBackColor = False
        '
        'btn5
        '
        Me.btn5.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn5.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn5.ForeColor = System.Drawing.Color.White
        Me.btn5.Location = New System.Drawing.Point(735, 74)
        Me.btn5.Name = "btn5"
        Me.btn5.Size = New System.Drawing.Size(100, 50)
        Me.btn5.TabIndex = 12
        Me.btn5.Text = "5"
        Me.btn5.UseVisualStyleBackColor = False
        '
        'btn6
        '
        Me.btn6.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn6.ForeColor = System.Drawing.Color.White
        Me.btn6.Location = New System.Drawing.Point(841, 74)
        Me.btn6.Name = "btn6"
        Me.btn6.Size = New System.Drawing.Size(100, 50)
        Me.btn6.TabIndex = 11
        Me.btn6.Text = "6"
        Me.btn6.UseVisualStyleBackColor = False
        '
        'btn20
        '
        Me.btn20.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn20.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn20.ForeColor = System.Drawing.Color.White
        Me.btn20.Location = New System.Drawing.Point(947, 74)
        Me.btn20.Name = "btn20"
        Me.btn20.Size = New System.Drawing.Size(100, 50)
        Me.btn20.TabIndex = 10
        Me.btn20.Text = "20"
        Me.btn20.UseVisualStyleBackColor = False
        '
        'btn4
        '
        Me.btn4.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn4.ForeColor = System.Drawing.Color.White
        Me.btn4.Location = New System.Drawing.Point(629, 74)
        Me.btn4.Name = "btn4"
        Me.btn4.Size = New System.Drawing.Size(100, 50)
        Me.btn4.TabIndex = 9
        Me.btn4.Text = "4"
        Me.btn4.UseVisualStyleBackColor = False
        '
        'btn8
        '
        Me.btn8.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn8.ForeColor = System.Drawing.Color.White
        Me.btn8.Location = New System.Drawing.Point(735, 130)
        Me.btn8.Name = "btn8"
        Me.btn8.Size = New System.Drawing.Size(100, 50)
        Me.btn8.TabIndex = 16
        Me.btn8.Text = "8"
        Me.btn8.UseVisualStyleBackColor = False
        '
        'btn9
        '
        Me.btn9.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn9.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn9.ForeColor = System.Drawing.Color.White
        Me.btn9.Location = New System.Drawing.Point(841, 130)
        Me.btn9.Name = "btn9"
        Me.btn9.Size = New System.Drawing.Size(100, 50)
        Me.btn9.TabIndex = 15
        Me.btn9.Text = "9"
        Me.btn9.UseVisualStyleBackColor = False
        '
        'btn50
        '
        Me.btn50.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn50.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn50.ForeColor = System.Drawing.Color.White
        Me.btn50.Location = New System.Drawing.Point(947, 130)
        Me.btn50.Name = "btn50"
        Me.btn50.Size = New System.Drawing.Size(100, 50)
        Me.btn50.TabIndex = 14
        Me.btn50.Text = "50"
        Me.btn50.UseVisualStyleBackColor = False
        '
        'btn7
        '
        Me.btn7.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn7.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn7.ForeColor = System.Drawing.Color.White
        Me.btn7.Location = New System.Drawing.Point(629, 130)
        Me.btn7.Name = "btn7"
        Me.btn7.Size = New System.Drawing.Size(100, 50)
        Me.btn7.TabIndex = 13
        Me.btn7.Text = "7"
        Me.btn7.UseVisualStyleBackColor = False
        '
        'btnDot
        '
        Me.btnDot.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnDot.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDot.ForeColor = System.Drawing.Color.White
        Me.btnDot.Location = New System.Drawing.Point(735, 186)
        Me.btnDot.Name = "btnDot"
        Me.btnDot.Size = New System.Drawing.Size(100, 50)
        Me.btnDot.TabIndex = 20
        Me.btnDot.Text = "."
        Me.btnDot.UseVisualStyleBackColor = False
        '
        'btn0
        '
        Me.btn0.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn0.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn0.ForeColor = System.Drawing.Color.White
        Me.btn0.Location = New System.Drawing.Point(841, 186)
        Me.btn0.Name = "btn0"
        Me.btn0.Size = New System.Drawing.Size(100, 50)
        Me.btn0.TabIndex = 19
        Me.btn0.Text = "0"
        Me.btn0.UseVisualStyleBackColor = False
        '
        'btn100
        '
        Me.btn100.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn100.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn100.ForeColor = System.Drawing.Color.White
        Me.btn100.Location = New System.Drawing.Point(947, 186)
        Me.btn100.Name = "btn100"
        Me.btn100.Size = New System.Drawing.Size(100, 50)
        Me.btn100.TabIndex = 18
        Me.btn100.Text = "100"
        Me.btn100.UseVisualStyleBackColor = False
        '
        'btnCE
        '
        Me.btnCE.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnCE.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCE.ForeColor = System.Drawing.Color.White
        Me.btnCE.Location = New System.Drawing.Point(629, 186)
        Me.btnCE.Name = "btnCE"
        Me.btnCE.Size = New System.Drawing.Size(100, 50)
        Me.btnCE.TabIndex = 17
        Me.btnCE.Text = "CE"
        Me.btnCE.UseVisualStyleBackColor = False
        '
        'dgvPayments
        '
        Me.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPayments.BackgroundColor = System.Drawing.Color.White
        Me.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPayments.Location = New System.Drawing.Point(209, 201)
        Me.dgvPayments.Name = "dgvPayments"
        Me.dgvPayments.Size = New System.Drawing.Size(399, 150)
        Me.dgvPayments.TabIndex = 21
        '
        'btnCompleteSale
        '
        Me.btnCompleteSale.BackColor = System.Drawing.Color.Blue
        Me.btnCompleteSale.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCompleteSale.ForeColor = System.Drawing.Color.White
        Me.btnCompleteSale.Location = New System.Drawing.Point(668, 257)
        Me.btnCompleteSale.Name = "btnCompleteSale"
        Me.btnCompleteSale.Size = New System.Drawing.Size(176, 39)
        Me.btnCompleteSale.TabIndex = 22
        Me.btnCompleteSale.Text = "Complete Sale"
        Me.btnCompleteSale.UseVisualStyleBackColor = False
        '
        'btnClearAmount
        '
        Me.btnClearAmount.BackColor = System.Drawing.Color.Blue
        Me.btnClearAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearAmount.ForeColor = System.Drawing.Color.White
        Me.btnClearAmount.Location = New System.Drawing.Point(668, 306)
        Me.btnClearAmount.Name = "btnClearAmount"
        Me.btnClearAmount.Size = New System.Drawing.Size(176, 39)
        Me.btnClearAmount.TabIndex = 23
        Me.btnClearAmount.Text = "Clear Amount"
        Me.btnClearAmount.UseVisualStyleBackColor = False
        '
        'btnRemovePayment
        '
        Me.btnRemovePayment.BackColor = System.Drawing.Color.Blue
        Me.btnRemovePayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRemovePayment.ForeColor = System.Drawing.Color.White
        Me.btnRemovePayment.Location = New System.Drawing.Point(850, 257)
        Me.btnRemovePayment.Name = "btnRemovePayment"
        Me.btnRemovePayment.Size = New System.Drawing.Size(176, 39)
        Me.btnRemovePayment.TabIndex = 24
        Me.btnRemovePayment.Text = "Remove Payment"
        Me.btnRemovePayment.UseVisualStyleBackColor = False
        '
        'btnClosePayment
        '
        Me.btnClosePayment.BackColor = System.Drawing.Color.Blue
        Me.btnClosePayment.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClosePayment.ForeColor = System.Drawing.Color.White
        Me.btnClosePayment.Location = New System.Drawing.Point(850, 302)
        Me.btnClosePayment.Name = "btnClosePayment"
        Me.btnClosePayment.Size = New System.Drawing.Size(176, 40)
        Me.btnClosePayment.TabIndex = 25
        Me.btnClosePayment.Text = "Close Payment"
        Me.btnClosePayment.UseVisualStyleBackColor = False
        '
        'lblCreditCustomerName
        '
        Me.lblCreditCustomerName.AutoSize = True
        Me.lblCreditCustomerName.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCreditCustomerName.Location = New System.Drawing.Point(429, 9)
        Me.lblCreditCustomerName.Name = "lblCreditCustomerName"
        Me.lblCreditCustomerName.Size = New System.Drawing.Size(148, 17)
        Me.lblCreditCustomerName.TabIndex = 26
        Me.lblCreditCustomerName.Text = "Credit Customer Name"
        '
        'lblCreditCustomerBalance
        '
        Me.lblCreditCustomerBalance.AutoSize = True
        Me.lblCreditCustomerBalance.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCreditCustomerBalance.Location = New System.Drawing.Point(429, 26)
        Me.lblCreditCustomerBalance.Name = "lblCreditCustomerBalance"
        Me.lblCreditCustomerBalance.Size = New System.Drawing.Size(159, 17)
        Me.lblCreditCustomerBalance.TabIndex = 27
        Me.lblCreditCustomerBalance.Text = "Credit Customer Balance"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(206, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 17)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Round Off"
        '
        'txtRoundOff
        '
        Me.txtRoundOff.Location = New System.Drawing.Point(284, 9)
        Me.txtRoundOff.Name = "txtRoundOff"
        Me.txtRoundOff.Size = New System.Drawing.Size(100, 20)
        Me.txtRoundOff.TabIndex = 29
        '
        'SalePaymentForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1059, 369)
        Me.Controls.Add(Me.txtRoundOff)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblCreditCustomerBalance)
        Me.Controls.Add(Me.lblCreditCustomerName)
        Me.Controls.Add(Me.btnClosePayment)
        Me.Controls.Add(Me.btnRemovePayment)
        Me.Controls.Add(Me.btnClearAmount)
        Me.Controls.Add(Me.btnCompleteSale)
        Me.Controls.Add(Me.dgvPayments)
        Me.Controls.Add(Me.btnDot)
        Me.Controls.Add(Me.btn0)
        Me.Controls.Add(Me.btn100)
        Me.Controls.Add(Me.btnCE)
        Me.Controls.Add(Me.btn8)
        Me.Controls.Add(Me.btn9)
        Me.Controls.Add(Me.btn50)
        Me.Controls.Add(Me.btn7)
        Me.Controls.Add(Me.btn5)
        Me.Controls.Add(Me.btn6)
        Me.Controls.Add(Me.btn20)
        Me.Controls.Add(Me.btn4)
        Me.Controls.Add(Me.btn2)
        Me.Controls.Add(Me.btn3)
        Me.Controls.Add(Me.btn10)
        Me.Controls.Add(Me.btn1)
        Me.Controls.Add(Me.lblTotalPaid)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.lblEnteredAmount)
        Me.Controls.Add(Me.lblGrandTotal)
        Me.Controls.Add(Me.Panel1)
        Me.MaximizeBox = False
        Me.Name = "SalePaymentForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SalePaymentForm"
        Me.Panel1.ResumeLayout(False)
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnCheque As Button
    Friend WithEvents btnDebitCard As Button
    Friend WithEvents btnWallet As Button
    Friend WithEvents btnCreditCustomer As Button
    Friend WithEvents btnLoyaltyCard As Button
    Friend WithEvents btnCash As Button
    Friend WithEvents lblGrandTotal As Label
    Friend WithEvents lblEnteredAmount As Label
    Friend WithEvents lblChange As Label
    Friend WithEvents lblTotalPaid As Label
    Friend WithEvents btn1 As Button
    Friend WithEvents btn10 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn20 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn50 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btnDot As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btn100 As Button
    Friend WithEvents btnCE As Button
    Friend WithEvents dgvPayments As DataGridView
    Friend WithEvents btnCompleteSale As Button
    Friend WithEvents btnClearAmount As Button
    Friend WithEvents btnRemovePayment As Button
    Friend WithEvents btnClosePayment As Button
    Friend WithEvents lblCreditCustomerName As Label
    Friend WithEvents lblCreditCustomerBalance As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtRoundOff As TextBox
End Class
