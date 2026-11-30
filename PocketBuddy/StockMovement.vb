Imports System.Data
Imports System.Data.SqlClient

Public NotInheritable Class StockMovement
    Private Sub New()
    End Sub

    Public Shared Sub EnsureSchema()
        query = "IF OBJECT_ID(N'dbo.StockMovement', N'U') IS NULL " &
                "CREATE TABLE dbo.StockMovement (" &
                "MovementID int IDENTITY(1,1) PRIMARY KEY, " &
                "ItemID int NOT NULL, MovementType varchar(3) NOT NULL, Quantity int NOT NULL, UserID varchar(50) NULL, " &
                "MovementDate datetime2 NOT NULL DEFAULT SYSDATETIME(), " &
                "CONSTRAINT CK_StockMovement_Type CHECK (MovementType IN ('IN','OUT')), " &
                "CONSTRAINT CK_StockMovement_Quantity CHECK (Quantity > 0), " &
                "CONSTRAINT FK_StockMovement_Item FOREIGN KEY (ItemID) REFERENCES dbo.Grocery_Item(ItemID)); " &
                "IF COL_LENGTH(N'dbo.StockMovement', N'UserID') IS NULL " &
                "ALTER TABLE dbo.StockMovement ADD UserID varchar(50) NULL; " &
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.StockMovement') AND name=N'IX_StockMovement_ItemID') " &
                "CREATE INDEX IX_StockMovement_ItemID ON dbo.StockMovement(ItemID); " &
                "IF COL_LENGTH(N'dbo.Grocery_Item', N'QuantityOnHand') IS NULL " &
                "ALTER TABLE dbo.Grocery_Item ADD QuantityOnHand int NOT NULL CONSTRAINT DF_Grocery_Item_QuantityOnHand DEFAULT 0;"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.ExecuteNonQuery()
        cmd.Dispose()

        ' Fill a zero balance from existing movements
        query = "UPDATE i SET QuantityOnHand = CASE WHEN ISNULL(m.Balance,0)<0 THEN 0 ELSE ISNULL(m.Balance,0) END " &
                "FROM dbo.Grocery_Item i LEFT JOIN (" &
                "SELECT ItemID,SUM(CASE WHEN MovementType='IN' THEN Quantity WHEN MovementType='OUT' THEN -Quantity ELSE 0 END) AS Balance " &
                "FROM dbo.StockMovement GROUP BY ItemID) m ON m.ItemID=i.ItemID " &
                "WHERE i.QuantityOnHand=0 AND ISNULL(m.Balance,0)<>0"
        cmd = New SqlClient.SqlCommand(query, sqlconn)
        cmd.ExecuteNonQuery()
        cmd.Dispose()
    End Sub

    Public Shared Sub ReceiveStock(itemId As Integer, quantity As Integer, userId As String)
        If quantity <= 0 Then
            Throw New ArgumentException("Enter a quantity greater than zero.")
        End If

        Dim trans As SqlTransaction = sqlconn.BeginTransaction()
        Try
            query = "UPDATE dbo.Grocery_Item SET QuantityOnHand = QuantityOnHand + @Quantity " &
                    "WHERE ItemID = @ItemID; " &
                    "INSERT INTO dbo.StockMovement (ItemID, MovementType, Quantity, UserID) " &
                    "VALUES (@ItemID, 'IN', @Quantity, @UserID);"
            cmd = New SqlClient.SqlCommand(query, sqlconn, trans)
            With cmd.Parameters
                .AddWithValue("@ItemID", itemId)
                .AddWithValue("@Quantity", quantity)
                .AddWithValue("@UserID", userId)
            End With
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            trans.Commit()
        Catch
            trans.Rollback()
            Throw
        End Try
    End Sub

    Public Shared Sub SellStock(itemId As Integer, quantity As Integer, userId As String)
        If quantity <= 0 Then
            Throw New ArgumentException("Enter a quantity greater than zero.")
        End If

        Dim trans As SqlTransaction = sqlconn.BeginTransaction()
        Try
            query = "UPDATE dbo.Grocery_Item SET QuantityOnHand = QuantityOnHand - @Quantity " &
                    "WHERE ItemID = @ItemID AND QuantityOnHand >= @Quantity; " &
                    "IF @@ROWCOUNT = 0 THROW 50001, 'Insufficient stock', 1; " &
                    "INSERT INTO dbo.StockMovement (ItemID, MovementType, Quantity, UserID) " &
                    "VALUES (@ItemID, 'OUT', @Quantity, @UserID);"
            cmd = New SqlClient.SqlCommand(query, sqlconn, trans)
            With cmd.Parameters
                .AddWithValue("@ItemID", itemId)
                .AddWithValue("@Quantity", quantity)
                .AddWithValue("@UserID", userId)
            End With
            cmd.ExecuteNonQuery()
            cmd.Dispose()
            trans.Commit()
        Catch
            trans.Rollback()
            Throw
        End Try
    End Sub

End Class