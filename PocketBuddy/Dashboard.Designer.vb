<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Role = New System.Windows.Forms.Label()
        Me.nameLBL = New System.Windows.Forms.Label()
        Me.Display = New System.Windows.Forms.Panel()
        Me.GenerateReportBTN = New System.Windows.Forms.Button()
        Me.usermanagementBTN = New System.Windows.Forms.Button()
        Me.InventoryManagementBtn = New System.Windows.Forms.Button()
        Me.recordStocksBTN = New System.Windows.Forms.Button()
        Me.StockInformationBtn = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.sessionLbl = New System.Windows.Forms.Label()
        Me.LogoutBTN = New System.Windows.Forms.Button()
        Me.userProfilepicbox = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.brandLabel2 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.dashboardBtn = New System.Windows.Forms.Button()
        Me.datetodayLbl = New System.Windows.Forms.Label()
        Me.timeLbl = New System.Windows.Forms.Label()
        Me.dateTxt = New System.Windows.Forms.Label()
        Me.timeTxt = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.SessionTimer = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        CType(Me.userProfilepicbox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(154, 152)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 19)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(154, 191)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Role : "
        '
        'Role
        '
        Me.Role.AutoSize = True
        Me.Role.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Role.ForeColor = System.Drawing.Color.White
        Me.Role.Location = New System.Drawing.Point(213, 191)
        Me.Role.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Role.Name = "Role"
        Me.Role.Size = New System.Drawing.Size(53, 19)
        Me.Role.TabIndex = 2
        Me.Role.Text = "Admin"
        '
        'nameLBL
        '
        Me.nameLBL.AutoSize = True
        Me.nameLBL.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nameLBL.ForeColor = System.Drawing.Color.White
        Me.nameLBL.Location = New System.Drawing.Point(213, 152)
        Me.nameLBL.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.nameLBL.Name = "nameLBL"
        Me.nameLBL.Size = New System.Drawing.Size(58, 19)
        Me.nameLBL.TabIndex = 3
        Me.nameLBL.Text = "Charles"
        '
        'Display
        '
        Me.Display.BackColor = System.Drawing.Color.White
        Me.Display.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Display.Location = New System.Drawing.Point(358, 0)
        Me.Display.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Display.Name = "Display"
        Me.Display.Size = New System.Drawing.Size(1085, 857)
        Me.Display.TabIndex = 4
        '
        'GenerateReportBTN
        '
        Me.GenerateReportBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GenerateReportBTN.ForeColor = System.Drawing.Color.Black
        Me.GenerateReportBTN.Location = New System.Drawing.Point(38, 514)
        Me.GenerateReportBTN.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GenerateReportBTN.Name = "GenerateReportBTN"
        Me.GenerateReportBTN.Size = New System.Drawing.Size(226, 34)
        Me.GenerateReportBTN.TabIndex = 8
        Me.GenerateReportBTN.Text = "Generate Report"
        Me.GenerateReportBTN.UseVisualStyleBackColor = True
        '
        'usermanagementBTN
        '
        Me.usermanagementBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usermanagementBTN.ForeColor = System.Drawing.Color.Black
        Me.usermanagementBTN.Location = New System.Drawing.Point(38, 568)
        Me.usermanagementBTN.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.usermanagementBTN.Name = "usermanagementBTN"
        Me.usermanagementBTN.Size = New System.Drawing.Size(226, 34)
        Me.usermanagementBTN.TabIndex = 7
        Me.usermanagementBTN.Text = "User Management"
        Me.usermanagementBTN.UseVisualStyleBackColor = True
        '
        'InventoryManagementBtn
        '
        Me.InventoryManagementBtn.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InventoryManagementBtn.ForeColor = System.Drawing.Color.Black
        Me.InventoryManagementBtn.Location = New System.Drawing.Point(38, 340)
        Me.InventoryManagementBtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.InventoryManagementBtn.Name = "InventoryManagementBtn"
        Me.InventoryManagementBtn.Size = New System.Drawing.Size(226, 34)
        Me.InventoryManagementBtn.TabIndex = 6
        Me.InventoryManagementBtn.Text = "Inventory Management"
        Me.InventoryManagementBtn.UseVisualStyleBackColor = True
        '
        'recordStocksBTN
        '
        Me.recordStocksBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.recordStocksBTN.ForeColor = System.Drawing.Color.Black
        Me.recordStocksBTN.Location = New System.Drawing.Point(38, 444)
        Me.recordStocksBTN.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.recordStocksBTN.Name = "recordStocksBTN"
        Me.recordStocksBTN.Size = New System.Drawing.Size(226, 34)
        Me.recordStocksBTN.TabIndex = 5
        Me.recordStocksBTN.Text = "Record Stocks"
        Me.recordStocksBTN.UseVisualStyleBackColor = True
        '
        'StockInformationBtn
        '
        Me.StockInformationBtn.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StockInformationBtn.ForeColor = System.Drawing.Color.Black
        Me.StockInformationBtn.Location = New System.Drawing.Point(38, 390)
        Me.StockInformationBtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.StockInformationBtn.Name = "StockInformationBtn"
        Me.StockInformationBtn.Size = New System.Drawing.Size(226, 34)
        Me.StockInformationBtn.TabIndex = 9
        Me.StockInformationBtn.Text = "Stock Information"
        Me.StockInformationBtn.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.Panel1.Controls.Add(Me.sessionLbl)
        Me.Panel1.Controls.Add(Me.LogoutBTN)
        Me.Panel1.Controls.Add(Me.userProfilepicbox)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.brandLabel2)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.dashboardBtn)
        Me.Panel1.Controls.Add(Me.datetodayLbl)
        Me.Panel1.Controls.Add(Me.timeLbl)
        Me.Panel1.Controls.Add(Me.dateTxt)
        Me.Panel1.Controls.Add(Me.GenerateReportBTN)
        Me.Panel1.Controls.Add(Me.recordStocksBTN)
        Me.Panel1.Controls.Add(Me.timeTxt)
        Me.Panel1.Controls.Add(Me.usermanagementBTN)
        Me.Panel1.Controls.Add(Me.StockInformationBtn)
        Me.Panel1.Controls.Add(Me.nameLBL)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Role)
        Me.Panel1.Controls.Add(Me.InventoryManagementBtn)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.ForeColor = System.Drawing.Color.Beige
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(358, 857)
        Me.Panel1.TabIndex = 5
        '
        'sessionLbl
        '
        Me.sessionLbl.AutoSize = True
        Me.sessionLbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold)
        Me.sessionLbl.ForeColor = System.Drawing.Color.PaleGreen
        Me.sessionLbl.Location = New System.Drawing.Point(184, 683)
        Me.sessionLbl.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sessionLbl.Name = "sessionLbl"
        Me.sessionLbl.Size = New System.Drawing.Size(97, 19)
        Me.sessionLbl.TabIndex = 38
        Me.sessionLbl.Text = "Elapsed Time"
        '
        'LogoutBTN
        '
        Me.LogoutBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LogoutBTN.ForeColor = System.Drawing.Color.Black
        Me.LogoutBTN.Location = New System.Drawing.Point(40, 638)
        Me.LogoutBTN.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.LogoutBTN.Name = "LogoutBTN"
        Me.LogoutBTN.Size = New System.Drawing.Size(226, 34)
        Me.LogoutBTN.TabIndex = 37
        Me.LogoutBTN.Text = "Log out "
        Me.LogoutBTN.UseVisualStyleBackColor = True
        '
        'userProfilepicbox
        '
        Me.userProfilepicbox.BackColor = System.Drawing.SystemColors.ControlLight
        Me.userProfilepicbox.ErrorImage = Nothing
        Me.userProfilepicbox.Location = New System.Drawing.Point(38, 152)
        Me.userProfilepicbox.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.userProfilepicbox.Name = "userProfilepicbox"
        Me.userProfilepicbox.Size = New System.Drawing.Size(111, 101)
        Me.userProfilepicbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.userProfilepicbox.TabIndex = 36
        Me.userProfilepicbox.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 16.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(98, 71)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(181, 30)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Inventory System"
        '
        'brandLabel2
        '
        Me.brandLabel2.AutoSize = True
        Me.brandLabel2.Font = New System.Drawing.Font("Segoe UI", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.brandLabel2.ForeColor = System.Drawing.Color.White
        Me.brandLabel2.Location = New System.Drawing.Point(94, 28)
        Me.brandLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.brandLabel2.Name = "brandLabel2"
        Me.brandLabel2.Size = New System.Drawing.Size(256, 51)
        Me.brandLabel2.TabIndex = 34
        Me.brandLabel2.Text = "PocketBuddy"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(-13, 0)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(133, 130)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 7
        Me.PictureBox2.TabStop = False
        '
        'dashboardBtn
        '
        Me.dashboardBtn.BackColor = System.Drawing.Color.LightGray
        Me.dashboardBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.dashboardBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.dashboardBtn.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dashboardBtn.ForeColor = System.Drawing.Color.Black
        Me.dashboardBtn.Location = New System.Drawing.Point(38, 289)
        Me.dashboardBtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dashboardBtn.Name = "dashboardBtn"
        Me.dashboardBtn.Padding = New System.Windows.Forms.Padding(2, 0, 0, 0)
        Me.dashboardBtn.Size = New System.Drawing.Size(226, 34)
        Me.dashboardBtn.TabIndex = 32
        Me.dashboardBtn.Text = "Dashboard"
        Me.dashboardBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.dashboardBtn.UseVisualStyleBackColor = False
        '
        'datetodayLbl
        '
        Me.datetodayLbl.AutoSize = True
        Me.datetodayLbl.BackColor = System.Drawing.Color.Transparent
        Me.datetodayLbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.datetodayLbl.ForeColor = System.Drawing.Color.White
        Me.datetodayLbl.Location = New System.Drawing.Point(224, 702)
        Me.datetodayLbl.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.datetodayLbl.Name = "datetodayLbl"
        Me.datetodayLbl.Size = New System.Drawing.Size(63, 19)
        Me.datetodayLbl.TabIndex = 31
        Me.datetodayLbl.Text = "Sept123"
        '
        'timeLbl
        '
        Me.timeLbl.AutoSize = True
        Me.timeLbl.BackColor = System.Drawing.Color.Transparent
        Me.timeLbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timeLbl.ForeColor = System.Drawing.Color.White
        Me.timeLbl.Location = New System.Drawing.Point(78, 702)
        Me.timeLbl.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.timeLbl.Name = "timeLbl"
        Me.timeLbl.Size = New System.Drawing.Size(39, 19)
        Me.timeLbl.TabIndex = 28
        Me.timeLbl.Text = "1pm"
        '
        'dateTxt
        '
        Me.dateTxt.AutoSize = True
        Me.dateTxt.BackColor = System.Drawing.Color.Transparent
        Me.dateTxt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dateTxt.ForeColor = System.Drawing.Color.White
        Me.dateTxt.Location = New System.Drawing.Point(184, 702)
        Me.dateTxt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.dateTxt.Name = "dateTxt"
        Me.dateTxt.Size = New System.Drawing.Size(48, 19)
        Me.dateTxt.TabIndex = 27
        Me.dateTxt.Text = "Date :"
        '
        'timeTxt
        '
        Me.timeTxt.AutoSize = True
        Me.timeTxt.BackColor = System.Drawing.Color.Transparent
        Me.timeTxt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timeTxt.ForeColor = System.Drawing.Color.White
        Me.timeTxt.Location = New System.Drawing.Point(38, 702)
        Me.timeTxt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.timeTxt.Name = "timeTxt"
        Me.timeTxt.Size = New System.Drawing.Size(54, 19)
        Me.timeTxt.TabIndex = 25
        Me.timeTxt.Text = "Time : "
        '
        'Timer1
        '
        '
        'SessionTimer
        '
        Me.SessionTimer.Interval = 1000
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1443, 857)
        Me.Controls.Add(Me.Display)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "Dashboard"
        Me.Text = "Dashboard"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.userProfilepicbox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Role As Label
    Friend WithEvents nameLBL As Label
    Friend WithEvents Display As Panel
    Friend WithEvents recordStocksBTN As Button
    Friend WithEvents InventoryManagementBtn As Button
    Friend WithEvents usermanagementBTN As Button
    Friend WithEvents GenerateReportBTN As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents timeLbl As Label
    Friend WithEvents dateTxt As Label
    Friend WithEvents timeTxt As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents dateLbl As Label
    Friend WithEvents datetodayLbl As Label
    Friend WithEvents dashboardBtn As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents brandLabel2 As Label
    Friend WithEvents userProfilepicbox As PictureBox
    Friend WithEvents StockInformationBtn As Button
    Friend WithEvents LogoutBTN As Button
    Friend WithEvents SessionTimer As Timer
    Friend WithEvents sessionLbl As Label
End Class
