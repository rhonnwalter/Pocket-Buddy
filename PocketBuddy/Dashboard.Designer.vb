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
        Me.Button3 = New System.Windows.Forms.Button()
        Me.usermanagementBTN = New System.Windows.Forms.Button()
        Me.InventoryManagementBtn = New System.Windows.Forms.Button()
        Me.recordStocksBTN = New System.Windows.Forms.Button()
        Me.StockInformationBtn = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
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
        Me.Label1.Location = New System.Drawing.Point(153, 226)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 23)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Name : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(153, 274)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 23)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Role : "
        '
        'Role
        '
        Me.Role.AutoSize = True
        Me.Role.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Role.ForeColor = System.Drawing.Color.White
        Me.Role.Location = New System.Drawing.Point(232, 274)
        Me.Role.Name = "Role"
        Me.Role.Size = New System.Drawing.Size(64, 23)
        Me.Role.TabIndex = 2
        Me.Role.Text = "Admin"
        '
        'nameLBL
        '
        Me.nameLBL.AutoSize = True
        Me.nameLBL.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nameLBL.ForeColor = System.Drawing.Color.White
        Me.nameLBL.Location = New System.Drawing.Point(232, 226)
        Me.nameLBL.Name = "nameLBL"
        Me.nameLBL.Size = New System.Drawing.Size(68, 23)
        Me.nameLBL.TabIndex = 3
        Me.nameLBL.Text = "Charles"
        '
        'Display
        '
        Me.Display.BackColor = System.Drawing.SystemColors.Info
        Me.Display.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Display.Location = New System.Drawing.Point(477, 0)
        Me.Display.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Display.Name = "Display"
        Me.Display.Size = New System.Drawing.Size(1447, 1055)
        Me.Display.TabIndex = 4
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(51, 750)
        Me.Button3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(301, 42)
        Me.Button3.TabIndex = 8
        Me.Button3.Text = "Generate Report"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'usermanagementBTN
        '
        Me.usermanagementBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usermanagementBTN.ForeColor = System.Drawing.Color.Black
        Me.usermanagementBTN.Location = New System.Drawing.Point(51, 822)
        Me.usermanagementBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.usermanagementBTN.Name = "usermanagementBTN"
        Me.usermanagementBTN.Size = New System.Drawing.Size(301, 42)
        Me.usermanagementBTN.TabIndex = 7
        Me.usermanagementBTN.Text = "User Management"
        Me.usermanagementBTN.UseVisualStyleBackColor = True
        '
        'InventoryManagementBtn
        '
        Me.InventoryManagementBtn.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InventoryManagementBtn.ForeColor = System.Drawing.Color.Black
        Me.InventoryManagementBtn.Location = New System.Drawing.Point(51, 473)
        Me.InventoryManagementBtn.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.InventoryManagementBtn.Name = "InventoryManagementBtn"
        Me.InventoryManagementBtn.Size = New System.Drawing.Size(301, 42)
        Me.InventoryManagementBtn.TabIndex = 6
        Me.InventoryManagementBtn.Text = "Inventory Management"
        Me.InventoryManagementBtn.UseVisualStyleBackColor = True
        '
        'recordStocksBTN
        '
        Me.recordStocksBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.recordStocksBTN.ForeColor = System.Drawing.Color.Black
        Me.recordStocksBTN.Location = New System.Drawing.Point(51, 615)
        Me.recordStocksBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.recordStocksBTN.Name = "recordStocksBTN"
        Me.recordStocksBTN.Size = New System.Drawing.Size(301, 42)
        Me.recordStocksBTN.TabIndex = 5
        Me.recordStocksBTN.Text = "Record Stocks"
        Me.recordStocksBTN.UseVisualStyleBackColor = True
        '
        'StockInformationBtn
        '
        Me.StockInformationBtn.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StockInformationBtn.ForeColor = System.Drawing.Color.Black
        Me.StockInformationBtn.Location = New System.Drawing.Point(51, 545)
        Me.StockInformationBtn.Name = "StockInformationBtn"
        Me.StockInformationBtn.Size = New System.Drawing.Size(301, 42)
        Me.StockInformationBtn.TabIndex = 9
        Me.StockInformationBtn.Text = "Stock Information"
        Me.StockInformationBtn.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.userProfilepicbox)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.brandLabel2)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.dashboardBtn)
        Me.Panel1.Controls.Add(Me.datetodayLbl)
        Me.Panel1.Controls.Add(Me.timeLbl)
        Me.Panel1.Controls.Add(Me.dateTxt)
        Me.Panel1.Controls.Add(Me.Button3)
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
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(477, 1055)
        Me.Panel1.TabIndex = 5
        '
        'userProfilepicbox
        '
        Me.userProfilepicbox.BackColor = System.Drawing.SystemColors.ControlLight
        Me.userProfilepicbox.ErrorImage = Nothing
        Me.userProfilepicbox.Location = New System.Drawing.Point(12, 226)
        Me.userProfilepicbox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.userProfilepicbox.Name = "userProfilepicbox"
        Me.userProfilepicbox.Size = New System.Drawing.Size(125, 114)
        Me.userProfilepicbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.userProfilepicbox.TabIndex = 36
        Me.userProfilepicbox.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 16.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(131, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(233, 38)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Inventory System"
        '
        'brandLabel2
        '
        Me.brandLabel2.AutoSize = True
        Me.brandLabel2.Font = New System.Drawing.Font("Segoe UI", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.brandLabel2.ForeColor = System.Drawing.Color.White
        Me.brandLabel2.Location = New System.Drawing.Point(125, 34)
        Me.brandLabel2.Name = "brandLabel2"
        Me.brandLabel2.Size = New System.Drawing.Size(316, 62)
        Me.brandLabel2.TabIndex = 34
        Me.brandLabel2.Text = "PocketBuddy"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(-17, 0)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(177, 160)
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
        Me.dashboardBtn.Location = New System.Drawing.Point(51, 406)
        Me.dashboardBtn.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dashboardBtn.Name = "dashboardBtn"
        Me.dashboardBtn.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.dashboardBtn.Size = New System.Drawing.Size(301, 42)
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
        Me.datetodayLbl.Location = New System.Drawing.Point(91, 986)
        Me.datetodayLbl.Name = "datetodayLbl"
        Me.datetodayLbl.Size = New System.Drawing.Size(77, 23)
        Me.datetodayLbl.TabIndex = 31
        Me.datetodayLbl.Text = "Sept123"
        '
        'timeLbl
        '
        Me.timeLbl.AutoSize = True
        Me.timeLbl.BackColor = System.Drawing.Color.Transparent
        Me.timeLbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timeLbl.ForeColor = System.Drawing.Color.White
        Me.timeLbl.Location = New System.Drawing.Point(91, 1022)
        Me.timeLbl.Name = "timeLbl"
        Me.timeLbl.Size = New System.Drawing.Size(47, 23)
        Me.timeLbl.TabIndex = 28
        Me.timeLbl.Text = "1pm"
        '
        'dateTxt
        '
        Me.dateTxt.AutoSize = True
        Me.dateTxt.BackColor = System.Drawing.Color.Transparent
        Me.dateTxt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dateTxt.ForeColor = System.Drawing.Color.White
        Me.dateTxt.Location = New System.Drawing.Point(8, 986)
        Me.dateTxt.Name = "dateTxt"
        Me.dateTxt.Size = New System.Drawing.Size(58, 23)
        Me.dateTxt.TabIndex = 27
        Me.dateTxt.Text = "Date :"
        '
        'timeTxt
        '
        Me.timeTxt.AutoSize = True
        Me.timeTxt.BackColor = System.Drawing.Color.Transparent
        Me.timeTxt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.timeTxt.ForeColor = System.Drawing.Color.White
        Me.timeTxt.Location = New System.Drawing.Point(8, 1022)
        Me.timeTxt.Name = "timeTxt"
        Me.timeTxt.Size = New System.Drawing.Size(65, 23)
        Me.timeTxt.TabIndex = 25
        Me.timeTxt.Text = "Time : "
        '
        'Timer1
        '
        '
        'Dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1924, 1055)
        Me.Controls.Add(Me.Display)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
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
    Friend WithEvents Button3 As Button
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
End Class
