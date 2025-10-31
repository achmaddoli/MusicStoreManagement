Imports System.Data.Odbc
Module Module1
    Public conn As OdbcConnection
    Public cmd As OdbcCommand
    Public Da As OdbcDataReader
    Public Da2 As OdbcDataReader
    Public Ds As DataSet
    Public Ds2 As DataSet
    Public Rd As OdbcDataReader
    Public Dt As DataTable

    Public MyDB As String

    Public Sub koneksi()
        MyDB = "Driver={MySQL ODBC 8.4 ANSI Driver};Database=db_musik;Server=localhost;uid=root"
        conn = New OdbcConnection(MyDB)
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub
End Module
