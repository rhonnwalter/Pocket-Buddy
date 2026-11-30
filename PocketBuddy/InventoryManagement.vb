Imports System.Data.SqlClient
Imports System.IO

Public Class InventoryManagement

    Dim showArchive As Boolean = False

    Private Sub LoadCategories()

        query = "SELECT CategoryID, CategoryName FROM Grocery_Category"
        Dim cmd As New SqlCommand(query, sqlconn)
        Dim adapter As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()

        adapter.Fill(dt)
        cmd.Dispose()

        cmbCategory.DisplayMember = "CategoryName"
        cmbCategory.ValueMember = "CategoryID"
        cmbCategory.DataSource = dt

        Dim blankRow = dt.NewRow()
        blankRow("CategoryID") = 0
        blankRow("CategoryName") = "-- Select Category --"
        dt.Rows.InsertAt(blankRow, 0)

        cmbCategory.DisplayMember = "CategoryName"
        cmbCategory.ValueMember = "CategoryID"
        cmbCategory.DataSource = dt
        cmbCategory.SelectedIndex = 0
    End Sub

    Private loadingFilter As Boolean = False

    Private Sub LoadFilter()
        loadingFilter = True
        Dim dt As New DataTable()
        Using c As New SqlCommand("SELECT CategoryID, CategoryName FROM Grocery_Category", sqlconn)
            Using ad As New SqlDataAdapter(c)
                ad.Fill(dt)
            End Using
        End Using

        Dim allRow = dt.NewRow()
        allRow("CategoryID") = 0
        allRow("CategoryName") = "All"
        dt.Rows.InsertAt(allRow, 0)

        filterCategoryCBX.DropDownStyle = ComboBoxStyle.DropDownList
        filterCategoryCBX.DisplayMember = "CategoryName"
        filterCategoryCBX.ValueMember = "CategoryID"
        filterCategoryCBX.DataSource = dt
        filterCategoryCBX.SelectedIndex = 0
        loadingFilter = False
    End Sub

    Private Sub filterCategoryCBX_SelectedIndexChanged(sender As Object, e As EventArgs) Handles filterCategoryCBX.SelectedIndexChanged
        If Not loadingFilter Then readdata()
    End Sub

    'NEW SUBPROCEDURE 

    Sub deactivatedata(ByVal id As String)
        query = "Update Grocery_Item Set IsActive = 0 Where ItemID = @ItemID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@ItemID", id)
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub

    Sub activatedata(ByVal id As String)
        query = "Update Grocery_Item Set IsActive = 1 Where ItemID = @ItemID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@ItemID", id)
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub
    Private Sub addCategoryBTN_Click(sender As Object, e As EventArgs) Handles addCategoryBTN.Click
        Dim name As String = InputBox("Enter the new category name:", "Add Category").Trim()
        If name = "" Then Exit Sub                      ' Cancel or blank = do nothing

        ' 1. Block duplicates
        Using chk As New SqlCommand("SELECT COUNT(*) FROM dbo.Grocery_Category WHERE CategoryName = @n", sqlconn)
            chk.Parameters.AddWithValue("@n", name)
            If Convert.ToInt32(chk.ExecuteScalar()) > 0 Then
                MsgBox("That category already exists.", MsgBoxStyle.Critical)
                Exit Sub
            End If
        End Using

        ' 2. Insert and get the new CategoryID back
        Dim newId As Integer
        Using ins As New SqlCommand("INSERT INTO dbo.Grocery_Category (CategoryName, STATUS) " &
                                "OUTPUT INSERTED.CategoryID VALUES (@n, 'Active')", sqlconn)
            ins.Parameters.AddWithValue("@n", name)
            newId = Convert.ToInt32(ins.ExecuteScalar())
        End Using

        ' 3. Reload the combo box and select the new category

        LoadCategories()
        LoadFilter()
        cmbCategory.SelectedValue = newId
        cmbCategory.SelectedValue = newId
    End Sub
    Private Sub InventoryManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Connect()

        If sqlconn.State = ConnectionState.Open Then StockMovement.EnsureSchema()

        IsActive()
        LoadCategories()
        LoadFilter()
        readdata()
        rowheight()
    End Sub
    Sub viewimage()
        Dim img() As Byte
        query = "Select * from Grocery_Item Where ItemID = @ItemID"

        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@ItemID", Convert.ToInt32(ItemIDbox.Text))
        dr = cmd.ExecuteReader

        While dr.Read
            If IsDBNull(dr("ProductImage")) Then
                productPicturebox.Image = Nothing
            Else
                img = dr("ProductImage")
                Dim ms As New MemoryStream(img)
                productPicturebox.Image = Image.FromStream(ms)
            End If
            IsActiveCBX.SelectedItem = If(Convert.ToBoolean(dr("IsActive")), "True", "False")
        End While
        dr.Close()
        cmd.Dispose()
    End Sub
    Sub IsActive()
        IsActiveCBX.Items.Clear()
        With IsActiveCBX.Items
            .Add("True")
            .Add("False")


        End With
        IsActiveCBX.SelectedIndex = 0
    End Sub

    Sub readdata()
        InventoryManagementGrid.Rows.Clear()
        InventoryManagementGrid.Columns(9).HeaderText = If(showArchive, "Restore", "Archive")

        query = "SELECT i.ItemID, i.ItemName, i.CategoryID, c.CategoryName, i.ItemPrice, i.IsActive, " &
                "ISNULL(m.TotalReceived,0) AS TotalReceived, i.QuantityOnHand AS QuantityOnHand, i.ProductImage " &
                "FROM Grocery_Item i LEFT JOIN Grocery_Category c ON i.CategoryID = c.CategoryID " &
                "LEFT JOIN (SELECT ItemID, " &
                "SUM(CASE WHEN MovementType='IN' THEN Quantity ELSE 0 END) AS TotalReceived " &
                "FROM dbo.StockMovement GROUP BY ItemID) m ON m.ItemID=i.ItemID " &
                "WHERE (i.ItemName LIKE @s OR c.CategoryName LIKE @s)"

        query &= " AND i.IsActive = " & If(showArchive, 0, 1)

        If filterCategoryCBX.Text <> "" AndAlso filterCategoryCBX.Text <> "All" Then
            query &= " AND i.CategoryID = @CategoryID"
        End If

        query &= " ORDER BY i.ItemID ASC"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@s", "%" & txtSearch.Text.Trim() & "%")

        If filterCategoryCBX.Text <> "" AndAlso filterCategoryCBX.Text <> "All" Then
            cmd.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(filterCategoryCBX.SelectedValue))
        End If

        dr = cmd.ExecuteReader
        While dr.Read
            InventoryManagementGrid.Rows.Add(
            dr("ItemID"),
            dr("ItemName"),
            dr("CategoryID"),
            dr("CategoryName"),
            dr("ItemPrice"),
            dr("QuantityOnHand"),
            dr("IsActive"),
            dr("ProductImage"),
            "EDIT",
            If(showArchive, "RESTORE", "DELETE"),
            "DELETE"
        )
        End While
        cmd.Dispose()
        dr.Close()

        rowheight()

    End Sub

    Sub adddata()
        Dim ms As New MemoryStream

        If productPicturebox.Image IsNot Nothing Then
            productPicturebox.Image.Save(ms, productPicturebox.Image.RawFormat)
        End If


        query = "Insert into Grocery_Item (CategoryID,ItemName,ItemPrice,QuantityOnHand,ProductImage,IsActive) " &
                "values (@CategoryID,@ItemName,@ItemPrice,0,@ProductImage,@IsActive); SELECT CAST(SCOPE_IDENTITY() AS int);"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@ItemName", itemnameBox.Text)
            .AddWithValue("@CategoryID", Convert.ToInt32(cmbCategory.SelectedValue))
            .AddWithValue("@ItemPrice", itempriceBox.Text)
            .AddWithValue("@IsActive", IsActiveCBX.Text)



            If productPicturebox.Image Is Nothing Then
                .Add("@ProductImage", SqlDbType.Image).Value = DBNull.Value
            Else
                .Add("@ProductImage", SqlDbType.Image).Value = ms.ToArray()
            End If

        End With
        cmd.ExecuteScalar()
        cmd.Dispose()
    End Sub

    Sub updatedata()
        Dim ms As New MemoryStream
        If productPicturebox.Image IsNot Nothing Then productPicturebox.Image.Save(ms, productPicturebox.Image.RawFormat)
        query = "UPDATE dbo.Grocery_Item SET CategoryID=@CategoryID, ItemName=@ItemName, ItemPrice=@ItemPrice, ProductImage=@ProductImage, IsActive=@IsActive WHERE ItemID=@ItemID"
        Using updateCommand As New SqlCommand(query, sqlconn)
            updateCommand.Parameters.AddWithValue("@ItemName", itemnameBox.Text.Trim())
            updateCommand.Parameters.AddWithValue("@CategoryID", Convert.ToInt32(cmbCategory.SelectedValue))
            updateCommand.Parameters.AddWithValue("@ItemPrice", Convert.ToDecimal(itempriceBox.Text))
            updateCommand.Parameters.AddWithValue("@IsActive", IsActiveCBX.Text)
            updateCommand.Parameters.Add("@ProductImage", SqlDbType.Image).Value = If(productPicturebox.Image Is Nothing, CType(DBNull.Value, Object), ms.ToArray())
            updateCommand.Parameters.AddWithValue("@ItemID", Convert.ToInt32(ItemIDbox.Text))
            updateCommand.ExecuteNonQuery()
        End Using
    End Sub

    Sub DeleteData(ByVal uid As String)
        query = "DELETE FROM Grocery_Item WHERE ItemID = @ItemID"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@ItemID", uid)
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub

    Sub clear()
        productPicturebox.Image = Nothing
        ItemIDbox.Clear()
        itemnameBox.Clear()
        If cmbCategory.Items.Count > 0 Then cmbCategory.SelectedIndex = 0
        itempriceBox.Clear()
        quantityOnHandBox.Clear()

    End Sub

    Private Sub AddToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToolStripMenuItem.Click
        Dim existingproduct As Boolean = False
        Dim price As Decimal
        Const duplicateSql As String = "SELECT COUNT(*) FROM dbo.Grocery_Item WHERE ItemName=@ItemName"
        Using duplicateCommand As New SqlCommand(duplicateSql, sqlconn)
            duplicateCommand.Parameters.AddWithValue("@ItemName", itemnameBox.Text.Trim())
            existingproduct = Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0
        End Using

        If existingproduct Then
            MsgBox("Product is already in the inventory.")

        ElseIf String.IsNullOrWhiteSpace(itemnameBox.Text) Then
            MsgBox("Item name cannot be blank.", MsgBoxStyle.Critical)
        ElseIf cmbCategory.SelectedValue Is Nothing OrElse Convert.ToInt32(cmbCategory.SelectedValue) = 0 Then
            MessageBox.Show("Please select a category.")
        ElseIf Not Decimal.TryParse(itempriceBox.Text, price) OrElse price < 0 Then
            MsgBox("Enter a valid item price.", MsgBoxStyle.Critical)
        Else
            adddata()
            MsgBox("Item added. Use Record Stocks to receive its first stock.")
            readdata()
            clear()


        End If

        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True

    End Sub

    Private Sub UpdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateToolStripMenuItem.Click
        Dim existingProduct As Boolean
        Dim price As Decimal
        Const duplicateSql As String = "SELECT COUNT(*) FROM dbo.Grocery_Item WHERE ItemName=@ItemName AND ItemID<>@ItemID"
        Using duplicateCommand As New SqlCommand(duplicateSql, sqlconn)
            duplicateCommand.Parameters.AddWithValue("@ItemName", itemnameBox.Text.Trim())
            duplicateCommand.Parameters.AddWithValue("@ItemID", Convert.ToInt32(ItemIDbox.Text))
            existingProduct = Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0
        End Using

        If existingProduct Then
            MsgBox("Another item already uses that name.")
        ElseIf String.IsNullOrWhiteSpace(itemnameBox.Text) Then
            MsgBox("Item name cannot be blank.", MsgBoxStyle.Critical)
        ElseIf cmbCategory.SelectedValue Is Nothing OrElse Convert.ToInt32(cmbCategory.SelectedValue) = 0 Then
            MsgBox("Please select a category.", MsgBoxStyle.Critical)
        ElseIf Not Decimal.TryParse(itempriceBox.Text, price) OrElse price < 0 Then
            MsgBox("Enter a valid item price.", MsgBoxStyle.Critical)
        Else
            updatedata()
            MsgBox("Item details updated.")
            readdata()
            clear()


        End If

        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True
    End Sub

    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        clear()
    End Sub

    Private Sub CancelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CancelToolStripMenuItem.Click

        itemnameBox.Clear()
        itempriceBox.Clear()
        cmbCategory.SelectedIndex = -1
        quantityOnHandBox.Clear()


        productPicturebox.Image = Nothing

        ItemIDbox.ReadOnly = False
        ItemIDbox.Clear()

        ItemIDbox.ReadOnly = True
        MsgBox("ItemID after : " & ItemIDbox.Text)
        ItemIDbox.ReadOnly = True

        AddToolStripMenuItem.Visible = True
        UpdateToolStripMenuItem.Visible = False
        CancelToolStripMenuItem.Visible = False
    End Sub
    Sub rowheight()
        For i = 0 To InventoryManagementGrid.Rows.Count - 1
            InventoryManagementGrid.Rows(i).Height = 100
        Next
    End Sub
    Private Sub InventoryManagementGrid_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles InventoryManagementGrid.CellContentClick
        If e.ColumnIndex = 8 Then
            Dim i As Integer = InventoryManagementGrid.CurrentRow.Index

            ItemIDbox.Text = InventoryManagementGrid.Item(0, i).Value
            itemnameBox.Text = InventoryManagementGrid.Item(1, i).Value
            cmbCategory.SelectedValue = Convert.ToInt32(InventoryManagementGrid.Item(2, i).Value)
            itempriceBox.Text = InventoryManagementGrid.Item(4, i).Value.ToString()
            quantityOnHandBox.Text = InventoryManagementGrid.Item(5, i).Value.ToString()
            IsActiveCBX.Text = InventoryManagementGrid.Item(6, i).Value.ToString()
            viewimage()

            UpdateToolStripMenuItem.Visible = True
            AddToolStripMenuItem.Visible = False
            CancelToolStripMenuItem.Visible = True

        ElseIf e.ColumnIndex = 9 Then
            Dim i As Integer = InventoryManagementGrid.CurrentRow.Index
            If showArchive Then
                If MsgBox("Do you want to restore this item?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    activatedata(InventoryManagementGrid.Item(0, i).Value)
                    readdata()
                End If
            Else
                If MsgBox("Do you want to archive this item?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                    deactivatedata(InventoryManagementGrid.Item(0, i).Value)
                    readdata()
                End If
            End If

        End If
        rowheight()
    End Sub

    Private Sub productPicturebox_Click(sender As Object, e As EventArgs) Handles productPicturebox.Click

        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "Image Files (*.jpg,*.png)|*.jpg;*.png"

        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            productPicturebox.Image = Image.FromFile(OpenFileDialog1.FileName)
        End If

    End Sub



    Private Sub itempriceBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles itempriceBox.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c Then e.Handled = True
        If e.KeyChar = "."c AndAlso itempriceBox.Text.Contains(".") Then e.Handled = True
    End Sub

    Private Sub archiveBTN_Click(sender As Object, e As EventArgs) Handles archiveBTN.Click
        showArchive = Not showArchive
        archiveBTN.Text = If(showArchive, "View Active Items", "View Archive Items")
        readdata()
    End Sub

    Private Sub searchBtn_Click(sender As Object, e As EventArgs) Handles searchBtn.Click
        readdata()
    End Sub
End Class