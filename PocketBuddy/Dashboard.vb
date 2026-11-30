Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms.DataVisualization.Charting
Public Class Dashboard
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub


    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub






    Private Sub UsermanagementBTN_Click_1(sender As Object, e As EventArgs) Handles usermanagementBTN.Click
        SetActiveNav(usermanagementBTN)
        Display.Controls.Clear()
        Form1.TopLevel = False
        Form1.FormBorderStyle = FormBorderStyle.None
        Form1.Dock = DockStyle.Fill
        Display.Controls.Add(Form1)
        Form1.Show()
    End Sub

    Private Sub RecordStocksBTN_Click(sender As Object, e As EventArgs) Handles recordStocksBTN.Click
        SetActiveNav(recordStocksBTN)
        Display.Controls.Clear()
        RecordStocks.RefreshMovements()
        RecordStocks.TopLevel = False
        RecordStocks.FormBorderStyle = FormBorderStyle.None
        RecordStocks.Dock = DockStyle.Fill
        Display.Controls.Add(RecordStocks)
        RecordStocks.Show()
    End Sub

    Private Sub Role_Click(sender As Object, e As EventArgs) Handles Role.Click

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        datetodayLbl.Text = DateTime.Now.ToString("MM/dd/yyyy")
        timeLbl.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub




    Private ReadOnly navFont As New Font("Segoe UI", 11.0F, FontStyle.Bold)
    Private navButtons() As Button

    Private Sub ApplyDashboardDesign()

        Me.BackColor = Theme.PageBack
        Me.Font = New Font("Segoe UI", 10.0F)
        Me.DoubleBuffered = True

        ' Main content area (same mint tone as the screens shown inside it)
        Display.BackColor = Theme.PageBack
        Display.Padding = New Padding(8)

        ' Sidebar
        Panel1.BackColor = Theme.SideBack

        ' Navigation buttons - the current page is highlighted
        navButtons = New Button() {dashboardBtn, InventoryManagementBtn, StockInformationBtn,
                                   recordStocksBTN, usermanagementBTN, GenerateReportBTN}
        SetActiveNav(dashboardBtn)

        ' Logout button
        With LogoutBTN
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.MouseOverBackColor = Theme.DangerHover
            .FlatAppearance.MouseDownBackColor = Theme.DangerHover
            .BackColor = Theme.Danger
            .ForeColor = Color.White
            .Font = navFont
            .Cursor = Cursors.Hand
            .UseVisualStyleBackColor = False
        End With

        ' Sidebar text: soft-white for main text, light mint for captions, gold for highlighted values
        For Each l As System.Windows.Forms.Label In New System.Windows.Forms.Label() {Label1, Label2, dateTxt, timeTxt}
            l.ForeColor = Theme.SideCaption
        Next
        For Each l As System.Windows.Forms.Label In New System.Windows.Forms.Label() {nameLBL, datetodayLbl, Label3, brandLabel2}
            l.ForeColor = Theme.SideText
        Next
        For Each l As System.Windows.Forms.Label In New System.Windows.Forms.Label() {Role, timeLbl}
            l.ForeColor = Theme.SideGold
        Next

    End Sub

    ' Marks one sidebar button as the current page (called from every navigation click).
    Friend Sub SetActiveNav(active As Button)
        If navButtons Is Nothing Then Return
        For Each b As Button In navButtons
            StyleNavButton(b, b Is active)
        Next
    End Sub

    Private Sub StyleNavButton(btn As Button, isActive As Boolean)

        With btn
            .UseVisualStyleBackColor = False
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .Font = navFont
            .TextAlign = ContentAlignment.MiddleLeft
            .Padding = New Padding(16, 0, 0, 0)
            .Cursor = Cursors.Hand

            If isActive Then
                .BackColor = Theme.SideActive
                .ForeColor = Theme.SideActiveText
                .FlatAppearance.MouseOverBackColor = Theme.SideActive
                .FlatAppearance.MouseDownBackColor = Theme.SideActive
            Else
                .BackColor = Theme.SideItem
                .ForeColor = Theme.SideText
                .FlatAppearance.MouseOverBackColor = Theme.SideHover
                .FlatAppearance.MouseDownBackColor = Theme.SideActive
            End If
        End With
    End Sub

    Private Sub PositionSidebarBottom()
        Dim wa = Screen.FromControl(Me).WorkingArea
        Dim visibleBottom As Integer = wa.Bottom - Me.PointToScreen(Point.Empty).Y

        LogoutBTN.Top = visibleBottom - LogoutBTN.Height - 15

        ' Time row, just above Logout
        timeTxt.Top = LogoutBTN.Top - timeTxt.Height - 6
        timeLbl.Top = timeTxt.Top

        ' Date row, just above time (smaller gap)
        dateTxt.Top = timeTxt.Top - dateTxt.Height - 2
        datetodayLbl.Top = dateTxt.Top

        ' Align the left edges so both rows line up
        dateTxt.Left = timeTxt.Left
        datetodayLbl.Left = timeLbl.Left

        LogoutBTN.Visible = True
        LogoutBTN.BringToFront()
    End Sub

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using pin As New PinForm()
            If pin.ShowDialog() <> DialogResult.OK Then
                Me.BeginInvoke(Sub()
                                   Me.Close()
                                   login.Show()
                               End Sub)
                Exit Sub
            End If
            SessionTimer.Start()
            Dim wa = Screen.FromControl(Me).WorkingArea
            Me.WindowState = FormWindowState.Normal
            Me.Bounds = wa
            Panel1.Height = Me.ClientSize.Height   ' skip if Panel1 is Dock = Left
            ApplyDashboardDesign()
            PositionSidebarBottom()

        End Using
        Timer1.Start()
        Display.Controls.Clear()
        DashboardCharts.TopLevel = False
        DashboardCharts.FormBorderStyle = FormBorderStyle.None
        DashboardCharts.Dock = DockStyle.Fill
        Display.Controls.Add(DashboardCharts)
        DashboardCharts.Show()



        If Role.Text = "Staff" Then
            usermanagementBTN.Visible = False
        Else
            usermanagementBTN.Visible = True
        End If

    End Sub


    Private Sub DashboardBtn_Click(sender As Object, e As EventArgs) Handles dashboardBtn.Click
        SetActiveNav(dashboardBtn)


        Display.Controls.Clear()
        DashboardCharts.RefreshDashboard()
        DashboardCharts.TopLevel = False
        DashboardCharts.FormBorderStyle = FormBorderStyle.None
        DashboardCharts.Dock = DockStyle.Fill
        Display.Controls.Add(DashboardCharts)
        DashboardCharts.Show()
        Debug.WriteLine($"Display client: {Display.ClientSize}   Charts form: {DashboardCharts.Size}")
        Debug.WriteLine($"AutoScale: {DashboardCharts.AutoScaleMode}  {DashboardCharts.AutoScaleDimensions} -> {DashboardCharts.CurrentAutoScaleDimensions}")


        DashboardCharts.stock()




    End Sub

    Private Sub InventoryManagementBtn_Click(sender As Object, e As EventArgs) Handles InventoryManagementBtn.Click
        SetActiveNav(InventoryManagementBtn)
        Display.Controls.Clear()
        InventoryManagement.TopLevel = False
        InventoryManagement.FormBorderStyle = FormBorderStyle.None
        InventoryManagement.Dock = DockStyle.Fill
        Display.Controls.Add(InventoryManagement)
        InventoryManagement.Show()
    End Sub

    Private Sub StockInformationBtn_Click(sender As Object, e As EventArgs) Handles StockInformationBtn.Click
        SetActiveNav(StockInformationBtn)
        Display.Controls.Clear()
        StockInformation.RefreshInformation()
        StockInformation.TopLevel = False
        StockInformation.FormBorderStyle = FormBorderStyle.None
        StockInformation.Dock = DockStyle.Fill
        Display.Controls.Add(StockInformation)
        StockInformation.Show()
    End Sub

    Private Sub GenerateReportBTN_Click(sender As Object, e As EventArgs) Handles GenerateReportBTN.Click
        SetActiveNav(GenerateReportBTN)
        Display.Controls.Clear()
        Generate_Reports.TopLevel = False
        Generate_Reports.FormBorderStyle = FormBorderStyle.None
        Generate_Reports.Dock = DockStyle.Fill
        Display.Controls.Add(Generate_Reports)
        Generate_Reports.Show()

    End Sub

    Private Sub LogoutBTN_Click(sender As Object, e As EventArgs) Handles LogoutBTN.Click
        If MsgBox("Do you want to log out?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            SessionTimer.Stop()
            Dim logoutTime As DateTime = DateTime.Now
            Dim Duration As TimeSpan = logoutTime - Session.loginTime

            MessageBox.Show("Session length: " & Duration.ToString("hh\:mm\:ss"))
            Session.loginTime = Nothing
            If Not dr Is Nothing And Not dr.IsClosed() Then dr.Close()
            Me.Close()
            login.matcheddata = False

            login.usernameBox.Clear()
                login.passwordBox.Clear()
                login.Show()
            End If
    End Sub

    Private Sub SessionTimer_Tick(sender As Object, e As EventArgs) Handles SessionTimer.Tick
        Dim elapsed As TimeSpan = DateTime.Now - Session.loginTime
        sessionLbl.Text = "Session Duration: " & elapsed.ToString("hh\:mm\:ss")
    End Sub


End Class