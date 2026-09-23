<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class login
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(login))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.loginBTN = New System.Windows.Forms.Button()
        Me.showpasschckbox = New System.Windows.Forms.CheckBox()
        Me.passwordBox = New System.Windows.Forms.TextBox()
        Me.warningLabel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.timeLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.usernameBox = New System.Windows.Forms.TextBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(1096, 21)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(100, 93)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'loginBTN
        '
        Me.loginBTN.Location = New System.Drawing.Point(893, 457)
        Me.loginBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.loginBTN.Name = "loginBTN"
        Me.loginBTN.Size = New System.Drawing.Size(121, 25)
        Me.loginBTN.TabIndex = 4
        Me.loginBTN.Text = "LOGIN"
        Me.loginBTN.UseVisualStyleBackColor = True
        '
        'showpasschckbox
        '
        Me.showpasschckbox.AutoSize = True
        Me.showpasschckbox.Location = New System.Drawing.Point(832, 409)
        Me.showpasschckbox.Name = "showpasschckbox"
        Me.showpasschckbox.Size = New System.Drawing.Size(125, 20)
        Me.showpasschckbox.TabIndex = 5
        Me.showpasschckbox.Text = "Show Password"
        Me.showpasschckbox.UseVisualStyleBackColor = True
        '
        'passwordBox
        '
        Me.passwordBox.BackColor = System.Drawing.Color.White
        Me.passwordBox.Location = New System.Drawing.Point(832, 382)
        Me.passwordBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.passwordBox.Name = "passwordBox"
        Me.passwordBox.Size = New System.Drawing.Size(227, 22)
        Me.passwordBox.TabIndex = 3
        '
        'warningLabel
        '
        Me.warningLabel.AutoSize = True
        Me.warningLabel.Location = New System.Drawing.Point(829, 162)
        Me.warningLabel.Name = "warningLabel"
        Me.warningLabel.Size = New System.Drawing.Size(156, 16)
        Me.warningLabel.TabIndex = 6
        Me.warningLabel.Text = "System Is now Disabled: "
        Me.warningLabel.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(829, 344)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "PASSWORD"
        '
        'timeLabel
        '
        Me.timeLabel.AutoSize = True
        Me.timeLabel.Location = New System.Drawing.Point(1010, 162)
        Me.timeLabel.Name = "timeLabel"
        Me.timeLabel.Size = New System.Drawing.Size(21, 16)
        Me.timeLabel.TabIndex = 7
        Me.timeLabel.Text = "20"
        Me.timeLabel.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(829, 247)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "USERNAME"
        '
        'usernameBox
        '
        Me.usernameBox.BackColor = System.Drawing.Color.White
        Me.usernameBox.Location = New System.Drawing.Point(833, 288)
        Me.usernameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.usernameBox.Name = "usernameBox"
        Me.usernameBox.Size = New System.Drawing.Size(227, 22)
        Me.usernameBox.TabIndex = 0
        '
        'login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(1221, 674)
        Me.ControlBox = False
        Me.Controls.Add(Me.usernameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.timeLabel)
        Me.Controls.Add(Me.passwordBox)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.loginBTN)
        Me.Controls.Add(Me.warningLabel)
        Me.Controls.Add(Me.showpasschckbox)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "login"
        Me.Text = "Form1"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents loginBTN As Button
    Friend WithEvents showpasschckbox As CheckBox
    Friend WithEvents passwordBox As TextBox
    Friend WithEvents warningLabel As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents timeLabel As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents usernameBox As TextBox
End Class
