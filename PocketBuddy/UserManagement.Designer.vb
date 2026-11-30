<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim ChartArea4 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend4 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.usermanagementGrid = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column10 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Delete = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CancelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.useridBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.firstnameBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.middlenameBox = New System.Windows.Forms.TextBox()
        Me.lastnameBox = New System.Windows.Forms.TextBox()
        Me.ageBox = New System.Windows.Forms.TextBox()
        Me.usernameBox = New System.Windows.Forms.TextBox()
        Me.passwordBox = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.roleComboBox = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.confirmpasswordtxt = New System.Windows.Forms.Label()
        Me.confirmpassBox = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.StatusCBX = New System.Windows.Forms.ComboBox()
        Me.chtUsers = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.userPictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.filterRolesCBX = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.archiveBTN = New System.Windows.Forms.Button()
        Me.searchBtn = New System.Windows.Forms.Button()
        CType(Me.usermanagementGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.chtUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.userPictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'usermanagementGrid
        '
        Me.usermanagementGrid.AllowUserToAddRows = False
        Me.usermanagementGrid.AllowUserToDeleteRows = False
        Me.usermanagementGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.usermanagementGrid.BackgroundColor = System.Drawing.Color.Silver
        Me.usermanagementGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.usermanagementGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Column11, Me.Column10, Me.Column9, Me.Delete})
        Me.usermanagementGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.usermanagementGrid.Location = New System.Drawing.Point(0, 0)
        Me.usermanagementGrid.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.usermanagementGrid.Name = "usermanagementGrid"
        Me.usermanagementGrid.ReadOnly = True
        Me.usermanagementGrid.RowHeadersWidth = 51
        Me.usermanagementGrid.RowTemplate.Height = 24
        Me.usermanagementGrid.Size = New System.Drawing.Size(1644, 1019)
        Me.usermanagementGrid.TabIndex = 0
        '
        'Column1
        '
        Me.Column1.FillWeight = 19.59706!
        Me.Column1.HeaderText = "User ID"
        Me.Column1.MinimumWidth = 7
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.FillWeight = 15.41349!
        Me.Column2.HeaderText = "First Name"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.FillWeight = 15.41349!
        Me.Column3.HeaderText = "Middle Name"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.FillWeight = 15.41349!
        Me.Column4.HeaderText = "Last Name"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.FillWeight = 15.41349!
        Me.Column5.HeaderText = "Age"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        Me.Column6.FillWeight = 15.41349!
        Me.Column6.HeaderText = "Role"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column7
        '
        Me.Column7.FillWeight = 15.41349!
        Me.Column7.HeaderText = "Username"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column8
        '
        Me.Column8.FillWeight = 15.41349!
        Me.Column8.HeaderText = "Password"
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        '
        'Column11
        '
        Me.Column11.FillWeight = 15.41349!
        Me.Column11.HeaderText = "STATUS"
        Me.Column11.MinimumWidth = 6
        Me.Column11.Name = "Column11"
        Me.Column11.ReadOnly = True
        '
        'Column10
        '
        Me.Column10.FillWeight = 15.41349!
        Me.Column10.HeaderText = "User Image"
        Me.Column10.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch
        Me.Column10.MinimumWidth = 6
        Me.Column10.Name = "Column10"
        Me.Column10.ReadOnly = True
        Me.Column10.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Column9
        '
        Me.Column9.FillWeight = 15.41349!
        Me.Column9.HeaderText = "Edit"
        Me.Column9.MinimumWidth = 6
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        Me.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Delete
        '
        Me.Delete.FillWeight = 15.41349!
        Me.Delete.HeaderText = "Archive "
        Me.Delete.MinimumWidth = 6
        Me.Delete.Name = "Delete"
        Me.Delete.ReadOnly = True
        Me.Delete.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Delete.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.Silver
        Me.MenuStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddToolStripMenuItem, Me.UpdateToolStripMenuItem, Me.ClearToolStripMenuItem, Me.CancelToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(5, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1924, 36)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'AddToolStripMenuItem
        '
        Me.AddToolStripMenuItem.BackColor = System.Drawing.Color.Silver
        Me.AddToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.AddToolStripMenuItem.Name = "AddToolStripMenuItem"
        Me.AddToolStripMenuItem.Size = New System.Drawing.Size(64, 32)
        Me.AddToolStripMenuItem.Text = "Add"
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(94, 32)
        Me.UpdateToolStripMenuItem.Text = "Update"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(74, 32)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CancelToolStripMenuItem
        '
        Me.CancelToolStripMenuItem.ForeColor = System.Drawing.Color.Black
        Me.CancelToolStripMenuItem.Name = "CancelToolStripMenuItem"
        Me.CancelToolStripMenuItem.Size = New System.Drawing.Size(88, 32)
        Me.CancelToolStripMenuItem.Text = "Cancel"
        '
        'useridBox
        '
        Me.useridBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.useridBox.Location = New System.Drawing.Point(25, 257)
        Me.useridBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.useridBox.Name = "useridBox"
        Me.useridBox.ReadOnly = True
        Me.useridBox.Size = New System.Drawing.Size(184, 30)
        Me.useridBox.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(21, 221)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 23)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "User ID"
        '
        'firstnameBox
        '
        Me.firstnameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.firstnameBox.Location = New System.Drawing.Point(25, 326)
        Me.firstnameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.firstnameBox.Name = "firstnameBox"
        Me.firstnameBox.Size = New System.Drawing.Size(184, 30)
        Me.firstnameBox.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(21, 301)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 23)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "First Name"
        '
        'middlenameBox
        '
        Me.middlenameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.middlenameBox.Location = New System.Drawing.Point(25, 391)
        Me.middlenameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.middlenameBox.Name = "middlenameBox"
        Me.middlenameBox.Size = New System.Drawing.Size(184, 30)
        Me.middlenameBox.TabIndex = 6
        '
        'lastnameBox
        '
        Me.lastnameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lastnameBox.Location = New System.Drawing.Point(25, 463)
        Me.lastnameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.lastnameBox.Name = "lastnameBox"
        Me.lastnameBox.Size = New System.Drawing.Size(184, 30)
        Me.lastnameBox.TabIndex = 7
        '
        'ageBox
        '
        Me.ageBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ageBox.Location = New System.Drawing.Point(25, 524)
        Me.ageBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ageBox.Name = "ageBox"
        Me.ageBox.Size = New System.Drawing.Size(184, 30)
        Me.ageBox.TabIndex = 8
        '
        'usernameBox
        '
        Me.usernameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.usernameBox.Location = New System.Drawing.Point(25, 669)
        Me.usernameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.usernameBox.Name = "usernameBox"
        Me.usernameBox.Size = New System.Drawing.Size(184, 30)
        Me.usernameBox.TabIndex = 10
        '
        'passwordBox
        '
        Me.passwordBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.passwordBox.Location = New System.Drawing.Point(25, 738)
        Me.passwordBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.passwordBox.Name = "passwordBox"
        Me.passwordBox.Size = New System.Drawing.Size(184, 30)
        Me.passwordBox.TabIndex = 11
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(21, 367)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(119, 23)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Middle Name"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(21, 437)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 23)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Last Name"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(22, 500)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(42, 23)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "Age"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(22, 564)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 23)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Role"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(21, 645)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(89, 23)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Username"
        '
        'roleComboBox
        '
        Me.roleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.roleComboBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.roleComboBox.FormattingEnabled = True
        Me.roleComboBox.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.roleComboBox.Location = New System.Drawing.Point(25, 594)
        Me.roleComboBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.roleComboBox.Name = "roleComboBox"
        Me.roleComboBox.Size = New System.Drawing.Size(184, 31)
        Me.roleComboBox.TabIndex = 18
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(21, 712)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(85, 23)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Password"
        '
        'confirmpasswordtxt
        '
        Me.confirmpasswordtxt.AutoSize = True
        Me.confirmpasswordtxt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.confirmpasswordtxt.ForeColor = System.Drawing.Color.Black
        Me.confirmpasswordtxt.Location = New System.Drawing.Point(21, 779)
        Me.confirmpasswordtxt.Name = "confirmpasswordtxt"
        Me.confirmpasswordtxt.Size = New System.Drawing.Size(156, 23)
        Me.confirmpasswordtxt.TabIndex = 20
        Me.confirmpasswordtxt.Text = "Confirm Password"
        '
        'confirmpassBox
        '
        Me.confirmpassBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.confirmpassBox.Location = New System.Drawing.Point(25, 813)
        Me.confirmpassBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.confirmpassBox.Name = "confirmpassBox"
        Me.confirmpassBox.Size = New System.Drawing.Size(184, 30)
        Me.confirmpassBox.TabIndex = 19
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Silver
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.StatusCBX)
        Me.Panel1.Controls.Add(Me.chtUsers)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.userPictureBox1)
        Me.Panel1.Controls.Add(Me.roleComboBox)
        Me.Panel1.Controls.Add(Me.confirmpasswordtxt)
        Me.Panel1.Controls.Add(Me.useridBox)
        Me.Panel1.Controls.Add(Me.confirmpassBox)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.firstnameBox)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.middlenameBox)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.lastnameBox)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.ageBox)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.usernameBox)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.passwordBox)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 36)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(280, 1019)
        Me.Panel1.TabIndex = 21
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(23, 854)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(72, 23)
        Me.Label11.TabIndex = 38
        Me.Label11.Text = "STATUS"
        '
        'StatusCBX
        '
        Me.StatusCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.StatusCBX.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusCBX.FormattingEnabled = True
        Me.StatusCBX.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.StatusCBX.Location = New System.Drawing.Point(25, 878)
        Me.StatusCBX.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.StatusCBX.Name = "StatusCBX"
        Me.StatusCBX.Size = New System.Drawing.Size(184, 31)
        Me.StatusCBX.TabIndex = 37
        '
        'chtUsers
        '
        ChartArea4.Name = "ChartArea1"
        Me.chtUsers.ChartAreas.Add(ChartArea4)
        Legend4.Name = "Legend1"
        Me.chtUsers.Legends.Add(Legend4)
        Me.chtUsers.Location = New System.Drawing.Point(15, 1084)
        Me.chtUsers.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.chtUsers.Name = "chtUsers"
        Series4.ChartArea = "ChartArea1"
        Series4.Legend = "Legend1"
        Series4.Name = "Series1"
        Me.chtUsers.Series.Add(Series4)
        Me.chtUsers.Size = New System.Drawing.Size(233, 110)
        Me.chtUsers.TabIndex = 1
        Me.chtUsers.Text = "Chart1"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(23, 2)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(100, 23)
        Me.Label10.TabIndex = 22
        Me.Label10.Text = "User Image"
        '
        'userPictureBox1
        '
        Me.userPictureBox1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.userPictureBox1.ErrorImage = Nothing
        Me.userPictureBox1.Location = New System.Drawing.Point(25, 36)
        Me.userPictureBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.userPictureBox1.Name = "userPictureBox1"
        Me.userPictureBox1.Size = New System.Drawing.Size(196, 183)
        Me.userPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.userPictureBox1.TabIndex = 21
        Me.userPictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.RosyBrown
        Me.Panel2.Controls.Add(Me.usermanagementGrid)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(280, 36)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1644, 1019)
        Me.Panel2.TabIndex = 22
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'filterRolesCBX
        '
        Me.filterRolesCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.filterRolesCBX.FormattingEnabled = True
        Me.filterRolesCBX.Location = New System.Drawing.Point(344, 2)
        Me.filterRolesCBX.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.filterRolesCBX.Name = "filterRolesCBX"
        Me.filterRolesCBX.Size = New System.Drawing.Size(111, 24)
        Me.filterRolesCBX.TabIndex = 25
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(474, 2)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(114, 22)
        Me.txtSearch.TabIndex = 26
        '
        'archiveBTN
        '
        Me.archiveBTN.Location = New System.Drawing.Point(786, 2)
        Me.archiveBTN.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.archiveBTN.Name = "archiveBTN"
        Me.archiveBTN.Size = New System.Drawing.Size(164, 26)
        Me.archiveBTN.TabIndex = 27
        Me.archiveBTN.Text = "Archive Users"
        Me.archiveBTN.UseVisualStyleBackColor = True
        '
        'searchBtn
        '
        Me.searchBtn.Location = New System.Drawing.Point(607, 2)
        Me.searchBtn.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.searchBtn.Name = "searchBtn"
        Me.searchBtn.Size = New System.Drawing.Size(75, 23)
        Me.searchBtn.TabIndex = 28
        Me.searchBtn.Text = "Search"
        Me.searchBtn.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DimGray
        Me.ClientSize = New System.Drawing.Size(1924, 1055)
        Me.ControlBox = False
        Me.Controls.Add(Me.searchBtn)
        Me.Controls.Add(Me.archiveBTN)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.filterRolesCBX)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.usermanagementGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.chtUsers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.userPictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents usermanagementGrid As DataGridView
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AddToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents useridBox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents firstnameBox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents middlenameBox As TextBox
    Friend WithEvents lastnameBox As TextBox
    Friend WithEvents ageBox As TextBox
    Friend WithEvents usernameBox As TextBox
    Friend WithEvents passwordBox As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents roleComboBox As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents confirmpasswordtxt As Label
    Friend WithEvents confirmpassBox As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents userPictureBox1 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents CancelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents filterRolesCBX As ComboBox
    Friend WithEvents chtUsers As DataVisualization.Charting.Chart
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents StatusCBX As ComboBox
    Friend WithEvents archiveBTN As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Column11 As DataGridViewTextBoxColumn
    Friend WithEvents Column10 As DataGridViewImageColumn
    Friend WithEvents Column9 As DataGridViewButtonColumn
    Friend WithEvents Delete As DataGridViewButtonColumn
    Friend WithEvents searchBtn As Button
End Class
