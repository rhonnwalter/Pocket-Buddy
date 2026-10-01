SELECT TOP (1000) [UserID]
      ,[FirstName]
      ,[MiddleName]
      ,[LastName]
      ,[Age]
      ,[Role]
      ,[Username]
      ,[Password]
      ,[Userimage]
  FROM [S5B2_DA_COOLPALS].[dbo].[USER_INFORMATION]



  use S5B2_DA_COOLPALS ;

  create table Grocery_Category (
   CategoryID   INT PRIMARY KEY IDENTITY(1,1),
   CategoryName VARCHAR(100) NOT NULL
  )

  create table Grocery_Item (
  ItemID          INT PRIMARY KEY IDENTITY(1,1),
  CategoryID      INT NOT NULL,
  ItemName        VARCHAR(150) NOT NULL,
  ItemPrice       DECIMAL(10,2) NOT NULL,
  QuantitySold    INT DEFAULT 0,
  QuantityStocked INT DEFAULT 0,
  Foreign Key (CategoryID) References Grocery_Category(CategoryID)
  )

  select * from Grocery_Item

  Insert Into Grocery_Category (CategoryName) Values 
  ('HouseholdProducts'),
  ('Beverages'),
  ('FreshProduce')

  select * from Grocery_Category

  select * from USER_INFORMATION
