using Microsoft.Data.Sqlite;
using RoomBooking.Models;

namespace RoomBooking.Data;

public class RoomRepository
{
    private readonly Database _database;

    public RoomRepository(Database database) => _database = database;

    public List<Room> GetAll(int? minCapacity)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Number, Capacity, Equipment FROM Rooms
            WHERE Capacity >= @minCapacity ORDER BY Number
            """;
        command.Parameters.AddWithValue("@minCapacity", minCapacity ?? 0);
        using var reader = command.ExecuteReader();
        var rooms = new List<Room>();
        while (reader.Read()) rooms.Add(Read(reader));
        return rooms;
    }

    public Room? GetById(int id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Number, Capacity, Equipment FROM Rooms WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    private static Room Read(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0), Number = reader.GetString(1),
        Capacity = reader.GetInt32(2), Equipment = reader.GetString(3)
    };
}
