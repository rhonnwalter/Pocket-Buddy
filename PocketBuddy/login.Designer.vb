<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class login
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(login))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.brandPanel = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.brandEyebrow = New System.Windows.Forms.Label()
        Me.brandTitle = New System.Windows.Forms.Label()
        Me.brandSubtitle = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.loginPanel = New System.Windows.Forms.Panel()
        Me.formTitle = New System.Windows.Forms.Label()
        Me.formSubtitle = New System.Windows.Forms.Label()
        Me.warningLabel = New System.Windows.Forms.Label()
        Me.timeLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.usernameBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.passwordBox = New System.Windows.Forms.TextBox()
        Me.showpasschckbox = New System.Windows.Forms.CheckBox()
        Me.loginBTN = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.brandPanel.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.loginPanel.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'brandPanel
        '
        Me.brandPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.brandPanel.Controls.Add(Me.PictureBox2)
        Me.brandPanel.Controls.Add(Me.brandEyebrow)
        Me.brandPanel.Controls.Add(Me.brandTitle)
        Me.brandPanel.Controls.Add(Me.brandSubtitle)
        Me.brandPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.brandPanel.Location = New System.Drawing.Point(0, 0)
        Me.brandPanel.Name = "brandPanel"
        Me.brandPanel.Size = New System.Drawing.Size(420, 674)
        Me.brandPanel.TabIndex = 1
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(346, 263)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 6
        Me.PictureBox2.TabStop = False
        '
        'brandEyebrow
        '
        Me.brandEyebrow.AutoSize = True
        Me.brandEyebrow.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.brandEyebrow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.brandEyebrow.Location = New System.Drawing.Point(56, 278)
        Me.brandEyebrow.Name = "brandEyebrow"
        Me.brandEyebrow.Size = New System.Drawing.Size(165, 20)
        Me.brandEyebrow.TabIndex = 1
        Me.brandEyebrow.Text = "YOUR STOCK, SORTED"
        '
        'brandTitle
        '
        Me.brandTitle.AutoSize = True
        Me.brandTitle.Font = New System.Drawing.Font("Segoe UI", 31.0!, System.Drawing.FontStyle.Bold)
        Me.brandTitle.ForeColor = System.Drawing.Color.White
        Me.brandTitle.Location = New System.Drawing.Point(51, 310)
        Me.brandTitle.Name = "brandTitle"
        Me.brandTitle.Size = New System.Drawing.Size(349, 70)
        Me.brandTitle.TabIndex = 2
        Me.brandTitle.Text = "PocketBuddy"
        '
        'brandSubtitle
        '
        Me.brandSubtitle.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(231, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.brandSubtitle.Location = New System.Drawing.Point(58, 393)
        Me.brandSubtitle.Name = "brandSubtitle"
        Me.brandSubtitle.Size = New System.Drawing.Size(300, 68)
        Me.brandSubtitle.TabIndex = 3
        Me.brandSubtitle.Text = "A simpler way to keep your inventory close and in control."
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(675, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(114, 111)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'loginPanel
        '
        Me.loginPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.loginPanel.Controls.Add(Me.PictureBox3)
        Me.loginPanel.Controls.Add(Me.PictureBox1)
        Me.loginPanel.Controls.Add(Me.formTitle)
        Me.loginPanel.Controls.Add(Me.formSubtitle)
        Me.loginPanel.Controls.Add(Me.warningLabel)
        Me.loginPanel.Controls.Add(Me.timeLabel)
        Me.loginPanel.Controls.Add(Me.Label1)
        Me.loginPanel.Controls.Add(Me.usernameBox)
        Me.loginPanel.Controls.Add(Me.Label2)
        Me.loginPanel.Controls.Add(Me.passwordBox)
        Me.loginPanel.Controls.Add(Me.showpasschckbox)
        Me.loginPanel.Controls.Add(Me.loginBTN)
        Me.loginPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loginPanel.Enabled = False
        Me.loginPanel.Location = New System.Drawing.Point(420, 0)
        Me.loginPanel.Name = "loginPanel"
        Me.loginPanel.Size = New System.Drawing.Size(801, 674)
        Me.loginPanel.TabIndex = 0
        '
        'formTitle
        '
        Me.formTitle.AutoSize = True
        Me.formTitle.Font = New System.Drawing.Font("Segoe UI", 25.0!, System.Drawing.FontStyle.Bold)
        Me.formTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.formTitle.Location = New System.Drawing.Point(138, 134)
        Me.formTitle.Name = "formTitle"
        Me.formTitle.Size = New System.Drawing.Size(312, 57)
        Me.formTitle.TabIndex = 0
        Me.formTitle.Text = "Welcome back"
        '
        'formSubtitle
        '
        Me.formSubtitle.AutoSize = True
        Me.formSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.formSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.formSubtitle.Location = New System.Drawing.Point(143, 194)
        Me.formSubtitle.Name = "formSubtitle"
        Me.formSubtitle.Size = New System.Drawing.Size(263, 23)
        Me.formSubtitle.TabIndex = 1
        Me.formSubtitle.Text = "Sign in to continue to your stock."
        '
        'warningLabel
        '
        Me.warningLabel.AutoSize = True
        Me.warningLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.warningLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(176, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.warningLabel.Location = New System.Drawing.Point(145, 235)
        Me.warningLabel.Name = "warningLabel"
        Me.warningLabel.Size = New System.Drawing.Size(198, 20)
        Me.warningLabel.TabIndex = 2
        Me.warningLabel.Text = "Sign-in temporarily paused"
        Me.warningLabel.Visible = False
        '
        'timeLabel
        '
        Me.timeLabel.AutoSize = True
        Me.timeLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.timeLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(176, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.timeLabel.Location = New System.Drawing.Point(349, 235)
        Me.timeLabel.Name = "timeLabel"
        Me.timeLabel.Size = New System.Drawing.Size(27, 20)
        Me.timeLabel.TabIndex = 3
        Me.timeLabel.Text = "20"
        Me.timeLabel.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(145, 270)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 20)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Username"
        '
        'usernameBox
        '
        Me.usernameBox.BackColor = System.Drawing.Color.White
        Me.usernameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.usernameBox.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.usernameBox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.usernameBox.Location = New System.Drawing.Point(145, 298)
        Me.usernameBox.Name = "usernameBox"
        Me.usernameBox.Size = New System.Drawing.Size(510, 32)
        Me.usernameBox.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(145, 354)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 20)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Password"
        '
        'passwordBox
        '
        Me.passwordBox.BackColor = System.Drawing.Color.White
        Me.passwordBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.passwordBox.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.passwordBox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.passwordBox.Location = New System.Drawing.Point(145, 382)
        Me.passwordBox.Name = "passwordBox"
        Me.passwordBox.Size = New System.Drawing.Size(510, 32)
        Me.passwordBox.TabIndex = 1
        '
        'showpasschckbox
        '
        Me.showpasschckbox.AutoSize = True
        Me.showpasschckbox.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.showpasschckbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(83, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.showpasschckbox.Location = New System.Drawing.Point(145, 427)
        Me.showpasschckbox.Name = "showpasschckbox"
        Me.showpasschckbox.Size = New System.Drawing.Size(134, 24)
        Me.showpasschckbox.TabIndex = 2
        Me.showpasschckbox.Text = "Show password"
        Me.showpasschckbox.UseVisualStyleBackColor = True
        '
        'loginBTN
        '
        Me.loginBTN.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.loginBTN.FlatAppearance.BorderSize = 0
        Me.loginBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.loginBTN.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.loginBTN.ForeColor = System.Drawing.Color.White
        Me.loginBTN.Location = New System.Drawing.Point(145, 476)
        Me.loginBTN.Name = "loginBTN"
        Me.loginBTN.Size = New System.Drawing.Size(510, 46)
        Me.loginBTN.TabIndex = 3
        Me.loginBTN.Text = "Sign in"
        Me.loginBTN.UseVisualStyleBackColor = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(536, 12)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(119, 111)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 7
        Me.PictureBox3.TabStop = False
        '
        'login
        '
        Me.AcceptButton = Me.loginBTN
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1221, 674)
        Me.Controls.Add(Me.loginPanel)
        Me.Controls.Add(Me.brandPanel)
        Me.Enabled = False
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PocketBuddy | Sign in"
        Me.brandPanel.ResumeLayout(False)
        Me.brandPanel.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.loginPanel.ResumeLayout(False)
        Me.loginPanel.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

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
    Friend WithEvents brandPanel As Panel
    Friend WithEvents brandEyebrow As Label
    Friend WithEvents brandTitle As Label
    Friend WithEvents brandSubtitle As Label
    Friend WithEvents loginPanel As Panel
    Friend WithEvents formTitle As Label
    Friend WithEvents formSubtitle As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
End Class
