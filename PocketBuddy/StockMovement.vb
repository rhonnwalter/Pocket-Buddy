Imports System.Data
Imports System.Data.SqlClient


Public NotInheritable Class StockMovement
    Private Sub New()
    End Sub

    Public Shared Sub EnsureSchema()
        Const query As String = "IF OBJECT_ID(N'dbo.ProductStocked', N'U') IS NULL " &
            "CREATE TABLE dbo.ProductStocked (ItemID int NOT NULL PRIMARY KEY, QuantityOnHand int NOT NULL CONSTRAINT DF_ProductStocked_OnHand DEFAULT 0, QuantityReceived int NOT NULL CONSTRAINT DF_ProductStocked_Received DEFAULT 0, UpdatedAt datetime2 NOT NULL CONSTRAINT DF_ProductStocked_Updated DEFAULT SYSDATETIME(), CONSTRAINT FK_ProductStocked_GroceryItem FOREIGN KEY (ItemID) REFERENCES dbo.Grocery_Item(ItemID)); " &
            "IF OBJECT_ID(N'dbo.ProductSold', N'U') IS NULL " &
            "CREATE TABLE dbo.ProductSold (SaleID int IDENTITY(1,1) NOT NULL PRIMARY KEY, ItemID int NOT NULL, Quantity int NOT NULL, SoldAt datetime2 NOT NULL CONSTRAINT DF_ProductSold_SoldAt DEFAULT SYSDATETIME(), CONSTRAINT FK_ProductSold_GroceryItem FOREIGN KEY (ItemID) REFERENCES dbo.Grocery_Item(ItemID)); " &
            "INSERT INTO dbo.ProductStocked(ItemID, QuantityOnHand, QuantityReceived) " &
            "SELECT i.ItemID, CASE WHEN ISNULL(i.QuantityStocked,0)-ISNULL(i.QuantitySold,0) < 0 THEN 0 ELSE ISNULL(i.QuantityStocked,0)-ISNULL(i.QuantitySold,0) END, ISNULL(i.QuantityStocked,0) " &
            "FROM dbo.Grocery_Item i WHERE NOT EXISTS (SELECT 1 FROM dbo.ProductStocked p WHERE p.ItemID=i.ItemID);"
        Using cmd As New SqlCommand(query, sqlconn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Shared Sub ReceiveStock(itemId As Integer, quantity As Integer)
        If quantity <= 0 Then Throw New ArgumentException("Enter a quantity greater than zero.")
        Using tx = Connection.sqlconn.BeginTransaction()
            Try
                Const query As String = "IF EXISTS (SELECT 1 FROM dbo.ProductStocked WITH (UPDLOCK,HOLDLOCK) WHERE ItemID=@id) " &
                    "UPDATE dbo.ProductStocked SET QuantityOnHand=QuantityOnHand+@qty, QuantityReceived=QuantityReceived+@qty, UpdatedAt=SYSDATETIME() WHERE ItemID=@id " &
                    "ELSE INSERT INTO dbo.ProductStocked(ItemID,QuantityOnHand,QuantityReceived) VALUES(@id,@qty,@qty); " &
                    "UPDATE dbo.Grocery_Item SET QuantityStocked=ISNULL(QuantityStocked,0)+@qty WHERE ItemID=@id;"
                Using cmd As New SqlCommand(query, sqlconn, tx)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = itemId
                    cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity
                    cmd.ExecuteNonQuery()
                End Using
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub

    Public Shared Sub SellStock(itemId As Integer, quantity As Integer)
        If quantity <= 0 Then Throw New ArgumentException("Enter a quantity greater than zero.")
        Using tx = Connection.sqlconn.BeginTransaction(IsolationLevel.Serializable)
            Try
                Const query As String = "UPDATE dbo.ProductStocked WITH (UPDLOCK,HOLDLOCK) SET QuantityOnHand=QuantityOnHand-@qty, UpdatedAt=SYSDATETIME() WHERE ItemID=@id AND QuantityOnHand>=@qty; " &
                    "IF @@ROWCOUNT=0 THROW 50001, 'There is not enough stock available for this sale.', 1; " &
                    "INSERT INTO dbo.ProductSold(ItemID,Quantity) VALUES(@id,@qty); " &
                    "UPDATE dbo.Grocery_Item SET QuantitySold=ISNULL(QuantitySold,0)+@qty WHERE ItemID=@id;"
                Using cmd As New SqlCommand(query, Connection.sqlconn, tx)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = itemId
                    cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity
                    cmd.ExecuteNonQuery()
                End Using
                tx.Commit()
            Catch
                tx.Rollback()
                Throw
            End Try
        End Using
    End Sub
End Class
