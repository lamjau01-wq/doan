Public Class Form3
    Private Sub QuảnLýToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuảnLýToolStripMenuItem.Click
        Dim frmBanHang As New Form1()
        frmBanHang.ShowDialog()
    End Sub

    Private Sub ĐăngKýToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐăngKýToolStripMenuItem.Click
        Dim frmDangNhap As New Form4()
        frmDangNhap.ShowDialog()
    End Sub

    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Dim frmDangKy As New Form5()
        frmDangKy.ShowDialog()
    End Sub

    Private Sub ThoátToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem1.Click
        Application.Exit()
    End Sub

    Private Sub XuấtHóaĐơnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles XuấtHóaĐơnToolStripMenuItem.Click
        Dim frmHoaDon As New Form2()
        frmHoaDon.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form4.Show()
    End Sub
End Class