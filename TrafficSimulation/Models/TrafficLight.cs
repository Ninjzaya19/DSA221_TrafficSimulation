
namespace DSA221_TrafficSimulation.Models;

public enum LightState
{
    Red,
    Yellow,
    Green
}

public class TrafficLight
{
    public Direction GreenDirection { get; set; }

    public LightState State { get; set; }

    public int GreenDuration { get; set; }

    public int YellowDuration { get; set; }

    public int RedDuration { get; set; }

    public int RemainingTime { get; set; }

    public TrafficLight(
        Direction direction,
        int greenDuration,
        int yellowDuration,
        int redDuration)
    {
        GreenDirection = direction;
        GreenDuration = greenDuration;
        YellowDuration = yellowDuration;
        RedDuration = redDuration;

        State = LightState.Green;
        RemainingTime = greenDuration;
    }

    public void Display()
    {
        Console.WriteLine("===== TRAFFIC LIGHT =====");
        Console.WriteLine($"Чиглэл: {GreenDirection}");
        Console.WriteLine($"Төлөв: {State}");
        Console.WriteLine($"Үлдсэн хугацаа: {RemainingTime} секунд");
    }
}
