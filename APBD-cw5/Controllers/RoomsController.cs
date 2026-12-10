using APBD_cw5.Models;
using APBD_cw5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly IReservationService _reservationService;

    public RoomsController(IRoomService roomService, IReservationService reservationService)
    {
        _roomService = roomService;
        _reservationService = reservationService;
    }

    [HttpGet]
    public IActionResult GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        if (minCapacity is < 0)
        {
            return BadRequest("minCapacity cannot be negative.");
        }

        if (minCapacity is null && hasProjector is null && activeOnly is null)
        {
            return Ok(_roomService.GetRooms());
        }

        return Ok(_roomService.GetByFilters(minCapacity, hasProjector, activeOnly));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetRoom([FromRoute] int id)
    {
        var room = _roomService.GetRoom(id);

        if (room is null)
        {
            return NotFound($"Room with id {id} was not found.");
        }

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding([FromRoute] string buildingCode)
    {
        if (string.IsNullOrWhiteSpace(buildingCode))
        {
            return BadRequest("buildingCode cannot be empty.");
        }

        var rooms = _roomService.GetByBuildingCode(buildingCode);

        if (rooms.Count == 0)
        {
            return NotFound($"No rooms found in building {buildingCode}.");
        }

        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        var created = _roomService.Add(room);

        return CreatedAtAction(nameof(GetRoom), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room room)
    {
        var updated = _roomService.Update(id, room);

        if (updated is null)
        {
            return NotFound($"Room with id {id} was not found.");
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        var room = _roomService.GetRoom(id);

        if (room is null)
        {
            return NotFound($"Room with id {id} was not found.");
        }

        if (_reservationService.HasFutureReservations(id))
        {
            return Conflict($"Room with id {id} has upcoming reservations and cannot be deleted.");
        }

        _roomService.Delete(id);

        return NoContent();
    }
}
