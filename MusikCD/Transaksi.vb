Imports System.Data.Odbc
Imports System.Drawing.Printing
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Transaksi
    Dim Da As OdbcDataAdapter
    Dim Ds As DataSet
    Dim Rd As OdbcDataReader
    Dim Dt As DataTable

    Sub awal()
        TextBox1.Text = ""
        ComboBox1.Text = ""
        ComboBox2.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
    End Sub

    Sub simpan()
        If TextBox1.Text = "" Or TextBox2.Text = "" Or ComboBox2.Text = "" Or ComboBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Or TextBox6.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim input As String = "insert into tbtransaksi values('" & TextBox1.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "','" & ComboBox2.Text & "','" & ComboBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & TextBox5.Text & "','" & TextBox6.Text & "')"
            cmd = New OdbcCommand(input, conn)
            cmd.ExecuteNonQuery()
            Try
                MsgBox("Berhasil Memasukkan Data!", vbInformation, "Sucsess")
            Catch ex As Exception
                MsgBox("Gagal Memasukkan Data!", vbInformation, "Error")
            End Try
        End If
        Call awal()

    End Sub
    Sub update()
        If TextBox1.Text = "" Or TextBox2.Text = "" Or ComboBox2.Text = "" Or ComboBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Or TextBox6.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim EditData As String = "UPDATE tbtransaksi SET kode_transaksi='" & TextBox1.Text & "', tanggal='" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "', id_pelanggan='" & ComboBox2.Text & "', id_barang='" & ComboBox1.Text & "', nama_pelanggan='" & TextBox2.Text & "', nama_barang='" & TextBox3.Text & "', harga_barang='" & TextBox5.Text & "', jumlah='" & TextBox4.Text & "', total='" & TextBox6.Text & "' WHERE kode_transaksi='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(EditData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diedit")
            Call awal()
        End If
    End Sub
    Sub hapus()
        If TextBox1.Text = "" Or TextBox2.Text = "" Or ComboBox2.Text = "" Or ComboBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim HapusData As String = "Delete from tbtransaksi where kode_transaksi='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(HapusData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Hapus Data Berhasil")
            Call awal()
        End If

    End Sub
    Sub tampilkan()
        DataGridView1.Rows.Clear()
        Try
            koneksi()
            Da = New OdbcDataAdapter("select * from tbtransaksi order by kode_transaksi asc", conn)
            Dt = New DataTable
            Da.Fill(Dt)
            For Each row In Dt.Rows
                DataGridView1.Rows.Add(row(0), row(1), row(2), row(3), row(4), row(5), row(6), row(7), row(8))
            Next
            Dt.Rows.Clear()
        Catch ex As Exception
            MsgBox("Data Gagal Ditampilkan", vbInformation, "Error")
        End Try
    End Sub


    Private Sub Transaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        awal()
        tampilkan()

    End Sub

    Private Sub Transaksi_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Dim RD2 As OdbcDataReader

        Call awal()
        Dim aksi2 As String = String.Empty
        Dim aksi3 As String = String.Empty
        aksi2 = "SELECT * FROM tbbarang"

        Dim comDB As New OdbcCommand(aksi2, conn)
        RD2 = comDB.ExecuteReader
        If RD2.HasRows = True Then
            ComboBox1.Items.Clear()
            While RD2.Read()
                ComboBox1.Items.Add(RD2("id_barang"))
            End While
        End If
        RD2.Close()

        aksi3 = "Select * from tbpelanggan"
        Dim comDB2 As New OdbcCommand(aksi3, conn)
        RD2 = comDB2.ExecuteReader
        If RD2.HasRows = True Then
            ComboBox2.Items.Clear()
            While RD2.Read()
                ComboBox2.Items.Add(RD2("id_pelanggan"))
            End While
        End If
        RD2.Close()

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim RD As OdbcDataReader
        Dim aksi1 As String = String.Empty


        aksi1 = "select * from tbbarang where id_barang = '" & ComboBox1.SelectedItem & "'"

        Dim comDB As New OdbcCommand(aksi1, conn)
        RD = comDB.ExecuteReader
        If RD.Read Then
            TextBox3.Text = RD.Item("nama_barang")
            TextBox4.Text = RD.Item("harga_barang")
            Call tampilkan()

        End If



    End Sub


    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Dim RD As OdbcDataReader
        Dim aksi1 As String = String.Empty
        aksi1 = "select * from tbpelanggan where id_pelanggan = '" & ComboBox2.SelectedItem & "'"

        Dim comDB As New OdbcCommand(aksi1, conn)
        RD = comDB.ExecuteReader
        If RD.Read Then
            TextBox2.Text = RD.Item("nama_pelanggan")
            Call tampilkan()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        TextBox6.Text = Val(TextBox5.Text) * Val(TextBox4.Text)
    End Sub


    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            TextBox1.Enabled = False
            TextBox2.Enabled = False
            TextBox3.Enabled = False
            TextBox4.Enabled = False
            TextBox6.Enabled = False
            Call koneksi()
            cmd = New OdbcCommand("Select * from tbtransaksi where kode_transaksi ='" & TextBox1.Text & "'", conn)
            Rd = cmd.ExecuteReader
            Rd.Read()


            If Rd.HasRows Then
                DateTimePicker1.Value = Rd.Item("tanggal")
                ComboBox2.Text = Rd.Item("id_pelanggan")
                ComboBox1.Text = Rd.Item("id_barang")
                TextBox2.Text = Rd.Item("nama_pelanggan")
                TextBox3.Text = Rd.Item("nama_barang")
                TextBox4.Text = Rd.Item("jumlah")
                TextBox5.Text = Rd.Item("harga_barang")
                TextBox6.Text = Rd.Item("total")
            Else
                MsgBox("Data Tidak Ada")
            End If
        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        simpan()
        Me.Hide()
        Me.Show()
        tampilkan()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        update()
        Me.Hide()
        Me.Show()
        tampilkan()
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox6.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        hapus()
        Hide()
        Show()
        tampilkan()
        TextBox1.Enabled = True
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        TextBox6.Enabled = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
        DataPelanggan.Show()


    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        PrintPreviewDialog1.ShowDialog()

        ' Show Print Dialog
        Dim printDialog As New PrintDialog
        printDialog.Document = PrintDocument1

        If printDialog.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' Mencetak isi DataGridView
        Dim format As New StringFormat
        format.Alignment = StringAlignment.Center

        ' Judul utama
        e.Graphics.DrawString("Laporan Transaksi Toko Alat Musik", New Font("Century Gothic", 20, FontStyle.Bold),
                      Brushes.Black, New Point(e.MarginBounds.Left + (e.MarginBounds.Width / 2), 20), format)

        ' Kalimat pertama di bawah judul utama
        e.Graphics.DrawString("Jln. Srijaya Negara", New Font("Century Gothic", 15, FontStyle.Bold),
                      Brushes.Black, New Point(e.MarginBounds.Left + (e.MarginBounds.Width / 2), 50), format)

        ' Kalimat kedua di bawah kalimat pertama
        e.Graphics.DrawString("Palembang, Sumatera Selatan", New Font("Century Gothic", 15, FontStyle.Bold),
                      Brushes.Black, New Point(e.MarginBounds.Left + (e.MarginBounds.Width / 2), 70), format)

        ' Mengatur format untuk isi tabel
        Dim fmt As StringFormat = New StringFormat(StringFormatFlags.LineLimit)
        fmt.LineAlignment = StringAlignment.Center
        fmt.Trimming = StringTrimming.EllipsisCharacter
        fmt.Alignment = StringAlignment.Center

        Dim y As Integer = 120
        Dim x As Integer
        Dim h As Integer = 0
        Dim rc As Rectangle

        ' Calculate total width of DataGridView
        Dim totalWidth As Integer = 0
        For Each column As DataGridViewColumn In DataGridView1.Columns
            If column.Visible Then
                totalWidth += column.Width
            End If
        Next

        ' Scale down the total width to 60%
        totalWidth = CInt(totalWidth * 0.6)

        ' Calculate starting X position to center DataGridView
        x = e.MarginBounds.Left + (e.MarginBounds.Width - totalWidth) / 2

        ' Draw header row (judul kolom)
        Dim headerX As Integer = x
        For Each column As DataGridViewColumn In DataGridView1.Columns
            If column.Visible Then
                Dim cellWidth As Integer = CInt(column.Width * 0.6) ' Scale down the cell width to 60%
                rc = New Rectangle(headerX, y, cellWidth, DataGridView1.ColumnHeadersHeight)
                e.Graphics.FillRectangle(Brushes.LightGray, rc)
                e.Graphics.DrawRectangle(Pens.Black, rc)
                e.Graphics.DrawString(column.HeaderText, DataGridView1.Font, Brushes.Black, rc, fmt)
                headerX += rc.Width
                h = Math.Max(h, rc.Height)
            End If
        Next
        y += h

        ' Draw data rows
        For displayRow As Integer = 0 To DataGridView1.RowCount - 1
            Dim row As DataGridViewRow = DataGridView1.Rows(displayRow)

            ' Skip empty rows
            If Not row.IsNewRow AndAlso Not row.Cells.Cast(Of DataGridViewCell).All(Function(c) String.IsNullOrEmpty(c.FormattedValue?.ToString())) Then
                Dim rowX As Integer = x
                h = 0

                For Each cell As DataGridViewCell In row.Cells
                    If cell.Visible Then
                        Dim cellWidth As Integer = CInt(cell.Size.Width * 0.6) ' Scale down the cell width to 60%
                        rc = New Rectangle(rowX, y, cellWidth, cell.Size.Height)
                        e.Graphics.DrawRectangle(Pens.Black, rc)
                        fmt.Alignment = If(DataGridView1.Columns(cell.ColumnIndex).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight, StringAlignment.Far, StringAlignment.Near)
                        e.Graphics.DrawString(cell.FormattedValue.ToString(), DataGridView1.Font, Brushes.Black, rc, fmt)

                        rowX += rc.Width
                        h = Math.Max(h, rc.Height)
                    End If
                Next
                y += h
            End If
        Next

        ' Check if more pages are to be printed
        If y + 50 < e.MarginBounds.Bottom Then
            e.HasMorePages = False
        Else
            e.HasMorePages = True
        End If


    End Sub

End Class