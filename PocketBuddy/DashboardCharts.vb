Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class DashboardCharts
    Private ReadOnly totalItemsValue As Label = MakeValueLabel()
    Private ReadOnly stockInValue As Label = MakeValueLabel()
    Private ReadOnly stockOutValue As Label = MakeValueLabel()
    Private ReadOnly inventoryValue As Label = MakeValueLabel()
    Private ReadOnly userChart As New Chart()
    Private ReadOnly itemChart As New Chart()

    Public Sub New()
        InitializeComponent()
        BuildDashboard()
    End Sub

    Private Shared Function MakeValueLabel() As Label
        Return New Label With {.AutoSize = False, .Dock = DockStyle.Fill, .Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold), .ForeColor = System.Drawing.Color.FromArgb(20, 59, 55), .TextAlign = System.Drawing.ContentAlignment.MiddleLeft}
    End Function

    Private Sub BuildDashboard()
        SuspendLayout()
        Controls.Clear()
        BackColor = System.Drawing.SystemColors.Info
        Dim page As New TableLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(24), .ColumnCount = 1, .RowCount = 3, .BackColor = System.Drawing.SystemColors.Info}
        page.RowStyles.Add(New RowStyle(SizeType.Absolute, 56))
        page.RowStyles.Add(New RowStyle(SizeType.Absolute, 142))
        page.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        page.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        page.Controls.Add(New Label With {.Text = "Inventory overview", .Dock = DockStyle.Fill, .Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold), .ForeColor = System.Drawing.Color.FromArgb(20, 59, 55), .TextAlign = System.Drawing.ContentAlignment.MiddleLeft}, 0, 0)

        Dim cards As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Padding = New Padding(0, 8, 0, 8)}
        For i = 0 To 3
            cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
        Next
        AddCard(cards, 0, "TOTAL ITEMS", totalItemsValue)
        AddCard(cards, 1, "STOCK RECEIVED", stockInValue)
        AddCard(cards, 2, "UNITS SOLD", stockOutValue)
        AddCard(cards, 3, "INVENTORY VALUE", inventoryValue)
        page.Controls.Add(cards, 0, 1)

        Dim charts As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Padding = New Padding(0, 12, 0, 0)}
        charts.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        charts.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        ConfigureChart(userChart, "Users by role")
        ConfigureChart(itemChart, "Available quantity by item")
        charts.Controls.Add(userChart, 0, 0)
        charts.Controls.Add(itemChart, 1, 0)
        page.Controls.Add(charts, 0, 2)
        Controls.Add(page)
        ResumeLayout(True)
    End Sub

    Private Shared Sub AddCard(parent As TableLayoutPanel, column As Integer, caption As String, valueLabel As Label)
        Dim card As New Panel With {.Dock = DockStyle.Fill, .BackColor = System.Drawing.Color.White, .Margin = New Padding(5), .Padding = New Padding(16, 10, 12, 8)}
        card.Controls.Add(valueLabel)
        card.Controls.Add(New Label With {.Text = caption, .Dock = DockStyle.Top, .Height = 25, .Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold), .ForeColor = System.Drawing.Color.DimGray})
        parent.Controls.Add(card, column, 0)
    End Sub

    Private Shared Sub ConfigureChart(chart As Chart, heading As String)
        chart.Dock = DockStyle.Fill
        chart.BackColor = System.Drawing.Color.White
        chart.Palette = ChartColorPalette.SeaGreen
        chart.Titles.Clear()
        chart.Titles.Add(heading)
        chart.ChartAreas.Clear()
        Dim area As New ChartArea("Main")
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro
        chart.ChartAreas.Add(area)
        chart.Legends.Clear()
    End Sub

    Private Sub DashboardCharts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshDashboard()
    End Sub

    Public Sub RefreshDashboard()
        Connection.connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then Return
        Try
            StockMovement.EnsureSchema()
            LoadKpis()
            LoadUsersChart()
            LoadItemsChart()
        Catch ex As Exception
            MessageBox.Show("The dashboard could not load its data: " & ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadKpis()
        Const sql As String = "SELECT (SELECT COUNT(*) FROM dbo.Grocery_Item) AS TotalItems, ISNULL((SELECT SUM(QuantityReceived) FROM dbo.ProductStocked),0) AS StockIn, ISNULL((SELECT SUM(Quantity) FROM dbo.ProductSold),0) AS StockOut, ISNULL((SELECT SUM(CAST(p.QuantityOnHand AS decimal(18,2))*i.ItemPrice) FROM dbo.ProductStocked p INNER JOIN dbo.Grocery_Item i ON i.ItemID=p.ItemID),0) AS InventoryValue"
        Using c As New SqlCommand(sql, Connection.sqlconn)
            Using r = c.ExecuteReader()
                If r.Read() Then
                    totalItemsValue.Text = Convert.ToInt64(r("TotalItems")).ToString("N0")
                    stockInValue.Text = Convert.ToInt64(r("StockIn")).ToString("N0")
                    stockOutValue.Text = Convert.ToInt64(r("StockOut")).ToString("N0")
                    inventoryValue.Text = Convert.ToDecimal(r("InventoryValue")).ToString("N2")
                End If
            End Using
        End Using
    End Sub

    Private Sub LoadUsersChart()
        Const sql As String = "SELECT Role, COUNT(*) AS Total FROM dbo.USER_INFORMATION GROUP BY Role ORDER BY Role"
        Dim series As New Series("Users") With {.ChartType = SeriesChartType.Column, .IsValueShownAsLabel = True, .ChartArea = "Main"}
        Using c As New SqlCommand(sql, Connection.sqlconn)
            Using r = c.ExecuteReader()
                While r.Read()
                    series.Points.AddXY(If(r.IsDBNull(0), "Unassigned", r.GetString(0).Trim()), r.GetInt32(1))
                End While
            End Using
        End Using
        userChart.Series.Clear()
        userChart.Series.Add(series)
    End Sub

    Private Sub LoadItemsChart()
        Const sql As String = "SELECT TOP (10) i.ItemName, ISNULL(p.QuantityOnHand,0) AS QuantityOnHand FROM dbo.Grocery_Item i LEFT JOIN dbo.ProductStocked p ON p.ItemID=i.ItemID ORDER BY QuantityOnHand DESC, i.ItemName"
        Dim series As New Series("Available units") With {.ChartType = SeriesChartType.Bar, .IsValueShownAsLabel = True, .ChartArea = "Main"}
        Using c As New SqlCommand(sql, Connection.sqlconn)
            Using r = c.ExecuteReader()
                While r.Read()
                    series.Points.AddXY(r.GetString(0), r.GetInt32(1))
                End While
            End Using
        End Using
        itemChart.Series.Clear()
        itemChart.Series.Add(series)
    End Sub
End Class
