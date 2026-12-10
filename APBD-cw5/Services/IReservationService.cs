using APBD_cw5.Models;

namespace APBD_cw5.Services;

public interface IReservationService
{
    List<Reservation> GetReservations();
    Reservation? GetReservation(int id);
    List<Reservation> GetByFilters(DateOnly? date, Status? status, int? roomId);
    List<Reservation> GetByRoom(int roomId);
    bool HasFutureReservations(int roomId);
    bool HasTimeConflict(Reservation reservation, int? excludeReservationId = null);
    Reservation Add(Reservation reservation);
    Reservation? Update(int id, Reservation reservation);
    bool Delete(int id);
}
