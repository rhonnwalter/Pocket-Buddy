Imports System.Data.SqlClient
Imports System.IO

Public Class InventoryManagement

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
    Private Sub InventoryManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connect()
        If sqlconn.State = ConnectionState.Open Then StockMovement.EnsureSchema()
        LoadCategories()
        readdata()
        rowheight()
    End Sub
    Sub viewimage()
        Dim img() As Byte
        query = "Select * from Grocery_Item where ItemID ='" & ItemIDbox.Text & "'"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader

        While dr.Read
            If IsDBNull(dr("ProductImage")) Then
                productPicturebox.Image = Nothing
            Else
                img = dr("ProductImage")
                Dim ms As New MemoryStream(img)
                productPicturebox.Image = Image.FromStream(ms)
            End If
        End While
        dr.Close()
        cmd.Dispose()
    End Sub

    Sub readdata()
        InventoryManagementGrid.Rows.Clear()

        query = "SELECT i.ItemID, i.ItemName, i.CategoryID, c.CategoryName, 
                    i.ItemPrice, i.QuantitySold, i.QuantityStocked, i.ProductImage
             FROM Grocery_Item i
             INNER JOIN Grocery_Category c ON i.CategoryID = c.CategoryID
             WHERE (i.ItemName LIKE @s OR c.CategoryName LIKE @s)"

        If filterCategoryCBX.Text <> "" AndAlso filterCategoryCBX.Text <> "All" Then
            query &= " AND i.CategoryID = @CategoryID"
        End If

        query &= " ORDER BY i.ItemID ASC"

        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.Parameters.AddWithValue("@s", "%" & txtSearch.Text.Trim() & "%")

        If filterCategoryCBX.Text <> "" AndAlso filterCategoryCBX.Text <> "All" Then
            cmd.Parameters.AddWithValue("@CategoryID", filterCategoryCBX.Text)
        End If

        dr = cmd.ExecuteReader
        While dr.Read
            InventoryManagementGrid.Rows.Add(
            dr("ItemID"),
            dr("ItemName"),
            dr("CategoryID"),
            dr("CategoryName"),
            dr("ItemPrice"),
            dr("QuantitySold"),
            dr("QuantityStocked"),
            dr("ProductImage"),
            "EDIT",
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


        query = "Insert into Grocery_Item (CategoryID,ItemName,ItemPrice,QuantitySold,QuantityStocked,ProductImage)
            values (@CategoryID,@ItemName,@ItemPrice,@QuantitySold,@QuantityStocked,@ProductImage); SELECT CAST(SCOPE_IDENTITY() AS int);"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@ItemName", itemnameBox.Text)
            .AddWithValue("@CategoryID", cmbCategory.SelectedIndex)
            .AddWithValue("@ItemPrice", itempriceBox.Text)
            .AddWithValue("@QuantitySold", quantitysoldBox.Text)
            .AddWithValue("@QuantityStocked", quantitystockedBox.Text)



            If productPicturebox.Image Is Nothing Then
                .Add("@ProductImage", SqlDbType.Image).Value = DBNull.Value
            Else
                .Add("@ProductImage", SqlDbType.Image).Value = ms.ToArray()
            End If



        End With
        Dim newItemId As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        cmd.Dispose()

        Dim openingStock As Integer = Math.Max(0, Convert.ToInt32(quantitystockedBox.Text) - Convert.ToInt32(quantitysoldBox.Text))
        query = "INSERT INTO dbo.ProductStocked(ItemID,QuantityOnHand,QuantityReceived) VALUES(@ItemID,@OnHand,@Received)"
        Using stockCmd As New SqlClient.SqlCommand(query, sqlconn)
            stockCmd.Parameters.AddWithValue("@ItemID", newItemId)
            stockCmd.Parameters.AddWithValue("@OnHand", openingStock)
            stockCmd.Parameters.AddWithValue("@Received", Convert.ToInt32(quantitystockedBox.Text))
            stockCmd.ExecuteNonQuery()
        End Using


    End Sub

    ''CategoryID,ItemName,ItemPrice,QuantitySold,QuantityStocked,ProductImage
    Sub updatedata()
        Dim ms As New MemoryStream
        productPicturebox.Image.Save(ms, productPicturebox.Image.RawFormat)
        query = "Update Grocery_Item Set CategoryID = @CategoryID, ItemName = @ItemName, LastName = @Lastname, QuantitySold = @QuantitySold, QuantityStocked = @QuantityStocked,
                 Where ItemID = '" & ItemIDbox.Text & "' "
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        With cmd.Parameters
            .AddWithValue("@ItemName", itempriceBox.Text)
            .AddWithValue("@CategoryID", cmbCategory.SelectedIndex)
            .AddWithValue("@temPrice", quantitysoldBox.Text)
            .AddWithValue("@QuantitySold", quantitystockedBox.Text)
            .AddWithValue("@QuantityStocked", quantitysoldBox.Text)
            .AddWithValue("@Userimage", ms.ToArray())
        End With
        cmd.ExecuteNonQuery()
        cmd.Dispose()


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
        itemnameBox.Clear()
        cmbCategory.Controls.Clear()
        itempriceBox.Clear()
        quantitysoldBox.Clear()
        quantitystockedBox.Clear()




    End Sub

    Private Sub AddToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToolStripMenuItem.Click
        Dim existingproduct As Boolean = False

        query = "Select * from Grocery_Item"
        cmd = New SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader

        While dr.Read
            If dr("ItemName").ToString.Equals(itemnameBox.Text) Then
                existingproduct = True
            End If
        End While
        dr.Close()
        cmd.Dispose()

        If existingproduct Then
            MsgBox("Product is already existing ! ! ! ")

        ElseIf itemnameBox.Text = "" Then
            MsgBox("First name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf cmbCategory.SelectedValue = 0 Then
            MessageBox.Show("Please select a category.")
        ElseIf itempriceBox.Text = "" Then
            MsgBox("Middle name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf quantitysoldBox.Text = "" Then
            MsgBox("last name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf quantitystockedBox.Text = "" Then
            MsgBox("age cannot be Blank", MsgBoxStyle.Critical)


        Else
            adddata()
            MsgBox("Data Added")
            readdata()
            clear()


        End If

        UpdateToolStripMenuItem.Visible = False
        AddToolStripMenuItem.Visible = True

    End Sub

    Private Sub UpdateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateToolStripMenuItem.Click

        Dim existingproduct As Boolean = False

        query = "Select * from Grocery_Item"
        cmd = New SqlCommand(query, sqlconn)
        dr = cmd.ExecuteReader

        While dr.Read
            If dr("ItemName").ToString.Equals(itemnameBox.Text) Then
                existingproduct = True
            End If
        End While
        dr.Close()
        cmd.Dispose()

        If existingproduct Then
            MsgBox("Product is already existing ! ! ! ")

        ElseIf itemnameBox.Text = "" Then
            MsgBox("First name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf cmbCategory.Text = "" Then
            MsgBox("First name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf itempriceBox.Text = "" Then
            MsgBox("Middle name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf quantitysoldBox.Text = "" Then
            MsgBox("last name cannot be Blank", MsgBoxStyle.Critical)
        ElseIf quantitystockedBox.Text = "" Then
            MsgBox("age cannot be Blank", MsgBoxStyle.Critical)
        Else
            updatedata()
            MsgBox("Data UP DIT ")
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
        quantitysoldBox.Clear()
        quantitystockedBox.Clear()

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
            cmbCategory.SelectedIndex = InventoryManagementGrid.Item(2, i).Value
            quantitysoldBox.Text = InventoryManagementGrid.Item(3, i).Value
            quantitystockedBox.Text = InventoryManagementGrid.Item(4, i).Value
            viewimage()

            UpdateToolStripMenuItem.Visible = True
            AddToolStripMenuItem.Visible = False
            CancelToolStripMenuItem.Visible = True

        ElseIf e.ColumnIndex = 9 Then
            Dim confirm = MsgBox("Do you want to delete this good shi?", MsgBoxStyle.YesNo)
            If confirm = MsgBoxResult.Yes Then
                Dim i As Integer = InventoryManagementGrid.CurrentRow.Index
                deletedata(InventoryManagementGrid.Item(0, i).Value)
                readdata()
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
End Class
