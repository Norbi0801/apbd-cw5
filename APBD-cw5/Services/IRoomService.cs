using APBD_cw5.Models;

namespace APBD_cw5.Services;

public interface IRoomService
{
    List<Room> GetRooms();
    Room? GetRoom(int id);
    List<Room> GetByBuildingCode(string buildingCode);
    List<Room> GetByFilters(int? minCapacity, bool? hasProjector, bool? activeOnly);
    Room Add(Room room);
    Room? Update(int id, Room room);
    bool Delete(int id);
}
