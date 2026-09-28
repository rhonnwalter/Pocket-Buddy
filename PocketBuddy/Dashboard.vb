Imports System.Windows.Forms.DataVisualization.Charting
Public Class Dashboard
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub


    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub usermanagementBTN_Click_1(sender As Object, e As EventArgs) Handles usermanagementBTN.Click
        Display.Controls.Clear()
        Form1.TopLevel = False
        Form1.FormBorderStyle = FormBorderStyle.None
        Form1.Dock = DockStyle.Fill
        Display.Controls.Add(Form1)
        Form1.Show()
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub recordStocksBTN_Click(sender As Object, e As EventArgs) Handles recordStocksBTN.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub



    Private Sub Role_Click(sender As Object, e As EventArgs) Handles Role.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        datetodayLbl.Text = DateTime.Now.ToString("MM/dd/yyyy")
        timeLbl.Text = DateTime.Now.ToString("hh:mm:ss tt")

    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Chart1.Legends.Clear()


        Chart1.BackColor = Color.FromArgb(31, 85, 68)

        ' Step 3: Create and configure the chart area
        Dim ca As New ChartArea("StockArea")
        ca.BackColor = Color.FromArgb(25, 70, 56)
        ca.BorderColor = Color.Transparent
        ca.AxisX.Minimum = 0
        ca.AxisX.Maximum = 100
        ca.AxisX.LabelStyle.ForeColor = Color.FromArgb(180, 255, 255, 255)
        ca.AxisX.LineColor = Color.FromArgb(60, 255, 255, 255)
        ca.AxisX.MajorGrid.LineColor = Color.FromArgb(30, 255, 255, 255)

        ca.AxisY.LabelStyle.ForeColor = Color.FromArgb(200, 255, 255, 255)
        ca.AxisY.LineColor = Color.Transparent
        ca.AxisY.MajorGrid.Enabled = False
        Chart1.ChartAreas.Add(ca)

        Dim series As New Series("StockLevels")
        series.ChartType = SeriesChartType.Bar  ' Bar = horizontal
        series.ChartArea = "StockArea"

        ' Add your categories and values (% of stock level)
        series.Points.AddXY("Canned Goods", 82)
        series.Points.AddXY("Beverages", 71)
        series.Points.AddXY("Dairy", 43)
        series.Points.AddXY("Fresh Produce", 31)
        series.Points.AddXY("Frozen Foods", 18)

        ' Color each bar based on its value
        For Each pt As DataPoint In series.Points
            If pt.YValues(0) >= 50 Then
                pt.Color = Color.FromArgb(74, 222, 128)   ' Green = healthy
            ElseIf pt.YValues(0) >= 20 Then
                pt.Color = Color.FromArgb(251, 191, 36)   ' Amber = low
            Else
                pt.Color = Color.FromArgb(248, 113, 113)   ' Red = critical
            End If
        Next

        Chart1.Series.Add(series)

    End Sub



    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub nameLBL_Click(sender As Object, e As EventArgs) Handles nameLBL.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)

    End Sub


End Class