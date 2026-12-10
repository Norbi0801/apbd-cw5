using APBD_cw5.Data;
using APBD_cw5.Models;

namespace APBD_cw5.Services;

public class RoomsService : IRoomService
{
    private static List<Room> Rooms => InMemoryDatabase.Rooms;

    public List<Room> GetRooms()
    {
        return Rooms.ToList();
    }

    public Room? GetRoom(int id)
    {
        return Rooms.FirstOrDefault(room => room.Id == id);
    }

    public List<Room> GetByBuildingCode(string buildingCode)
    {
        return Rooms
            .Where(room => string.Equals(room.BuildingCode, buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Room> GetByFilters(int? minCapacity, bool? hasProjector, bool? activeOnly)
    {
        IEnumerable<Room> query = Rooms;

        if (minCapacity.HasValue)
        {
            query = query.Where(room => room.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(room => room.HasProjector == hasProjector.Value);
        }

        // activeOnly=true -> active rooms only, false -> inactive rooms only.
        if (activeOnly.HasValue)
        {
            query = query.Where(room => room.IsActive == activeOnly.Value);
        }

        return query.ToList();
    }

    public Room Add(Room room)
    {
        room.Id = Rooms.Count == 0 ? 1 : Rooms.Max(r => r.Id) + 1;
        Rooms.Add(room);
        return room;
    }

    public Room? Update(int id, Room room)
    {
        var existing = GetRoom(id);

        if (existing is null)
        {
            return null;
        }

        existing.Name = room.Name;
        existing.BuildingCode = room.BuildingCode;
        existing.Floor = room.Floor;
        existing.Capacity = room.Capacity;
        existing.HasProjector = room.HasProjector;
        existing.IsActive = room.IsActive;

        return existing;
    }

    public bool Delete(int id)
    {
        var room = GetRoom(id);

        if (room is null)
        {
            return false;
        }

        Rooms.Remove(room);
        return true;
    }
}
