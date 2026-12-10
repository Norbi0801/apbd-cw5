using APBD_cw5.Models;

namespace APBD_cw5.Services;

public interface IReservationService
{
    List<Reservation> GetReservations();
    Reservation? GetReservation(int id);
    List<Reservation> GetByFilters(DateOnly date, Status status, int roomId);
    void Add(Reservation reservation);
    void Update(int id, Reservation reservation);
    void Delete(int id);
}