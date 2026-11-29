using Microsoft.Data.Sqlite;
using RoomBooking.Models;

namespace RoomBooking.Data;

public class BookingRepository
{
    private readonly Database _database;

    public BookingRepository(Database database) => _database = database;

    public List<Booking> GetAll(int? roomId, string? date)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, RoomId, TeacherName, Date, StartTime, EndTime FROM Bookings
            WHERE (@roomId IS NULL OR RoomId = @roomId)
              AND (@date IS NULL OR Date = @date)
            ORDER BY Date, StartTime, RoomId, Id
            """;
        command.Parameters.AddWithValue("@roomId", (object?)roomId ?? DBNull.Value);
        command.Parameters.AddWithValue("@date", (object?)date ?? DBNull.Value);
        using var reader = command.ExecuteReader();
        var bookings = new List<Booking>();
        while (reader.Read()) bookings.Add(Read(reader));
        return bookings;
    }

    public Booking? GetById(int id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, RoomId, TeacherName, Date, StartTime, EndTime FROM Bookings WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public Booking? Add(BookingInput input)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Bookings (RoomId, TeacherName, Date, StartTime, EndTime)
            VALUES (@roomId, @teacherName, @date, @start, @end)
            RETURNING Id
            """;
        command.Parameters.AddWithValue("@roomId", input.RoomId);
        command.Parameters.AddWithValue("@teacherName", input.TeacherName.Trim());
        command.Parameters.AddWithValue("@date", input.Date);
        command.Parameters.AddWithValue("@start", input.StartTime);
        command.Parameters.AddWithValue("@end", input.EndTime);
        try
        {
            var id = Convert.ToInt32(command.ExecuteScalar());
            return new Booking
            {
                Id = id, RoomId = input.RoomId, TeacherName = input.TeacherName.Trim(),
                Date = input.Date, StartTime = input.StartTime, EndTime = input.EndTime
            };
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19 && ex.Message.Contains("BOOKING_CONFLICT"))
        {
            return null;
        }
    }

    public bool Delete(int id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Bookings WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        return command.ExecuteNonQuery() > 0;
    }

    private static Booking Read(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0), RoomId = reader.GetInt32(1), TeacherName = reader.GetString(2),
        Date = reader.GetString(3), StartTime = reader.GetString(4), EndTime = reader.GetString(5)
    };
}
