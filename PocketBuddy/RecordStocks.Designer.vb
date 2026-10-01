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
        Me.pageLayout.SuspendLayout()
        Me.fieldsPanel.SuspendLayout()
        CType(Me.quantityPicker, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.actionsPanel.SuspendLayout()
        CType(Me.historyGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pageLayout
        '
        Me.pageLayout.ColumnCount = 1
        Me.pageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pageLayout.Controls.Add(Me.titleLabel, 0, 0)
        Me.pageLayout.Controls.Add(Me.fieldsPanel, 0, 1)
        Me.pageLayout.Controls.Add(Me.actionsPanel, 0, 2)
        Me.pageLayout.Controls.Add(Me.historyGrid, 0, 3)
        Me.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.titleLabel.ForeColor = System.Drawing.Color.FromArgb(20, 59, 55)
        Me.titleLabel.Text = "Stock movements"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'fieldsPanel
        '
        Me.fieldsPanel.Controls.Add(Me.productCaption)
        Me.fieldsPanel.Controls.Add(Me.itemPicker)
        Me.fieldsPanel.Controls.Add(Me.quantityCaption)
        Me.fieldsPanel.Controls.Add(Me.quantityPicker)
        Me.fieldsPanel.Controls.Add(Me.stockLabel)
        Me.fieldsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fieldsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.fieldsPanel.WrapContents = True
        '
        'productCaption
        '
        Me.productCaption.AutoSize = True
        Me.productCaption.Margin = New System.Windows.Forms.Padding(3, 17, 2, 3)
        Me.productCaption.Text = "Product"
        '
        'itemPicker
        '
        Me.itemPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.itemPicker.Margin = New System.Windows.Forms.Padding(3, 12, 18, 3)
        Me.itemPicker.Width = 280
        '
        'quantityCaption
        '
        Me.quantityCaption.AutoSize = True
        Me.quantityCaption.Margin = New System.Windows.Forms.Padding(3, 17, 2, 3)
        Me.quantityCaption.Text = "Quantity"
        '
        'quantityPicker
        '
        Me.quantityPicker.Margin = New System.Windows.Forms.Padding(3, 12, 18, 3)
        Me.quantityPicker.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.quantityPicker.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.quantityPicker.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.quantityPicker.Width = 130
        '
        'stockLabel
        '
        Me.stockLabel.AutoSize = True
        Me.stockLabel.Margin = New System.Windows.Forms.Padding(3, 17, 20, 3)
        Me.stockLabel.Text = "Available: loading..."
        '
        'actionsPanel
        '
        Me.actionsPanel.Controls.Add(Me.receiveButton)
        Me.actionsPanel.Controls.Add(Me.sellButton)
        Me.actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.actionsPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        '
        'receiveButton
        '
        Me.receiveButton.BackColor = System.Drawing.Color.FromArgb(20, 94, 81)
        Me.receiveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.receiveButton.ForeColor = System.Drawing.Color.White
        Me.receiveButton.Size = New System.Drawing.Size(170, 42)
        Me.receiveButton.Text = "Receive stock"
        Me.receiveButton.UseVisualStyleBackColor = False
        '
        'sellButton
        '
        Me.sellButton.BackColor = System.Drawing.Color.FromArgb(190, 75, 65)
        Me.sellButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sellButton.ForeColor = System.Drawing.Color.White
        Me.sellButton.Margin = New System.Windows.Forms.Padding(12, 3, 3, 3)
        Me.sellButton.Size = New System.Drawing.Size(170, 42)
        Me.sellButton.Text = "Record sale"
        Me.sellButton.UseVisualStyleBackColor = False
        '
        'historyGrid
        '
        Me.historyGrid.AllowUserToAddRows = False
        Me.historyGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.historyGrid.BackgroundColor = System.Drawing.Color.White
        Me.historyGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.historyGrid.ReadOnly = True
        Me.historyGrid.RowHeadersVisible = False
        Me.historyGrid.Size = New System.Drawing.Size(1044, 380)
        Me.historyGrid.TabIndex = 1
        '
        'RecordStocks
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.Controls.Add(Me.pageLayout)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular)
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
End Class
