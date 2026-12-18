ASP.NET MVC - Products Database (CP6)

Submit the source project with Queries/04_Products_Manipulation.sql and Data/Products.db.
The database is already populated with the final four rows from 04 LMS Performance Task 1.
The MVC form connects ProductID, ProductName, Brand and Price to tblProducts.
It supports adding, editing and deleting product records.

To run on a computer with .NET 9 SDK:
  cd ProductsMvc
  dotnet run --urls http://localhost:5075
Open http://localhost:5075/Products
No separate database server is required.

Queries/MVC_Web_Form_Queries.sql documents the parameterized database operations.
The Queries/04_Products_Manipulation.sql file reconstructs the original exercise.
The project uses SQLite and ASP.NET Core MVC.
