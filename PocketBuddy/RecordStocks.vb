Imports System.Data
Imports System.Data.SqlClient

Partial Public Class RecordStocks
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub RecordStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        RefreshMovements()
    End Sub

    Private loadingCategories As Boolean = False
    Public Sub RefreshMovements()
        Connection.Connect()
        If Connection.sqlconn.State <> ConnectionState.Open Then
            stockLabel.Text = "Available: database unavailable"
            Return
        End If

        Try
            StockMovement.EnsureSchema()
            LoadProducts()
            LoadCategories()
            readdata()
        Catch ex As Exception
            stockLabel.Text = "Available: unable to load"
            MessageBox.Show("Could not prepare the stock movement table: " & ex.Message, "Stock movements", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadCategories()
        loadingCategories = True
        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter("SELECT CategoryID, CategoryName FROM dbo.Grocery_Category ORDER BY CategoryName", Connection.sqlconn)
            adapter.Fill(dt)
        End Using

        Dim allRow = dt.NewRow()
        allRow("CategoryID") = 0
        allRow("CategoryName") = "All categories"
        dt.Rows.InsertAt(allRow, 0)

        categoryPicker.DisplayMember = "CategoryName"
        categoryPicker.ValueMember = "CategoryID"
        categoryPicker.DataSource = dt
        categoryPicker.SelectedIndex = 0
        loadingCategories = False
    End Sub

    Private Sub LoadProducts()
        Dim categoryId As Integer = 0
        If categoryPicker.SelectedIndex > 0 Then categoryId = Convert.ToInt32(categoryPicker.SelectedValue)

        ' remember the current product so it stays selected after a save
        Dim previousId As Object = itemPicker.SelectedValue

        Dim products As New DataTable()
        Using cmd As New SqlCommand(
            "SELECT ItemID, ItemName, QuantityOnHand FROM dbo.Grocery_Item " &
            "WHERE (@category = 0 OR CategoryID = @category) ORDER BY ItemName", Connection.sqlconn)
            cmd.Parameters.Add("@category", SqlDbType.Int).Value = categoryId
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(products)
            End Using
        End Using

        itemPicker.DisplayMember = "ItemName"
        itemPicker.ValueMember = "ItemID"
        itemPicker.DataSource = products
        If previousId IsNot Nothing AndAlso TypeOf previousId IsNot DataRowView Then
            itemPicker.SelectedValue = previousId   ' ignored if it's not in this category
        End If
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

        Dim available As Integer = Convert.ToInt32(productRow("QuantityOnHand"))
        stockLabel.Text = "Available: " & available.ToString("N0")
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
            Dim UserId As String = UserSession.UserID

            If isSale Then
                StockMovement.SellStock(itemId, quantity, UserId)
            Else
                StockMovement.ReceiveStock(itemId, quantity, UserId)
            End If

            LoadProducts()
            readdata()
            MessageBox.Show(If(isSale, "Sale recorded and available stock updated.", "Stock received and balance updated."), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As SqlException When ex.Number = 50001
            MessageBox.Show("There is not enough stock available for this sale.", "Insufficient stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("The stock movement could not be saved: " & ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ReadData: fill the grid with the latest stock-in and stock-out records.
    Private Sub readdata()
        Const sql As String = "SELECT TOP (100) m.MovementID, i.ItemName AS Product, m.MovementType, m.Quantity, m.MovementDate, m.UserID " &
                              "FROM dbo.StockMovement m INNER JOIN dbo.Grocery_Item i ON i.ItemID=m.ItemID ORDER BY m.MovementDate DESC,m.MovementID DESC"
        Dim movements As New DataTable()
        Using adapter As New SqlDataAdapter(sql, Connection.sqlconn)
            adapter.Fill(movements)
        End Using

        historyGrid.DataSource = movements
        If historyGrid.Columns.Contains("MovementID") Then historyGrid.Columns("MovementID").HeaderText = "Movement #"
        If historyGrid.Columns.Contains("MovementType") Then historyGrid.Columns("MovementType").HeaderText = "Type (IN/OUT)"
        If historyGrid.Columns.Contains("MovementDate") Then historyGrid.Columns("MovementDate").HeaderText = "Date"
        If historyGrid.Columns.Contains("UserID") Then historyGrid.Columns("UserID").HeaderText = "User ID"
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub categoryPicker_SelectedIndexChanged(sender As Object, e As EventArgs) Handles categoryPicker.SelectedIndexChanged
        If loadingCategories OrElse Connection.sqlconn.State <> ConnectionState.Open Then Return
        LoadProducts()
    End Sub
End Class
