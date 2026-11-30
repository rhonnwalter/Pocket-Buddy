Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting
Imports Microsoft.VisualBasic.ApplicationServices
Imports System.Drawing.Drawing2D


Partial Public Class DashboardCharts
    Public Sub New()
        InitializeComponent()
    End Sub


    Private lowStockPanel As Panel
    Private lowStockTitle As System.Windows.Forms.Label
    Private lowStockGrid As DataGridView
    Private lowStockAccent As Panel
    Private Const LowStockLevel As Integer = 50
    Private Const MediumStockLevel As Integer = 100



    Private Sub ArrangeLayout() Handles MyBase.Resize
        If dashboardOverview Is Nothing OrElse userChart Is Nothing OrElse
       itemChart Is Nothing OrElse lowStockPanel Is Nothing Then Return

        Const pad As Integer = 16
        Const gap As Integer = 16
        Const titleH As Integer = 44
        Const alertH As Integer = 150

        Dim w As Integer = ClientSize.Width
        Dim h As Integer = ClientSize.Height
        If w <= 0 OrElse h <= 0 Then Return

        titleLabel.SetBounds(pad, 10, w - pad * 2, titleH)

        Dim bodyTop As Integer = 10 + titleH + 6
        Dim bodyH As Integer = h - bodyTop - pad

        ' Charts get roughly a third of the width, but never less than 300 or more than 420 px
        Dim rightW As Integer = Math.Max(300, Math.Min(420, (w - pad * 2 - gap) \ 3))
        Dim leftW As Integer = w - pad * 2 - gap - rightW

        Dim overviewH As Integer = Math.Max(250, bodyH - alertH - gap)
        Dim chartH As Integer = (bodyH - gap) \ 2
        Dim rightX As Integer = pad + leftW + gap

        dashboardOverview.SetBounds(pad, bodyTop, leftW, overviewH)
        lowStockPanel.SetBounds(pad, bodyTop + overviewH + gap, leftW, bodyH - overviewH - gap)
        itemChart.SetBounds(rightX, bodyTop, rightW, chartH)
        userChart.SetBounds(rightX, bodyTop + chartH + gap, rightW, bodyH - chartH - gap)
    End Sub

    Public Sub DashboardCharts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        RefreshDashboard()
        BuildLowStockPanel()
        RefreshLowStock()
        dashboardOverview.Controls.Clear()
        StockInformation.TopLevel = False
        StockInformation.FormBorderStyle = FormBorderStyle.None
        StockInformation.Dock = DockStyle.Fill
        dashboardOverview.Controls.Add(StockInformation)
        StockInformation.Show()


        ArrangeLayout()

    End Sub

    Sub stock()

        dashboardOverview.Controls.Clear()
        StockInformation.TopLevel = False
        StockInformation.FormBorderStyle = FormBorderStyle.None
        StockInformation.Dock = DockStyle.Fill
        dashboardOverview.Controls.Add(StockInformation)
        StockInformation.Show()

    End Sub

    Public Sub RefreshDashboard()
        Connection.connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then Return

        Try
            StockMovement.EnsureSchema()
            LoadUsersChart()
            LoadItemsChart()
            RefreshLowStock()
        Catch ex As Exception
            MessageBox.Show("The dashboard could not load its data: " & ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub LoadUsersChart()
        Const sql As String = "SELECT Role, COUNT(*) AS Total FROM dbo.USER_INFORMATION GROUP BY Role ORDER BY Role"
        Dim users As New Series("Users") With {
        .ChartType = SeriesChartType.Doughnut,
        .IsValueShownAsLabel = True,
        .ChartArea = "Main",
        .Legend = "Legend1",
        .BorderColor = Theme.CardBack,
        .BorderWidth = 3
        }
        users("DoughnutRadius") = "55"
        Dim palette() As System.Drawing.Color = {
        Theme.ChartDeep,     ' sidebar teal
        Theme.ChartTeal,
        Theme.ChartAmber,
        Theme.ChartSlate}


        users("PieLabelStyle") = "Inside"
        users.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        usersChartAreaForPie()

        Using command As New SqlCommand(sql, Connection.sqlconn)
            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    Dim roleName As String = If(reader.IsDBNull(0), "Unassigned", reader.GetString(0).Trim())
                    Dim userCount As Integer = reader.GetInt32(1)
                    Dim pointIndex As Integer = users.Points.AddXY(roleName, userCount)
                    users.Points(pointIndex).Label = roleName & Environment.NewLine & userCount.ToString()
                    users.Points(pointIndex).LabelForeColor = System.Drawing.Color.White

                    users.Points(pointIndex).Color = palette(pointIndex Mod palette.Length)
                End While
            End Using
        End Using

        ' Hiding the legend leaves more room for a larger pie; labels identify each slice.
        If userChart.Legends.Count > 0 Then userChart.Legends(0).Enabled = False
        userChart.Series.Clear()
        userChart.Series.Add(users)
    End Sub

    Private Sub usersChartAreaForPie()
        ' Use nearly the whole chart for the pie instead of leaving the default margins.
        Dim area As ChartArea = userChart.ChartAreas("Main")
        Dim chartPosition As New ElementPosition(2, 8, 96, 90)
        chartPosition.Auto = False
        area.Position = chartPosition

        Dim plotPosition As New ElementPosition(3, 3, 94, 94)
        plotPosition.Auto = False
        area.InnerPlotPosition = plotPosition
    End Sub

    Private Sub LoadItemsChart()
        Const sql As String = "SELECT TOP (10) ItemName, QuantityOnHand FROM dbo.Grocery_Item ORDER BY QuantityOnHand DESC,ItemName"
        Dim items As New Series("Available units") With {
            .ChartType = SeriesChartType.Column,
            .IsValueShownAsLabel = True,
            .ChartArea = "Main",
            .Legend = "Legend1",
            .Color = Theme.ChartTeal,
            .LabelForeColor = Theme.TextDark,
            .Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        }

        Dim area As ChartArea = itemChart.ChartAreas("Main")
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.Enabled = True
        area.AxisY.MajorGrid.LineColor = Theme.GridLine

        Using command As New SqlCommand(sql, Connection.sqlconn)
            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    items.Points.AddXY(reader.GetString(0), reader.GetInt32(1))
                End While
            End Using
        End Using

        itemChart.Series.Clear()
        itemChart.Series.Add(items)
        If itemChart.Legends.Count > 0 Then itemChart.Legends(0).Enabled = False
    End Sub

    Private Sub userChart_Click(sender As Object, e As EventArgs) Handles userChart.Click
        Dashboard.SetActiveNav(Dashboard.usermanagementBTN)
        Dashboard.Display.Controls.Clear()
        Form1.TopLevel = False
        Form1.FormBorderStyle = FormBorderStyle.None
        Form1.Dock = DockStyle.Fill
        Dashboard.Display.Controls.Add(Form1)
        Form1.Show()
    End Sub

    Private Sub itemChart_Click(sender As Object, e As EventArgs) Handles itemChart.Click
        Dashboard.SetActiveNav(Dashboard.StockInformationBtn)
        Dashboard.Display.Controls.Clear()
        StockInformation.TopLevel = False
        StockInformation.FormBorderStyle = FormBorderStyle.None
        StockInformation.Dock = DockStyle.Fill
        Dashboard.Display.Controls.Add(StockInformation)
        StockInformation.Show()
    End Sub

    Private Sub StatusColors(status As String, ByRef back As System.Drawing.Color,
                             ByRef fore As System.Drawing.Color, ByRef badge As System.Drawing.Color)
        Select Case status
            Case "OUT OF STOCK"
                back = System.Drawing.Color.FromArgb(252, 236, 234)
                fore = System.Drawing.Color.FromArgb(120, 0, 0)
                badge = System.Drawing.Color.FromArgb(176, 0, 32)
            Case "LOW"
                back = System.Drawing.Color.FromArgb(253, 240, 226)
                fore = System.Drawing.Color.FromArgb(130, 52, 0)
                badge = System.Drawing.Color.FromArgb(184, 78, 8)
            Case Else
                back = System.Drawing.Color.FromArgb(250, 246, 222)
                fore = System.Drawing.Color.FromArgb(100, 72, 0)
                badge = System.Drawing.Color.FromArgb(140, 98, 0)
        End Select
    End Sub

    Private Sub LowStockGrid_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim status As String = Convert.ToString(lowStockGrid.Rows(e.RowIndex).Cells("Status").Value)
        Dim back, fore, badge As System.Drawing.Color
        StatusColors(status, back, fore, badge)

        e.CellStyle.BackColor = back
        e.CellStyle.ForeColor = fore
        e.CellStyle.SelectionBackColor = back      ' keep colors when a row is clicked
        e.CellStyle.SelectionForeColor = fore

        Dim colName As String = lowStockGrid.Columns(e.ColumnIndex).Name
        If colName = "Item #" OrElse colName = "On hand" Then
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
        If colName = "On hand" Then
            e.CellStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        End If
    End Sub

    Private Sub LowStockGrid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If lowStockGrid.Columns(e.ColumnIndex).Name <> "Status" Then Return

        Dim text As String = Convert.ToString(e.Value)
        Dim back, fore, badge As System.Drawing.Color
        StatusColors(text, back, fore, badge)

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)

        Dim pill As New System.Drawing.Rectangle(
            e.CellBounds.X + (e.CellBounds.Width - 104) \ 2,
            e.CellBounds.Y + (e.CellBounds.Height - 22) \ 2, 104, 22)

        Using path As New GraphicsPath()
            Dim d As Integer = pill.Height
            path.AddArc(pill.X, pill.Y, d, d, 90, 180)
            path.AddArc(pill.Right - d, pill.Y, d, d, 270, 180)
            path.CloseFigure()
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using br As New System.Drawing.SolidBrush(badge)
                e.Graphics.FillPath(br, path)
            End Using
        End Using

        Using f As New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
            TextRenderer.DrawText(e.Graphics, text, f, pill, System.Drawing.Color.White,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using

        e.Handled = True
    End Sub
    Private Sub BuildLowStockPanel()
        lowStockPanel = New Panel With {.BackColor = Theme.CardBack}

        lowStockAccent = New Panel With {
            .Dock = DockStyle.Left,
            .Width = 8,
            .BackColor = Theme.ChartTeal
        }

        lowStockTitle = New System.Windows.Forms.Label With {
            .Dock = DockStyle.Top,
            .Height = 40,
            .Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold),
            .TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 0, 0)
        }

        lowStockGrid = New DataGridView With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToResizeRows = False,
            .RowHeadersVisible = False,
            .BackgroundColor = Theme.CardBack,
            .BorderStyle = System.Windows.Forms.BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .GridColor = Theme.GridLine,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .EnableHeadersVisualStyles = False,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .ColumnHeadersHeight = 30
        }
        lowStockGrid.RowTemplate.Height = 30
        lowStockGrid.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        lowStockGrid.ColumnHeadersDefaultCellStyle.BackColor = Theme.AccentDark
        lowStockGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White
        lowStockGrid.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lowStockGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.AccentDark
        lowStockGrid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        AddHandler lowStockGrid.CellFormatting, AddressOf LowStockGrid_CellFormatting
        AddHandler lowStockGrid.CellPainting, AddressOf LowStockGrid_CellPainting

        ' Add order matters for docking: grid, then title, then accent stripe
        lowStockPanel.Controls.Add(lowStockGrid)
        lowStockPanel.Controls.Add(lowStockTitle)
        lowStockPanel.Controls.Add(lowStockAccent)
        Controls.Add(lowStockPanel)
    End Sub

    Public Sub RefreshLowStock()
        If lowStockPanel Is Nothing Then Return

        Try
            Dim dt As New DataTable()
            Const sql As String =
                "SELECT ItemID AS [Item #], ItemName AS [Product], QuantityOnHand AS [On hand], " &
                "CASE WHEN QuantityOnHand = 0 THEN 'OUT OF STOCK' " &
                "     WHEN QuantityOnHand <= @low THEN 'LOW' " &
                "     ELSE 'MEDIUM' END AS [Status] " &
                "FROM dbo.Grocery_Item WHERE QuantityOnHand <= @medium " &
                "ORDER BY QuantityOnHand, ItemName"

            Using cmd As New SqlCommand(sql, Connection.sqlconn)
                cmd.Parameters.Add("@low", SqlDbType.Int).Value = LowStockLevel
                cmd.Parameters.Add("@medium", SqlDbType.Int).Value = MediumStockLevel
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            lowStockGrid.DataSource = dt

            lowStockGrid.Columns("Item #").FillWeight = 15
            lowStockGrid.Columns("Product").FillWeight = 45
            lowStockGrid.Columns("On hand").FillWeight = 18
            lowStockGrid.Columns("Status").FillWeight = 25

            Dim outCount As Integer = 0, lowCount As Integer = 0, medCount As Integer = 0
            For Each r As DataRow In dt.Rows
                Select Case r("Status").ToString()
                    Case "OUT OF STOCK" : outCount += 1
                    Case "LOW" : lowCount += 1
                    Case Else : medCount += 1
                End Select
            Next

            Dim accent, tint, titleColor As System.Drawing.Color
            If dt.Rows.Count = 0 Then
                lowStockTitle.Text = "All items are sufficiently stocked"
                accent = Theme.ChartTeal
                tint = System.Drawing.Color.FromArgb(226, 241, 235)
                titleColor = System.Drawing.Color.FromArgb(14, 84, 68)
            Else
                lowStockTitle.Text = $"STOCK ALERT     {outCount} out   |   {lowCount} low (<={LowStockLevel})   |   {medCount} medium (<={MediumStockLevel})"
                If outCount > 0 Then
                    accent = System.Drawing.Color.FromArgb(176, 0, 32)
                    tint = System.Drawing.Color.FromArgb(252, 232, 230)
                    titleColor = System.Drawing.Color.FromArgb(120, 0, 0)
                ElseIf lowCount > 0 Then
                    accent = System.Drawing.Color.FromArgb(184, 78, 8)
                    tint = System.Drawing.Color.FromArgb(253, 238, 220)
                    titleColor = System.Drawing.Color.FromArgb(130, 52, 0)
                Else
                    accent = System.Drawing.Color.FromArgb(140, 98, 0)
                    tint = System.Drawing.Color.FromArgb(248, 243, 214)
                    titleColor = System.Drawing.Color.FromArgb(100, 72, 0)
                End If
            End If

            lowStockAccent.BackColor = accent
            lowStockTitle.BackColor = tint
            lowStockTitle.ForeColor = titleColor

            lowStockGrid.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Low stock error: " & ex.Message)
        End Try
    End Sub


End Class
