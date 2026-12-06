
namespace DSA221_TrafficSimulation.Models;

public class Car
{
    public int Id { get; set; }
    public int ArrivalTime { get; set; }
    public int WaitingTime { get; set; }

    public Car(int id, int arrivalTime)
    {
        Id = id;
        ArrivalTime = arrivalTime;
        WaitingTime = 0;
    }

    public override string ToString()
    {
        return $"Car #{Id} | Ирсэн: {ArrivalTime} сек | Хүлээсэн: {WaitingTime} сек";
    }
}
