using System.Text;
using Lab1;

Console.OutputEncoding = Encoding.UTF8;
if (OperatingSystem.IsWindows()) Console.InputEncoding = Encoding.Unicode;

while (true)
{
    Console.WriteLine("\n1 - Builder\n2 - Abstract Factory\n3 - Factory Method + Prototype\n4 - Singleton\n0 - Выход");
    switch (Console.ReadLine())
    {
        case "1": BuilderDemo.Run(); break;
        case "2": CinemaDemo.Run(); break;
        case "3": FigureDemo.Run(); break;
        case "4": ElevatorDemo.Run(); break;
        case "0": case null: return;
    }
}
