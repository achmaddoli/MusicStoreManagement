Imports System.Data.Odbc

Public Class DataPelanggan
    Dim Da As OdbcDataAdapter
    Dim Ds As DataSet
    Dim Rd As OdbcDataReader
    Dim Dt As DataTable

    Sub awal()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
    End Sub
    Sub simpan()
        koneksi()
        Dim sql As String = "insert into tbpelanggan values('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & TextBox5.Text & "','" & TextBox6.Text & "')"
        cmd = New OdbcCommand(sql, conn)
        cmd.ExecuteNonQuery()
        Try
            MsgBox("Berhasil Memasukkan Data!", vbInformation, "Sucsess")
        Catch ex As Exception
            MsgBox("Gagal Memasukkan Data!", vbInformation, "Error")
        End Try
    End Sub
    Sub tampilkan()
        DataGridView1.Rows.Clear()
        Try
            koneksi()
            Da = New OdbcDataAdapter("select * from tbpelanggan order by id_pelanggan asc", conn)
            Dt = New DataTable
            Da.Fill(Dt)
            For Each row In Dt.Rows
                DataGridView1.Rows.Add(row(0), row(1), row(2), row(3), row(4), row(5))
            Next
            Dt.Rows.Clear()
        Catch ex As Exception
            MsgBox("Data Gagal Ditampilkan", vbInformation, "Error")
        End Try
    End Sub

    Sub update()
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Or TextBox6.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim EditData As String = "Update tbpelanggan Set id_pelanggan='" & TextBox1.Text & "', nama_pelanggan='" & TextBox2.Text & "', alamat='" & TextBox3.Text & "', nomor_telepon = '" & TextBox4.Text & "' , email = '" & TextBox5.Text & "', Komentar_pelanggan = '" & TextBox6.Text & "' where id_pelanggan='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(EditData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diedit")
            Call awal()
        End If

    End Sub

    Sub hapus()
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or TextBox5.Text = "" Or TextBox6.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim HapusData As String = "Delete from tbpelanggan where id_pelanggan='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(HapusData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Hapus Data Berhasil")
            Call awal()
        End If

    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        simpan()
        Me.Hide()
        Me.Show()
        tampilkan()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Barang.Show()

    End Sub

    Private Sub DataPelanggan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tampilkan()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        hapus()
        Me.Hide()
        Me.Show()
        tampilkan()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        update()
        Me.Hide()
        Me.Show()
        tampilkan()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Hide()
        Transaksi.Show()

    End Sub


    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then

            Call koneksi()
            cmd = New OdbcCommand("Select * from tbpelanggan where id_pelanggan ='" & TextBox1.Text & "'", conn)
            Rd = cmd.ExecuteReader
            Rd.Read()


            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("nama_pelanggan")
                TextBox3.Text = Rd.Item("alamat")
                TextBox4.Text = Rd.Item("nomor_telepon")
                TextBox5.Text = Rd.Item("email")
                TextBox6.Text = Rd.Item("Komentar_pelanggan")
            Else
                MsgBox("Data Tidak Ada")
            End If
        End If
    End Sub
End Class