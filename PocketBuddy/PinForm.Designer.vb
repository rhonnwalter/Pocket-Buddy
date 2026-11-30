<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PinForm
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

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PinForm))
        Me.brandPanel = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.brandStatusPanel = New System.Windows.Forms.Panel()
        Me.brandStatusText = New System.Windows.Forms.Label()
        Me.brandStatusTitle = New System.Windows.Forms.Label()
        Me.brandFooter = New System.Windows.Forms.Label()
        Me.brandSubtitle = New System.Windows.Forms.Label()
        Me.brandEyebrow = New System.Windows.Forms.Label()
        Me.contentPanel = New System.Windows.Forms.Panel()
        Me.systemFooterLabel = New System.Windows.Forms.Label()
        Me.cardPanel = New System.Windows.Forms.Panel()
        Me.buttonHintLabel = New System.Windows.Forms.Label()
        Me.btnOk = New System.Windows.Forms.Button()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.pinHintLabel = New System.Windows.Forms.Label()
        Me.txtPin = New System.Windows.Forms.TextBox()
        Me.pinLabel = New System.Windows.Forms.Label()
        Me.subtitleLabel = New System.Windows.Forms.Label()
        Me.titleLabel = New System.Windows.Forms.Label()
        Me.formEyebrow = New System.Windows.Forms.Label()
        Me.lockedBadgePanel = New System.Windows.Forms.Panel()
        Me.lockedBadgeLabel = New System.Windows.Forms.Label()
        Me.brandPanel.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.brandStatusPanel.SuspendLayout()
        Me.contentPanel.SuspendLayout()
        Me.cardPanel.SuspendLayout()
        Me.lockedBadgePanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'brandPanel
        '
        Me.brandPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.brandPanel.Controls.Add(Me.PictureBox2)
        Me.brandPanel.Controls.Add(Me.brandStatusPanel)
        Me.brandPanel.Controls.Add(Me.brandFooter)
        Me.brandPanel.Controls.Add(Me.brandSubtitle)
        Me.brandPanel.Controls.Add(Me.brandEyebrow)
        Me.brandPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.brandPanel.Location = New System.Drawing.Point(0, 0)
        Me.brandPanel.Name = "brandPanel"
        Me.brandPanel.Size = New System.Drawing.Size(320, 680)
        Me.brandPanel.TabIndex = 0
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(3, 3)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(320, 311)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 7
        Me.PictureBox2.TabStop = False
        '
        'brandStatusPanel
        '
        Me.brandStatusPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.brandStatusPanel.Controls.Add(Me.brandStatusText)
        Me.brandStatusPanel.Controls.Add(Me.brandStatusTitle)
        Me.brandStatusPanel.Location = New System.Drawing.Point(38, 505)
        Me.brandStatusPanel.Name = "brandStatusPanel"
        Me.brandStatusPanel.Size = New System.Drawing.Size(244, 78)
        Me.brandStatusPanel.TabIndex = 4
        '
        'brandStatusText
        '
        Me.brandStatusText.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.brandStatusText.ForeColor = System.Drawing.Color.White
        Me.brandStatusText.Location = New System.Drawing.Point(15, 36)
        Me.brandStatusText.Name = "brandStatusText"
        Me.brandStatusText.Size = New System.Drawing.Size(212, 22)
        Me.brandStatusText.TabIndex = 1
        Me.brandStatusText.Text = "PIN required to enter"
        Me.brandStatusText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'brandStatusTitle
        '
        Me.brandStatusTitle.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.brandStatusTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.brandStatusTitle.Location = New System.Drawing.Point(15, 12)
        Me.brandStatusTitle.Name = "brandStatusTitle"
        Me.brandStatusTitle.Size = New System.Drawing.Size(212, 16)
        Me.brandStatusTitle.TabIndex = 0
        Me.brandStatusTitle.Text = "ACCESS CONTROL"
        Me.brandStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'brandFooter
        '
        Me.brandFooter.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.brandFooter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.brandFooter.Location = New System.Drawing.Point(40, 635)
        Me.brandFooter.Name = "brandFooter"
        Me.brandFooter.Size = New System.Drawing.Size(240, 18)
        Me.brandFooter.TabIndex = 5
        Me.brandFooter.Text = "POCKETBUDDY  |  INVENTORY SYSTEM"
        Me.brandFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'brandSubtitle
        '
        Me.brandSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(231, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.brandSubtitle.Location = New System.Drawing.Point(40, 384)
        Me.brandSubtitle.Name = "brandSubtitle"
        Me.brandSubtitle.Size = New System.Drawing.Size(234, 76)
        Me.brandSubtitle.TabIndex = 3
        Me.brandSubtitle.Text = "A secure workspace for your products, stock movements and reports."
        '
        'brandEyebrow
        '
        Me.brandEyebrow.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.brandEyebrow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(134, Byte), Integer), CType(CType(218, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.brandEyebrow.Location = New System.Drawing.Point(40, 350)
        Me.brandEyebrow.Name = "brandEyebrow"
        Me.brandEyebrow.Size = New System.Drawing.Size(236, 20)
        Me.brandEyebrow.TabIndex = 1
        Me.brandEyebrow.Text = "POCKETBUDDY SYSTEM"
        Me.brandEyebrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'contentPanel
        '
        Me.contentPanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.contentPanel.Controls.Add(Me.systemFooterLabel)
        Me.contentPanel.Controls.Add(Me.cardPanel)
        Me.contentPanel.Controls.Add(Me.lockedBadgePanel)
        Me.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.contentPanel.Location = New System.Drawing.Point(320, 0)
        Me.contentPanel.Name = "contentPanel"
        Me.contentPanel.Size = New System.Drawing.Size(720, 680)
        Me.contentPanel.TabIndex = 1
        '
        'systemFooterLabel
        '
        Me.systemFooterLabel.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.systemFooterLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.systemFooterLabel.Location = New System.Drawing.Point(40, 622)
        Me.systemFooterLabel.Name = "systemFooterLabel"
        Me.systemFooterLabel.Size = New System.Drawing.Size(640, 22)
        Me.systemFooterLabel.TabIndex = 3
        Me.systemFooterLabel.Text = "PocketBuddy system access  |  Enter your PIN to continue"
        Me.systemFooterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cardPanel
        '
        Me.cardPanel.BackColor = System.Drawing.Color.White
        Me.cardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cardPanel.Controls.Add(Me.buttonHintLabel)
        Me.cardPanel.Controls.Add(Me.btnOk)
        Me.cardPanel.Controls.Add(Me.lblInfo)
        Me.cardPanel.Controls.Add(Me.pinHintLabel)
        Me.cardPanel.Controls.Add(Me.txtPin)
        Me.cardPanel.Controls.Add(Me.pinLabel)
        Me.cardPanel.Controls.Add(Me.subtitleLabel)
        Me.cardPanel.Controls.Add(Me.titleLabel)
        Me.cardPanel.Controls.Add(Me.formEyebrow)
        Me.cardPanel.Location = New System.Drawing.Point(82, 83)
        Me.cardPanel.Name = "cardPanel"
        Me.cardPanel.Size = New System.Drawing.Size(561, 500)
        Me.cardPanel.TabIndex = 2
        '
        'buttonHintLabel
        '
        Me.buttonHintLabel.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.buttonHintLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.buttonHintLabel.Location = New System.Drawing.Point(44, 427)
        Me.buttonHintLabel.Name = "buttonHintLabel"
        Me.buttonHintLabel.Size = New System.Drawing.Size(468, 20)
        Me.buttonHintLabel.TabIndex = 6
        Me.buttonHintLabel.Text = "Select OK to verify your PIN and open PocketBuddy."
        Me.buttonHintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnOk
        '
        Me.btnOk.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnOk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOk.FlatAppearance.BorderSize = 0
        Me.btnOk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnOk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(144, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnOk.ForeColor = System.Drawing.Color.White
        Me.btnOk.Location = New System.Drawing.Point(44, 354)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(468, 50)
        Me.btnOk.TabIndex = 2
        Me.btnOk.Text = "OK"
        Me.btnOk.UseVisualStyleBackColor = False
        '
        'lblInfo
        '
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.lblInfo.Location = New System.Drawing.Point(44, 299)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(468, 26)
        Me.lblInfo.TabIndex = 5
        Me.lblInfo.Text = "ENTER PIN"
        Me.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pinHintLabel
        '
        Me.pinHintLabel.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.pinHintLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.pinHintLabel.Location = New System.Drawing.Point(44, 267)
        Me.pinHintLabel.Name = "pinHintLabel"
        Me.pinHintLabel.Size = New System.Drawing.Size(468, 19)
        Me.pinHintLabel.TabIndex = 4
        Me.pinHintLabel.Text = "For privacy, your PIN is hidden while you type."
        Me.pinHintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtPin
        '
        Me.txtPin.BackColor = System.Drawing.Color.White
        Me.txtPin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPin.Font = New System.Drawing.Font("Segoe UI", 18.0!)
        Me.txtPin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.txtPin.Location = New System.Drawing.Point(44, 211)
        Me.txtPin.Name = "txtPin"
        Me.txtPin.Size = New System.Drawing.Size(468, 47)
        Me.txtPin.TabIndex = 1
        Me.txtPin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtPin.UseSystemPasswordChar = True
        '
        'pinLabel
        '
        Me.pinLabel.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.pinLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(51, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.pinLabel.Location = New System.Drawing.Point(44, 184)
        Me.pinLabel.Name = "pinLabel"
        Me.pinLabel.Size = New System.Drawing.Size(464, 19)
        Me.pinLabel.TabIndex = 3
        Me.pinLabel.Text = "PIN CODE"
        Me.pinLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'subtitleLabel
        '
        Me.subtitleLabel.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.subtitleLabel.Location = New System.Drawing.Point(44, 116)
        Me.subtitleLabel.Name = "subtitleLabel"
        Me.subtitleLabel.Size = New System.Drawing.Size(464, 42)
        Me.subtitleLabel.TabIndex = 2
        Me.subtitleLabel.Text = "Enter your PocketBuddy PIN to continue to the system."
        Me.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'titleLabel
        '
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.titleLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(48, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.titleLabel.Location = New System.Drawing.Point(40, 61)
        Me.titleLabel.Name = "titleLabel"
        Me.titleLabel.Size = New System.Drawing.Size(470, 48)
        Me.titleLabel.TabIndex = 1
        Me.titleLabel.Text = "Enter your PIN"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'formEyebrow
        '
        Me.formEyebrow.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.formEyebrow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.formEyebrow.Location = New System.Drawing.Point(44, 30)
        Me.formEyebrow.Name = "formEyebrow"
        Me.formEyebrow.Size = New System.Drawing.Size(450, 20)
        Me.formEyebrow.TabIndex = 0
        Me.formEyebrow.Text = "SECURE ACCESS"
        Me.formEyebrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lockedBadgePanel
        '
        Me.lockedBadgePanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(231, Byte), Integer))
        Me.lockedBadgePanel.Controls.Add(Me.lockedBadgeLabel)
        Me.lockedBadgePanel.Location = New System.Drawing.Point(580, 18)
        Me.lockedBadgePanel.Name = "lockedBadgePanel"
        Me.lockedBadgePanel.Size = New System.Drawing.Size(96, 28)
        Me.lockedBadgePanel.TabIndex = 1
        '
        'lockedBadgeLabel
        '
        Me.lockedBadgeLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lockedBadgeLabel.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lockedBadgeLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(67, Byte), Integer))
        Me.lockedBadgeLabel.Location = New System.Drawing.Point(0, 0)
        Me.lockedBadgeLabel.Name = "lockedBadgeLabel"
        Me.lockedBadgeLabel.Size = New System.Drawing.Size(96, 28)
        Me.lockedBadgeLabel.TabIndex = 0
        Me.lockedBadgeLabel.Text = "LOCKED"
        Me.lockedBadgeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PinForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1040, 680)
        Me.Controls.Add(Me.contentPanel)
        Me.Controls.Add(Me.brandPanel)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "PinForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PocketBuddy | Secure access"
        Me.brandPanel.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.brandStatusPanel.ResumeLayout(False)
        Me.contentPanel.ResumeLayout(False)
        Me.cardPanel.ResumeLayout(False)
        Me.cardPanel.PerformLayout()
        Me.lockedBadgePanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblInfo As Label
    Friend WithEvents txtPin As TextBox
    Friend WithEvents btnOk As Button
    Friend WithEvents brandPanel As Panel
    Friend WithEvents brandEyebrow As Label
    Friend WithEvents brandSubtitle As Label
    Friend WithEvents brandStatusPanel As Panel
    Friend WithEvents brandStatusTitle As Label
    Friend WithEvents brandStatusText As Label
    Friend WithEvents brandFooter As Label
    Friend WithEvents contentPanel As Panel
    Friend WithEvents lockedBadgePanel As Panel
    Friend WithEvents lockedBadgeLabel As Label
    Friend WithEvents cardPanel As Panel
    Friend WithEvents formEyebrow As Label
    Friend WithEvents titleLabel As Label
    Friend WithEvents subtitleLabel As Label
    Friend WithEvents pinLabel As Label
    Friend WithEvents pinHintLabel As Label
    Friend WithEvents buttonHintLabel As Label
    Friend WithEvents systemFooterLabel As Label
    Friend WithEvents PictureBox2 As PictureBox
End Class
