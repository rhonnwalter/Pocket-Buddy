Imports System.Data.SqlClient
Imports System.IO

Public Class Generate_Reports

    Private rowIndex As Integer = 0

    Private Sub Generate_Reports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ArrangeLayout()
        SetupGrid()

    End Sub

    Private Sub StyleHeaderButton(btn As Button)
        btn.Dock = DockStyle.Left
        btn.Width = 200
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Theme.Accent
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btn.Cursor = Cursors.Hand
        btn.UseVisualStyleBackColor = False
    End Sub

    ' Header bar on top with the button, grid fills the rest - nothing overlaps.
    Private Sub ArrangeLayout()
        Me.SuspendLayout()
        Me.BackColor = Theme.PageBack

        Dim header As New Panel()
        header.Dock = DockStyle.Top
        header.Height = 72
        header.BackColor = Theme.PanelBack
        header.Padding = New Padding(16, 14, 16, 14)

        Dim body As New Panel()
        body.Dock = DockStyle.Fill
        body.BackColor = Theme.PageBack
        body.Padding = New Padding(16)

        Me.Controls.Remove(generatebtn)
        Me.Controls.Remove(PrintBtn)
        Me.Controls.Remove(cboPeriod)
        Me.Controls.Remove(reportGrid)

        StyleHeaderButton(generatebtn)
        StyleHeaderButton(PrintBtn)

        ' Style the combo to match the theme
        cboPeriod.DropDownStyle = ComboBoxStyle.DropDownList
        cboPeriod.FlatStyle = FlatStyle.Flat
        cboPeriod.Font = New Font("Segoe UI", 11.0F)
        cboPeriod.BackColor = Color.White
        cboPeriod.ForeColor = Theme.Accent
        cboPeriod.Cursor = Cursors.Hand
        cboPeriod.Dock = DockStyle.Top   ' fills the width of its host

        ' Host panel so the combo sits vertically centered with the buttons
        Dim periodHost As New Panel()
        periodHost.Dock = DockStyle.Left
        periodHost.Width = 150
        periodHost.Padding = New Padding(0, 8, 0, 0)   ' pushes it down to center
        periodHost.Controls.Add(cboPeriod)

        Dim gap1 As New Panel() : gap1.Dock = DockStyle.Left : gap1.Width = 12
        Dim gap2 As New Panel() : gap2.Dock = DockStyle.Left : gap2.Width = 12

        ' Last added = leftmost
        header.Controls.Add(PrintBtn)
        header.Controls.Add(gap2)
        header.Controls.Add(generatebtn)
        header.Controls.Add(gap1)
        header.Controls.Add(periodHost)

        reportGrid.Dock = DockStyle.Fill
        body.Controls.Add(reportGrid)

        Me.Controls.Add(body)
        Me.Controls.Add(header)
        Me.ResumeLayout(True)
    End Sub

    Private Sub SetupGrid()
        reportGrid.Columns.Clear()
        reportGrid.Columns.Add("ItemID", "Item ID")
        reportGrid.Columns.Add("ItemName", "Item Name")
        reportGrid.Columns.Add("Category", "Category")
        reportGrid.Columns.Add("MovementType", "Movement Type")
        reportGrid.Columns.Add("Quantity", "Quantity")
        reportGrid.Columns.Add("MovementDate", "Date")
        reportGrid.Columns.Add("MovementTime", "Time")
        reportGrid.Columns.Add("UserName", "Recorded By")


        reportGrid.AllowUserToAddRows = False
        reportGrid.AllowUserToDeleteRows = False
        reportGrid.AllowUserToResizeRows = False
        reportGrid.ReadOnly = True
        reportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        reportGrid.MultiSelect = False
        reportGrid.RowHeadersVisible = False

        Theme.StyleGrid(reportGrid)
        reportGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        reportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        reportGrid.ColumnHeadersHeight = 35
        reportGrid.DefaultCellStyle.Font = New Font("Segoe UI", 9)
        reportGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        reportGrid.RowTemplate.Height = 28

        reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        reportGrid.Columns("ItemID").FillWeight = 50
        reportGrid.Columns("ItemName").FillWeight = 120
        reportGrid.Columns("Category").FillWeight = 60
        reportGrid.Columns("MovementType").FillWeight = 70
        reportGrid.Columns("Quantity").FillWeight = 60
        reportGrid.Columns("MovementDate").FillWeight = 80
        reportGrid.Columns("MovementTime").FillWeight = 70
        reportGrid.Columns("UserName").FillWeight = 110

    End Sub




    Private Sub PrintBtn_Click(sender As Object, e As EventArgs) Handles PrintBtn.Click
        If reportGrid.Rows.Count = 0 Then
            MessageBox.Show("Generate a report first.")
            Exit Sub
        End If
        PrintDocument1.DefaultPageSettings.Landscape = True
        Using preview As New PrintPreviewDialog()
            preview.Document = PrintDocument1
            preview.WindowState = FormWindowState.Maximized
            preview.ShowDialog()
        End Using
    End Sub

    Private Sub PrintDocument1_BeginPrint(sender As Object, e As Printing.PrintEventArgs) Handles PrintDocument1.BeginPrint
        rowIndex = 0
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim colCount As Integer = reportGrid.Columns.Count
        Dim ratios() As Double = {0.06, 0.18, 0.09, 0.12, 0.09, 0.12, 0.1, 0.24}


        If ratios.Length <> colCount Then
            ReDim ratios(colCount - 1)
            For i As Integer = 0 To colCount - 1
                ratios(i) = 1.0 / colCount
            Next
        End If

        Dim colX(colCount - 1) As Single
        Dim colW(colCount - 1) As Single
        Dim cx As Single = e.MarginBounds.Left
        For i As Integer = 0 To colCount - 1
            colX(i) = cx
            colW(i) = CSng(e.MarginBounds.Width * ratios(i))
            cx += colW(i)
        Next

        Dim y As Single = e.MarginBounds.Top

        Using titleFont As New Font("Arial", 16, FontStyle.Bold),
        headFont As New Font("Arial", 9, FontStyle.Bold),
        bodyFont As New Font("Arial", 9),
          fmt As New StringFormat()

            fmt.Trimming = StringTrimming.EllipsisCharacter
            fmt.FormatFlags = StringFormatFlags.NoWrap

            e.Graphics.DrawString(cboPeriod.Text + " " + "Inventory Report", titleFont, Brushes.Black, e.MarginBounds.Left, y)
            y += 30
            e.Graphics.DrawString("Date: " & DateTime.Now.ToString("MM/dd/yyyy"), bodyFont, Brushes.Black, e.MarginBounds.Left, y)
            y += 18
            e.Graphics.DrawString("Generated By: " & UserSession.UserID & " " & UserSession.FullName, bodyFont, Brushes.Black, e.MarginBounds.Left, y)
            y += 35

            For i As Integer = 0 To colCount - 1
                e.Graphics.DrawString(reportGrid.Columns(i).HeaderText, headFont, Brushes.Black,
                                  New RectangleF(colX(i), y, colW(i) - 5, 20), fmt)
            Next
            y += 25
            e.Graphics.DrawLine(Pens.Black, e.MarginBounds.Left, y, e.MarginBounds.Right, y)
            y += 8

            While rowIndex < reportGrid.Rows.Count
                If y > e.MarginBounds.Bottom - 25 Then
                    e.HasMorePages = True
                    Exit Sub
                End If

                Dim row As DataGridViewRow = reportGrid.Rows(rowIndex)
                For i As Integer = 0 To colCount - 1
                    Dim value As String = If(row.Cells(i).Value Is Nothing, "", row.Cells(i).Value.ToString())
                    e.Graphics.DrawString(value, bodyFont, Brushes.Black,
                                      New RectangleF(colX(i), y, colW(i) - 5, 20), fmt)
                Next
                y += 25
                rowIndex += 1
            End While
        End Using

        e.HasMorePages = False
    End Sub

    Private Sub generatebtn_Click(sender As Object, e As EventArgs) Handles generatebtn.Click
        If sqlconn Is Nothing OrElse sqlconn.State <> ConnectionState.Open Then
            Connect()
        End If

        Dim fromDate As Date
        Dim toDate As Date


        If Not cboPeriod.Text = Nothing Then
            Select Case cboPeriod.Text
                Case "Daily"
                    fromDate = DateTime.Today
                    toDate = DateTime.Today.AddDays(1)
                Case "Weekly"
                    Dim diff As Integer = (7 + CInt(DateTime.Today.DayOfWeek) - CInt(DayOfWeek.Monday)) Mod 7
                    fromDate = DateTime.Today.AddDays(-diff)
                    toDate = DateTime.Today.AddDays(7)
                Case "Monthly"
                    fromDate = New Date(DateTime.Today.Year, DateTime.Today.Month, 1)
                    toDate = fromDate.AddMonths(1)
                Case "Yearly"
                    fromDate = New Date(DateTime.Today.Year, 1, 1)
                    toDate = fromDate.AddYears(1)
            End Select

        Else
            MsgBox("Please Select Period to Generate first", MsgBoxStyle.Critical)
            Exit Sub
        End If





        reportGrid.Rows.Clear()
        query = "SELECT i.ItemID, i.ItemName, c.CategoryName,
        m.MovementType, m.Quantity, m.MovementDate, " &
        "ISNULL(u.FirstName + ' ' + u.LastName, m.UserID) AS UserName " &
        "FROM dbo.StockMovement m " &
        "INNER JOIN dbo.Grocery_Item i ON i.ItemID = m.ItemID " &
        "INNER JOIN dbo.Grocery_Category c On c.CategoryID = i.CategoryID " &
        "LEFT JOIN dbo.USER_INFORMATION u ON u.UserID = m.UserID OR u.Username = m.UserID " &
        "WHERE m.MovementDate >= @from AND m.MovementDate < @to " &
        "ORDER BY m.MovementDate DESC"

        cmd = New SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@from", fromDate)
        cmd.Parameters.AddWithValue("@to", toDate)
        dr = cmd.ExecuteReader()

        Dim totalIn As Integer = 0
        Dim totalOut As Integer = 0

        While dr.Read()

            Dim qty As Integer = Convert.ToInt32(dr("Quantity"))
            If dr("MovementType").ToString() = "IN" Then
                totalIn += qty
            ElseIf dr("MovementType").ToString() = "OUT" Then
                totalOut += qty
            End If

            Dim moveDate As DateTime = Convert.ToDateTime(dr("MovementDate"))
            reportGrid.Rows.Add(
        dr("ItemID"), dr("ItemName"), dr("CategoryName"), dr("MovementType"), dr("Quantity"),
        moveDate.ToString("MM/dd/yyyy"),
        moveDate.ToString("hh:mm tt"), dr("UserName"))

        End While

        dr.Close()
        cmd.Dispose()


    End Sub

End Class