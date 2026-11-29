using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Data;
using RoomBooking.Models;

namespace RoomBooking.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly RoomRepository _rooms;

    public RoomsController(RoomRepository rooms) => _rooms = rooms;

    [HttpGet]
    public ActionResult<List<Room>> GetAll([FromQuery, Range(1, int.MaxValue)] int? minCapacity)
        => Ok(_rooms.GetAll(minCapacity));

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = _rooms.GetById(id);
        return room is null ? NotFound(new { message = "Аудитория не найдена." }) : Ok(room);
    }
}
