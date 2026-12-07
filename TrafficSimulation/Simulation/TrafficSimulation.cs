using System;
using DSA221_TrafficSimulation.DataStructures;
using DSA221_TrafficSimulation.Models;
using DSA221_TrafficSimulation.Statistics;

namespace DSA221_TrafficSimulation.Simulation;

public class TrafficSimulation
{
    // Чиглэл бүрийн хүлээлтийн дараалал (дугуй массив)
    private readonly CircularQueue northQueue;
    private readonly CircularQueue southQueue;
    private readonly CircularQueue eastQueue;
    private readonly CircularQueue westQueue;

    // Бүх машиныг ID-аар бүртгэх, хайх модон бүтэц
    private readonly BinarySearchTree carTree = new BinarySearchTree();

    // Нэвтэрсэн машинуудын түүх (холбоост жагсаалт)
    private readonly CustomLinkedList passedCars = new CustomLinkedList();

    private readonly TrafficLight trafficLight;
    private readonly TrafficStatistics statistics;
    private readonly Random random;

    private int currentTime;
    private int nextCarId;
    private int totalPassed;

    public Direction? LastPassedDirection { get; private set; }

    // GUI-д зориулсан мэдээллүүд
    public int CurrentTime => currentTime;
    public int PassedCars => totalPassed;

    public int NorthWaiting => northQueue.Count();
    public int SouthWaiting => southQueue.Count();
    public int EastWaiting => eastQueue.Count();
    public int WestWaiting => westQueue.Count();

    public int TotalWaiting =>
        NorthWaiting + SouthWaiting + EastWaiting + WestWaiting;

    public Direction CurrentGreenDirection =>
        trafficLight.GreenDirection;

    public LightState CurrentLightState =>
        trafficLight.State;

    public double AverageWaitingTime =>
        statistics.GetAverageWaitingTime();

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

    // Чиглэлд тохирох дарааллыг буцаах
    private CircularQueue GetQueue(Direction direction)
    {
        return direction switch
        {
            Direction.North => northQueue,
            Direction.South => southQueue,
            Direction.East => eastQueue,
            Direction.West => westQueue,
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }

    // Машиныг ID-аар хайх (олдохгүй бол null)
    public Car SearchCar(int id)
    {
        return carTree.Search(id);
    }

    // Модонд бүртгэлтэй машины тоо (ирсэн бүх машин)
    public int RegisteredCars()
    {
        return carTree.Count();
    }

    // Модны өндөр (тэнцвэржилтийг харуулахад)
    public int RegistryHeight()
    {
        return carTree.Height();
    }

    // Машинуудыг ID өсөх дарааллаар харуулах
    public void DisplayAllCars()
    {
        carTree.InOrder();
    }

    // Нэвтэрсэн машинуудын жагсаалтыг харуулах
    public void DisplayPassedCars()
    {
        passedCars.Display();
    }

    // Жагсаалтад бүртгэгдсэн нэвтэрсэн машины тоо
    public int PassedCarsInHistory => passedCars.Count();

    // Машины мэдээлэл болон төлөвийг текст болгож буцаах
    public string DescribeCar(int id)
    {
        Car car = carTree.Search(id);

        if (car == null)
            return $"ID {id} бүхий машин олдсонгүй.";

        if (passedCars.Search(id) != null)
            return $"Машин #{id} | Ирсэн: {car.ArrivalTime} сек | Нэвтэрсэн | Хүлээсэн: {car.WaitingTime} сек";

        return $"Машин #{id} | Ирсэн: {car.ArrivalTime} сек | Хүлээж байна: {currentTime - car.ArrivalTime} сек";
    }

    // Машин нэмэх. Дараалал дүүрсэн бол InvalidOperationException шидэнэ.
    public void AddCar(Direction direction)
    {
        CircularQueue queue = GetQueue(direction);

        // ID-г зөвхөн амжилттай нэмэгдэхэд авна, ингэснээр ID-ууд тасрахгүй
        Car car = new Car(nextCarId, currentTime);
        queue.Enqueue(car);
        nextCarId++;

        carTree.Insert(car);
        UpdateStatisticsWaiting();

        Console.WriteLine($"{direction} чиглэлд машин нэмэгдлээ.");
    }

    // Нэг секунд симуляц ажиллуулах
    public void Step()
    {
        LastPassedDirection = null;

        currentTime++;

        trafficLight.Tick();

        AddRandomCars();

        PassCar();

        UpdateStatisticsWaiting();

        DisplayStatus();
    }

    // Чиглэл бүрт санамсаргүйгээр машин нэмэх
    private void AddRandomCars()
    {
        Direction[] directions =
        {
            Direction.North,
            Direction.South,
            Direction.East,
            Direction.West
        };

        foreach (Direction direction in directions)
        {
            if (random.Next(0, 4) == 0)
                TryAddCar(direction);
        }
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

        Direction green = trafficLight.GreenDirection;
        PassFromQueue(GetQueue(green), green);
    }

    private void PassFromQueue(CircularQueue queue, Direction direction)
    {
        if (queue.IsEmpty())
            return;

        Car car = queue.Dequeue();

        car.WaitingTime = currentTime - car.ArrivalTime;
        LastPassedDirection = direction;

        statistics.RecordPassedCar(direction, car.WaitingTime);
        passedCars.AddLast(car);
        totalPassed++;

        Console.WriteLine($"{direction}: {car} нэвтэрлээ.");
    }

    // Хүлээж байгаа нийт машины тоог статистикт шинэчлэх
    private void UpdateStatisticsWaiting()
    {
        statistics.UpdateWaitingCars(TotalWaiting);
    }

    // Төлөв харуулах
    public void DisplayStatus()
    {
        Console.WriteLine("\n===== SIMULATION STATUS =====");
        Console.WriteLine($"Хугацаа: {currentTime} секунд");

        trafficLight.Display();

        Console.WriteLine($"North: {NorthWaiting} машин");
        Console.WriteLine($"South: {SouthWaiting} машин");
        Console.WriteLine($"East:  {EastWaiting} машин");
        Console.WriteLine($"West:  {WestWaiting} машин");

        Console.WriteLine($"Нэвтэрсэн: {totalPassed}");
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

    // Статистик тайлангийн текст (UI-д харуулахад)
    public string GetStatisticsReport()
    {
        UpdateStatisticsWaiting();
        return statistics.GetReport();
    }
}
