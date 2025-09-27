Imports System.Data.SqlClient
Public Class Form1
    Private connectionString As String = "Data Source=LAPTOP-G9B713U9\SQLEXPRESS;Initial Catalog=QLThuoc;Integrated Security=True;"
    Dim connection As New SqlConnection(connectionString)
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With LsvThongTin
            LsvThongTin.View = View.Details
            LsvThongTin.FullRowSelect = True
            LsvThongTin.GridLines = True
            LsvThongTin.Columns.Clear()
            LsvThongTin.Columns.Add("Mã Thuốc", 100)
            LsvThongTin.Columns.Add("Tên Thuốc", 150)
            LsvThongTin.Columns.Add("Đơn Giá", 100)
            LsvThongTin.Columns.Add("Hạn Sử Dụng", 120)
            LsvThongTin.Columns.Add("Số Lượng", 80)
            LsvThongTin.Columns.Add("Tổng Tiền", 100)
            LsvThongTin.Columns.Add("Ngày Bán", 100)
        End With
        ' Gọi hàm hiển thị dữ liệu
        HienThiThuoc()
    End Sub
    Private Sub HienThiThuoc()
        LsvThongTin.Items.Clear()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Using cmd As New SqlCommand("SELECT * FROM HOADON", connection)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim item As New ListViewItem(reader("MaThuoc").ToString())
                            item.SubItems.Add(reader("TenThuoc").ToString())
                            item.SubItems.Add(reader("DonGia").ToString())
                            item.SubItems.Add(reader("HanSuDung").ToString())
                            item.SubItems.Add(reader("SoLuong").ToString())
                            item.SubItems.Add(reader("TongTien").ToString())
                            item.SubItems.Add(Convert.ToDateTime(reader("Ngay")).ToString("dd/MM/yyyy"))
                            LsvThongTin.Items.Add(item)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click


        ' Kiểm tra dữ liệu
        If txtMaThuoc.Text = "" Or txtTenThuoc.Text = "" Or txtDonGia.Text = "" Or txtSoLuong.Text = "" Or txtHanSD.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!")
            Exit Sub
        End If

        If Not IsNumeric(txtDonGia.Text) Or Not IsNumeric(txtSoLuong.Text) Then
            MessageBox.Show("Đơn giá và số lượng phải là số!")
            Exit Sub
        End If

        If Val(txtDonGia.Text) <= 0 Or Val(txtSoLuong.Text) <= 0 Then
            MessageBox.Show("Đơn giá và số lượng phải lớn hơn 0!")
            Exit Sub
        End If

        Dim tongTien As Double = Val(txtDonGia.Text) * Val(txtSoLuong.Text)
        txtTongTien.Text = tongTien.ToString("C0")

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Using cmd As New SqlCommand("INSERT INTO HOADON VALUES (@Ma, @Ten, @DonGia, @HSD, @SoLuong, @TongTien, @Ngay)", connection)
                    cmd.Parameters.AddWithValue("@Ma", txtMaThuoc.Text)
                    cmd.Parameters.AddWithValue("@Ten", txtTenThuoc.Text)
                    cmd.Parameters.AddWithValue("@DonGia", Val(txtDonGia.Text))
                    cmd.Parameters.AddWithValue("@HSD", txtHanSD.Text)
                    cmd.Parameters.AddWithValue("@SoLuong", Val(txtSoLuong.Text))
                    cmd.Parameters.AddWithValue("@TongTien", tongTien)
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgay.Value.Date)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm thuốc thành công!")
            HienThiThuoc()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub


    Private Function CreateCommand(query As String) As SqlCommand
        ' Tạo lệnh SQL mới
        Dim cmd As New SqlCommand(query, connection)

        ' Thêm các tham số vào lệnh SQL
        cmd.Parameters.AddWithValue("@Ma", txtMaThuoc.Text)
        cmd.Parameters.AddWithValue("@Ten", txtTenThuoc.Text)
        cmd.Parameters.AddWithValue("@DonGia", Val(txtDonGia.Text))
        cmd.Parameters.AddWithValue("@HSD", txtHanSD.Text)
        cmd.Parameters.AddWithValue("@SoLuong", Val(txtSoLuong.Text))
        cmd.Parameters.AddWithValue("@TongTien", Val(txtDonGia.Text) * Val(txtSoLuong.Text))
        cmd.Parameters.AddWithValue("@Ngay", dtpNgay.Value.Date)
        Return cmd
    End Function
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        ' Kiểm tra đơn giá và số lượng
        If Val(txtDonGia.Text) <= 0 Or Val(txtSoLuong.Text) <= 0 Then
            MessageBox.Show("Đơn giá và số lượng phải lớn hơn 0!")
            Exit Sub
        End If

        ' Tính tổng tiền
        Dim tongTien As Double = Val(txtDonGia.Text) * Val(txtSoLuong.Text)
        txtTongTien.Text = tongTien.ToString("C0")


        Try
            connection.Open()
            ' Sử dụng CreateCommand
            Dim cmd As SqlCommand = CreateCommand("UPDATE HOADON SET TenThuoc=@Ten, DonGia=@DonGia, HanSuDung=@HSD, SoLuong=@SoLuong, TongTien=@TongTien, Ngay=@Ngay WHERE MaThuoc=@Ma")
            cmd.ExecuteNonQuery()
            MessageBox.Show("Sửa thuốc thành công!")
            HienThiThuoc()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            connection.Close()
        End Try

    End Sub

    Private Sub BtnXoa_Click(sender As Object, e As EventArgs) Handles BtnXoa.Click
        If MessageBox.Show("Bạn có chắc chắn muốn xóa thuốc này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        Try
            connection.Open()
            Dim cmd As New SqlCommand("DELETE FROM HOADON WHERE MaThuoc=@Ma", connection)
            cmd.Parameters.AddWithValue("@Ma", txtMaThuoc.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Xóa thuốc thành công!")
            HienThiThuoc()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            connection.Close()
        End Try

    End Sub

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        If txtMaThuoc.Text = "" Then
            MessageBox.Show("Vui lòng nhập mã thuốc để tìm kiếm!")
            Exit Sub
        End If

        LsvThongTin.Items.Clear()
        Try
            connection.Open()
            Dim cmd As New SqlCommand("SELECT * FROM HOADON WHERE MaThuoc=@Ma", connection)
            cmd.Parameters.AddWithValue("@Ma", txtMaThuoc.Text)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim item As New ListViewItem(reader("MaThuoc").ToString())
                item.SubItems.Add(reader("TenThuoc").ToString())
                item.SubItems.Add(reader("DonGia").ToString())
                item.SubItems.Add(reader("HanSuDung").ToString())
                item.SubItems.Add(reader("SoLuong").ToString())
                item.SubItems.Add(reader("TongTien").ToString())
                item.SubItems.Add(Convert.ToDateTime(reader("Ngay")).ToString("dd/MM/yyyy"))
                LsvThongTin.Items.Add(item)
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        txtMaThuoc.Clear()
        txtTenThuoc.Clear()
        txtDonGia.Clear()
        txtSoLuong.Clear()
        txtTongTien.Clear()
        txtHanSD.Clear()
        dtpNgay.Value = DateTime.Now

    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LsvThongTin.SelectedIndexChanged
        If LsvThongTin.SelectedItems.Count > 0 Then
            Dim item As ListViewItem = LsvThongTin.SelectedItems(0)
            txtMaThuoc.Text = item.SubItems(0).Text
            txtTenThuoc.Text = item.SubItems(1).Text
            txtDonGia.Text = item.SubItems(2).Text
            txtHanSD.Text = item.SubItems(3).Text
            txtSoLuong.Text = item.SubItems(4).Text
            txtTongTien.Text = item.SubItems(5).Text
            dtpNgay.Value = Convert.ToDateTime(item.SubItems(6).Text)
        End If
    End Sub
    Private Sub txtDonGia_TextChanged(sender As Object, e As EventArgs) Handles txtDonGia.TextChanged
        TinhTongTien()
    End Sub

    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged
        TinhTongTien()
    End Sub

    Private Sub TinhTongTien()
        ' Kiểm tra nếu giá trị trong txtDonGia và txtSoLuong là hợp lệ
        If IsNumeric(txtDonGia.Text) And IsNumeric(txtSoLuong.Text) Then
            Dim donGia As Double = Convert.ToDouble(txtDonGia.Text)
            Dim soLuong As Integer = Convert.ToInt32(txtSoLuong.Text)
            Dim tongTien As Double = donGia * soLuong
            txtTongTien.Text = tongTien.ToString("C0") ' Định dạng tiền tệ
        Else
            txtTongTien.Clear()
        End If
    End Sub

    Private Sub BtnHoaDon_Click(sender As Object, e As EventArgs) Handles BtnHoaDon.Click
        Dim form2 As New Form2() ' Khởi tạo Form2
        form2.ShowDialog()
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub
End Class
