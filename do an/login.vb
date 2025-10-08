Imports System.Data.SqlClient

Public Class login
    Private connectionString As String = "Data Source=D512\SQLEXPRESS;Initial Catalog=sql_login;Integrated Security=True"

    ' Thoát ứng dụng
    Private Sub btExit_Click(sender As Object, e As EventArgs) Handles btExit.Click
        Dim ask As DialogResult = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ask = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    ' Xử lý đăng nhập
    Private Sub Signin_Click(sender As Object, e As EventArgs) Handles Signin.Click
        ' Kiểm tra người dùng đã nhập chưa
        If String.IsNullOrWhiteSpace(TxtUsername.Text) OrElse TxtUsername.Text = "Tên Đăng Nhập" OrElse
           String.IsNullOrWhiteSpace(TxtPass.Text) OrElse TxtPass.Text = "Mật Khẩu" Then
            MessageBox.Show("Bạn chưa nhập đủ thông tin!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Tạo kết nối và truy vấn
        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT COUNT(*) FROM NguoiDung WHERE TenDN = @Username AND MK = @MK"
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@Username", TxtUsername.Text.Trim())
                command.Parameters.AddWithValue("@MK", TxtPass.Text)

                connection.Open()
                Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' TODO: Mở form chính tại đây
                    Dim mainForm As New main()
                    mainForm.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng kiểm tra lại.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    TxtUsername.Text = ""
                    TxtPass.Text = ""
                    TxtUsername.Focus()
                End If
            End Using
        End Using
    End Sub

    ' Hiển thị hoặc ẩn mật khẩu
    Private Sub showpass_CheckedChanged(sender As Object, e As EventArgs) Handles showpass.CheckedChanged
        If showpass.Checked Then
            TxtPass.PasswordChar = ""
        Else
            TxtPass.PasswordChar = "•"
        End If
    End Sub

    ' Mở form đăng ký
    Private Sub LSignup_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LSignup.LinkClicked
        Dim Fr_Signup As New Signup()
        Fr_Signup.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)

    End Sub
End Class
