Imports System.Data
Imports System.Data.SqlClient

Partial Public Class RecordStocks
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub RecordStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RefreshMovements()
    End Sub

    Public Sub RefreshMovements()
        Connection.connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then
            stockLabel.Text = "Available: database unavailable"
            Return
        End If

        Try
            StockMovement.EnsureSchema()
            LoadProducts()
            LoadHistory()
        Catch ex As Exception
            stockLabel.Text = "Available: unable to load"
            MessageBox.Show("Could not prepare the stock tables: " & ex.Message, "Stock movements", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadProducts()
        Const sql As String = "SELECT i.ItemID, i.ItemName, ISNULL(p.QuantityOnHand,0) AS QuantityOnHand FROM dbo.Grocery_Item i LEFT JOIN dbo.ProductStocked p ON p.ItemID=i.ItemID ORDER BY i.ItemName"
        Dim products As New DataTable()
        Using adapter As New SqlDataAdapter(sql, Connection.sqlconn)
            adapter.Fill(products)
        End Using

        itemPicker.DisplayMember = "ItemName"
        itemPicker.ValueMember = "ItemID"
        itemPicker.DataSource = products
        UpdateAvailableStock()
    End Sub

    Private Sub itemPicker_SelectedIndexChanged(sender As Object, e As EventArgs) Handles itemPicker.SelectedIndexChanged
        UpdateAvailableStock()
    End Sub

    Private Sub UpdateAvailableStock()
        If Connection.sqlconn.State <> ConnectionState.Open Then
            stockLabel.Text = "Available: database unavailable"
            Return
        End If

        Dim productRow = TryCast(itemPicker.SelectedItem, DataRowView)
        If productRow Is Nothing Then
            stockLabel.Text = If(itemPicker.Items.Count = 0, "Available: no products", "Available: select a product")
            Return
        End If

        Try
            ' Read the latest balance for the selected product from SQL Server.
            Const sql As String = "SELECT QuantityOnHand FROM dbo.ProductStocked WHERE ItemID = @ItemID"
            Using command As New SqlCommand(sql, Connection.sqlconn)
                command.Parameters.Add("@ItemID", SqlDbType.Int).Value = Convert.ToInt32(productRow("ItemID"))
                Dim result As Object = command.ExecuteScalar()
                Dim available As Integer = If(result Is Nothing OrElse result Is DBNull.Value, 0, Convert.ToInt32(result))
                stockLabel.Text = "Available: " & available.ToString("N0")
            End Using
        Catch
            stockLabel.Text = "Available: unable to load"
        End Try
    End Sub

    Private Sub ReceiveButton_Click(sender As Object, e As EventArgs) Handles receiveButton.Click
        ApplyMovement(isSale:=False)
    End Sub

    Private Sub SellButton_Click(sender As Object, e As EventArgs) Handles sellButton.Click
        ApplyMovement(isSale:=True)
    End Sub

    Private Sub ApplyMovement(isSale As Boolean)
        If itemPicker.SelectedValue Is Nothing Then
            MessageBox.Show("Add a product in Inventory Management first.", "No product selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Dim itemId As Integer = Convert.ToInt32(itemPicker.SelectedValue)
            Dim quantity As Integer = Convert.ToInt32(quantityPicker.Value)

            If isSale Then
                StockMovement.SellStock(itemId, quantity)
            Else
                StockMovement.ReceiveStock(itemId, quantity)
            End If

            LoadProducts()
            LoadHistory()
            MessageBox.Show(If(isSale, "Sale recorded and available stock updated.", "Stock received and balance updated."), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As SqlException When ex.Number = 50001
            MessageBox.Show("There is not enough stock available for this sale.", "Insufficient stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("The stock movement could not be saved: " & ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadHistory()
        Const sql As String = "SELECT TOP (100) s.SaleID, i.ItemName AS Product, s.Quantity, s.SoldAt FROM dbo.ProductSold s INNER JOIN dbo.Grocery_Item i ON i.ItemID=s.ItemID ORDER BY s.SoldAt DESC"
        Dim sales As New DataTable()
        Using adapter As New SqlDataAdapter(sql, Connection.sqlconn)
            adapter.Fill(sales)
        End Using

        historyGrid.DataSource = sales
        If historyGrid.Columns.Contains("SaleID") Then historyGrid.Columns("SaleID").HeaderText = "Sale #"
        If historyGrid.Columns.Contains("SoldAt") Then historyGrid.Columns("SoldAt").HeaderText = "Sold at"
    End Sub
End Class
