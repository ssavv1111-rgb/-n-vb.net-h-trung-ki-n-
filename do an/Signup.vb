Imports System.Data.SqlClient
Public Class Signup
    Private connectionString As String = "Data Source=D512\SQLEXPRESS;Initial Catalog=sql_login;Integrated Security=True"
    Private Sub btSingup_Click(sender As Object, e As EventArgs) Handles btSingup.Click
        If (pass1.Text = "Tên Đăng Nhập") Or String.IsNullOrWhiteSpace(pass1.Text) Or
       (userSignup.Text = "Nhập Mật Khẩu") Or String.IsNullOrWhiteSpace(userSignup.Text) Then
            MessageBox.Show("Bạn chưa nhập đủ thông tin", "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf userSignup.TextLength < 6 Then
            MessageBox.Show("Mật khẩu phải có ít nhất 6 kí tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Kết nối cơ sở dữ liệu
        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim transaction As SqlTransaction = connection.BeginTransaction()

            Try
                ' Kiểm tra trùng tên đăng nhập
                Dim checkQuery As String = "SELECT COUNT(*) FROM NguoiDung WHERE TenDN = @TenDN"
                Using checkCmd As New SqlCommand(checkQuery, connection, transaction)
                    checkCmd.Parameters.AddWithValue("@TenDN", pass1.Text.Trim())
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        transaction.Rollback()
                        Exit Sub
                    End If
                End Using

                ' Thêm tài khoản mới
                Dim insertQuery As String = "INSERT INTO NguoiDung (TenDN, MK) VALUES (@TenDN, @MK)"
                Using insertCmd As New SqlCommand(insertQuery, connection, transaction)
                    insertCmd.Parameters.AddWithValue("@TenDN", pass1.Text.Trim())
                    insertCmd.Parameters.AddWithValue("@MK", userSignup.Text)
                    insertCmd.ExecuteNonQuery()
                End Using

                ' Commit khi không có lỗi
                transaction.Commit()

                ' Thông báo thành công
                Dim dialog As New Form() With {
                .FormBorderStyle = FormBorderStyle.FixedDialog,
                .MaximizeBox = False,
                .MinimizeBox = False,
                .StartPosition = FormStartPosition.CenterScreen,
                .Width = 400,
                .Height = 150,
                .Text = "Thông báo"
            }

                Dim lblMessage As New Label() With {
                .Text = "Chương trình đồ án của Phạm Văn Chinh",
                .Font = New Font("Arial", 12),
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter
            }

                dialog.Controls.Add(lblMessage)

                Dim countDown As Integer = 5
                Dim timer As New Timer() With {.Interval = 1000}

                AddHandler timer.Tick, Sub()
                                           countDown -= 1
                                           If countDown = 0 Then
                                               dialog.DialogResult = DialogResult.OK
                                               dialog.Close()
                                               timer.Stop()

                                               ' Quay lại form đăng nhập
                                               Dim frmLogin As New login()
                                               frmLogin.Show()
                                               Me.Hide()
                                           Else
                                               lblMessage.Text = $"Đăng ký thành công! Đăng nhập sau {countDown} giây..."
                                           End If
                                       End Sub

                AddHandler dialog.Load, Sub()
                                            timer.Start()
                                        End Sub

                dialog.ShowDialog()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Đăng ký thất bại. Lỗi: " & ex.Message, "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub Llogin_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles Llogin.LinkClicked
        Dim link As login = New login
        link.Show()
        Me.Hide()
    End Sub

    Private Sub btExit_Click(sender As Object, e As EventArgs) Handles btExit.Click
        Dim ask As DialogResult = MessageBox.Show("Bạn có muốn thoát không", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ask = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub Signup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class