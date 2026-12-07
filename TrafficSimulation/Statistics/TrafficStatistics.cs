using System;
using DSA221_TrafficSimulation.DataStructures;
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.Statistics;

// Статистикийг өөрийн хэш хүснэгтэд хадгална:
//  - passedPerDirection: чиглэл бүрээр нэвтэрсэн машины тоо
//  - waitingTimeFrequency: хүлээлтийн хугацаа бүрээр хэдэн машин хүлээсэн
public class TrafficStatistics
{
    private static readonly Direction[] Directions =
    {
        Direction.North,
        Direction.South,
        Direction.East,
        Direction.West
    };

    private readonly CustomHashTable<Direction, int> passedPerDirection =
        new CustomHashTable<Direction, int>();

    private readonly CustomHashTable<int, int> waitingTimeFrequency =
        new CustomHashTable<int, int>();

    private int totalPassedCars;
    private int totalWaitingCars;
    private long totalWaitingTime;

    // Нэвтэрсэн машиныг бүртгэх
    public void RecordPassedCar(Direction direction, int waitingTime)
    {
        totalPassedCars++;
        totalWaitingTime += waitingTime;

        Increment(passedPerDirection, direction);
        Increment(waitingTimeFrequency, waitingTime);
    }

    // Хүлээж байгаа машины тоог шинэчлэх
    public void UpdateWaitingCars(int count)
    {
        totalWaitingCars = count;
    }

    // Тухайн чиглэлээр нэвтэрсэн машины тоо
    public int GetPassedCount(Direction direction)
    {
        passedPerDirection.TryGet(direction, out int count);
        return count;
    }

    // Дундаж хүлээлгийн хугацаа
    public double GetAverageWaitingTime()
    {
        if (totalPassedCars == 0)
            return 0;

        return (double)totalWaitingTime / totalPassedCars;
    }

    // Хамгийн урт хугацаагаар хүлээсэн машины хүлээлт
    public int GetMaxWaitingTime()
    {
        int max = 0;

        foreach (var (time, _) in waitingTimeFrequency.Entries())
        {
            if (time > max)
                max = time;
        }

        return max;
    }

    // Хамгийн олон машин хүлээсэн хугацаа (давтамж хамгийн их).
    // Тэнцсэн бол богино хугацааг сонгоно.
    public int GetMostCommonWaitingTime()
    {
        int bestTime = 0;
        int bestCount = 0;

        foreach (var (time, count) in waitingTimeFrequency.Entries())
        {
            if (count > bestCount || (count == bestCount && time < bestTime))
            {
                bestTime = time;
                bestCount = count;
            }
        }

        return bestTime;
    }

    // Хамгийн ачаалалтай чиглэл. Тэнцсэн бол North > South > East > West дарааллаар.
    public string GetBusiestDirection()
    {
        Direction busiest = Directions[0];
        int max = GetPassedCount(busiest);

        foreach (Direction direction in Directions)
        {
            int passed = GetPassedCount(direction);

            if (passed > max)
            {
                max = passed;
                busiest = direction;
            }
        }

        return busiest.ToString();
    }

    // Статистик тайлан хэвлэх
    public void DisplayReport()
    {
        Console.WriteLine("\n===== TRAFFIC STATISTICS =====");

        Console.WriteLine($"Нийт нэвтэрсэн машин: {totalPassedCars}");
        Console.WriteLine($"Хүлээж байгаа машин: {totalWaitingCars}");

        foreach (Direction direction in Directions)
            Console.WriteLine($"{direction}: {GetPassedCount(direction)}");

        Console.WriteLine($"Дундаж хүлээлгийн хугацаа: {GetAverageWaitingTime():F2} секунд");
        Console.WriteLine($"Хамгийн урт хүлээлт: {GetMaxWaitingTime()} секунд");
        Console.WriteLine($"Хамгийн түгээмэл хүлээлт: {GetMostCommonWaitingTime()} секунд");
        Console.WriteLine($"Хамгийн ачаалалтай чиглэл: {GetBusiestDirection()}");
    }

    // Түлхүүрийн тоолуурыг 1-ээр нэмэгдүүлэх
    private static void Increment<TKey>(CustomHashTable<TKey, int> table, TKey key)
        where TKey : notnull
    {
        table.TryGet(key, out int current);
        table.Put(key, current + 1);
    }
}
