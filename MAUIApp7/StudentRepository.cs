using SQLite;
using MAUIApp7.Models;
namespace MAUIApp7;
public class StudentRepository
{
    private readonly string _dbPath;
    public string StatusMessage { get; set; } = "";
    private SQLiteConnection? conn;
    private void Init()
    {
        if (conn != null) return;
        conn = new SQLiteConnection(_dbPath);
        conn.CreateTable<Student>();
    }
    public StudentRepository(string dbPath)
    {
        _dbPath = dbPath;
    }
    public void AddNewStudent(string? name)
    {
        try
        {
            Init();
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Valid name required");
            conn!.Insert(new Student { Name = name.Trim() });
            StatusMessage = $"Record added (Name: {name.Trim()})";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to add {name}. Error: {ex.Message}";
        }
    }
    public List<Student> GetSection()
    {
        try
        {
            Init();
            var section = conn!.Table<Student>().OrderBy(s => s.Id).ToList();
            StatusMessage = "";
            return section;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to retrieve data. {ex.Message}";
            return new List<Student>();
        }
    }
}