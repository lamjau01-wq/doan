Imports System.Data.SqlClient
Public Class Form4
    Dim conn As SqlConnection
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection("Data Source=LAPTOP-G9B713U9\SQLEXPRESS;Initial Catalog=QLThuoc;Integrated Security=True;")
        conn.Open()
        If conn.State = ConnectionState.Open Then
            MsgBox(" Kết nối thành công ")
        Else
            MsgBox("Lỗi kết nối !")
        End If
        conn.Close()
    End Sub

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        Dim da As New SqlDataAdapter("select * from DKTaiKhoan where TaiKhoan='" & txtUser.Text & "' AND MatKhau='" & txtPass.Text & "'", conn)
        Dim dt As New DataTable
        conn.Open()
        da.Fill(dt)
        If dt.Rows.Count > 0 Then
            MsgBox(" Đăng nhập thành công ")
            Form1.Show()
            Me.Hide()
        Else
            MsgBox("Lỗi User or Pass ")
        End If
    End Sub

    Private Sub btnTaoTK_Click(sender As Object, e As EventArgs) Handles btnTaoTK.Click
        Dim Form4 As New Form5()
        Form4.ShowDialog()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub
End Class