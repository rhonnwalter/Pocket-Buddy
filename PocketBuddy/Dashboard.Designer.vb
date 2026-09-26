<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Role = New System.Windows.Forms.Label()
        Me.nameLBL = New System.Windows.Forms.Label()
        Me.Display = New System.Windows.Forms.Panel()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.usermanagementBTN = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.recordStocksBTN = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.brandTitle = New System.Windows.Forms.Label()
        Me.timeLbl = New System.Windows.Forms.Label()
        Me.dateTxt = New System.Windows.Forms.Label()
        Me.timeTxt = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.datetodayLbl = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(12, 114)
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
        Me.Label2.Location = New System.Drawing.Point(12, 161)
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
        Me.Role.Location = New System.Drawing.Point(91, 161)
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
        Me.nameLBL.Location = New System.Drawing.Point(91, 114)
        Me.nameLBL.Name = "nameLBL"
        Me.nameLBL.Size = New System.Drawing.Size(68, 23)
        Me.nameLBL.TabIndex = 3
        Me.nameLBL.Text = "Charles"
        '
        'Display
        '
        Me.Display.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.Display.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Display.Location = New System.Drawing.Point(403, 0)
        Me.Display.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Display.Name = "Display"
        Me.Display.Size = New System.Drawing.Size(1521, 1055)
        Me.Display.TabIndex = 4
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Black
        Me.Button3.Location = New System.Drawing.Point(35, 480)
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
        Me.usermanagementBTN.Location = New System.Drawing.Point(35, 583)
        Me.usermanagementBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.usermanagementBTN.Name = "usermanagementBTN"
        Me.usermanagementBTN.Size = New System.Drawing.Size(301, 42)
        Me.usermanagementBTN.TabIndex = 7
        Me.usermanagementBTN.Text = "User Management"
        Me.usermanagementBTN.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Black
        Me.Button1.Location = New System.Drawing.Point(35, 295)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(301, 42)
        Me.Button1.TabIndex = 6
        Me.Button1.Text = "Inventory Management"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'recordStocksBTN
        '
        Me.recordStocksBTN.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.recordStocksBTN.ForeColor = System.Drawing.Color.Black
        Me.recordStocksBTN.Location = New System.Drawing.Point(35, 391)
        Me.recordStocksBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.recordStocksBTN.Name = "recordStocksBTN"
        Me.recordStocksBTN.Size = New System.Drawing.Size(301, 42)
        Me.recordStocksBTN.TabIndex = 5
        Me.recordStocksBTN.Text = "Record Stocks"
        Me.recordStocksBTN.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.datetodayLbl)
        Me.Panel1.Controls.Add(Me.brandTitle)
        Me.Panel1.Controls.Add(Me.timeLbl)
        Me.Panel1.Controls.Add(Me.dateTxt)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Controls.Add(Me.recordStocksBTN)
        Me.Panel1.Controls.Add(Me.timeTxt)
        Me.Panel1.Controls.Add(Me.usermanagementBTN)
        Me.Panel1.Controls.Add(Me.nameLBL)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Role)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(403, 1055)
        Me.Panel1.TabIndex = 5
        '
        'brandTitle
        '
        Me.brandTitle.AutoSize = True
        Me.brandTitle.Font = New System.Drawing.Font("Segoe UI", 31.0!, System.Drawing.FontStyle.Bold)
        Me.brandTitle.ForeColor = System.Drawing.Color.White
        Me.brandTitle.Location = New System.Drawing.Point(3, 0)
        Me.brandTitle.Name = "brandTitle"
        Me.brandTitle.Size = New System.Drawing.Size(349, 70)
        Me.brandTitle.TabIndex = 29
        Me.brandTitle.Text = "PocketBuddy"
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
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Role As Label
    Friend WithEvents nameLBL As Label
    Friend WithEvents Display As Panel
    Friend WithEvents recordStocksBTN As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents usermanagementBTN As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents timeLbl As Label
    Friend WithEvents dateTxt As Label
    Friend WithEvents timeTxt As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents brandTitle As Label
    Friend WithEvents dateLbl As Label
    Friend WithEvents datetodayLbl As Label
End Class
