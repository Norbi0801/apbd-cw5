using APBD_cw5.Models;
using APBD_cw5.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw5.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    public IActionResult GetReservations()
    {
        return Ok(_reservationService.GetReservations());
    }

    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = _reservationService.GetReservation(id);
        if (reservation == null)
        {
            return NotFound();
        }
        return Ok(reservation);
    }

    [HttpGet]
    public IActionResult GetByFilters(DateOnly date, Status status, int roomId)
    {
        var list = _reservationService.GetByFilters(date, status, roomId);
        
        return Ok(list);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        _reservationService.Add(reservation);
        return Created();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation reservation)
    {
        try
        {
            _reservationService.Update(id, reservation);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }

        return Ok(_reservationService.GetReservation(reservation.Id));
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation([FromQuery] int id)
    {
        try
        {
            _reservationService.Delete(id);
        }
        catch (Exception e)
        {
            return Conflict(e.Message);
        }

        return NoContent();
    }
}