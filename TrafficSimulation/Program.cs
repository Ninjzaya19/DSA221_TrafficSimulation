
using DSA221_TrafficSimulation.Models;
using DSA221_TrafficSimulation.Simulation;

namespace DSA221_TrafficSimulation;

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("======================================");
        Console.WriteLine(" ЗАМЫН ХӨДӨЛГӨӨНИЙ УРСГАЛЫН СИМУЛЯЦ");
        Console.WriteLine("======================================");

        Console.Write("Queue-ийн багтаамж оруулна уу: ");
        int capacity = ReadPositiveNumber();

        Console.Write("Random seed оруулна уу: ");
        int seed = ReadNumber();

        TrafficSimulation simulation =
            new TrafficSimulation(capacity, seed);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== ҮНДСЭН ЦЭС ==========");
            Console.WriteLine("1. Симуляц ажиллуулах");
            Console.WriteLine("2. Машин нэмэх");
            Console.WriteLine("3. Одоогийн төлөв харах");
            Console.WriteLine("4. Статистик тайлан харах");
            Console.WriteLine("0. Гарах");
            Console.Write("Сонголтоо оруулна уу: ");

            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "1":
                    Console.Write("Хэдэн секунд ажиллуулах вэ? ");
                    int seconds = ReadPositiveNumber();
                    simulation.Start(seconds);
                    break;

                case "2":
                    Direction direction = SelectDirection();
                    simulation.AddCar(direction);
                    break;

                case "3":
                    simulation.DisplayStatus();
                    break;

                case "4":
                    simulation.DisplayStatistics();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Програм дууслаа.");
                    break;

                default:
                    Console.WriteLine("Буруу сонголт байна!");
                    break;
            }
        }
    }

    private static Direction SelectDirection()
    {
        Console.WriteLine("\nЧиглэл сонгоно уу:");
        Console.WriteLine("1. North");
        Console.WriteLine("2. South");
        Console.WriteLine("3. East");
        Console.WriteLine("4. West");
        Console.Write("Сонголт: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                return Direction.North;

            case "2":
                return Direction.South;

            case "3":
                return Direction.East;

            case "4":
                return Direction.West;

            default:
                Console.WriteLine("Буруу сонголт. North сонгогдлоо.");
                return Direction.North;
        }
    }

    private static int ReadPositiveNumber()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int number)
                && number > 0)
            {
                return number;
            }

            Console.Write("0-ээс их бүхэл тоо оруулна уу: ");
        }
    }

    private static int ReadNumber()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }

            Console.Write("Зөв бүхэл тоо оруулна уу: ");
        }
    }
}
