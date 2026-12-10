using APBD_cw5.Models;

namespace APBD_cw5.Services;

public class RoomsService :  IRoomService
{
    public static List<Room> _rooms = new List<Room>();

    public List<Room> GetRooms()
    {
        return _rooms;
    }

    public Room? GetRoom(int id)
    {
        return _rooms.FirstOrDefault(room => room.Id == id);
    }

    public Room? GetByBuildingCode(string buildingCode)
    {
        return  _rooms.FirstOrDefault(room => room.BuildingCode == buildingCode);
    }

    public List<Room> GetByFilters(int minCapacity, bool hasProjector, bool activeOnly)
    {
        return _rooms.Where(e=>e.Capacity >= minCapacity && e.HasProjector == hasProjector && e.IsActive == activeOnly).ToList();
    }

    public void Add(Room room)
    {
        _rooms.Add(room);
    }

    public void Update(int id, Room room)
    {
        Delete(id);
        Add(room);
    }

    public void Delete(int id)
    {
        var room = GetRoom(id);
        
        if (room == null)
        {
            throw new ArgumentException($"Room with id {id} not found");
        }
        
        _rooms.Remove(room);
    }
}