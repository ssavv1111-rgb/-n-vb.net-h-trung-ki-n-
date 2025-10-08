
Imports System.Data.SqlClient

Public Class main


    Private connectionString As String = "Data Source=D512\SQLEXPRESS;Initial Catalog=sql_login;Integrated Security=True"
    Private Sub LoadData()
        Dim query As String = "SELECT * FROM SinhVien"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvSinhVien.DataSource = table
            End Using
        End Using
    End Sub
    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub


    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles Btsua.Click
        If txtMaSV.Text = "" Then
            MessageBox.Show("Vui lòng nhập Mã sinh viên cần sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMaSV.Focus()
            Return
        End If

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "UPDATE SinhVien SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, Lop = @Lop, DiaChi = @DiaChi WHERE MaSV = @MaSV"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim())
                cmd.Parameters.AddWithValue("@HoTen", TxtHOTEN.Text.Trim())
                cmd.Parameters.AddWithValue("@NgaySinh", dtNgaySinh.Value)
                cmd.Parameters.AddWithValue("@GioiTinh", cbGioiTinh.Text)
                cmd.Parameters.AddWithValue("@Lop", Txtlop.Text)
                cmd.Parameters.AddWithValue("@DiaChi", TxtDIACHI.Text.Trim())

                conn.Open()
                Try
                    Dim rowsAffected = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Else
                        MessageBox.Show("Không tìm thấy sinh viên cần cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi cập nhật: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, GioiTinh, Lop, DiaChi) 
                               VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @Lop, @DiaChi)"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim())
                cmd.Parameters.AddWithValue("@HoTen", TxtHOTEN.Text.Trim())
                cmd.Parameters.AddWithValue("@NgaySinh", dtNgaySinh.Value)
                cmd.Parameters.AddWithValue("@GioiTinh", cbGioiTinh.Text)
                cmd.Parameters.AddWithValue("@Lop", Txtlop.Text)
                cmd.Parameters.AddWithValue("@DiaChi", TxtDIACHI.Text.Trim())

                conn.Open()
                Try
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Lưu sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadData() ' Gọi lại hàm load DataGridView
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi lưu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        If txtMaSV.Text = "" Then
            MessageBox.Show("Vui lòng nhập Mã sinh viên cần xoá.")
            Exit Sub
        End If

        Using conn As New SqlConnection(connectionString)
            Dim query As String = "DELETE FROM SinhVien WHERE MaSV = @MaSV"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text.Trim())
                conn.Open()
                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Xoá thành công.")
                    LoadData()
                Else
                    MessageBox.Show("Không tìm thấy sinh viên để xoá.")
                End If
            End Using
        End Using
    End Sub

    Private Sub BtTimkiem_Click(sender As Object, e As EventArgs) Handles BtTimkiem.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT * FROM SinhVien WHERE MaSV LIKE @keyword OR HoTen LIKE @keyword"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@keyword", "%" & txtMaSV.Text.Trim() & "%")
                Dim adapter As New SqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvSinhVien.DataSource = table
            End Using
        End Using
    End Sub





    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim ask = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ask = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class

