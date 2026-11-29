using Microsoft.Data.Sqlite;

namespace RoomBooking.Data;

public class Database
{
    private readonly string _connectionString;

    public Database(IConfiguration configuration)
    {
        var file = configuration["DatabaseFile"] ?? "database/bookings.db";
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, file));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true,
            DefaultTimeout = 10
        }.ToString();
    }

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void Initialize()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", "schema.sql"));
        command.ExecuteNonQuery();
    }
}
