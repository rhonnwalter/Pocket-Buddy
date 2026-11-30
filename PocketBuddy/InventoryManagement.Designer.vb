<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InventoryManagement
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CancelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.addCategoryBTN = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.IsActiveCBX = New System.Windows.Forms.ComboBox()
        Me.ItemIDbox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.productPicturebox = New System.Windows.Forms.PictureBox()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.itemnameBox = New System.Windows.Forms.TextBox()
        Me.categorynamelbl = New System.Windows.Forms.Label()
        Me.itempriceBox = New System.Windows.Forms.TextBox()
        Me.quantityOnHandBox = New System.Windows.Forms.TextBox()
        Me.InventoryManagementGrid = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Edit = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.filterCategoryCBX = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.archiveBTN = New System.Windows.Forms.Button()
        Me.searchBtn = New System.Windows.Forms.Button()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.productPicturebox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.InventoryManagementGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.MenuStrip1.TabIndex = 2
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'AddToolStripMenuItem
        '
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
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Silver
        Me.Panel1.Controls.Add(Me.addCategoryBTN)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.IsActiveCBX)
        Me.Panel1.Controls.Add(Me.ItemIDbox)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.productPicturebox)
        Me.Panel1.Controls.Add(Me.cmbCategory)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.itemnameBox)
        Me.Panel1.Controls.Add(Me.categorynamelbl)
        Me.Panel1.Controls.Add(Me.itempriceBox)
        Me.Panel1.Controls.Add(Me.quantityOnHandBox)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 36)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(365, 1019)
        Me.Panel1.TabIndex = 3
        '
        'addCategoryBTN
        '
        Me.addCategoryBTN.Location = New System.Drawing.Point(163, 537)
        Me.addCategoryBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.addCategoryBTN.Name = "addCategoryBTN"
        Me.addCategoryBTN.Size = New System.Drawing.Size(64, 32)
        Me.addCategoryBTN.TabIndex = 38
        Me.addCategoryBTN.Text = "+"
        Me.addCategoryBTN.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(27, 788)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 23)
        Me.Label6.TabIndex = 37
        Me.Label6.Text = "Is Active"
        '
        'IsActiveCBX
        '
        Me.IsActiveCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.IsActiveCBX.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IsActiveCBX.FormattingEnabled = True
        Me.IsActiveCBX.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.IsActiveCBX.Location = New System.Drawing.Point(33, 814)
        Me.IsActiveCBX.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.IsActiveCBX.Name = "IsActiveCBX"
        Me.IsActiveCBX.Size = New System.Drawing.Size(184, 31)
        Me.IsActiveCBX.TabIndex = 36
        '
        'ItemIDbox
        '
        Me.ItemIDbox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemIDbox.Location = New System.Drawing.Point(33, 359)
        Me.ItemIDbox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ItemIDbox.Name = "ItemIDbox"
        Me.ItemIDbox.ReadOnly = True
        Me.ItemIDbox.Size = New System.Drawing.Size(184, 30)
        Me.ItemIDbox.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(29, 322)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 23)
        Me.Label2.TabIndex = 34
        Me.Label2.Text = "Item Id"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(29, 59)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(128, 23)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "Product Image"
        '
        'productPicturebox
        '
        Me.productPicturebox.BackColor = System.Drawing.SystemColors.ControlLight
        Me.productPicturebox.ErrorImage = Nothing
        Me.productPicturebox.Location = New System.Drawing.Point(32, 108)
        Me.productPicturebox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.productPicturebox.Name = "productPicturebox"
        Me.productPicturebox.Size = New System.Drawing.Size(209, 191)
        Me.productPicturebox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.productPicturebox.TabIndex = 31
        Me.productPicturebox.TabStop = False
        '
        'cmbCategory
        '
        Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCategory.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.cmbCategory.Location = New System.Drawing.Point(33, 537)
        Me.cmbCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(124, 31)
        Me.cmbCategory.TabIndex = 30
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(28, 583)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 23)
        Me.Label3.TabIndex = 26
        Me.Label3.Text = "Item Price"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(29, 502)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 23)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Category "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(28, 667)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(156, 23)
        Me.Label4.TabIndex = 27
        Me.Label4.Text = "Quantity On Hand"
        '
        'itemnameBox
        '
        Me.itemnameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.itemnameBox.Location = New System.Drawing.Point(32, 439)
        Me.itemnameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.itemnameBox.Name = "itemnameBox"
        Me.itemnameBox.Size = New System.Drawing.Size(184, 30)
        Me.itemnameBox.TabIndex = 21
        '
        'categorynamelbl
        '
        Me.categorynamelbl.AutoSize = True
        Me.categorynamelbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.categorynamelbl.ForeColor = System.Drawing.Color.Black
        Me.categorynamelbl.Location = New System.Drawing.Point(28, 414)
        Me.categorynamelbl.Name = "categorynamelbl"
        Me.categorynamelbl.Size = New System.Drawing.Size(99, 23)
        Me.categorynamelbl.TabIndex = 22
        Me.categorynamelbl.Text = "Item Name"
        '
        'itempriceBox
        '
        Me.itempriceBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.itempriceBox.Location = New System.Drawing.Point(32, 609)
        Me.itempriceBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.itempriceBox.Name = "itempriceBox"
        Me.itempriceBox.Size = New System.Drawing.Size(184, 30)
        Me.itempriceBox.TabIndex = 23
        '
        'quantityOnHandBox
        '
        Me.quantityOnHandBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantityOnHandBox.Location = New System.Drawing.Point(32, 692)
        Me.quantityOnHandBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.quantityOnHandBox.Name = "quantityOnHandBox"
        Me.quantityOnHandBox.Size = New System.Drawing.Size(184, 30)
        Me.quantityOnHandBox.TabIndex = 24
        '
        'InventoryManagementGrid
        '
        Me.InventoryManagementGrid.AllowUserToAddRows = False
        Me.InventoryManagementGrid.AllowUserToDeleteRows = False
        Me.InventoryManagementGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.InventoryManagementGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.InventoryManagementGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Edit, Me.Column9})
        Me.InventoryManagementGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.InventoryManagementGrid.Location = New System.Drawing.Point(365, 36)
        Me.InventoryManagementGrid.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.InventoryManagementGrid.Name = "InventoryManagementGrid"
        Me.InventoryManagementGrid.ReadOnly = True
        Me.InventoryManagementGrid.RowHeadersWidth = 51
        Me.InventoryManagementGrid.Size = New System.Drawing.Size(1559, 1019)
        Me.InventoryManagementGrid.TabIndex = 4
        '
        'Column1
        '
        Me.Column1.HeaderText = "Item ID"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.HeaderText = "Item Name"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.HeaderText = "Category ID"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.HeaderText = "Category Name"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.HeaderText = "Item Price"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column6
        '
        Me.Column6.HeaderText = "Quantity On Hand"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        '
        'Column7
        '
        Me.Column7.HeaderText = "Is Active"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        '
        'Column8
        '
        Me.Column8.HeaderText = "Product Image"
        Me.Column8.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        Me.Column8.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Edit
        '
        Me.Edit.HeaderText = "Edit"
        Me.Edit.MinimumWidth = 6
        Me.Edit.Name = "Edit"
        Me.Edit.ReadOnly = True
        Me.Edit.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Edit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'Column9
        '
        Me.Column9.HeaderText = "Archive"
        Me.Column9.MinimumWidth = 6
        Me.Column9.Name = "Column9"
        Me.Column9.ReadOnly = True
        Me.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'filterCategoryCBX
        '
        Me.filterCategoryCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.filterCategoryCBX.FormattingEnabled = True
        Me.filterCategoryCBX.Location = New System.Drawing.Point(419, 0)
        Me.filterCategoryCBX.Margin = New System.Windows.Forms.Padding(4)
        Me.filterCategoryCBX.Name = "filterCategoryCBX"
        Me.filterCategoryCBX.Size = New System.Drawing.Size(111, 24)
        Me.filterCategoryCBX.TabIndex = 26
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(563, 0)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(100, 22)
        Me.txtSearch.TabIndex = 27
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'archiveBTN
        '
        Me.archiveBTN.Location = New System.Drawing.Point(843, -1)
        Me.archiveBTN.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.archiveBTN.Name = "archiveBTN"
        Me.archiveBTN.Size = New System.Drawing.Size(165, 24)
        Me.archiveBTN.TabIndex = 38
        Me.archiveBTN.Text = "View Archive Items"
        Me.archiveBTN.UseVisualStyleBackColor = True
        '
        'searchBtn
        '
        Me.searchBtn.Location = New System.Drawing.Point(684, 0)
        Me.searchBtn.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.searchBtn.Name = "searchBtn"
        Me.searchBtn.Size = New System.Drawing.Size(103, 24)
        Me.searchBtn.TabIndex = 39
        Me.searchBtn.Text = "Search"
        Me.searchBtn.UseVisualStyleBackColor = True
        '
        'InventoryManagement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1924, 1055)
        Me.Controls.Add(Me.searchBtn)
        Me.Controls.Add(Me.archiveBTN)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.filterCategoryCBX)
        Me.Controls.Add(Me.InventoryManagementGrid)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "InventoryManagement"
        Me.Text = "InventoryManagement"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.productPicturebox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.InventoryManagementGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AddToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CancelToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents InventoryManagementGrid As DataGridView
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents itemnameBox As TextBox
    Friend WithEvents categorynamelbl As Label
    Friend WithEvents itempriceBox As TextBox
    Friend WithEvents quantityOnHandBox As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents productPicturebox As PictureBox
    Friend WithEvents filterCategoryCBX As ComboBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents ItemIDbox As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents IsActiveCBX As ComboBox
    Friend WithEvents archiveBTN As Button
    Friend WithEvents addCategoryBTN As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewImageColumn
    Friend WithEvents Edit As DataGridViewButtonColumn
    Friend WithEvents Column9 As DataGridViewButtonColumn
    Friend WithEvents searchBtn As Button
End Class
