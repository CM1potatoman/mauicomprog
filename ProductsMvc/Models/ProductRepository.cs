using Microsoft.Data.Sqlite;
namespace ProductsMvc.Models;

public class ProductRepository(string database)
{
    private SqliteConnection Open()
    {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder {
            DataSource = database, Mode = SqliteOpenMode.ReadWrite }.ToString());
        db.Open();
        return db;
    }

    public List<Product> GetAll()
    {
        var products = new List<Product>();
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT ProductID, ProductName, Brand, Price FROM tblProducts ORDER BY ProductID";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            products.Add(new Product { ProductID = reader.GetInt32(0),
                ProductName = reader.GetString(1),
                Brand = reader.IsDBNull(2) ? null : reader.GetString(2),
                Price = Convert.ToDecimal(reader.GetDouble(3)) });
        return products;
    }

    public void Save(Product p, bool editing)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = editing
            ? "UPDATE tblProducts SET ProductName=@name, Brand=@brand, Price=@price WHERE ProductID=@id"
            : "INSERT INTO tblProducts (ProductID, ProductName, Brand, Price) VALUES (@id,@name,@brand,@price)";
        cmd.Parameters.AddWithValue("@id", p.ProductID);
        cmd.Parameters.AddWithValue("@name", p.ProductName.Trim());
        cmd.Parameters.AddWithValue("@brand", string.IsNullOrWhiteSpace(p.Brand) ? DBNull.Value : p.Brand.Trim());
        cmd.Parameters.AddWithValue("@price", (double)p.Price);
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Product not found.");
    }

    public void Delete(int id)
    {
        using var db = Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "DELETE FROM tblProducts WHERE ProductID=@id";
        cmd.Parameters.AddWithValue("@id", id);
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Product not found.");
    }
}
