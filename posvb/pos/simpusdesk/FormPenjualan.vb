Imports Microsoft.Reporting.WinForms
Imports System.Drawing.Printing
Imports Newtonsoft.Json
Imports System.Net.Http
Imports System.Text

Imports Newtonsoft.Json.Linq
Public Class FormPenjualan
    Dim WithEvents PD As New PrintDocument
    Dim PPD As New PrintPreviewDialog
    Dim jmltotal As Integer
    Dim granttotal As Integer
    Dim jmldiskon As Integer

    Dim panjang As Integer
    Sub ubahharga()
        If (kategori.Text = "umum") Then
            cbjenisharga.Items.Clear()
            cbjenisharga.Items.Add("Harga HV")
            cbjenisharga.Items.Add("Harga Grosir")
            cbjenisharga.Items.Add("Harga Resep")
            cbjenisharga.SelectedIndex = 0
        End If
        If (kategori.Text = "khusus") Then
            cbjenisharga.Items.Clear()
            cbjenisharga.Items.Add("Harga Beli")
            cbjenisharga.SelectedIndex = 0
        End If

    End Sub
    Sub ubahpanjang()
        Dim rowcount As Integer
        panjang = 0
        rowcount = DataGridView1.Rows.Count
        panjang = rowcount * 15
        panjang = panjang + 300
    End Sub


    Sub CariBarang(kode)
        Dim xkdbarang, xnamabarang, xsatuan As String
        Dim xharga, xqty, jumlah, qty, total As Int32
        Dim parameters = New Specialized.NameValueCollection
        parameters.Add("kdbarang", kode)
        parameters.Add("idlokasi", "TOKO")
        parameters.Add("nim", nim)
        Dim respons = postData(urlprefix + "barang/caribarang", "POST", parameters)
        Dim state = respons.SelectToken("success").ToString

        If state = "success" Then
            For Each Row2 In respons("data")
                xkdbarang = Row2("kdbarang").ToString()
                xnamabarang = Row2("namabarang").ToString()
                xsatuan = Row2("satuan").ToString()
                xqty = Row2("stok").ToString()

                If (xqty = 0) Then
                    MsgBox("stok barang tidak tersedia", vbOK, "Informasi")
                    txtkdbarang.Text = ""
                    Exit Sub

                End If
                If (cbjenisharga.Text = "Harga Grosir") Then
                    xharga = Row2("hargagrosir").ToString()
                ElseIf (cbjenisharga.Text = "Harga Resep") Then
                    xharga = Row2("hargaresep").ToString()
                ElseIf (cbjenisharga.Text = "Harga Beli") Then
                    xharga = Row2("hargabeli").ToString()
                Else
                    xharga = Row2("hargahv").ToString()
                End If
                If xnamabarang <> "" Then

                    Dim golongan = Row2("idgolongan").ToString()
                    qty = txtqty.Text
                    jumlah = xharga * qty
                    total = jumlah

                    ' Cek apakah barang sudah ada di grid
                    For Each dgvRow As DataGridViewRow In DataGridView1.Rows

                        If Not dgvRow.IsNewRow AndAlso
       dgvRow.Cells(0).Value IsNot Nothing AndAlso
       dgvRow.Cells(0).Value.ToString() = xkdbarang Then

                            MsgBox("Barang sudah ada di daftar!" & vbCrLf &
               "Nama Barang: " & xnamabarang,
               vbInformation, "Informasi")

                            ' Fokus ke baris barang yang sudah ada
                            DataGridView1.ClearSelection()
                            DataGridView1.CurrentCell = dgvRow.Cells(0)
                            dgvRow.Selected = True

                            DataGridView1.FirstDisplayedScrollingRowIndex = dgvRow.Index

                            txtkdbarang.Text = ""
                            txtqty.Text = "1"
                            txtkdbarang.Select()

                            Exit Sub
                        End If

                    Next

                    ' Jika belum ada, tambahkan barang
                    Dim row As String() = New String() {
    xkdbarang, xnamabarang, xharga, qty,
    xsatuan, jumlah, "0", "0", total, golongan
}

                    DataGridView1.Rows.Add(row)


                    'Dim row As String() = New String() {xkdbarang, xnamabarang, xharga, qty, xsatuan, jumlah, "0", "0", total, golongan}
                    'DataGridView1.Rows.Add(row)

                Else
                    MsgBox("Data tidak ditemukan", vbOK, "Informasi")

                End If
                Call hitung()
                txtkdbarang.Text = ""
                txtqty.Text = "1"
                txtkdbarang.Select()
            Next
        Else
            MsgBox("Data tidak ditemukan", vbOK, "Informasi")
            txtkdbarang.Text = ""
            txtqty.Text = "1"
            txtkdbarang.Select()
        End If
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Try
            Dim selectedrow As Integer = DataGridView1.CurrentCell.RowIndex
            Dim selectedcol As Integer = DataGridView1.CurrentCell.ColumnIndex

            If (e.KeyCode = Keys.F5) Then
                If (selectedrow > -1) Then
                    DataGridView1.Rows.RemoveAt(selectedrow)
                    DataGridView1.Refresh()
                End If
            End If

        Catch ex As Exception
            MsgBox("ada kesalahan : " + ex.ToString)

        End Try

    End Sub

    Private Sub TextBox3_KeyDown(sender As Object, e As KeyEventArgs)

    End Sub
    Private Sub AturLayoutKasir()

        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height

        Dim MarginKiri As Integer = 20
        Dim MarginKanan As Integer = 20
        Dim MarginAtas As Integer = 10

        '========================================
        ' PANEL INFO - KIRI ATAS
        '========================================
        Panel_info.Dock = DockStyle.None

        Panel_info.SetBounds(
        MarginKiri,
        MarginAtas,
        CInt(W * 0.32),
        CInt(H * 0.18)
    )

        '========================================
        ' PANEL TOTAL - KANAN ATAS
        '========================================
        Panel_total.Dock = DockStyle.None

        Panel_total.SetBounds(
        CInt(W * 0.37),
        MarginAtas,
        CInt(W * 0.47),
        CInt(H * 0.12)
    )

        '========================================
        ' PANEL GRID - MEMENUHI AREA TENGAH
        '========================================
        Panel_grid.Dock = DockStyle.None

        Panel_grid.SetBounds(
        MarginKiri,
        CInt(H * 0.2),
        W - MarginKiri - MarginKanan,
        CInt(H * 0.5)
    )

        '========================================
        ' PANEL FOOTER - BAGIAN BAWAH
        '========================================
        Panel_footer.Dock = DockStyle.None

        Panel_footer.SetBounds(
        MarginKiri,
        CInt(H * 0.73),
        W - MarginKiri - MarginKanan,
        CInt(H * 0.25)
    )

    End Sub


    Private Sub FormPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterScreen

        AturLayoutKasir()
        DataGridView1.Dock = DockStyle.Fill
        txtdisplayjmltotal.Dock = DockStyle.Fill

        'With DataGridView1

        '    .Columns("Total").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        'End With
        txtkdbarang.Select()
        cbjenisharga.SelectedIndex = 0
        txtkasir.Text = FormUtama.ToolStripStatusLabel1.Text
        Call bersih()

    End Sub
    Sub bersih()
        txtkdcustomer.Text = "C0001"
        txtnamacustomer.Text = "Pelanggan Umum"
        TextGrandTotal.Text = 0
        txtjmltotal.Text = 0
        txtdisplayjmltotal.Text = 0
        txtbayar.Text = 0
        txtkembali.Text = 0
        DataGridView1.Rows.Clear()
        tgltransaksi.Value = Now()
        txtkdbarang.Select()
        cbjenisharga.SelectedIndex = 0
        btncetak.Enabled = False
        btnsimpan.Enabled = False
        ubahharga()
        combotipepenjualan.Text = "T"
        txtbayar.Enabled = True
        ComboBox1.SelectedIndex = 0
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    Sub hitung()
        Try
            jmltotal = 0
            jmldiskon = 0
            Dim jmldata As Integer
            jmldata = DataGridView1.Rows.Count

            For i = 0 To jmldata - 1
                jmldiskon += Int(DataGridView1.Item(7, i).Value)
                jmltotal += Int(DataGridView1.Item(8, i).Value)

            Next


            granttotal = jmltotal + jmldiskon
            TextGrandTotal.Text = granttotal.ToString("#,##0")
            txtjmltotal.Text = jmltotal.ToString()
            TextDiskon.Text = jmldiskon.ToString
            txtdisplayjmltotal.Text = jmltotal.ToString("#,##0")

        Catch ex As Exception

        End Try
    End Sub
    Sub hitungitem()
        Try
            txtjmltotal.Text = jmltotal.ToString()
            txtdisplayjmltotal.Text = jmltotal.ToString("#,##0")

        Catch ex As Exception

        End Try
    End Sub
    Private Sub txtkdbarang_TextChanged(sender As Object, e As EventArgs) Handles txtkdbarang.TextChanged

    End Sub

    Private Sub txtkdbarang_KeyDown(sender As Object, e As KeyEventArgs) Handles txtkdbarang.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            If (txtkdbarang.Text <> "") Then
                Call CariBarang(txtkdbarang.Text)
            End If

        ElseIf (e.KeyCode = Keys.Add) Then
            txtbayar.Select()
        ElseIf (e.KeyCode = Keys.F2) Then
            FormBarang.Close()
            FormBarang.ShowDialog()
        End If
    End Sub

    Private Sub txtbayar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtbayar.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            If (txtbayar.Text = "") Then
                Exit Sub
            End If
            If (Int(txtbayar.Text) < Int(txtjmltotal.Text)) Then
                MsgBox("uangnya kurang")
            Else
                Dim kembali As Integer = Int(txtbayar.Text) - Int(txtjmltotal.Text)
                txtkembali.Text = kembali.ToString("#,##0")
                btnsimpan.Enabled = True
                btnsimpan.Select()
            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        Call bersih()
    End Sub
    Sub cetakrdlc()
        Dim barcode = New BarcodeLib.Barcode()
        Dim data As New DataTable
        Dim jmldata As Integer
        jmldata = DataGridView1.Rows.Count

        Dim kdbarang, namabarang As String
        Dim qty, harga, jumlah, disc1, disc2, total As Integer
        data.Columns.Add("kdbarang", GetType(String))
        data.Columns.Add("namabarang", GetType(String))
        data.Columns.Add("qty", GetType(Integer))
        data.Columns.Add("harga", GetType(Integer))
        data.Columns.Add("jumlah", GetType(Integer))
        data.Columns.Add("disc1", GetType(Integer))
        data.Columns.Add("disc2", GetType(Integer))
        data.Columns.Add("total", GetType(Integer))
        For i = 0 To jmldata - 1
            kdbarang = DataGridView1.Item(0, i).Value
            namabarang = DataGridView1.Item(1, i).Value
            qty = DataGridView1.Item(3, i).Value
            harga = DataGridView1.Item(2, i).Value
            jumlah = DataGridView1.Item(4, i).Value
            disc1 = DataGridView1.Item(6, i).Value
            disc2 = DataGridView1.Item(7, i).Value
            total = DataGridView1.Item(8, i).Value

            data.Rows.Add(kdbarang, namabarang, qty, harga, jumlah, disc1, disc2, total)
        Next

        Dim parms = New ReportParameterCollection
        parms.Add(New ReportParameter("pnonota", "test"))
        parms.Add(New ReportParameter("pnonota", "test"))

        FormInvoice.ReportViewer1.LocalReport.SetParameters(parms)


        FormInvoice.ReportViewer1.LocalReport.DataSources.Clear()
        FormInvoice.ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource("DataSet1", data))
        FormInvoice.ReportViewer1.LocalReport.EnableExternalImages = True
        FormInvoice.ReportViewer1.LocalReport.Refresh()
        FormInvoice.ShowDialog()
    End Sub

    Private Sub btncetak_Click(sender As Object, e As EventArgs) Handles btncetak.Click
        If (kategori.Text = "khusus") Then
            cetakrdlc()
        Else
            ubahpanjang()
            PPD.Document = PD
            ' PPD.ShowDialog()
            PD.Print()
        End If


    End Sub

    Private Sub PD_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PD.PrintPage
        Dim namaprinter = cekprinter()
        Dim f10 As New Font("Times New Roman", 8, FontStyle.Regular)
        Dim f6 As New Font("Times New Roman", 6, FontStyle.Regular)
        Dim f10b As New Font("Times New Roman", 8, FontStyle.Bold)
        Dim f14 As New Font("Times New Roman", 12, FontStyle.Bold)
        Dim leftmargin As Integer = PD.DefaultPageSettings.Margins.Left
        Dim centermargin As Integer = PD.DefaultPageSettings.PaperSize.Width / 2
        Dim rigtmargin As Integer = PD.DefaultPageSettings.PaperSize.Width
        Dim garis = "----------------------------------------------------------------------------"

        If (namaprinter = "EPSON TM-U220 Receipt") Then
            f10 = New Font("FontB11", 6, FontStyle.Regular)
            f6 = New Font("FontB11", 6, FontStyle.Regular)
            f10b = New Font("FontB11", 7, FontStyle.Bold)
            f14 = New Font("Times New Roman", 14, FontStyle.Bold)
            leftmargin = PD.DefaultPageSettings.Margins.Left
            centermargin = PD.DefaultPageSettings.PaperSize.Width / 2
            rigtmargin = PD.DefaultPageSettings.PaperSize.Width
            garis = "--------------------------------------------------------------------------------------------------------"

        End If

        Dim kanan As New StringFormat
        Dim tengah As New StringFormat
        kanan.Alignment = StringAlignment.Far
        tengah.Alignment = StringAlignment.Center
        Dim hargagolongan = 0

        e.Graphics.DrawString(toko, f14, Brushes.Black, centermargin, 5, tengah)
        e.Graphics.DrawString(alamat, f10, Brushes.Black, centermargin, 25, tengah)
        e.Graphics.DrawString(telpon, f10, Brushes.Black, centermargin, 40, tengah)

        e.Graphics.DrawString("NOTA APOTEK", f10, Brushes.Black, 0, 60)
        e.Graphics.DrawString(tgltransaksi.Value, f10, Brushes.Black, 0, 75)
        e.Graphics.DrawString(npwp, f10, Brushes.Black, 0, 90)
        e.Graphics.DrawString("Harga sudah termasuk PPN", f10, Brushes.Black, 0, 105)
        e.Graphics.DrawString("No. Nota", f10, Brushes.Black, 0, 125)
        e.Graphics.DrawString(":", f10, Brushes.Black, 65, 125)
        e.Graphics.DrawString(txtnonota.Text, f10, Brushes.Black, 68, 125)
        e.Graphics.DrawString(garis, f10, Brushes.Black, 0, 135)
        e.Graphics.DrawString("Qty", f10, Brushes.Black, 0, 150)
        e.Graphics.DrawString("Nama", f10, Brushes.Black, 25, 150)
        e.Graphics.DrawString("Harga", f10, Brushes.Black, 180, 150)
        e.Graphics.DrawString(garis, f10, Brushes.Black, 0, 165)
        Dim jmldata As Integer
        jmldata = DataGridView1.Rows.Count
        Dim tinggi As Integer
        Dim i As Long

        For baris As Integer = 0 To jmldata - 1
            If (DataGridView1.Rows(baris).Cells(9).Value.ToString = "G0001" Or DataGridView1.Rows(baris).Cells(9).Value.ToString = "G0004") Or DataGridView1.Rows(baris).Cells(9).Value.ToString = "G0006" Then
                hargagolongan = hargagolongan + (DataGridView1.Rows(baris).Cells(8).Value)
            Else
                tinggi += 15
                e.Graphics.DrawString(DataGridView1.Rows(baris).Cells(3).Value.ToString, f6, Brushes.Black, 0, 165 + tinggi)
                Dim jmlnamabarang = Len(DataGridView1.Rows(baris).Cells(1).Value.ToString)
                If jmlnamabarang > 30 Then
                    Dim namabarangpendek = DataGridView1.Rows(baris).Cells(1).Value.ToString

                    e.Graphics.DrawString(namabarangpendek.Substring(0, Math.Min(30, namabarangpendek.Length)), f6, Brushes.Black, 25, 165 + tinggi)
                Else
                    e.Graphics.DrawString(DataGridView1.Rows(baris).Cells(1).Value.ToString, f6, Brushes.Black, 25, 165 + tinggi)
                End If
                i = DataGridView1.Rows(baris).Cells(5).Value
                DataGridView1.Rows(baris).Cells(5).Value = Format(i, "##,##0")
                e.Graphics.DrawString(DataGridView1.Rows(baris).Cells(5).Value.ToString, f6, Brushes.Black, rigtmargin, 165 + tinggi, kanan)
            End If
        Next
        If (hargagolongan > 0) Then
            tinggi += 15
            e.Graphics.DrawString("1", f10, Brushes.Black, 0, 165 + tinggi)
            e.Graphics.DrawString("Obat-Obatan", f10, Brushes.Black, 25, 165 + tinggi)
            e.Graphics.DrawString(Format(hargagolongan, "##,##0"), f10, Brushes.Black, rigtmargin, 165 + tinggi, kanan)
        End If
        tinggi = 180 + tinggi
        Dim bayar = Int(txtbayar.Text)
        e.Graphics.DrawString(garis, f10, Brushes.Black, 0, tinggi)
        e.Graphics.DrawString(txtkasir.Text, f6, Brushes.Black, 0, 10 + tinggi)
        e.Graphics.DrawString("Total : ", f10b, Brushes.Black, 120, 10 + tinggi)
        e.Graphics.DrawString(Format(granttotal, "##,##0"), f10b, Brushes.Black, rigtmargin, 10 + tinggi, kanan)
        e.Graphics.DrawString("Diskon: ", f10b, Brushes.Black, 120, 20 + tinggi)
        e.Graphics.DrawString(Format(jmldiskon, "##,##0"), f10b, Brushes.Black, rigtmargin, 20 + tinggi, kanan)
        e.Graphics.DrawString("Jumlah : ", f10b, Brushes.Black, 120, 30 + tinggi)
        e.Graphics.DrawString(Format(jmltotal, "##,##0"), f10b, Brushes.Black, rigtmargin, 30 + tinggi, kanan)

        e.Graphics.DrawString("Bayar : ", f10b, Brushes.Black, 120, 40 + tinggi)
        e.Graphics.DrawString(Format(bayar, "##,##0"), f10b, Brushes.Black, rigtmargin, 40 + tinggi, kanan)
        e.Graphics.DrawString("Kembalian : ", f10b, Brushes.Black, 120, 50 + tinggi)
        e.Graphics.DrawString(txtkembali.Text, f10b, Brushes.Black, rigtmargin, 50 + tinggi, kanan)

        e.Graphics.DrawString("Mohon periksa kembalian dan barang yang telah", f10, Brushes.Black, 0, 70 + tinggi)
        e.Graphics.DrawString("dibeli tidak bisa dikembalikan", f10, Brushes.Black, 0, 80 + tinggi)
        e.Graphics.DrawString("SEMOGA LEKAS SEMBUH", f10, Brushes.Black, 0, 90 + tinggi)
        e.Graphics.DrawString("~ 0 ~", f10, Brushes.Black, centermargin, 110 + tinggi)
    End Sub

    Private Sub PD_BeginPrint(sender As Object, e As PrintEventArgs) Handles PD.BeginPrint
        Dim pagesetup As New PageSettings
        Dim namaprinter = cekprinter()
        If (namaprinter = "EPSON TM-U220 Receipt") Then
            pagesetup.PaperSize = New PaperSize("Custom", 240, panjang)
        Else
            pagesetup.PaperSize = New PaperSize("Custom", 280, panjang)
        End If
        PD.DefaultPageSettings = pagesetup
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub DataGridView1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles DataGridView1.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            SendKeys.Send("{TAB}")
            e.Handled = True
        End If
    End Sub
    Function cekstok(kode, inqty)
        Dim xkdbarang, xnamabarang As String
        Dim xharga, xqty, jumlah, qty, total As Int32
        Dim url = urlprefix + "barang/" + kode
        Dim jsonObject = getData(url)
        Dim isdata = jsonObject.SelectToken("data")

        If (isdata.Count > 0) Then
            xkdbarang = jsonObject.SelectToken("data")("kdbarang").ToString
            xnamabarang = jsonObject.SelectToken("data")("namabarang").ToString
            xqty = jsonObject.SelectToken("data")("stok").ToString
            If (xqty = 0) Then
                Return False
            ElseIf (Int(xqty) < Int(inqty)) Then
                Return False
            End If
            Return True
        Else
            MsgBox("Data tidak ditemukan", vbOK, "Informasi")
            txtkdbarang.Text = ""
            txtqty.Text = "1"
            txtkdbarang.Select()
        End If
    End Function
    Sub cellenter()
        Try
            Dim selectedrow As Integer = DataGridView1.CurrentCell.RowIndex
            Dim selectedcol As Integer = DataGridView1.CurrentCell.ColumnIndex
            Dim qty, jumlah, harga, total, disk1, disk2, diskperson As Integer

            qty = Int(DataGridView1.Item(3, selectedrow).Value)
            If (cekstok(DataGridView1.Item(0, selectedrow).Value, qty) = True) Then
                harga = Int(DataGridView1.Item(2, selectedrow).Value)
                disk1 = Int(DataGridView1.Item(6, selectedrow).Value)
                disk2 = Int(DataGridView1.Item(7, selectedrow).Value)
                If (disk1 > 0) Then
                    diskperson = (harga * qty) * disk1 / 100
                    DataGridView1.Item(7, selectedrow).Value = diskperson
                    disk2 = diskperson
                End If
                jumlah = (harga * qty) - disk2
                total = jumlah
                DataGridView1.Item(5, selectedrow).Value = (harga * qty)
                DataGridView1.Item(8, selectedrow).Value = total
                hitung()
            Else
                MsgBox("cek stok")
                qty = 1
                DataGridView1.Item(3, selectedrow).Value = 1
                harga = Int(DataGridView1.Item(2, selectedrow).Value)
                disk1 = Int(DataGridView1.Item(6, selectedrow).Value)
                disk2 = Int(DataGridView1.Item(7, selectedrow).Value)
                If (disk1 > 0) Then
                    diskperson = (harga * qty) * disk1 / 100
                    DataGridView1.Item(7, selectedrow).Value = diskperson
                    disk2 = diskperson
                End If
                jumlah = (harga * qty) - disk2
                total = jumlah
                DataGridView1.Item(5, selectedrow).Value = (harga * qty)
                DataGridView1.Item(8, selectedrow).Value = total
                hitung()


            End If


        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function SendJsonToApi(apiUrl As String, jsonData As String, ByRef responseContent As String) As Boolean

        Try

            Using client As New HttpClient()

                client.Timeout = TimeSpan.FromSeconds(30)

                Dim content As New StringContent(jsonData, Encoding.UTF8, "application/json")

                Dim response = client.PostAsync(apiUrl, content).Result


                responseContent = response.Content.ReadAsStringAsync().Result

                If responseContent = "" Then
                    MessageBox.Show("Response API kosong")
                    Return False
                End If

                Dim json = JObject.Parse(responseContent)

                Dim status As String = ""

                If json("status") IsNot Nothing Then
                    status = json("status").ToString()
                End If

                If status = "success" Then

                    If json("id_penjualan") IsNot Nothing Then
                        txtnonota.Text = json("id_penjualan").ToString()
                    End If

                    Return True

                ElseIf status = "stok_tidak_cukup" Then

                    Dim pesan As String = "Stok tidak cukup :" & vbCrLf

                    If json("items") IsNot Nothing Then
                        For Each item In json("items")

                            pesan &= "Barang ID " & item("kdbarang").ToString() &
                             " stok tersedia " & item("stok").ToString() &
                             " diminta " & item("diminta").ToString() & vbCrLf

                        Next
                    End If

                    MessageBox.Show(pesan, "Stok Tidak Cukup")

                    Return False

                Else

                    Dim message As String = "Unknown error"

                    If json("message") IsNot Nothing Then
                        message = json("message").ToString()
                    End If

                    MessageBox.Show("Error API : " & message)

                    Return False

                End If

            End Using

        Catch ex As Exception

            responseContent = ex.Message
            MessageBox.Show("API Error : " & ex.Message)

            Return False

        End Try

    End Function
    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click

        Dim modebayar As String
        btnsimpan.Enabled = False
        modebayar = "Cash"
        If ComboBox1.SelectedIndex = 0 Then
            modebayar = "Cash"
        ElseIf ComboBox1.SelectedIndex = 1 Then
            modebayar = "Transfer"
        ElseIf ComboBox1.SelectedIndex = 2 Then
            modebayar = "QRIS"
        ElseIf ComboBox1.SelectedIndex = 3 Then
            modebayar = "Debit Card (EDC)"
        End If

        btnsimpan.Enabled = False


        ' Mengumpulkan data untuk Items dari DataGridView1
        Dim items As New List(Of Dictionary(Of String, String))
        Dim jmldata As Integer = DataGridView1.Rows.Count

        For i As Integer = 0 To jmldata - 1
            Dim item As New Dictionary(Of String, String) From {
                    {"kdbarang", DataGridView1.Item(0, i).Value},
                    {"qty", DataGridView1.Item(3, i).Value},
                    {"harga", DataGridView1.Item(2, i).Value},
                    {"diskonpersen", DataGridView1.Item(6, i).Value},
                    {"diskon", DataGridView1.Item(7, i).Value},
                    {"jumlah", DataGridView1.Item(8, i).Value},
                    {"idlokasi", "TOKO"}
                }
            items.Add(item)
        Next

        ' Membuat dictionary utama untuk JSON
        Dim datapenjualan As New Dictionary(Of String, Object) From {
                    {"idcustomer", txtkdcustomer.Text},
                    {"total", jmltotal},
                    {"email", txtkasir.Text},
                    {"modebayar", modebayar},
                    {"tgltrans", tgltransaksi.Value},
                    {"tipepenjualan", combotipepenjualan.Text},
                    {"Items", items}
            }

        ' Serialize ke JSON string
        Dim jsonString As String = JsonConvert.SerializeObject(datapenjualan, Formatting.Indented)

        ' Kirim ke API
        Dim apiUrl As String = urlprefix + "penjualan/store" ' Ganti dengan URL API Anda
        Dim responseContent As String = ""
        'Console.WriteLine(jsonString)
        Dim isSuccess As Boolean = SendJsonToApi(apiUrl, jsonString, responseContent)

        If isSuccess Then
            MsgBox("Simpan Sukses")
            ' Dim lastid As Integer = respons("data")("lastid")
            'txtnonota.Text = lastid

            ' API sukses
            If kategori.Text = "khusus" Then
                cetakrdlc()
            Else
                PD.Print()
            End If


            txtbayar.Enabled = False
            btncetak.Enabled = True
            btnclear.Select()
        Else

            ' API gagal
            MsgBox($"Gagal simpan. Respon: {responseContent}")
            txtbayar.Enabled = True
            txtbayar.Select()
        End If


    End Sub

    Private Sub txtbayar_TextChanged(sender As Object, e As EventArgs) Handles txtbayar.TextChanged

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FormCustomer.Close()
        FormCustomer.caller.Text = "penjualan"
        FormCustomer.ShowDialog()
    End Sub

    Private Sub btnpending_Click(sender As Object, e As EventArgs) Handles btnpending.Click
        Dim modebayar As String
        'If CheckBox1.Checked = True Then
        '    modebayar = "NON TUNAI"
        'Else
        '    modebayar = "TUNAI"
        'End If
        modebayar = "Cash"
        If ComboBox1.SelectedIndex = 0 Then
            modebayar = "Cash"
        ElseIf ComboBox1.SelectedIndex = 1 Then
            modebayar = "Transfer"
        ElseIf ComboBox1.SelectedIndex = 2 Then
            modebayar = "QRIS"
        ElseIf ComboBox1.SelectedIndex = 3 Then
            modebayar = "Debit Card (EDC)"
        End If

        Dim parameters = New Specialized.NameValueCollection

        parameters.Add("idcustomer", txtkdcustomer.Text)
        parameters.Add("total", jmltotal)
        parameters.Add("email", txtkasir.Text)
        parameters.Add("modebayar", modebayar)
        parameters.Add("tgltrans", tgltransaksi.Value)


        Dim respons = postData(urlprefix + "penjualan/storepending", "POST", parameters)
        Dim state = respons.SelectToken("status").ToString
        If state = "success" Then
            Dim lastid As Integer = respons("data")("lastid")
            txtnonota.Text = lastid
            'Dim parameteritems = New Specialized.NameValueCollection
            Dim jmldata As Integer = DataGridView1.Rows.Count
            For i As Integer = 0 To jmldata - 1
                Dim parameteritems = New Specialized.NameValueCollection
                parameteritems.Add("idpenjualan", lastid)
                parameteritems.Add("kdbarang", DataGridView1.Item(0, i).Value)
                parameteritems.Add("qty", DataGridView1.Item(3, i).Value)
                parameteritems.Add("harga", DataGridView1.Item(2, i).Value)
                parameteritems.Add("diskonpersen", DataGridView1.Item(6, i).Value)
                parameteritems.Add("diskon", DataGridView1.Item(7, i).Value)
                parameteritems.Add("jumlah", DataGridView1.Item(8, i).Value)
                parameteritems.Add("idlokasi", "TOKO")

                respons = postData(urlprefix + "penjualan/storependingitem", "POST", parameteritems)
            Next
            Call bersih()
            MsgBox("Pending Data Sukses")

        Else
            MsgBox("ada kesahalan data")
        End If

    End Sub

    Private Sub btnambilpending_Click(sender As Object, e As EventArgs) Handles btnambilpending.Click
        FormPending.Close()
        FormPending.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

    End Sub

    Private Sub DataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        Call cellenter()
    End Sub

    Private Sub DataGridView1_Layout(sender As Object, e As LayoutEventArgs) Handles DataGridView1.Layout

    End Sub

    Private Sub FormPenjualan_LocationChanged(sender As Object, e As EventArgs) Handles Me.LocationChanged

    End Sub

    Function cekprinter()
        Dim settings As PrinterSettings = New PrinterSettings()
        Dim paijo = settings.PrinterName
        Return paijo
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub
End Class