Imports System.Data
Imports System.Data.SqlClient

Partial Public Class StockInformation
    Private stockTable As DataTable

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub StockInformation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshInformation()
    End Sub

    Public Sub RefreshInformation()
        Connection.connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then
            statusLabel.Text = "Database unavailable. Check the connection settings."
            Return
        End If

        Try
            StockMovement.EnsureSchema()
            LoadSummary()
            LoadStockTable()
            LoadSalesHistory()
            statusLabel.Text = "Stock information updated " & DateTime.Now.ToString("g")
        Catch ex As Exception
            statusLabel.Text = "Could not load stock information."
            MessageBox.Show("Could not load stock information: " & ex.Message, "Stock Information", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub LoadSummary()
        Const sql As String = _
            "SELECT COUNT(*) AS ProductCount, " &
            "ISNULL(SUM(ISNULL(p.QuantityOnHand, 0)), 0) AS UnitsAvailable, " &
            "ISNULL(SUM(ISNULL(p.QuantityReceived, ISNULL(i.QuantityStocked, 0))), 0) AS UnitsReceived, " &
            "ISNULL(SUM(ISNULL(i.QuantitySold, 0)), 0) AS UnitsSold, " &
            "ISNULL(SUM(ISNULL(p.QuantityOnHand, 0) * i.ItemPrice), 0) AS InventoryValue " &
            "FROM dbo.Grocery_Item AS i LEFT JOIN dbo.ProductStocked AS p ON p.ItemID = i.ItemID"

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
        Const sql As String = _
            "SELECT i.ItemID, i.ItemName AS Product, ISNULL(c.CategoryName, 'Uncategorized') AS Category, " &
            "i.ItemPrice AS Price, ISNULL(p.QuantityReceived, ISNULL(i.QuantityStocked, 0)) AS Received, " &
            "ISNULL(i.QuantitySold, 0) AS Sold, " &
            "ISNULL(p.QuantityOnHand, CASE WHEN ISNULL(i.QuantityStocked, 0) - ISNULL(i.QuantitySold, 0) < 0 " &
            "THEN 0 ELSE ISNULL(i.QuantityStocked, 0) - ISNULL(i.QuantitySold, 0) END) AS Available, " &
            "CAST(ISNULL(p.QuantityOnHand, CASE WHEN ISNULL(i.QuantityStocked, 0) - ISNULL(i.QuantitySold, 0) < 0 " &
            "THEN 0 ELSE ISNULL(i.QuantityStocked, 0) - ISNULL(i.QuantitySold, 0) END) * i.ItemPrice AS decimal(18,2)) AS StockValue, " &
            "p.UpdatedAt AS LastUpdated " &
            "FROM dbo.Grocery_Item AS i " &
            "LEFT JOIN dbo.Grocery_Category AS c ON c.CategoryID = i.CategoryID " &
            "LEFT JOIN dbo.ProductStocked AS p ON p.ItemID = i.ItemID " &
            "WHERE i.ItemName LIKE @Search OR c.CategoryName LIKE @Search " &
            "ORDER BY i.ItemName"

        stockTable = New DataTable()
        Using command As New SqlCommand(sql, Connection.sqlconn)
            command.Parameters.Add("@Search", SqlDbType.VarChar, 150).Value = "%" & searchBox.Text.Trim() & "%"
            Using adapter As New SqlDataAdapter(command)
                adapter.Fill(stockTable)
            End Using
        End Using

        stockGrid.DataSource = stockTable
        SetHeader("ItemID", "Item #")
        SetHeader("Price", "Unit price")
        SetHeader("Received", "Total received")
        SetHeader("Sold", "Total sold")
        SetHeader("Available", "On hand")
        SetHeader("StockValue", "Stock value")
        SetHeader("LastUpdated", "Last updated")
        statusLabel.Text = stockTable.Rows.Count.ToString("N0") & " product(s)"
    End Sub

    Private Sub SetHeader(columnName As String, heading As String)
        If stockGrid.Columns.Contains(columnName) Then stockGrid.Columns(columnName).HeaderText = heading
    End Sub

    Private Sub LoadSalesHistory()
        Const sql As String = _
            "SELECT TOP (300) s.SaleID, i.ItemName AS Product, s.Quantity, s.SoldAt " &
            "FROM dbo.ProductSold AS s INNER JOIN dbo.Grocery_Item AS i ON i.ItemID = s.ItemID " &
            "ORDER BY s.SoldAt DESC"

        Dim sales As New DataTable()
        Using adapter As New SqlDataAdapter(sql, Connection.sqlconn)
            adapter.Fill(sales)
        End Using
        salesGrid.DataSource = sales
        If salesGrid.Columns.Contains("SaleID") Then salesGrid.Columns("SaleID").HeaderText = "Sale #"
        If salesGrid.Columns.Contains("SoldAt") Then salesGrid.Columns("SoldAt").HeaderText = "Sold at"
    End Sub
End Class
