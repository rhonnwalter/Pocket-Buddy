<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RecordStocks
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
        Me.pageLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.titleLabel = New System.Windows.Forms.Label()
        Me.fieldsPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.productCaption = New System.Windows.Forms.Label()
        Me.itemPicker = New System.Windows.Forms.ComboBox()
        Me.quantityCaption = New System.Windows.Forms.Label()
        Me.quantityPicker = New System.Windows.Forms.NumericUpDown()
        Me.stockLabel = New System.Windows.Forms.Label()
        Me.actionsPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.receiveButton = New System.Windows.Forms.Button()
        Me.sellButton = New System.Windows.Forms.Button()
        Me.historyGrid = New System.Windows.Forms.DataGridView()
        Me.categoryPicker = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pageLayout.SuspendLayout()
        Me.fieldsPanel.SuspendLayout()
        CType(Me.quantityPicker, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.actionsPanel.SuspendLayout()
        CType(Me.historyGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pageLayout
        '
        Me.pageLayout.BackColor = System.Drawing.Color.Silver
        Me.pageLayout.ColumnCount = 1
        Me.pageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pageLayout.Controls.Add(Me.titleLabel, 0, 0)
        Me.pageLayout.Controls.Add(Me.fieldsPanel, 0, 1)
        Me.pageLayout.Controls.Add(Me.actionsPanel, 0, 2)
        Me.pageLayout.Controls.Add(Me.historyGrid, 0, 3)
        Me.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pageLayout.Location = New System.Drawing.Point(0, 0)
        Me.pageLayout.Name = "pageLayout"
        Me.pageLayout.Padding = New System.Windows.Forms.Padding(28)
        Me.pageLayout.RowCount = 4
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pageLayout.Size = New System.Drawing.Size(1100, 720)
        Me.pageLayout.TabIndex = 0
        '
        'titleLabel
        '
        Me.titleLabel.BackColor = System.Drawing.Color.Silver
        Me.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.titleLabel.ForeColor = System.Drawing.Color.Black
        Me.titleLabel.Location = New System.Drawing.Point(31, 28)
        Me.titleLabel.Name = "titleLabel"
        Me.titleLabel.Size = New System.Drawing.Size(1038, 64)
        Me.titleLabel.TabIndex = 0
        Me.titleLabel.Text = "Stock movements"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'fieldsPanel
        '
        Me.fieldsPanel.Controls.Add(Me.productCaption)
        Me.fieldsPanel.Controls.Add(Me.itemPicker)
        Me.fieldsPanel.Controls.Add(Me.Label1)
        Me.fieldsPanel.Controls.Add(Me.categoryPicker)
        Me.fieldsPanel.Controls.Add(Me.quantityCaption)
        Me.fieldsPanel.Controls.Add(Me.quantityPicker)
        Me.fieldsPanel.Controls.Add(Me.stockLabel)
        Me.fieldsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fieldsPanel.Location = New System.Drawing.Point(31, 95)
        Me.fieldsPanel.Name = "fieldsPanel"
        Me.fieldsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.fieldsPanel.Size = New System.Drawing.Size(1038, 144)
        Me.fieldsPanel.TabIndex = 1
        '
        'productCaption
        '
        Me.productCaption.AutoSize = True
        Me.productCaption.ForeColor = System.Drawing.Color.Black
        Me.productCaption.Location = New System.Drawing.Point(3, 25)
        Me.productCaption.Margin = New System.Windows.Forms.Padding(3, 17, 2, 3)
        Me.productCaption.Name = "productCaption"
        Me.productCaption.Size = New System.Drawing.Size(70, 23)
        Me.productCaption.TabIndex = 0
        Me.productCaption.Text = "Product"
        '
        'itemPicker
        '
        Me.itemPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.itemPicker.Location = New System.Drawing.Point(78, 20)
        Me.itemPicker.Margin = New System.Windows.Forms.Padding(3, 12, 18, 3)
        Me.itemPicker.Name = "itemPicker"
        Me.itemPicker.Size = New System.Drawing.Size(280, 31)
        Me.itemPicker.TabIndex = 1
        '
        'quantityCaption
        '
        Me.quantityCaption.AutoSize = True
        Me.quantityCaption.ForeColor = System.Drawing.Color.Black
        Me.quantityCaption.Location = New System.Drawing.Point(617, 25)
        Me.quantityCaption.Margin = New System.Windows.Forms.Padding(3, 17, 2, 3)
        Me.quantityCaption.Name = "quantityCaption"
        Me.quantityCaption.Size = New System.Drawing.Size(76, 23)
        Me.quantityCaption.TabIndex = 2
        Me.quantityCaption.Text = "Quantity"
        '
        'quantityPicker
        '
        Me.quantityPicker.Location = New System.Drawing.Point(698, 20)
        Me.quantityPicker.Margin = New System.Windows.Forms.Padding(3, 12, 18, 3)
        Me.quantityPicker.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.quantityPicker.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.quantityPicker.Name = "quantityPicker"
        Me.quantityPicker.Size = New System.Drawing.Size(130, 30)
        Me.quantityPicker.TabIndex = 3
        Me.quantityPicker.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'stockLabel
        '
        Me.stockLabel.AutoSize = True
        Me.stockLabel.ForeColor = System.Drawing.Color.Black
        Me.stockLabel.Location = New System.Drawing.Point(849, 25)
        Me.stockLabel.Margin = New System.Windows.Forms.Padding(3, 17, 20, 3)
        Me.stockLabel.Name = "stockLabel"
        Me.stockLabel.Size = New System.Drawing.Size(156, 23)
        Me.stockLabel.TabIndex = 4
        Me.stockLabel.Text = "Available: loading..."
        '
        'actionsPanel
        '
        Me.actionsPanel.Controls.Add(Me.receiveButton)
        Me.actionsPanel.Controls.Add(Me.sellButton)
        Me.actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.actionsPanel.Location = New System.Drawing.Point(31, 245)
        Me.actionsPanel.Name = "actionsPanel"
        Me.actionsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.actionsPanel.Size = New System.Drawing.Size(1038, 64)
        Me.actionsPanel.TabIndex = 2
        '
        'receiveButton
        '
        Me.receiveButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.receiveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.receiveButton.ForeColor = System.Drawing.Color.White
        Me.receiveButton.Location = New System.Drawing.Point(3, 11)
        Me.receiveButton.Name = "receiveButton"
        Me.receiveButton.Size = New System.Drawing.Size(170, 42)
        Me.receiveButton.TabIndex = 0
        Me.receiveButton.Text = "Receive stock"
        Me.receiveButton.UseVisualStyleBackColor = False
        '
        'sellButton
        '
        Me.sellButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(190, Byte), Integer), CType(CType(75, Byte), Integer), CType(CType(65, Byte), Integer))
        Me.sellButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sellButton.ForeColor = System.Drawing.Color.White
        Me.sellButton.Location = New System.Drawing.Point(188, 11)
        Me.sellButton.Margin = New System.Windows.Forms.Padding(12, 3, 3, 3)
        Me.sellButton.Name = "sellButton"
        Me.sellButton.Size = New System.Drawing.Size(170, 42)
        Me.sellButton.TabIndex = 1
        Me.sellButton.Text = "Record sale"
        Me.sellButton.UseVisualStyleBackColor = False
        '
        'historyGrid
        '
        Me.historyGrid.AllowUserToAddRows = False
        Me.historyGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.historyGrid.BackgroundColor = System.Drawing.Color.White
        Me.historyGrid.ColumnHeadersHeight = 29
        Me.historyGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.historyGrid.Location = New System.Drawing.Point(31, 315)
        Me.historyGrid.Name = "historyGrid"
        Me.historyGrid.ReadOnly = True
        Me.historyGrid.RowHeadersVisible = False
        Me.historyGrid.RowHeadersWidth = 51
        Me.historyGrid.Size = New System.Drawing.Size(1038, 374)
        Me.historyGrid.TabIndex = 1
        '
        'categoryPicker
        '
        Me.categoryPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.categoryPicker.Location = New System.Drawing.Point(463, 20)
        Me.categoryPicker.Margin = New System.Windows.Forms.Padding(3, 12, 18, 3)
        Me.categoryPicker.Name = "categoryPicker"
        Me.categoryPicker.Size = New System.Drawing.Size(133, 31)
        Me.categoryPicker.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(379, 25)
        Me.Label1.Margin = New System.Windows.Forms.Padding(3, 17, 2, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 23)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Category"
        '
        'RecordStocks
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.pageLayout)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "RecordStocks"
        Me.Text = "Record Stocks"
        Me.pageLayout.ResumeLayout(False)
        Me.fieldsPanel.ResumeLayout(False)
        Me.fieldsPanel.PerformLayout()
        CType(Me.quantityPicker, System.ComponentModel.ISupportInitialize).EndInit()
        Me.actionsPanel.ResumeLayout(False)
        CType(Me.historyGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pageLayout As TableLayoutPanel
    Friend WithEvents titleLabel As Label
    Friend WithEvents fieldsPanel As FlowLayoutPanel
    Friend WithEvents productCaption As Label
    Friend WithEvents itemPicker As ComboBox
    Friend WithEvents quantityCaption As Label
    Friend WithEvents quantityPicker As NumericUpDown
    Friend WithEvents stockLabel As Label
    Friend WithEvents actionsPanel As FlowLayoutPanel
    Friend WithEvents receiveButton As Button
    Friend WithEvents sellButton As Button
    Friend WithEvents historyGrid As DataGridView
    Friend WithEvents categoryPicker As ComboBox
    Friend WithEvents Label1 As Label
End Class
