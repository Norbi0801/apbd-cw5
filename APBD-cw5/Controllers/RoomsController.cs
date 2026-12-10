using APBD_cw5.Models;
using APBD_cw5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }
    
    [HttpGet]
    public IActionResult GetRooms()
    {
        return Ok(_roomService.GetRooms());
    }
    
    [HttpGet("/{id}")]
    public IActionResult GetRoom(int id)
    {
        var room = _roomService.GetRoom(id);
        
        if (room == null)
        {
            return NotFound();
        }
        
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomBuilding([FromRoute] string buildingCode)
    {
        var building = _roomService.GetByBuildingCode(buildingCode);

        if (building == null)
        {
            return NotFound();
        }
        
        return Ok(building);
    }

    [HttpGet]
    public IActionResult GetByFilters(int minCapacity, bool hasProjector, bool activeOnly)
    {
        var list = _roomService.GetByFilters(minCapacity, hasProjector, activeOnly);
        
        return Ok(list);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        _roomService.Add(room);
        return Created();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room room)
    {
        try
        {
            _roomService.Update(id, room);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }

        return Ok(_roomService.GetRoom(room.Id));
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom([FromQuery] int id)
    {
        try
        {
            _roomService.Delete(id);
        }
        catch (Exception e)
        {
            return Conflict(e.Message);
        }

        return NoContent();
    }
}

