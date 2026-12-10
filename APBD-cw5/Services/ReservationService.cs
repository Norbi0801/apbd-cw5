using APBD_cw5.Models;

namespace APBD_cw5.Services;

public class ReservationService : IReservationService
{
    public static List<Reservation> _reservations = new();
    public List<Reservation> GetReservations()
    {
        return _reservations;
    }

    public Reservation? GetReservation(int id)
    {
        return _reservations.FirstOrDefault(x => x.Id == id);
    }

    public List<Reservation> GetByFilters(DateOnly date, Status status, int roomId)
    {
        return _reservations.Where(x => x.Date == date && x.Status == status && x.RoomId == roomId).ToList();
    }

    public void Add(Reservation reservation)
    {
        _reservations.Add(reservation);
    }

    public void Update(int id, Reservation reservation)
    {
        Delete(id);
        Add(reservation);
    }

    public void Delete(int id)
    {
        var reservation = GetReservation(id);
        
        if (reservation == null)
        {
            throw new ArgumentException($"Room with id {id} not found");
        }
        
        _reservations.Remove(reservation);
    }
}