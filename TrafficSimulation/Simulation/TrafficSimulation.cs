
using DSA221_TrafficSimulation.Models;
using DSA221_TrafficSimulation.DataStructures;
using DSA221_TrafficSimulation.Statistics;

namespace DSA221_TrafficSimulation.Simulation;

public class TrafficSimulation
{
    private CircularQueue northQueue;
    private CircularQueue southQueue;
    private CircularQueue eastQueue;
    private CircularQueue westQueue;

    private TrafficLight trafficLight;
    private TrafficStatistics statistics;

    private int currentTime;
    private int nextCarId;
    private Random random;
    private int totalPassed = 0;

    public TrafficSimulation(int queueCapacity, int seed)
    {
        northQueue = new CircularQueue(queueCapacity);
        southQueue = new CircularQueue(queueCapacity);
        eastQueue = new CircularQueue(queueCapacity);
        westQueue = new CircularQueue(queueCapacity);

        trafficLight = new TrafficLight(
            Direction.North, 10, 3, 10);

        statistics = new TrafficStatistics();

        currentTime = 0;
        nextCarId = 1;
        random = new Random(seed);
    }

    // Машин нэмэх
    public void AddCar(Direction direction)
    {
        Car car = new Car(nextCarId++, currentTime);

        switch (direction)
        {
            case Direction.North:
                northQueue.Enqueue(car);
                break;

            case Direction.South:
                southQueue.Enqueue(car);
                break;

            case Direction.East:
                eastQueue.Enqueue(car);
                break;

            case Direction.West:
                westQueue.Enqueue(car);
                break;
        }

        UpdateStatisticsWaiting();

        Console.WriteLine($"{direction} чиглэлд машин нэмэгдлээ.");
    }

    // Нэг секунд симуляц ажиллуулах
    public void Step()
    {
        currentTime++;

        trafficLight.Tick();

        AddRandomCars();

        PassCar();

        UpdateStatisticsWaiting();

        DisplayStatus();
    }

    // Санамсаргүй машин нэмэх
    private void AddRandomCars()
    {
        if (random.Next(0, 4) == 0)
            TryAddCar(Direction.North);

        if (random.Next(0, 4) == 0)
            TryAddCar(Direction.South);

        if (random.Next(0, 4) == 0)
            TryAddCar(Direction.East);

        if (random.Next(0, 4) == 0)
            TryAddCar(Direction.West);
    }

    private void TryAddCar(Direction direction)
    {
        try
        {
            AddCar(direction);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine($"{direction} дараалал дүүрсэн!");
        }
    }

    // Ногоон чиглэлийн машинаар нэвтрүүлэх
    private void PassCar()
    {
        if (trafficLight.State != LightState.Green)
            return;

        switch (trafficLight.GreenDirection)
        {
            case Direction.North:
                PassFromQueue(northQueue, Direction.North);
                break;

            case Direction.South:
                PassFromQueue(southQueue, Direction.South);
                break;

            case Direction.East:
                PassFromQueue(eastQueue, Direction.East);
                break;

            case Direction.West:
                PassFromQueue(westQueue, Direction.West);
                break;
        }
    }

    private void PassFromQueue(
        CircularQueue queue,
        Direction direction)
    {
        if (queue.IsEmpty())
            return;

        Car car = queue.Dequeue();

        car.WaitingTime = currentTime - car.ArrivalTime;

        statistics.RecordPassedCar(
            direction,
            car.WaitingTime);
            totalPassed++;

        Console.WriteLine($"{direction}: {car} нэвтэрлээ.");
    }

    // Хүлээж байгаа нийт машины тоог шинэчлэх
    private void UpdateStatisticsWaiting()
    {
        int totalWaiting =
            northQueue.Count() +
            southQueue.Count() +
            eastQueue.Count() +
            westQueue.Count();

        statistics.UpdateWaitingCars(totalWaiting);
    }

    // Төлөв харуулах
    public void DisplayStatus()
    {
        Console.WriteLine("\n===== SIMULATION STATUS =====");
        Console.WriteLine($"Хугацаа: {currentTime} секунд");

        trafficLight.Display();

        Console.WriteLine($"North: {northQueue.Count()} машин");
        Console.WriteLine($"South: {southQueue.Count()} машин");
        Console.WriteLine($"East:  {eastQueue.Count()} машин");
        Console.WriteLine($"West:  {westQueue.Count()} машин");

        int totalPassed =
            GetPassedCars();

        Console.WriteLine($"Нэвтэрсэн: {totalPassed}");
    }

    private int GetPassedCars()
    {
        return totalPassed; 
    }

    // Симуляц эхлүүлэх
    public void Start(int totalSeconds)
    {
        for (int i = 0; i < totalSeconds; i++)
        {
            Console.WriteLine($"\n--- {i + 1}-р секунд ---");
            Step();
        }
    }

    // Статистик тайлан харуулах
    public void DisplayStatistics()
    {
        UpdateStatisticsWaiting();
        statistics.DisplayReport();
    }
}
