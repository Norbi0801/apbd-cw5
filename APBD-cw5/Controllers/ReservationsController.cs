using APBD_cw5.Models;
using APBD_cw5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;
    private readonly IRoomService _roomService;

    public ReservationsController(IReservationService reservationService, IRoomService roomService)
    {
        _reservationService = reservationService;
        _roomService = roomService;
    }

    [HttpGet]
    public IActionResult GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] Status? status,
        [FromQuery] int? roomId)
    {
        if (roomId is <= 0)
        {
            return BadRequest("roomId must be greater than zero.");
        }

        if (date is null && status is null && roomId is null)
        {
            return Ok(_reservationService.GetReservations());
        }

        return Ok(_reservationService.GetByFilters(date, status, roomId));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetReservation([FromRoute] int id)
    {
        var reservation = _reservationService.GetReservation(id);

        if (reservation is null)
        {
            return NotFound($"Reservation with id {id} was not found.");
        }

        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        var problem = ValidateBusinessRules(reservation, excludeReservationId: null);

        if (problem is not null)
        {
            return problem;
        }

        var created = _reservationService.Add(reservation);

        return CreatedAtAction(nameof(GetReservation), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation([FromRoute] int id, [FromBody] Reservation reservation)
    {
        if (_reservationService.GetReservation(id) is null)
        {
            return NotFound($"Reservation with id {id} was not found.");
        }

        var problem = ValidateBusinessRules(reservation, excludeReservationId: id);

        if (problem is not null)
        {
            return problem;
        }

        var updated = _reservationService.Update(id, reservation);

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation([FromRoute] int id)
    {
        if (!_reservationService.Delete(id))
        {
            return NotFound($"Reservation with id {id} was not found.");
        }

        return NoContent();
    }

    private IActionResult? ValidateBusinessRules(Reservation reservation, int? excludeReservationId)
    {
        var room = _roomService.GetRoom(reservation.RoomId);

        if (room is null)
        {
            return NotFound($"Room with id {reservation.RoomId} was not found.");
        }

        if (!room.IsActive)
        {
            return Conflict($"Room with id {reservation.RoomId} is inactive and cannot be reserved.");
        }

        if (_reservationService.HasTimeConflict(reservation, excludeReservationId))
        {
            return Conflict(
                $"Room with id {reservation.RoomId} is already reserved on {reservation.Date:yyyy-MM-dd} " +
                $"in the time range {reservation.StartTime:HH\\:mm}-{reservation.EndTime:HH\\:mm}.");
        }

        return null;
    }
}
