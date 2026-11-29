namespace RoomBooking.Models;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string TeacherName { get; set; } = "";
    public string Date { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
}
