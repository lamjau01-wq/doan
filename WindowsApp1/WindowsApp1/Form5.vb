Imports System.Data.SqlClient
Public Class Form5
    Private Sub btnDangKy_Click(sender As Object, e As EventArgs) Handles btnDangKy.Click
        Dim username As String = txtUser.Text
        Dim password As String = txtPass.Text

        Dim conn As New SqlConnection("Data Source=DESKTOP-3S2AMSS;Initial Catalog=QuanLyDiDong;Integrated Security=True;")
        Try
            conn.Open()
            If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.")
                Exit Sub
            End If
            Dim query As String = "INSERT INTO DKTaiKhoan (TaiKhoan, MatKhau) VALUES (@TaiKhoan, @MatKhau)"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@TaiKhoan", username)
                cmd.Parameters.AddWithValue("@MatKhau", password)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Tạo tài khoản thành công!")

            ' Gọi form đăng nhập
            Dim FormLogin As New Form4()
            FormLogin.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
End Class