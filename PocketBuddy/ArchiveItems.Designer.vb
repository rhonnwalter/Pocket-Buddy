<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ArchiveItems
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
        Me.archiveGrid = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.IsActiveCBX = New System.Windows.Forms.ComboBox()
        Me.ItemIDbox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.productPicturebox = New System.Windows.Forms.PictureBox()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.itemnameBox = New System.Windows.Forms.TextBox()
        Me.quantitystockedBox = New System.Windows.Forms.TextBox()
        Me.categorynamelbl = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.itempriceBox = New System.Windows.Forms.TextBox()
        Me.quantitysoldBox = New System.Windows.Forms.TextBox()
        CType(Me.archiveGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.productPicturebox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'archiveGrid
        '
        Me.archiveGrid.AllowUserToAddRows = False
        Me.archiveGrid.AllowUserToDeleteRows = False
        Me.archiveGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.archiveGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5, Me.Column6, Me.Column7, Me.Column8})
        Me.archiveGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.archiveGrid.Location = New System.Drawing.Point(0, 0)
        Me.archiveGrid.Name = "archiveGrid"
        Me.archiveGrid.ReadOnly = True
        Me.archiveGrid.RowHeadersWidth = 51
        Me.archiveGrid.RowTemplate.Height = 24
        Me.archiveGrid.Size = New System.Drawing.Size(1902, 1033)
        Me.archiveGrid.TabIndex = 0
        '
        'Column1
        '
        Me.Column1.HeaderText = "Item ID"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        Me.Column1.Width = 125
        '
        'Column2
        '
        Me.Column2.HeaderText = "Item Name"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        Me.Column2.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "Category ID"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        Me.Column3.Width = 125
        '
        'Column4
        '
        Me.Column4.HeaderText = "Item Price"
        Me.Column4.MinimumWidth = 6
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        Me.Column4.Width = 125
        '
        'Column5
        '
        Me.Column5.HeaderText = "Quantity Sold"
        Me.Column5.MinimumWidth = 6
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 125
        '
        'Column6
        '
        Me.Column6.HeaderText = "Quantity Stocked"
        Me.Column6.MinimumWidth = 6
        Me.Column6.Name = "Column6"
        Me.Column6.ReadOnly = True
        Me.Column6.Width = 125
        '
        'Column7
        '
        Me.Column7.HeaderText = "Product Image"
        Me.Column7.MinimumWidth = 6
        Me.Column7.Name = "Column7"
        Me.Column7.ReadOnly = True
        Me.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Column7.Width = 125
        '
        'Column8
        '
        Me.Column8.HeaderText = "Restore"
        Me.Column8.MinimumWidth = 6
        Me.Column8.Name = "Column8"
        Me.Column8.ReadOnly = True
        Me.Column8.Width = 125
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Info
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.IsActiveCBX)
        Me.Panel1.Controls.Add(Me.ItemIDbox)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.productPicturebox)
        Me.Panel1.Controls.Add(Me.cmbCategory)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.itemnameBox)
        Me.Panel1.Controls.Add(Me.quantitystockedBox)
        Me.Panel1.Controls.Add(Me.categorynamelbl)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.itempriceBox)
        Me.Panel1.Controls.Add(Me.quantitysoldBox)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(280, 1033)
        Me.Panel1.TabIndex = 22
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.Desktop
        Me.Label6.Location = New System.Drawing.Point(27, 708)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(77, 23)
        Me.Label6.TabIndex = 52
        Me.Label6.Text = "Is Active"
        '
        'IsActiveCBX
        '
        Me.IsActiveCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.IsActiveCBX.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IsActiveCBX.FormattingEnabled = True
        Me.IsActiveCBX.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.IsActiveCBX.Location = New System.Drawing.Point(31, 733)
        Me.IsActiveCBX.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.IsActiveCBX.Name = "IsActiveCBX"
        Me.IsActiveCBX.Size = New System.Drawing.Size(184, 31)
        Me.IsActiveCBX.TabIndex = 51
        '
        'ItemIDbox
        '
        Me.ItemIDbox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ItemIDbox.Location = New System.Drawing.Point(31, 280)
        Me.ItemIDbox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.ItemIDbox.Name = "ItemIDbox"
        Me.ItemIDbox.ReadOnly = True
        Me.ItemIDbox.Size = New System.Drawing.Size(184, 30)
        Me.ItemIDbox.TabIndex = 50
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(27, 242)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 23)
        Me.Label2.TabIndex = 49
        Me.Label2.Text = "Item Id"
        '
        'productPicturebox
        '
        Me.productPicturebox.BackColor = System.Drawing.SystemColors.ControlLight
        Me.productPicturebox.ErrorImage = Nothing
        Me.productPicturebox.Location = New System.Drawing.Point(30, 28)
        Me.productPicturebox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.productPicturebox.Name = "productPicturebox"
        Me.productPicturebox.Size = New System.Drawing.Size(209, 191)
        Me.productPicturebox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.productPicturebox.TabIndex = 48
        Me.productPicturebox.TabStop = False
        '
        'cmbCategory
        '
        Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCategory.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Items.AddRange(New Object() {"Admin", "Staff"})
        Me.cmbCategory.Location = New System.Drawing.Point(31, 456)
        Me.cmbCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(184, 31)
        Me.cmbCategory.TabIndex = 47
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(26, 504)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(91, 23)
        Me.Label3.TabIndex = 44
        Me.Label3.Text = "Item Price"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(27, 422)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(89, 23)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Category "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(26, 574)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(121, 23)
        Me.Label4.TabIndex = 45
        Me.Label4.Text = "Quantity Sold"
        '
        'itemnameBox
        '
        Me.itemnameBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.itemnameBox.Location = New System.Drawing.Point(30, 359)
        Me.itemnameBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.itemnameBox.Name = "itemnameBox"
        Me.itemnameBox.Size = New System.Drawing.Size(184, 30)
        Me.itemnameBox.TabIndex = 39
        '
        'quantitystockedBox
        '
        Me.quantitystockedBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantitystockedBox.Location = New System.Drawing.Point(30, 661)
        Me.quantitystockedBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.quantitystockedBox.Name = "quantitystockedBox"
        Me.quantitystockedBox.Size = New System.Drawing.Size(184, 30)
        Me.quantitystockedBox.TabIndex = 43
        '
        'categorynamelbl
        '
        Me.categorynamelbl.AutoSize = True
        Me.categorynamelbl.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.categorynamelbl.ForeColor = System.Drawing.Color.Black
        Me.categorynamelbl.Location = New System.Drawing.Point(26, 334)
        Me.categorynamelbl.Name = "categorynamelbl"
        Me.categorynamelbl.Size = New System.Drawing.Size(99, 23)
        Me.categorynamelbl.TabIndex = 40
        Me.categorynamelbl.Text = "Item Name"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.Desktop
        Me.Label5.Location = New System.Drawing.Point(27, 637)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(150, 23)
        Me.Label5.TabIndex = 46
        Me.Label5.Text = "Quantity Stocked"
        '
        'itempriceBox
        '
        Me.itempriceBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.itempriceBox.Location = New System.Drawing.Point(30, 529)
        Me.itempriceBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.itempriceBox.Name = "itempriceBox"
        Me.itempriceBox.Size = New System.Drawing.Size(184, 30)
        Me.itempriceBox.TabIndex = 41
        '
        'quantitysoldBox
        '
        Me.quantitysoldBox.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.quantitysoldBox.Location = New System.Drawing.Point(30, 600)
        Me.quantitysoldBox.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.quantitysoldBox.Name = "quantitysoldBox"
        Me.quantitysoldBox.Size = New System.Drawing.Size(184, 30)
        Me.quantitysoldBox.TabIndex = 42
        '
        'ArchiveItems
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1902, 1033)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.archiveGrid)
        Me.Name = "ArchiveItems"
        Me.Text = "ArchiveItems"
        CType(Me.archiveGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.productPicturebox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents archiveGrid As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewImageColumn
    Friend WithEvents Column8 As DataGridViewButtonColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents IsActiveCBX As ComboBox
    Friend WithEvents ItemIDbox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents productPicturebox As PictureBox
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents itemnameBox As TextBox
    Friend WithEvents quantitystockedBox As TextBox
    Friend WithEvents categorynamelbl As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents itempriceBox As TextBox
    Friend WithEvents quantitysoldBox As TextBox
End Class
