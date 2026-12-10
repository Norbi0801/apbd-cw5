using APBD_cw5.Data;
using APBD_cw5.Models;

namespace APBD_cw5.Services;

public class ReservationService : IReservationService
{
    private static List<Reservation> Reservations => InMemoryDatabase.Reservations;

    public List<Reservation> GetReservations()
    {
        return Reservations.ToList();
    }

    public Reservation? GetReservation(int id)
    {
        return Reservations.FirstOrDefault(reservation => reservation.Id == id);
    }

    public List<Reservation> GetByFilters(DateOnly? date, Status? status, int? roomId)
    {
        IEnumerable<Reservation> query = Reservations;

        if (date.HasValue)
        {
            query = query.Where(reservation => reservation.Date == date.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(reservation => reservation.Status == status.Value);
        }

        if (roomId.HasValue)
        {
            query = query.Where(reservation => reservation.RoomId == roomId.Value);
        }

        return query.ToList();
    }

    public List<Reservation> GetByRoom(int roomId)
    {
        return Reservations.Where(reservation => reservation.RoomId == roomId).ToList();
    }

    public bool HasFutureReservations(int roomId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return Reservations.Any(reservation =>
            reservation.RoomId == roomId
            && reservation.Status != Status.Cancelled
            && reservation.Date >= today);
    }

    public bool HasTimeConflict(Reservation reservation, int? excludeReservationId = null)
    {
        return Reservations.Any(existing =>
            existing.Id != excludeReservationId
            && existing.RoomId == reservation.RoomId
            && existing.Date == reservation.Date
            && existing.Status != Status.Cancelled
            && reservation.StartTime < existing.EndTime
            && existing.StartTime < reservation.EndTime);
    }

    public Reservation Add(Reservation reservation)
    {
        reservation.Id = Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;
        Reservations.Add(reservation);
        return reservation;
    }

    public Reservation? Update(int id, Reservation reservation)
    {
        var existing = GetReservation(id);

        if (existing is null)
        {
            return null;
        }

        existing.RoomId = reservation.RoomId;
        existing.OrganizerName = reservation.OrganizerName;
        existing.Topic = reservation.Topic;
        existing.Date = reservation.Date;
        existing.StartTime = reservation.StartTime;
        existing.EndTime = reservation.EndTime;
        existing.Status = reservation.Status;

        return existing;
    }

    public bool Delete(int id)
    {
        var reservation = GetReservation(id);

        if (reservation is null)
        {
            return false;
        }

        Reservations.Remove(reservation);
        return true;
    }
}
