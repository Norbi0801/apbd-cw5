using APBD_cw5.Models;

namespace APBD_cw5.Services;

public interface IRoomService
{
    List<Room> GetRooms();
    Room? GetRoom(int id);
    Room? GetByBuildingCode(string buildingCode);
    List<Room> GetByFilters(int minCapacity, bool hasProjector, bool activeOnly);
    void Add(Room room);
    void Update(int id, Room room);
    void Delete(int id);
}