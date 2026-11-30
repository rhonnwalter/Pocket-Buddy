<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardCharts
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim ChartArea5 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend5 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series5 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title5 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Dim ChartArea6 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend6 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series6 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Title6 As System.Windows.Forms.DataVisualization.Charting.Title = New System.Windows.Forms.DataVisualization.Charting.Title()
        Me.titleLabel = New System.Windows.Forms.Label()
        Me.userChart = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.itemChart = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.dashboardOverview = New System.Windows.Forms.Panel()
        CType(Me.userChart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.itemChart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'titleLabel
        '
        Me.titleLabel.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.titleLabel.ForeColor = System.Drawing.Color.Black
        Me.titleLabel.Location = New System.Drawing.Point(43, 7)
        Me.titleLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.titleLabel.Name = "titleLabel"
        Me.titleLabel.Size = New System.Drawing.Size(784, 49)
        Me.titleLabel.TabIndex = 0
        Me.titleLabel.Text = "Inventory Information"
        Me.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'userChart
        '
        Me.userChart.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.userChart.BorderlineColor = System.Drawing.Color.Silver
        ChartArea5.AxisX.MajorGrid.Enabled = False
        ChartArea5.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro
        ChartArea5.Name = "Main"
        Me.userChart.ChartAreas.Add(ChartArea5)
        Legend5.Name = "Legend1"
        Me.userChart.Legends.Add(Legend5)
        Me.userChart.Location = New System.Drawing.Point(958, 611)
        Me.userChart.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.userChart.Name = "userChart"
        Series5.ChartArea = "Main"
        Series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series5.Legend = "Legend1"
        Series5.Name = "Users"
        Me.userChart.Series.Add(Series5)
        Me.userChart.Size = New System.Drawing.Size(316, 93)
        Me.userChart.TabIndex = 5
        Title5.Name = "Title1"
        Title5.Text = "Users by role"
        Me.userChart.Titles.Add(Title5)
        '
        'itemChart
        '
        Me.itemChart.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.itemChart.BorderlineColor = System.Drawing.Color.Silver
        ChartArea6.AxisX.MajorGrid.Enabled = False
        ChartArea6.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro
        ChartArea6.Name = "Main"
        Me.itemChart.ChartAreas.Add(ChartArea6)
        Legend6.Name = "Legend1"
        Me.itemChart.Legends.Add(Legend6)
        Me.itemChart.Location = New System.Drawing.Point(958, 233)
        Me.itemChart.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.itemChart.Name = "itemChart"
        Me.itemChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen
        Series6.ChartArea = "Main"
        Series6.Legend = "Legend1"
        Series6.Name = "Available units"
        Me.itemChart.Series.Add(Series6)
        Me.itemChart.Size = New System.Drawing.Size(313, 236)
        Me.itemChart.TabIndex = 6
        Title6.Name = "Title1"
        Title6.Text = "Available quantity by item"
        Me.itemChart.Titles.Add(Title6)
        '
        'dashboardOverview
        '
        Me.dashboardOverview.BackColor = System.Drawing.Color.White
        Me.dashboardOverview.Location = New System.Drawing.Point(9, 65)
        Me.dashboardOverview.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.dashboardOverview.Name = "dashboardOverview"
        Me.dashboardOverview.Size = New System.Drawing.Size(726, 494)
        Me.dashboardOverview.TabIndex = 7
        '
        'DashboardCharts
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(1155, 687)
        Me.Controls.Add(Me.dashboardOverview)
        Me.Controls.Add(Me.titleLabel)
        Me.Controls.Add(Me.userChart)
        Me.Controls.Add(Me.itemChart)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "DashboardCharts"
        Me.Text = "Dashboard"
        CType(Me.userChart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.itemChart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents titleLabel As Label
    Friend WithEvents userChart As DataVisualization.Charting.Chart
    Friend WithEvents itemChart As DataVisualization.Charting.Chart
    Friend WithEvents dashboardOverview As Panel
End Class
