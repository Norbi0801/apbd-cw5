using APBD_cw5.Models;

namespace APBD_cw5.Data;

public static class InMemoryDatabase
{
    public static List<Room> Rooms { get; } = new();
    public static List<Reservation> Reservations { get; } = new();

    static InMemoryDatabase()
    {
        Seed();
    }

    // Empty on purpose: touching the class runs the static constructor,
    // so the data is seeded at startup instead of on the first request.
    public static void EnsureSeeded()
    {
    }

    private static void Seed()
    {
        Rooms.AddRange(new[]
        {
            new Room
            {
                Id = 1, Name = "Sala 101", BuildingCode = "A", Floor = 1,
                Capacity = 30, HasProjector = true, IsActive = true
            },
            new Room
            {
                Id = 2, Name = "Lab 202", BuildingCode = "B", Floor = 2,
                Capacity = 20, HasProjector = true, IsActive = true
            },
            new Room
            {
                Id = 3, Name = "Sala 103", BuildingCode = "A", Floor = 1,
                Capacity = 12, HasProjector = false, IsActive = true
            },
            new Room
            {
                Id = 4, Name = "Aula Glowna", BuildingCode = "C", Floor = 0,
                Capacity = 120, HasProjector = true, IsActive = true
            },
            new Room
            {
                Id = 5, Name = "Sala 310", BuildingCode = "B", Floor = 3,
                Capacity = 18, HasProjector = false, IsActive = false
            }
        });

        Reservations.AddRange(new[]
        {
            new Reservation
            {
                Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",
                Topic = "Wprowadzenie do ASP.NET Core",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(10, 0),
                Status = Status.Confirmed
            },
            new Reservation
            {
                Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska",
                Topic = "Warsztaty z HTTP i REST",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0),
                Status = Status.Confirmed
            },
            new Reservation
            {
                Id = 3, RoomId = 2, OrganizerName = "Piotr Zielinski",
                Topic = "Konsultacje projektowe",
                Date = new DateOnly(2026, 5, 10),
                StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 0),
                Status = Status.Planned
            },
            new Reservation
            {
                Id = 4, RoomId = 3, OrganizerName = "Maria Wisniewska",
                Topic = "Code review",
                Date = new DateOnly(2026, 5, 11),
                StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30),
                Status = Status.Cancelled
            },
            new Reservation
            {
                Id = 5, RoomId = 4, OrganizerName = "Tomasz Lewandowski",
                Topic = "Wyklad otwarty: bazy danych",
                Date = new DateOnly(2027, 1, 15),
                StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(14, 0),
                Status = Status.Confirmed
            },
            new Reservation
            {
                Id = 6, RoomId = 1, OrganizerName = "Katarzyna Dabrowska",
                Topic = "Warsztaty z Entity Framework",
                Date = new DateOnly(2027, 2, 3),
                StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(12, 0),
                Status = Status.Planned
            }
        });
    }
}
