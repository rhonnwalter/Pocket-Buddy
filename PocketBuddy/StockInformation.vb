Imports System.Data.SqlClient

Partial Public Class StockInformation

    ' Totals per item, used by both the summary and the stock table
    Private Const MovementTotals As String =
        "(SELECT ItemID, " &
        "SUM(CASE WHEN MovementType='IN' THEN Quantity WHEN MovementType='OUT' THEN -Quantity ELSE 0 END) AS Available, " &
        "SUM(CASE WHEN MovementType='IN' THEN Quantity ELSE 0 END) AS UnitsReceived, " &
        "SUM(CASE WHEN MovementType='OUT' THEN Quantity ELSE 0 END) AS UnitsSold, " &
        "MAX(MovementDate) AS LastUpdated " &
        "FROM dbo.StockMovement GROUP BY ItemID) AS m ON m.ItemID = i.ItemID"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub StockInformation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        RefreshInformation()
    End Sub

    Public Sub RefreshInformation()
        Connection.Connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then
            statusLabel.Text = "Database unavailable. Check the connection settings."
            Return
        End If

        Try
            StockMovement.EnsureSchema()
            If filterCategoriesCBX.Items.Count = 0 Then LoadCategories()
            LoadSummary()
            LoadStockTable()
            LoadSalesHistory()
            statusLabel.Text = "Stock information updated " & DateTime.Now.ToString("g")
        Catch ex As Exception
            statusLabel.Text = "Could not load stock information."
            MessageBox.Show("Could not load stock information: " & ex.Message, "Stock Information", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadCategories()
        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Grocery_Category", Connection.sqlconn)
            adapter.Fill(dt)
        End Using

        Dim allRow = dt.NewRow()
        allRow("CategoryID") = 0
        allRow("CategoryName") = "All"
        dt.Rows.InsertAt(allRow, 0)

        filterCategoriesCBX.DisplayMember = "CategoryName"
        filterCategoriesCBX.ValueMember = "CategoryID"
        filterCategoriesCBX.DataSource = dt
        filterCategoriesCBX.SelectedIndex = 0
    End Sub

    Private Sub LoadSummary()
        Dim sql As String =
            "SELECT COUNT(*) AS ProductCount, " &
            "ISNULL(SUM(m.Available), 0) AS UnitsAvailable, " &
            "ISNULL(SUM(m.UnitsReceived), 0) AS UnitsReceived, " &
            "ISNULL(SUM(m.UnitsSold), 0) AS UnitsSold, " &
            "ISNULL(SUM(m.Available * i.ItemPrice), 0) AS InventoryValue " &
            "FROM dbo.Grocery_Item AS i LEFT JOIN " & MovementTotals

        Using command As New SqlCommand(sql, Connection.sqlconn)
            Using reader As SqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    productsValue.Text = Convert.ToInt32(reader("ProductCount")).ToString("N0")
                    availableValue.Text = Convert.ToInt64(reader("UnitsAvailable")).ToString("N0")
                    receivedValue.Text = Convert.ToInt64(reader("UnitsReceived")).ToString("N0")
                    soldValue.Text = Convert.ToInt64(reader("UnitsSold")).ToString("N0")
                    inventoryValue.Text = Convert.ToDecimal(reader("InventoryValue")).ToString("N2")
                End If
            End Using
        End Using
    End Sub

    Private Sub LoadStockTable()
        Dim sql As String =
            "SELECT i.ItemID AS [Item #], i.ItemName AS Product, " &
            "ISNULL(c.CategoryName, 'Uncategorized') AS Category, " &
            "i.ItemPrice AS [Unit price], " &
            "ISNULL(m.UnitsReceived, 0) AS [Total received], " &
            "ISNULL(m.UnitsSold, 0) AS [Total sold], " &
            "ISNULL(m.Available, 0) AS [On hand], " &
            "CAST(ISNULL(m.Available, 0) * i.ItemPrice AS decimal(18,2)) AS [Stock value], " &
            "m.LastUpdated AS [Last updated] " &
            "FROM dbo.Grocery_Item AS i " &
            "LEFT JOIN dbo.Grocery_Category AS c ON c.CategoryID = i.CategoryID " &
            "LEFT JOIN " & MovementTotals & " " &
            "WHERE (i.ItemName LIKE @Search OR c.CategoryName LIKE @Search) " &
            "AND (@CategoryID = 0 OR i.CategoryID = @CategoryID) " &
            "ORDER BY i.ItemName"

        Dim categoryId As Integer = 0
        If filterCategoriesCBX.SelectedIndex > 0 Then
            categoryId = Convert.ToInt32(filterCategoriesCBX.SelectedValue)
        End If

        Dim stockTable As New DataTable()
        Using command As New SqlCommand(sql, Connection.sqlconn)
            command.Parameters.AddWithValue("@Search", "%" & searchBox.Text.Trim() & "%")
            command.Parameters.AddWithValue("@CategoryID", categoryId)
            Using adapter As New SqlDataAdapter(command)
                adapter.Fill(stockTable)
            End Using
        End Using

        stockGrid.DataSource = stockTable
        statusLabel.Text = stockTable.Rows.Count.ToString("N0") & " product(s)"
    End Sub

    Private Sub LoadSalesHistory()
        Dim sql As String =
            "SELECT TOP (300) m.MovementID AS [Sale #], i.ItemName AS Product, m.Quantity, m.MovementDate AS [Sold at] " &
            "FROM dbo.StockMovement AS m INNER JOIN dbo.Grocery_Item AS i ON i.ItemID = m.ItemID " &
            "WHERE m.MovementType = 'OUT' ORDER BY m.MovementDate DESC, m.MovementID DESC"

        Dim sales As New DataTable()
        Using adapter As New SqlDataAdapter(sql, Connection.sqlconn)
            adapter.Fill(sales)
        End Using
        salesGrid.DataSource = sales
    End Sub

    Private Sub RefreshButton_Click(sender As Object, e As EventArgs) Handles refreshButton.Click
        RefreshInformation()
    End Sub

    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles searchButton.Click
        LoadStockTable()
    End Sub

    Private Sub SearchBox_KeyDown(sender As Object, e As KeyEventArgs) Handles searchBox.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadStockTable()
        End If
    End Sub

    Private Sub filterCategoriesCBX_SelectedIndexChanged(sender As Object, e As EventArgs) Handles filterCategoriesCBX.SelectedIndexChanged
        LoadStockTable()
    End Sub

End Class