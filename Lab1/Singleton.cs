namespace Lab1;

public sealed class Elevator
{
    private static readonly Lazy<Elevator> _instance = new(() => new Elevator());
    public static Elevator Instance => _instance.Value;
    private Elevator() { }

    public int CurrentFloor { get; private set; } = 1;

    public void MoveTo(int floor)
    {
        while (CurrentFloor != floor)
        {
            CurrentFloor += Math.Sign(floor - CurrentFloor);
            Console.WriteLine($"Лифт проезжает этаж {CurrentFloor}");
        }
        Console.WriteLine($"Двери открыты на этаже {floor}");
    }
}

public record Room(string Name);

public class Floor
{
    public int Number { get; }
    public IReadOnlyList<Room> Rooms { get; }
    public Elevator Elevator => Elevator.Instance; // общий для всех этажей

    public Floor(int number, int roomCount)
    {
        Number = number;
        Rooms = Enumerable.Range(1, roomCount).Select(i => new Room($"Помещение {number * 100 + i}")).ToList();
    }
}

public sealed class Building
{
    private static readonly Lazy<Building> _instance = new(() => new Building());
    public static Building Instance => _instance.Value;

    public IReadOnlyList<Floor> Floors { get; }
    private Building() => Floors = Enumerable.Range(1, 5).Select(n => new Floor(n, 3)).ToList();
}

public static class ElevatorDemo
{
    public static void Run()
    {
        var building = Building.Instance;
        Console.WriteLine($"Здание одно: {ReferenceEquals(building, Building.Instance)}");
        Console.WriteLine($"Лифт один: {ReferenceEquals(building.Floors[0].Elevator, building.Floors[4].Elevator)}");
        foreach (var f in building.Floors)
            Console.WriteLine($"Этаж {f.Number}: {string.Join(", ", f.Rooms.Select(r => r.Name))}");

        while (true)
        {
            Console.WriteLine($"Лифт на этаже {Elevator.Instance.CurrentFloor}. Куда ехать (1-{building.Floors.Count}, q - назад)?");
            var line = Console.ReadLine();
            if (line is null or "q") return;
            if (int.TryParse(line, out int n) && n >= 1 && n <= building.Floors.Count)
                building.Floors[n - 1].Elevator.MoveTo(n);
        }
    }
}
