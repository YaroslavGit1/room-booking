using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using RoomBooking.Data;
using RoomBooking.Models;

namespace RoomBooking.Controllers;

[ApiController]
[Route("api/bookings")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
public class BookingsController : ControllerBase
{
    private readonly BookingRepository _bookings;
    private readonly RoomRepository _rooms;

    public BookingsController(BookingRepository bookings, RoomRepository rooms)
    {
        _bookings = bookings;
        _rooms = rooms;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Booking>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public ActionResult<List<Booking>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int? roomId, [FromQuery] string? date)
    {
        if (date is not null && !DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _))
            return BadRequest(new { message = "Укажите существующую дату в формате ГГГГ-ММ-ДД." });
        return Ok(_bookings.GetAll(roomId, date));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Booking), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public ActionResult<Booking> GetById(int id)
    {
        var booking = _bookings.GetById(id);
        return booking is null ? NotFound(new { message = "Бронь не найдена." }) : Ok(booking);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Booking), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(object), StatusCodes.Status409Conflict)]
    public ActionResult<Booking> Create(BookingInput input)
    {
        if (_rooms.GetById(input.RoomId) is null)
            return NotFound(new { message = "Аудитория не найдена." });
        var booking = _bookings.Add(input);
        if (booking is null)
            return Conflict(new { message = "Аудитория уже занята в это время. Выберите другой интервал." });
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!_bookings.Delete(id))
            return NotFound(new { message = "Бронь уже отменена или не найдена." });
        return NoContent();
    }
}
