Imports System.Data.SqlClient

Module Connection

    Public sqlconn As New SqlConnection
    Public cmd As New SqlCommand
    Public query As String
    Public dr As SqlDataReader

    Sub connect()
        Try
            If sqlconn.State = ConnectionState.Open Then sqlconn.Close()
            sqlconn.ConnectionString = "Data Source=LAPTOP-BTPMFN1N\SQLEXPRESS; Database=S5B2_DA_COOLPALS; Trusted_Connection=True; MultipleActiveResultSets=True;"
            sqlconn.Open()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

End Module
