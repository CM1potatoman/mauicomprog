using SQLite;
using MAUIApp7.Models;

namespace MAUIApp7;

public class StudentRepository
{
    string _dbPath;
    public string StatusMessage { get; set; } = "";
    private SQLiteAsyncConnection? conn;

    private async Task Init()
    {
        if (conn != null)
            return;

        conn = new SQLiteAsyncConnection(_dbPath);
        await conn.CreateTableAsync<Student>();
    }

    public StudentRepository(string dbPath)
    {
        _dbPath = dbPath;
    }

    public async Task AddNewStudent(string name)
    {
        int result = 0;
        try
        {
            await Init();

            if (string.IsNullOrEmpty(name))
                throw new Exception("Valid name required");

            result = await conn!.InsertAsync(new Student { Name = name });
            StatusMessage = string.Format("Record added (Name: {1})", result, name);
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Failed to add {0}. Error: {1}", name, ex.Message);
        }
    }

    public async Task<List<Student>> GetSection()
    {
        try
        {
            await Init();
            return await conn!.Table<Student>().ToListAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = string.Format("Failed to retrieve data. {0}", ex.Message);
        }

        return new List<Student>();
    }
}