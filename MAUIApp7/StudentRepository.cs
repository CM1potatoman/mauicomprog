using SQLite;
using MAUIApp7.Models;
namespace MAUIApp7;
public class StudentRepository
{
    private readonly string _dbPath;
    public string StatusMessage { get; set; } = "";
    private SQLiteAsyncConnection? conn;
    private async Task Init()
    {
        if (conn != null) return;
        conn = new SQLiteAsyncConnection(_dbPath);
        await conn.CreateTableAsync<Student>();
    }
    public StudentRepository(string dbPath) { _dbPath = dbPath; }
    public async Task AddNewStudent(string? name)
    {
        try
        {
            await Init();
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Valid name required");
            int result = await conn!.InsertAsync(new Student { Name = name.Trim() });
            StatusMessage = $"Record added (Name: {name.Trim()})";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to add {name}. Error: {ex.Message}";
        }
    }
    public async Task<List<Student>> GetSection()
    {
        try
        {
            await Init();
            StatusMessage = "";
            return await conn!.Table<Student>().ToListAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to retrieve data. {ex.Message}";
            return new List<Student>();
        }
    }
}