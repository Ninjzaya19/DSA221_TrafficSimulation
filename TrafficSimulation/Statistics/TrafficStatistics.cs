
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.Statistics;

public class TrafficStatistics
{
    private int totalPassedCars;
    private int totalWaitingCars;

    private int northPassed;
    private int southPassed;
    private int eastPassed;
    private int westPassed;

    private int totalWaitingTime;

    public TrafficStatistics()
    {
        totalPassedCars = 0;
        totalWaitingCars = 0;

        northPassed = 0;
        southPassed = 0;
        eastPassed = 0;
        westPassed = 0;

        totalWaitingTime = 0;
    }

    // Нэвтэрсэн машиныг бүртгэх
    public void RecordPassedCar(
        Direction direction,
        int waitingTime)
    {
        totalPassedCars++;
        totalWaitingTime += waitingTime;

        switch (direction)
        {
            case Direction.North:
                northPassed++;
                break;

            case Direction.South:
                southPassed++;
                break;

            case Direction.East:
                eastPassed++;
                break;

            case Direction.West:
                westPassed++;
                break;
        }
    }

    // Хүлээж байгаа машины тоог шинэчлэх
    public void UpdateWaitingCars(int count)
    {
        totalWaitingCars = count;
    }

    // Дундаж хүлээлгийн хугацаа
    public double GetAverageWaitingTime()
    {
        if (totalPassedCars == 0)
            return 0;

        return (double)totalWaitingTime / totalPassedCars;
    }

    // Хамгийн ачаалалтай чиглэл
    public string GetBusiestDirection()
    {
        int max = northPassed;
        string busiest = "North";

        if (southPassed > max)
        {
            max = southPassed;
            busiest = "South";
        }

        if (eastPassed > max)
        {
            max = eastPassed;
            busiest = "East";
        }

        if (westPassed > max)
        {
            max = westPassed;
            busiest = "West";
        }

        return busiest;
    }

    // Статистик тайлан хэвлэх
    public void DisplayReport()
    {
        Console.WriteLine("\n===== TRAFFIC STATISTICS =====");

        Console.WriteLine($"Нийт нэвтэрсэн машин: {totalPassedCars}");
        Console.WriteLine($"Хүлээж байгаа машин: {totalWaitingCars}");

        Console.WriteLine($"North: {northPassed}");
        Console.WriteLine($"South: {southPassed}");
        Console.WriteLine($"East: {eastPassed}");
        Console.WriteLine($"West: {westPassed}");

        Console.WriteLine(
            $"Дундаж хүлээлгийн хугацаа: {GetAverageWaitingTime():F2} секунд");

        Console.WriteLine(
            $"Хамгийн ачаалалтай чиглэл: {GetBusiestDirection()}");
    }
}
