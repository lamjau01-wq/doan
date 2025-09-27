Imports System.Data.SqlClient
Imports System.Drawing.Printing
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form2
    Dim WithEvents pd As New PrintDocument
    Dim hoaDonText As String = ""
    Dim connectionString As String = "Data Source=LAPTOP-G9B713U9\SQLEXPRESS;Initial Catalog=QLThuoc;Integrated Security=True;"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpNgay.Value = DateTime.Now
        SetupListView()
        LoadHoaDonToListView()
    End Sub

    ' Cài đặt ListView hiển thị hóa đơn
    Private Sub SetupListView()
        With lsvHoaDon
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
            .Columns.Clear()
            .Columns.Add("Mã Thuốc", 80)
            .Columns.Add("Tên Thuốc", 100)
            .Columns.Add("Đơn Giá", 80)
            .Columns.Add("Số Lượng", 80)
            .Columns.Add("Tổng Tiền", 100)
            .Columns.Add("Hạn SD", 80)
            .Columns.Add("Ngày", 90)
        End With
    End Sub

    ' Tải dữ liệu từ CSDL lên ListView
    Private Sub LoadHoaDonToListView()
        lsvHoaDon.Items.Clear()
        Dim query As String = "SELECT * FROM HOADON"

        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim item As New ListViewItem(reader("MaThuoc").ToString())
                        item.SubItems.Add(reader("TenThuoc").ToString())
                        item.SubItems.Add(reader("DonGia").ToString())
                        item.SubItems.Add(reader("SoLuong").ToString())
                        item.SubItems.Add(reader("TongTien").ToString())
                        item.SubItems.Add(reader("HanSuDung").ToString())
                        item.SubItems.Add(Convert.ToDateTime(reader("Ngay")).ToShortDateString())
                        lsvHoaDon.Items.Add(item)
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' Tự tính tổng tiền khi nhập số lượng và đơn giá
    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged, txtDonGia.TextChanged
        Dim soLuong As Integer
        Dim donGia As Decimal

        If Integer.TryParse(txtSoLuong.Text, soLuong) AndAlso Decimal.TryParse(txtDonGia.Text, donGia) Then
            txtTongTien.Text = (soLuong * donGia).ToString("N0")
        Else
            txtTongTien.Clear()
        End If
    End Sub

    ' In hóa đơn
    Private Sub btnInHoaDon_Click(sender As Object, e As EventArgs) Handles btnInHoaDon.Click
        If String.IsNullOrEmpty(hoaDonText) Then
            MessageBox.Show("Chưa có hóa đơn để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim preview As New PrintPreviewDialog
        preview.Document = pd
        preview.ShowDialog()
    End Sub

    ' Sự kiện in
    Private Sub pd_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pd.PrintPage
        e.Graphics.DrawString(hoaDonText, New Font("Arial", 12), Brushes.Black, 100, 100)
    End Sub

    ' Khi chọn 1 dòng trong ListView -> hiển thị dữ liệu ra TextBox + tạo nội dung hóa đơn
    Private Sub lsvHoaDon_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lsvHoaDon.SelectedIndexChanged
        If lsvHoaDon.SelectedItems.Count > 0 Then
            Dim item As ListViewItem = lsvHoaDon.SelectedItems(0)

            ' Gán dữ liệu từ ListView vào các ô nhập
            txtMaThuoc.Text = item.SubItems(0).Text
            txtTenThuoc.Text = item.SubItems(1).Text
            txtDonGia.Text = item.SubItems(2).Text
            txtSoLuong.Text = item.SubItems(3).Text
            txtTongTien.Text = item.SubItems(4).Text
            txtHanSD.Text = item.SubItems(5).Text
            dtpNgay.Value = Convert.ToDateTime(item.SubItems(6).Text)

            ' Tạo nội dung hóa đơn để in
            hoaDonText = ""
            hoaDonText &= "======================================" & vbCrLf
            hoaDonText &= "           HÓA ĐƠN THANH TOÁN         " & vbCrLf
            hoaDonText &= "======================================" & vbCrLf
            hoaDonText &= $" Ngày lập:     {dtpNgay.Value:dd/MM/yyyy}" & vbCrLf
            hoaDonText &= $" Mã thuốc:     {txtMaThuoc.Text}" & vbCrLf
            hoaDonText &= $" Tên thuốc:    {txtTenThuoc.Text}" & vbCrLf
            hoaDonText &= $" Đơn giá:      {txtDonGia.Text} VNĐ" & vbCrLf
            hoaDonText &= $" Số lượng:     {txtSoLuong.Text}" & vbCrLf
            hoaDonText &= $" Tổng tiền:    {txtTongTien.Text} VNĐ" & vbCrLf
            hoaDonText &= $" Hạn sử dụng:  {txtHanSD.Text}" & vbCrLf
            hoaDonText &= "======================================"
        End If
    End Sub

    ' Nút thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

    Private Sub txtTenThuoc_TextChanged(sender As Object, e As EventArgs) Handles txtTenThuoc.TextChanged
    End Sub

    ' Lưu hóa đơn vào CSDL
    Private Sub btnLuuHoaDon_Click(sender As Object, e As EventArgs) Handles btnLuuHoaDon.Click
        If txtMaThuoc.Text = "" Or txtTenThuoc.Text = "" Or txtDonGia.Text = "" Or txtSoLuong.Text = "" Or txtTongTien.Text = "" Or txtHanSD.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()
                Dim query As String = "INSERT INTO LuuHoaDon (MaThuoc, TenThuoc, DonGia, SoLuong, TongTien, HanSuDung, Ngay)
                                       VALUES (@MaThuoc, @TenThuoc, @DonGia, @SoLuong, @TongTien, @HanSuDung, @Ngay)"
                cx
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaThuoc", txtMaThuoc.Text)
                    cmd.Parameters.AddWithValue("@TenThuoc", txtTenThuoc.Text)
                    cmd.Parameters.AddWithValue("@DonGia", Decimal.Parse(txtDonGia.Text.Replace(",", "")))
                    cmd.Parameters.AddWithValue("@SoLuong", Integer.Parse(txtSoLuong.Text))
                    cmd.Parameters.AddWithValue("@TongTien", Decimal.Parse(txtTongTien.Text.Replace(",", "")))
                    cmd.Parameters.AddWithValue("@HanSuDung", txtHanSD.Text)
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgay.Value)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using

                LoadHoaDonToListView()

                ' Xóa dữ liệu sau khi lưu
                txtMaThuoc.Clear()
                txtTenThuoc.Clear()
                txtDonGia.Clear()
                txtSoLuong.Clear()
                txtTongTien.Clear()
                txtHanSD.Clear()
                dtpNgay.Value = DateTime.Now
                hoaDonText = ""

            Catch ex As Exception
                MessageBox.Show("Lỗi khi lưu hóa đơn: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class
