<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class main
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.BtTimkiem = New System.Windows.Forms.Button()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.dtNgaySinh = New System.Windows.Forms.DateTimePicker()
        Me.dgvSinhVien = New System.Windows.Forms.DataGridView()
        Me.cbGioiTinh = New System.Windows.Forms.ComboBox()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.Btsua = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtHOTEN = New System.Windows.Forms.TextBox()
        Me.TxtDIACHI = New System.Windows.Forms.TextBox()
        Me.txtMaSV = New System.Windows.Forms.TextBox()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Txtlop = New System.Windows.Forms.TextBox()
        CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtTimkiem
        '
        Me.BtTimkiem.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtTimkiem.Location = New System.Drawing.Point(785, 433)
        Me.BtTimkiem.Margin = New System.Windows.Forms.Padding(4)
        Me.BtTimkiem.Name = "BtTimkiem"
        Me.BtTimkiem.Size = New System.Drawing.Size(100, 28)
        Me.BtTimkiem.TabIndex = 31
        Me.BtTimkiem.Text = "Tìm kiếm"
        Me.BtTimkiem.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtLuu.Location = New System.Drawing.Point(415, 433)
        Me.BtLuu.Margin = New System.Windows.Forms.Padding(4)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.BtLuu.Size = New System.Drawing.Size(100, 28)
        Me.BtLuu.TabIndex = 30
        Me.BtLuu.Text = "Lưa"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'dtNgaySinh
        '
        Me.dtNgaySinh.Location = New System.Drawing.Point(389, 586)
        Me.dtNgaySinh.Margin = New System.Windows.Forms.Padding(4)
        Me.dtNgaySinh.Name = "dtNgaySinh"
        Me.dtNgaySinh.Size = New System.Drawing.Size(205, 22)
        Me.dtNgaySinh.TabIndex = 29
        '
        'dgvSinhVien
        '
        Me.dgvSinhVien.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSinhVien.Location = New System.Drawing.Point(117, 103)
        Me.dgvSinhVien.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvSinhVien.Name = "dgvSinhVien"
        Me.dgvSinhVien.RowHeadersWidth = 51
        Me.dgvSinhVien.Size = New System.Drawing.Size(1047, 305)
        Me.dgvSinhVien.TabIndex = 28
        '
        'cbGioiTinh
        '
        Me.cbGioiTinh.FormattingEnabled = True
        Me.cbGioiTinh.Items.AddRange(New Object() {"Nam", "Nữ"})
        Me.cbGioiTinh.Location = New System.Drawing.Point(816, 498)
        Me.cbGioiTinh.Margin = New System.Windows.Forms.Padding(4)
        Me.cbGioiTinh.Name = "cbGioiTinh"
        Me.cbGioiTinh.Size = New System.Drawing.Size(205, 24)
        Me.cbGioiTinh.TabIndex = 27
        '
        'BtXoa
        '
        Me.BtXoa.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtXoa.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.BtXoa.Location = New System.Drawing.Point(588, 433)
        Me.BtXoa.Margin = New System.Windows.Forms.Padding(4)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(120, 28)
        Me.BtXoa.TabIndex = 25
        Me.BtXoa.Text = "Xoá"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'Btsua
        '
        Me.Btsua.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btsua.Location = New System.Drawing.Point(207, 433)
        Me.Btsua.Margin = New System.Windows.Forms.Padding(4)
        Me.Btsua.Name = "Btsua"
        Me.Btsua.Size = New System.Drawing.Size(120, 28)
        Me.Btsua.TabIndex = 24
        Me.Btsua.Text = "Sửa"
        Me.Btsua.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(683, 540)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(41, 22)
        Me.Label8.TabIndex = 22
        Me.Label8.Text = "lớp:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(224, 580)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 22)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "Ngày sinh:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(672, 586)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(73, 22)
        Me.Label7.TabIndex = 20
        Me.Label7.Text = "Địa chỉ:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(672, 498)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 22)
        Me.Label6.TabIndex = 19
        Me.Label6.Text = "Giới tính:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(224, 540)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 22)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Họ tên:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(224, 498)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(125, 22)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "Mã Sinh Viên:"
        '
        'TxtHOTEN
        '
        Me.TxtHOTEN.Location = New System.Drawing.Point(391, 540)
        Me.TxtHOTEN.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtHOTEN.Multiline = True
        Me.TxtHOTEN.Name = "TxtHOTEN"
        Me.TxtHOTEN.Size = New System.Drawing.Size(204, 29)
        Me.TxtHOTEN.TabIndex = 14
        '
        'TxtDIACHI
        '
        Me.TxtDIACHI.Location = New System.Drawing.Point(816, 586)
        Me.TxtDIACHI.Margin = New System.Windows.Forms.Padding(4)
        Me.TxtDIACHI.Multiline = True
        Me.TxtDIACHI.Name = "TxtDIACHI"
        Me.TxtDIACHI.Size = New System.Drawing.Size(204, 29)
        Me.TxtDIACHI.TabIndex = 13
        '
        'txtMaSV
        '
        Me.txtMaSV.Location = New System.Drawing.Point(391, 497)
        Me.txtMaSV.Margin = New System.Windows.Forms.Padding(4)
        Me.txtMaSV.Multiline = True
        Me.txtMaSV.Name = "txtMaSV"
        Me.txtMaSV.Size = New System.Drawing.Size(204, 29)
        Me.txtMaSV.TabIndex = 16
        '
        'btnClose
        '
        Me.btnClose.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnClose.Location = New System.Drawing.Point(972, 433)
        Me.btnClose.Margin = New System.Windows.Forms.Padding(4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(100, 28)
        Me.btnClose.TabIndex = 12
        Me.btnClose.Text = "Thoát"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Mongolian Baiti", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(368, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(532, 40)
        Me.Label1.TabIndex = 33
        Me.Label1.Text = "Chương Trình Quản Lý Sinh Viên"
        '
        'Txtlop
        '
        Me.Txtlop.Location = New System.Drawing.Point(817, 540)
        Me.Txtlop.Margin = New System.Windows.Forms.Padding(4)
        Me.Txtlop.Multiline = True
        Me.Txtlop.Name = "Txtlop"
        Me.Txtlop.Size = New System.Drawing.Size(204, 29)
        Me.Txtlop.TabIndex = 34
        '
        'main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1269, 722)
        Me.Controls.Add(Me.Txtlop)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtTimkiem)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.dtNgaySinh)
        Me.Controls.Add(Me.dgvSinhVien)
        Me.Controls.Add(Me.cbGioiTinh)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.Btsua)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtHOTEN)
        Me.Controls.Add(Me.TxtDIACHI)
        Me.Controls.Add(Me.txtMaSV)
        Me.Controls.Add(Me.btnClose)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "main"
        Me.Text = "main"
        CType(Me.dgvSinhVien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtTimkiem As Button
    Friend WithEvents BtLuu As Button
    Friend WithEvents dtNgaySinh As DateTimePicker
    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents cbGioiTinh As ComboBox
    Friend WithEvents BtXoa As Button
    Friend WithEvents Btsua As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtHOTEN As TextBox
    Friend WithEvents TxtDIACHI As TextBox
    Friend WithEvents txtMaSV As TextBox
    Friend WithEvents btnClose As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Txtlop As TextBox
End Class
