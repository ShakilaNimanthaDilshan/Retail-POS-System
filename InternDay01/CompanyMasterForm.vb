Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO

Public Class CompanyMasterForm

    ' ─────────────────────────────────────────────
    '  FORM LOAD
    ' ─────────────────────────────────────────────
    Private Sub CompanyMasterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboCountry.Items.AddRange(New String() {
            "Sri Lanka", "India", "United States", "United Kingdom",
            "Australia", "Singapore", "Malaysia", "Other"})
        cboPrintSize.Items.AddRange(New String() {"80mm RollPaper", "A4", "A5"})
        cboPrintSize.Items.AddRange(New String() {"Barcode with Price", "Barcode Only", "None"})

        LoadCompanyData()
    End Sub

    ' ─────────────────────────────────────────────
    '  LOAD EXISTING DATA
    ' ─────────────────────────────────────────────
    Private Sub LoadCompanyData()
        Try
            Dim sda As New SqlDataAdapter(
                "SELECT TOP 1 * FROM ShopSettings ORDER BY SettingID DESC", con)
            Dim dt As New DataTable
            sda.Fill(dt)

            If dt.Rows.Count = 0 Then
                ' No data yet — leave form blank for first-time Save
                btnSave.Enabled = True
                btnUpdate.Enabled = False
                btnDelete.Enabled = False
                Return
            End If

            Dim row As DataRow = dt.Rows(0)

            txtCompanyName.Text = SafeStr(row, "ShopName")
            txtAddress1.Text = SafeStr(row, "AddressLine1")
            txtAddress2.Text = SafeStr(row, "AddressLine2")
            txtAddress3.Text = SafeStr(row, "AddressLine3")
            txtPostalCode.Text = SafeStr(row, "PostalCode")
            txtContactNo.Text = SafeStr(row, "ContactNo")
            txtFax.Text = SafeStr(row, "FaxNo")
            txtEmail.Text = SafeStr(row, "Email")
            txtTINVAT.Text = SafeStr(row, "TINVATNo")
            txtCardFee.Text = SafeStr(row, "CardFeePercent")
            txtCapital.Text = SafeStr(row, "CapitalAccount")
            txtBaseCurrency.Text = SafeStr(row, "BaseCurrency")
            txtCurrencyCode.Text = SafeStr(row, "CurrencyCode")
            txtFooter.Text = SafeStr(row, "FooterNote")
            txtQuotation.Text = SafeStr(row, "QuotationTerms")
            txtInvoiceHeader.Text = SafeStr(row, "InvoiceHeader")

            Dim copies As String = SafeStr(row, "PrintCopies")
            txtPrintCopies.Text = If(copies = "", "1", copies)

            ' Dropdowns
            SetCombo(cboCountry, SafeStr(row, "CountryName"))
            SetCombo(cboPrintSize, SafeStr(row, "DefaultPrintSize"))
            SetCombo(cboPrintSize, SafeStr(row, "BarcodeType"))

            ' Checkboxes
            chkShowLogo.Checked = SafeBool(row, "ShowLogoInPOS")
            chkAskAdminPIN.Checked = SafeBool(row, "ApplyTaxOnWholesale")
            chkApplyTax.Checked = SafeBool(row, "AskAdminPIN")

            ' Logo
            If Not IsDBNull(row("LogoImageData")) Then
                Dim imgBytes As Byte() = CType(row("LogoImageData"), Byte())
                Using ms As New MemoryStream(imgBytes)
                    picLogo.Image = Image.FromStream(ms)
                End Using
            End If

            ' After load — only Update/Delete enabled
            btnSave.Enabled = False
            btnUpdate.Enabled = True
            btnDelete.Enabled = True

        Catch ex As Exception
            MessageBox.Show("Error loading company data: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  BROWSE LOGO
    ' ─────────────────────────────────────────────
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            ofd.Title = "Select Company Logo"
            If ofd.ShowDialog() = DialogResult.OK Then
                picLogo.Image = Image.FromFile(ofd.FileName)
                picLogo.SizeMode = PictureBoxSizeMode.Zoom
            End If
        End Using
    End Sub

    ' ─────────────────────────────────────────────
    '  SAVE (New Record)
    ' ─────────────────────────────────────────────
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtCompanyName.Text.Trim() = "" Then
            MessageBox.Show("Company Name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand("
                INSERT INTO ShopSettings 
                (ShopName, CountryName, AddressLine1, AddressLine2, AddressLine3,
                 PostalCode, ContactNo, FaxNo, Email, TINVATNo,
                 DefaultPrintSize, BarcodeType, CardFeePercent, CapitalAccount,
                 BaseCurrency, CurrencyCode, ShowLogoInPOS, ApplyTaxOnWholesale,
                 AskAdminPIN, FooterNote, QuotationTerms, PrintCopies,
                 InvoiceHeader, LogoImageData, Address)
                VALUES
                (@name, @country, @addr1, @addr2, @addr3,
                 @postal, @contact, @fax, @email, @tin,
                 @printsize, @barcode, @cardfee, @capital,
                 @currency, @currcode, @showlogo, @tax,
                 @pin, @footer, @quotation, @copies,
                 @invheader, @logo, @addr1)", con)

            cmd.Connection = con
            BuildParams(cmd)
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Company information saved successfully!",
                            "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnSave.Enabled = False
            btnUpdate.Enabled = True
            btnDelete.Enabled = True

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error saving: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  UPDATE
    ' ─────────────────────────────────────────────
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtCompanyName.Text.Trim() = "" Then
            MessageBox.Show("Company Name is required.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            con.Open()
            Dim cmd As New SqlCommand("
                UPDATE ShopSettings SET
                    ShopName           = @name,
                    CountryName        = @country,
                    AddressLine1       = @addr1,
                    AddressLine2       = @addr2,
                    AddressLine3       = @addr3,
                    PostalCode         = @postal,
                    ContactNo          = @contact,
                    FaxNo              = @fax,
                    Email              = @email,
                    TINVATNo           = @tin,
                    DefaultPrintSize   = @printsize,
                    BarcodeType        = @barcode,
                    CardFeePercent     = @cardfee,
                    CapitalAccount     = @capital,
                    BaseCurrency       = @currency,
                    CurrencyCode       = @currcode,
                    ShowLogoInPOS      = @showlogo,
                    ApplyTaxOnWholesale= @tax,
                    AskAdminPIN        = @pin,
                    FooterNote         = @footer,
                    QuotationTerms     = @quotation,
                    PrintCopies        = @copies,
                    InvoiceHeader      = @invheader,
                    LogoImageData      = @logo,
                    Address            = @addr1
                WHERE SettingID = (SELECT TOP 1 SettingID FROM ShopSettings ORDER BY SettingID DESC)", con)

            BuildParams(cmd)
            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("Company information updated successfully!",
                            "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error updating: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  DELETE
    ' ─────────────────────────────────────────────
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim confirm = MessageBox.Show(
            "Are you sure you want to delete all company information?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirm <> DialogResult.Yes Then Return

        Try
            con.Open()
            Dim cmd As New SqlCommand(
                "DELETE FROM ShopSettings WHERE SettingID = " &
                "(SELECT TOP 1 SettingID FROM ShopSettings ORDER BY SettingID DESC)", con)
            cmd.ExecuteNonQuery()
            con.Close()

            ' Clear form
            ClearForm()
            btnSave.Enabled = True
            btnUpdate.Enabled = False
            btnDelete.Enabled = False

            MessageBox.Show("Company information deleted.",
                            "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error deleting: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ─────────────────────────────────────────────
    '  BUILD SQL PARAMETERS (shared Save/Update)
    ' ─────────────────────────────────────────────
    Private Sub BuildParams(cmd As SqlCommand)
        cmd.Parameters.AddWithValue("@name", txtCompanyName.Text.Trim())
        cmd.Parameters.AddWithValue("@country", cboCountry.Text)
        cmd.Parameters.AddWithValue("@addr1", txtAddress1.Text.Trim())
        cmd.Parameters.AddWithValue("@addr2", txtAddress2.Text.Trim())
        cmd.Parameters.AddWithValue("@addr3", txtAddress3.Text.Trim())
        cmd.Parameters.AddWithValue("@postal", txtPostalCode.Text.Trim())
        cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim())
        cmd.Parameters.AddWithValue("@fax", txtFax.Text.Trim())
        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
        cmd.Parameters.AddWithValue("@tin", txtTINVAT.Text.Trim())
        cmd.Parameters.AddWithValue("@printsize", cboPrintSize.Text)
        cmd.Parameters.AddWithValue("@barcode", cboBarcodeType.Text)

        Dim fee As Decimal = 0
        Decimal.TryParse(txtCardFee.Text, fee)
        cmd.Parameters.AddWithValue("@cardfee", fee)

        Dim capital As Decimal = 0
        Decimal.TryParse(txtCapital.Text, capital)
        cmd.Parameters.AddWithValue("@capital", capital)

        cmd.Parameters.AddWithValue("@currency", txtBaseCurrency.Text.Trim())
        cmd.Parameters.AddWithValue("@currcode", txtCurrencyCode.Text.Trim())
        cmd.Parameters.AddWithValue("@showlogo", If(chkShowLogo.Checked, 1, 0))
        cmd.Parameters.AddWithValue("@tax", If(chkApplyTax.Checked, 1, 0))
        cmd.Parameters.AddWithValue("@pin", If(chkAskAdminPIN.Checked, 1, 0))
        cmd.Parameters.AddWithValue("@footer", txtFooter.Text.Trim())
        cmd.Parameters.AddWithValue("@quotation", txtQuotation.Text.Trim())

        Dim copies As Integer = 1
        Integer.TryParse(txtPrintCopies.Text, copies)
        cmd.Parameters.AddWithValue("@copies", copies)

        cmd.Parameters.AddWithValue("@invheader", txtInvoiceHeader.Text.Trim())

        ' Logo image to bytes
        If picLogo.Image IsNot Nothing Then
            Using ms As New MemoryStream()
                picLogo.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                cmd.Parameters.Add("@logo", SqlDbType.VarBinary).Value = ms.ToArray()
            End Using
        Else
            cmd.Parameters.Add("@logo", SqlDbType.VarBinary).Value = DBNull.Value
        End If


    End Sub

    ' ─────────────────────────────────────────────
    '  HELPERS
    ' ─────────────────────────────────────────────
    Private Function SafeStr(row As DataRow, col As String) As String
        Try
            If row.Table.Columns.Contains(col) AndAlso Not IsDBNull(row(col)) Then
                Return row(col).ToString()
            End If
        Catch
        End Try
        Return ""
    End Function

    Private Function SafeBool(row As DataRow, col As String) As Boolean
        Try
            If row.Table.Columns.Contains(col) AndAlso Not IsDBNull(row(col)) Then
                Return CBool(row(col))
            End If
        Catch
        End Try
        Return False
    End Function

    Private Sub SetCombo(cbo As ComboBox, val As String)
        Dim idx = cbo.Items.IndexOf(val)
        cbo.SelectedIndex = If(idx >= 0, idx, 0)
    End Sub

    Private Sub ClearForm()
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then CType(ctrl, TextBox).Clear()
        Next
        picLogo.Image = Nothing
        chkShowLogo.Checked = False
        cboPrintSize.SelectedIndex = -1
        chkApplyTax.Checked = False
        cboCountry.SelectedIndex = 0
        cboPrintSize.SelectedIndex = 0
        cboPrintSize.SelectedIndex = 0
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class