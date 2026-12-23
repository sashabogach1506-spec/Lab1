namespace Lab1;

public interface IPrototype<T> { T Clone(); }

public class Figure : IPrototype<Figure>
{
    public string Name { get; }
    private (int X, int Y)[] _cells;
    public int Size => _cells.Length;

    public Figure(string name, params (int X, int Y)[] cells)
    {
        Name = name;
        _cells = cells;
    }

    // Глубокая копия: массив клеток копируется
    public Figure Clone() => new(Name, ((int X, int Y)[])_cells.Clone());

    public void Rotate()
    {
        int maxY = _cells.Max(c => c.Y);
        _cells = _cells.Select(c => (maxY - c.Y, c.X)).ToArray();
    }

    public void Print()
    {
        Console.WriteLine($"{Name} (клеток: {Size})");
        for (int y = 0; y <= _cells.Max(c => c.Y); y++)
        {
            for (int x = 0; x <= _cells.Max(c => c.X); x++)
                Console.Write(_cells.Contains((x, y)) ? "[]" : "  ");
            Console.WriteLine();
        }
    }
}

public abstract class FigureCreator
{
    public abstract Figure CreateFigure(); // фабричный метод
}

public class RegularFigureCreator : FigureCreator
{
    public override Figure CreateFigure() => Random.Shared.Next(4) switch
    {
        0 => new Figure("Палка", (0, 0), (1, 0), (2, 0), (3, 0)),
        1 => new Figure("Квадрат", (0, 0), (1, 0), (0, 1), (1, 1)),
        2 => new Figure("Т-фигура", (0, 0), (1, 0), (2, 0), (1, 1)),
        _ => new Figure("Уголок", (0, 0), (0, 1), (0, 2), (1, 2))
    };
}

public class SuperFigureCreator : FigureCreator
{
    public override Figure CreateFigure() => Random.Shared.Next(3) switch
    {
        0 => new Figure("Супер-крест", (1, 0), (0, 1), (1, 1), (2, 1), (1, 2)),
        1 => new Figure("Супер-палка", (0, 0), (1, 0), (2, 0), (3, 0), (4, 0), (5, 0)),
        _ => new Figure("Супер-П", (0, 0), (1, 0), (2, 0), (0, 1), (2, 1))
    };
}

public static class FigureDemo
{
    public static void Run()
    {
        FigureCreator regular = new RegularFigureCreator(), super = new SuperFigureCreator();
        while (true)
        {
            // суперфигура выпадает с вероятностью 20%
            var creator = Random.Shared.Next(100) < 20 ? super : regular;
            var figure = creator.CreateFigure();
            figure.Print();

            Console.WriteLine("c - копия с поворотом, Enter - новая фигура, q - назад");
            var key = Console.ReadLine();
            if (key is null or "q") return;
            if (key == "c")
            {
                var copy = figure.Clone();
                copy.Rotate();
                Console.WriteLine("Оригинал:"); figure.Print();
                Console.WriteLine("Копия:"); copy.Print();
            }
        }
    }
}
