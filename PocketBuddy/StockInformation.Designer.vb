<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StockInformation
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
        Me.summaryLayout = New System.Windows.Forms.TableLayoutPanel()
        Me.productsCard = New System.Windows.Forms.Panel()
        Me.productsValue = New System.Windows.Forms.Label()
        Me.productsCaption = New System.Windows.Forms.Label()
        Me.availableCard = New System.Windows.Forms.Panel()
        Me.availableValue = New System.Windows.Forms.Label()
        Me.availableCaption = New System.Windows.Forms.Label()
        Me.receivedCard = New System.Windows.Forms.Panel()
        Me.receivedValue = New System.Windows.Forms.Label()
        Me.receivedCaption = New System.Windows.Forms.Label()
        Me.soldCard = New System.Windows.Forms.Panel()
        Me.soldValue = New System.Windows.Forms.Label()
        Me.soldCaption = New System.Windows.Forms.Label()
        Me.valueCard = New System.Windows.Forms.Panel()
        Me.inventoryValue = New System.Windows.Forms.Label()
        Me.valueCaption = New System.Windows.Forms.Label()
        Me.toolbarPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.searchCaption = New System.Windows.Forms.Label()
        Me.searchBox = New System.Windows.Forms.TextBox()
        Me.searchButton = New System.Windows.Forms.Button()
        Me.refreshButton = New System.Windows.Forms.Button()
        Me.tabs = New System.Windows.Forms.TabControl()
        Me.stockTab = New System.Windows.Forms.TabPage()
        Me.stockGrid = New System.Windows.Forms.DataGridView()
        Me.salesTab = New System.Windows.Forms.TabPage()
        Me.salesGrid = New System.Windows.Forms.DataGridView()
        Me.statusLabel = New System.Windows.Forms.Label()
        Me.pageLayout.SuspendLayout()
        Me.summaryLayout.SuspendLayout()
        Me.productsCard.SuspendLayout()
        Me.availableCard.SuspendLayout()
        Me.receivedCard.SuspendLayout()
        Me.soldCard.SuspendLayout()
        Me.valueCard.SuspendLayout()
        Me.toolbarPanel.SuspendLayout()
        Me.tabs.SuspendLayout()
        Me.stockTab.SuspendLayout()
        CType(Me.stockGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.salesTab.SuspendLayout()
        CType(Me.salesGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pageLayout
        '
        Me.pageLayout.ColumnCount = 1
        Me.pageLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pageLayout.Controls.Add(Me.titleLabel, 0, 0)
        Me.pageLayout.Controls.Add(Me.summaryLayout, 0, 1)
        Me.pageLayout.Controls.Add(Me.toolbarPanel, 0, 2)
        Me.pageLayout.Controls.Add(Me.tabs, 0, 3)
        Me.pageLayout.Controls.Add(Me.statusLabel, 0, 4)
        Me.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pageLayout.Location = New System.Drawing.Point(0, 0)
        Me.pageLayout.Name = "pageLayout"
        Me.pageLayout.Padding = New System.Windows.Forms.Padding(24)
        Me.pageLayout.RowCount = 5
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pageLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28.0!))
        Me.pageLayout.Size = New System.Drawing.Size(1200, 780)
        Me.pageLayout.TabIndex = 0
        '
        'titleLabel
        '
        Me.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.titleLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.titleLabel.Location = New System.Drawing.Point(27, 24)
        Me.titleLabel.Name = "titleLabel"
        Me.titleLabel.Size = New System.Drawing.Size(1146, 58)
        Me.titleLabel.TabIndex = 0
        Me.titleLabel.Text = "Stock information"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'summaryLayout
        '
        Me.summaryLayout.ColumnCount = 5
        Me.summaryLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.summaryLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.summaryLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.summaryLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.summaryLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.summaryLayout.Controls.Add(Me.productsCard, 0, 0)
        Me.summaryLayout.Controls.Add(Me.availableCard, 1, 0)
        Me.summaryLayout.Controls.Add(Me.receivedCard, 2, 0)
        Me.summaryLayout.Controls.Add(Me.soldCard, 3, 0)
        Me.summaryLayout.Controls.Add(Me.valueCard, 4, 0)
        Me.summaryLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.summaryLayout.Location = New System.Drawing.Point(27, 85)
        Me.summaryLayout.Name = "summaryLayout"
        Me.summaryLayout.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
        Me.summaryLayout.RowCount = 1
        Me.summaryLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.summaryLayout.Size = New System.Drawing.Size(1146, 106)
        Me.summaryLayout.TabIndex = 1
        '
        'productsCard
        '
        Me.productsCard.BackColor = System.Drawing.Color.White
        Me.productsCard.Controls.Add(Me.productsValue)
        Me.productsCard.Controls.Add(Me.productsCaption)
        Me.productsCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.productsCard.Location = New System.Drawing.Point(4, 8)
        Me.productsCard.Margin = New System.Windows.Forms.Padding(4)
        Me.productsCard.Name = "productsCard"
        Me.productsCard.Padding = New System.Windows.Forms.Padding(12)
        Me.productsCard.Size = New System.Drawing.Size(221, 90)
        Me.productsCard.TabIndex = 0
        '
        'productsValue
        '
        Me.productsValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.productsValue.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.productsValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.productsValue.Location = New System.Drawing.Point(12, 34)
        Me.productsValue.Name = "productsValue"
        Me.productsValue.Size = New System.Drawing.Size(197, 44)
        Me.productsValue.TabIndex = 0
        Me.productsValue.Text = "0"
        Me.productsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'productsCaption
        '
        Me.productsCaption.Dock = System.Windows.Forms.DockStyle.Top
        Me.productsCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.productsCaption.ForeColor = System.Drawing.Color.DimGray
        Me.productsCaption.Location = New System.Drawing.Point(12, 12)
        Me.productsCaption.Name = "productsCaption"
        Me.productsCaption.Size = New System.Drawing.Size(197, 22)
        Me.productsCaption.TabIndex = 1
        Me.productsCaption.Text = "PRODUCTS"
        '
        'availableCard
        '
        Me.availableCard.BackColor = System.Drawing.Color.White
        Me.availableCard.Controls.Add(Me.availableValue)
        Me.availableCard.Controls.Add(Me.availableCaption)
        Me.availableCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.availableCard.Location = New System.Drawing.Point(233, 8)
        Me.availableCard.Margin = New System.Windows.Forms.Padding(4)
        Me.availableCard.Name = "availableCard"
        Me.availableCard.Padding = New System.Windows.Forms.Padding(12)
        Me.availableCard.Size = New System.Drawing.Size(221, 90)
        Me.availableCard.TabIndex = 1
        '
        'availableValue
        '
        Me.availableValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.availableValue.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.availableValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.availableValue.Location = New System.Drawing.Point(12, 34)
        Me.availableValue.Name = "availableValue"
        Me.availableValue.Size = New System.Drawing.Size(197, 44)
        Me.availableValue.TabIndex = 0
        Me.availableValue.Text = "0"
        Me.availableValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'availableCaption
        '
        Me.availableCaption.Dock = System.Windows.Forms.DockStyle.Top
        Me.availableCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.availableCaption.ForeColor = System.Drawing.Color.DimGray
        Me.availableCaption.Location = New System.Drawing.Point(12, 12)
        Me.availableCaption.Name = "availableCaption"
        Me.availableCaption.Size = New System.Drawing.Size(197, 22)
        Me.availableCaption.TabIndex = 1
        Me.availableCaption.Text = "UNITS ON HAND"
        '
        'receivedCard
        '
        Me.receivedCard.BackColor = System.Drawing.Color.White
        Me.receivedCard.Controls.Add(Me.receivedValue)
        Me.receivedCard.Controls.Add(Me.receivedCaption)
        Me.receivedCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.receivedCard.Location = New System.Drawing.Point(462, 8)
        Me.receivedCard.Margin = New System.Windows.Forms.Padding(4)
        Me.receivedCard.Name = "receivedCard"
        Me.receivedCard.Padding = New System.Windows.Forms.Padding(12)
        Me.receivedCard.Size = New System.Drawing.Size(221, 90)
        Me.receivedCard.TabIndex = 2
        '
        'receivedValue
        '
        Me.receivedValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.receivedValue.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.receivedValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.receivedValue.Location = New System.Drawing.Point(12, 34)
        Me.receivedValue.Name = "receivedValue"
        Me.receivedValue.Size = New System.Drawing.Size(197, 44)
        Me.receivedValue.TabIndex = 0
        Me.receivedValue.Text = "0"
        Me.receivedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'receivedCaption
        '
        Me.receivedCaption.Dock = System.Windows.Forms.DockStyle.Top
        Me.receivedCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.receivedCaption.ForeColor = System.Drawing.Color.DimGray
        Me.receivedCaption.Location = New System.Drawing.Point(12, 12)
        Me.receivedCaption.Name = "receivedCaption"
        Me.receivedCaption.Size = New System.Drawing.Size(197, 22)
        Me.receivedCaption.TabIndex = 1
        Me.receivedCaption.Text = "TOTAL RECEIVED"
        '
        'soldCard
        '
        Me.soldCard.BackColor = System.Drawing.Color.White
        Me.soldCard.Controls.Add(Me.soldValue)
        Me.soldCard.Controls.Add(Me.soldCaption)
        Me.soldCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.soldCard.Location = New System.Drawing.Point(691, 8)
        Me.soldCard.Margin = New System.Windows.Forms.Padding(4)
        Me.soldCard.Name = "soldCard"
        Me.soldCard.Padding = New System.Windows.Forms.Padding(12)
        Me.soldCard.Size = New System.Drawing.Size(221, 90)
        Me.soldCard.TabIndex = 3
        '
        'soldValue
        '
        Me.soldValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.soldValue.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.soldValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.soldValue.Location = New System.Drawing.Point(12, 34)
        Me.soldValue.Name = "soldValue"
        Me.soldValue.Size = New System.Drawing.Size(197, 44)
        Me.soldValue.TabIndex = 0
        Me.soldValue.Text = "0"
        Me.soldValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'soldCaption
        '
        Me.soldCaption.Dock = System.Windows.Forms.DockStyle.Top
        Me.soldCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.soldCaption.ForeColor = System.Drawing.Color.DimGray
        Me.soldCaption.Location = New System.Drawing.Point(12, 12)
        Me.soldCaption.Name = "soldCaption"
        Me.soldCaption.Size = New System.Drawing.Size(197, 22)
        Me.soldCaption.TabIndex = 1
        Me.soldCaption.Text = "TOTAL SOLD"
        '
        'valueCard
        '
        Me.valueCard.BackColor = System.Drawing.Color.White
        Me.valueCard.Controls.Add(Me.inventoryValue)
        Me.valueCard.Controls.Add(Me.valueCaption)
        Me.valueCard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.valueCard.Location = New System.Drawing.Point(920, 8)
        Me.valueCard.Margin = New System.Windows.Forms.Padding(4)
        Me.valueCard.Name = "valueCard"
        Me.valueCard.Padding = New System.Windows.Forms.Padding(12)
        Me.valueCard.Size = New System.Drawing.Size(222, 90)
        Me.valueCard.TabIndex = 4
        '
        'inventoryValue
        '
        Me.inventoryValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.inventoryValue.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.inventoryValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.inventoryValue.Location = New System.Drawing.Point(12, 34)
        Me.inventoryValue.Name = "inventoryValue"
        Me.inventoryValue.Size = New System.Drawing.Size(198, 44)
        Me.inventoryValue.TabIndex = 0
        Me.inventoryValue.Text = "0.00"
        Me.inventoryValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'valueCaption
        '
        Me.valueCaption.Dock = System.Windows.Forms.DockStyle.Top
        Me.valueCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.valueCaption.ForeColor = System.Drawing.Color.DimGray
        Me.valueCaption.Location = New System.Drawing.Point(12, 12)
        Me.valueCaption.Name = "valueCaption"
        Me.valueCaption.Size = New System.Drawing.Size(198, 22)
        Me.valueCaption.TabIndex = 1
        Me.valueCaption.Text = "INVENTORY VALUE"
        '
        'toolbarPanel
        '
        Me.toolbarPanel.Controls.Add(Me.searchCaption)
        Me.toolbarPanel.Controls.Add(Me.searchBox)
        Me.toolbarPanel.Controls.Add(Me.searchButton)
        Me.toolbarPanel.Controls.Add(Me.refreshButton)
        Me.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.toolbarPanel.Location = New System.Drawing.Point(27, 197)
        Me.toolbarPanel.Name = "toolbarPanel"
        Me.toolbarPanel.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.toolbarPanel.Size = New System.Drawing.Size(1146, 48)
        Me.toolbarPanel.TabIndex = 2
        Me.toolbarPanel.WrapContents = False
        '
        'searchCaption
        '
        Me.searchCaption.AutoSize = True
        Me.searchCaption.Location = New System.Drawing.Point(3, 16)
        Me.searchCaption.Margin = New System.Windows.Forms.Padding(3, 8, 8, 3)
        Me.searchCaption.Name = "searchCaption"
        Me.searchCaption.Size = New System.Drawing.Size(111, 23)
        Me.searchCaption.TabIndex = 0
        Me.searchCaption.Text = "Find product:"
        '
        'searchBox
        '
        Me.searchBox.Location = New System.Drawing.Point(125, 12)
        Me.searchBox.Margin = New System.Windows.Forms.Padding(3, 4, 8, 3)
        Me.searchBox.Name = "searchBox"
        Me.searchBox.Size = New System.Drawing.Size(280, 30)
        Me.searchBox.TabIndex = 1
        '
        'searchButton
        '
        Me.searchButton.Location = New System.Drawing.Point(416, 10)
        Me.searchButton.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.searchButton.Name = "searchButton"
        Me.searchButton.Size = New System.Drawing.Size(100, 34)
        Me.searchButton.TabIndex = 2
        Me.searchButton.Text = "Search"
        '
        'refreshButton
        '
        Me.refreshButton.Location = New System.Drawing.Point(527, 10)
        Me.refreshButton.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.refreshButton.Name = "refreshButton"
        Me.refreshButton.Size = New System.Drawing.Size(110, 34)
        Me.refreshButton.TabIndex = 3
        Me.refreshButton.Text = "Refresh"
        '
        'tabs
        '
        Me.tabs.Controls.Add(Me.stockTab)
        Me.tabs.Controls.Add(Me.salesTab)
        Me.tabs.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabs.Location = New System.Drawing.Point(27, 251)
        Me.tabs.Name = "tabs"
        Me.tabs.SelectedIndex = 0
        Me.tabs.Size = New System.Drawing.Size(1146, 474)
        Me.tabs.TabIndex = 3
        '
        'stockTab
        '
        Me.stockTab.Controls.Add(Me.stockGrid)
        Me.stockTab.Location = New System.Drawing.Point(4, 32)
        Me.stockTab.Name = "stockTab"
        Me.stockTab.Size = New System.Drawing.Size(1138, 438)
        Me.stockTab.TabIndex = 0
        Me.stockTab.Text = "Current stock"
        Me.stockTab.UseVisualStyleBackColor = True
        '
        'stockGrid
        '
        Me.stockGrid.AllowUserToAddRows = False
        Me.stockGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.stockGrid.BackgroundColor = System.Drawing.Color.White
        Me.stockGrid.ColumnHeadersHeight = 29
        Me.stockGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.stockGrid.Location = New System.Drawing.Point(0, 0)
        Me.stockGrid.Name = "stockGrid"
        Me.stockGrid.ReadOnly = True
        Me.stockGrid.RowHeadersVisible = False
        Me.stockGrid.RowHeadersWidth = 51
        Me.stockGrid.Size = New System.Drawing.Size(1138, 438)
        Me.stockGrid.TabIndex = 0
        '
        'salesTab
        '
        Me.salesTab.Controls.Add(Me.salesGrid)
        Me.salesTab.Location = New System.Drawing.Point(4, 32)
        Me.salesTab.Name = "salesTab"
        Me.salesTab.Size = New System.Drawing.Size(1138, 438)
        Me.salesTab.TabIndex = 1
        Me.salesTab.Text = "Recent sales"
        Me.salesTab.UseVisualStyleBackColor = True
        '
        'salesGrid
        '
        Me.salesGrid.AllowUserToAddRows = False
        Me.salesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.salesGrid.BackgroundColor = System.Drawing.Color.White
        Me.salesGrid.ColumnHeadersHeight = 29
        Me.salesGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.salesGrid.Location = New System.Drawing.Point(0, 0)
        Me.salesGrid.Name = "salesGrid"
        Me.salesGrid.ReadOnly = True
        Me.salesGrid.RowHeadersVisible = False
        Me.salesGrid.RowHeadersWidth = 51
        Me.salesGrid.Size = New System.Drawing.Size(1138, 438)
        Me.salesGrid.TabIndex = 0
        '
        'statusLabel
        '
        Me.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.statusLabel.ForeColor = System.Drawing.Color.DimGray
        Me.statusLabel.Location = New System.Drawing.Point(27, 728)
        Me.statusLabel.Name = "statusLabel"
        Me.statusLabel.Size = New System.Drawing.Size(1146, 28)
        Me.statusLabel.TabIndex = 4
        Me.statusLabel.Text = "Ready"
        Me.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'StockInformation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 23.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(1200, 780)
        Me.Controls.Add(Me.pageLayout)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "StockInformation"
        Me.Text = "Stock Information"
        Me.pageLayout.ResumeLayout(False)
        Me.summaryLayout.ResumeLayout(False)
        Me.productsCard.ResumeLayout(False)
        Me.availableCard.ResumeLayout(False)
        Me.receivedCard.ResumeLayout(False)
        Me.soldCard.ResumeLayout(False)
        Me.valueCard.ResumeLayout(False)
        Me.toolbarPanel.ResumeLayout(False)
        Me.toolbarPanel.PerformLayout()
        Me.tabs.ResumeLayout(False)
        Me.stockTab.ResumeLayout(False)
        CType(Me.stockGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.salesTab.ResumeLayout(False)
        CType(Me.salesGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pageLayout As TableLayoutPanel
    Friend WithEvents titleLabel As Label
    Friend WithEvents summaryLayout As TableLayoutPanel
    Friend WithEvents productsCard As Panel
    Friend WithEvents productsValue As Label
    Friend WithEvents productsCaption As Label
    Friend WithEvents availableCard As Panel
    Friend WithEvents availableValue As Label
    Friend WithEvents availableCaption As Label
    Friend WithEvents receivedCard As Panel
    Friend WithEvents receivedValue As Label
    Friend WithEvents receivedCaption As Label
    Friend WithEvents soldCard As Panel
    Friend WithEvents soldValue As Label
    Friend WithEvents soldCaption As Label
    Friend WithEvents valueCard As Panel
    Friend WithEvents inventoryValue As Label
    Friend WithEvents valueCaption As Label
    Friend WithEvents toolbarPanel As FlowLayoutPanel
    Friend WithEvents searchCaption As Label
    Friend WithEvents searchBox As TextBox
    Friend WithEvents searchButton As Button
    Friend WithEvents refreshButton As Button
    Friend WithEvents tabs As TabControl
    Friend WithEvents stockTab As TabPage
    Friend WithEvents stockGrid As DataGridView
    Friend WithEvents salesTab As TabPage
    Friend WithEvents salesGrid As DataGridView
    Friend WithEvents statusLabel As Label
End Class
