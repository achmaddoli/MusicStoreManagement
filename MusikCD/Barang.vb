Imports System.Data.Odbc

Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Barang
    Dim Da As OdbcDataAdapter
    Dim Ds As DataSet
    Dim Rd As OdbcDataReader
    Dim Dt As DataTable
    Sub awal()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""

    End Sub
    Sub tampilkan()
        DataGridView1.Rows.Clear()
        Try
            koneksi()
            Da = New OdbcDataAdapter("select * from tbbarang order by id_barang asc", conn)
            Dt = New DataTable
            Da.Fill(Dt)
            For Each row In Dt.Rows
                DataGridView1.Rows.Add(row(0), row(1), row(2), row(3))
            Next
            Dt.Rows.Clear()
        Catch ex As Exception
            MsgBox("Data Gagal Ditampilkan", vbInformation, "Error")
        End Try
        TextBox1.Enabled = True
    End Sub
    Sub simpan()
        koneksi()
        Dim sql As String = "insert into tbbarang values('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "')"
        cmd = New OdbcCommand(sql, conn)
        cmd.ExecuteNonQuery()
        Try
            MsgBox("Berhasil Memasukkan Data!", vbInformation, "Sucsess")
        Catch ex As Exception
            MsgBox("Gagal Memasukkan Data!", vbInformation, "Error")
        End Try
    End Sub


    Private Sub Barang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        awal()
        tampilkan()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        DataPelanggan.Show()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        simpan()
        Me.Hide()
        Me.Show()
        tampilkan()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim EditData As String = "Update tbbarang Set id_barang='" & TextBox1.Text & "', nama_barang='" & TextBox2.Text & "', stok_barang='" & TextBox3.Text & "', harga_barang = '" & TextBox4.Text & "' where id_barang='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(EditData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Data Berhasil diedit")
            Call awal()
        End If

        Me.Hide()
        Me.Show()
        tampilkan()


    End Sub


    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then

            Call koneksi()
            cmd = New OdbcCommand("Select * from tbbarang where id_barang ='" & TextBox1.Text & "'", conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            TextBox1.Enabled = False
            Button3.Focus()

            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("nama_barang")
                TextBox3.Text = Rd.Item("stok_barang")
                TextBox4.Text = Rd.Item("harga_barang")
            Else
                MsgBox("Data Tidak Ada")
            End If
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
            MsgBox("Data Tidak Boleh Kosong")
        Else
            Call koneksi()
            Dim HapusData As String = "Delete from tbbarang where id_barang='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(HapusData, conn)
            cmd.ExecuteNonQuery()
            MsgBox("Hapus Data Berhasil")
            Call awal()
        End If
        Me.Hide()
        Me.Show()
        tampilkan()
    End Sub
End Class