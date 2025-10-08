<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Signup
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
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.pass1 = New System.Windows.Forms.TextBox()
        Me.userSignup = New System.Windows.Forms.TextBox()
        Me.btSingup = New System.Windows.Forms.Button()
        Me.Llogin = New System.Windows.Forms.LinkLabel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btExit = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.White
        Me.Panel5.Controls.Add(Me.pass1)
        Me.Panel5.Location = New System.Drawing.Point(131, 276)
        Me.Panel5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(256, 39)
        Me.Panel5.TabIndex = 1
        '
        'pass1
        '
        Me.pass1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.pass1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pass1.Location = New System.Drawing.Point(48, 11)
        Me.pass1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pass1.Multiline = True
        Me.pass1.Name = "pass1"
        Me.pass1.Size = New System.Drawing.Size(205, 26)
        Me.pass1.TabIndex = 5
        '
        'userSignup
        '
        Me.userSignup.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.userSignup.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.userSignup.Location = New System.Drawing.Point(33, 9)
        Me.userSignup.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.userSignup.Multiline = True
        Me.userSignup.Name = "userSignup"
        Me.userSignup.Size = New System.Drawing.Size(205, 26)
        Me.userSignup.TabIndex = 9
        '
        'btSingup
        '
        Me.btSingup.BackColor = System.Drawing.Color.Tomato
        Me.btSingup.Font = New System.Drawing.Font("Segoe UI Semibold", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btSingup.ForeColor = System.Drawing.Color.White
        Me.btSingup.Location = New System.Drawing.Point(181, 351)
        Me.btSingup.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btSingup.Name = "btSingup"
        Me.btSingup.Size = New System.Drawing.Size(117, 41)
        Me.btSingup.TabIndex = 4
        Me.btSingup.Text = "Đăng ký"
        Me.btSingup.UseVisualStyleBackColor = False
        '
        'Llogin
        '
        Me.Llogin.AutoSize = True
        Me.Llogin.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Llogin.LinkColor = System.Drawing.Color.Khaki
        Me.Llogin.Location = New System.Drawing.Point(284, 433)
        Me.Llogin.Name = "Llogin"
        Me.Llogin.Size = New System.Drawing.Size(95, 23)
        Me.Llogin.TabIndex = 3
        Me.Llogin.TabStop = True
        Me.Llogin.Text = "Đăng nhập"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(97, 433)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(170, 23)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Bạn đã có tài khoản?"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.btExit)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.btSingup)
        Me.Panel1.Controls.Add(Me.Llogin)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Panel5)
        Me.Panel1.Location = New System.Drawing.Point(97, 64)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(512, 543)
        Me.Panel1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(52, 297)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(26, 16)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "MK"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(52, 231)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "TÊN TK"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.userSignup)
        Me.Panel2.Location = New System.Drawing.Point(131, 212)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(256, 39)
        Me.Panel2.TabIndex = 10
        '
        'btExit
        '
        Me.btExit.BackColor = System.Drawing.Color.Red
        Me.btExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btExit.ForeColor = System.Drawing.Color.White
        Me.btExit.Location = New System.Drawing.Point(449, 486)
        Me.btExit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btExit.Name = "btExit"
        Me.btExit.Size = New System.Drawing.Size(60, 57)
        Me.btExit.TabIndex = 5
        Me.btExit.Text = "EXIT"
        Me.btExit.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Mongolian Baiti", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Red
        Me.Label4.Location = New System.Drawing.Point(57, 114)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(378, 40)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "ĐĂNG KÍ TÀI KHOẢN"
        '
        'Signup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(729, 670)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Signup"
        Me.Text = "Signup"
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btSingup As Button
    Friend WithEvents Llogin As LinkLabel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btExit As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pass1 As TextBox
    Friend WithEvents userSignup As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
End Class
