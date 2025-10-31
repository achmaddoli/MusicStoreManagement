Imports System.Data.Common
Imports System.Data.Odbc

Public Class Login
    Sub terbuka()
        MusikCD.LoginToolStripMenuItem.Enabled = False
        MusikCD.LogoutToolStripMenuItem.Enabled = True
        MusikCD.DataBarangToolStripMenuItem.Enabled = True
        MusikCD.DataPelangganToolStripMenuItem.Enabled = True
        MusikCD.TransaksiToolStripMenuItem.Enabled = True
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.PasswordChar = "*"
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Then
            MsgBox("Username dan/atau Password harus diisi !", vbCritical, "Error")
        Else
            Call koneksi()
            cmd = New OdbcCommand("Select * From user where username = '" & TextBox1.Text & "' and password = '" & TextBox2.Text & "'", conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                'If TextBox1.Text = "aa" And TextBox2.Text = "bb" Then
                MsgBox("Selamat, login anda berhasil", vbInformation, "Success")
                Me.Close()
                Call terbuka()
                TextBox1.Text = ""
                TextBox2.Text = ""
            Else
                MsgBox("Username dan/atau Password yang dimasukkan salah, Silahkan ulangi lagi !", vbCritical, "Error")
                TextBox1.Text = ""
                TextBox2.Text = ""
            End If
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.Click
        If CheckBox1.Checked = True Then
            TextBox2.PasswordChar = ""
        Else
            TextBox2.PasswordChar = "*"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class