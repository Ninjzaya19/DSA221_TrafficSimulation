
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

    private Direction[] directions =
    {
        Direction.North,
        Direction.East,
        Direction.South,
        Direction.West
    };

    private int currentDirectionIndex = 0;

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

        currentDirectionIndex = Array.IndexOf(directions, direction);

        if (currentDirectionIndex < 0)
            currentDirectionIndex = 0;

        State = LightState.Green;
        RemainingTime = greenDuration;
    }

    public void Tick()
    {
        RemainingTime--;

        if (RemainingTime > 0)
            return;

        if (State == LightState.Green)
        {
            State = LightState.Yellow;
            RemainingTime = YellowDuration;
        }
        else if (State == LightState.Yellow)
        {
            State = LightState.Red;
            currentDirectionIndex =
                (currentDirectionIndex + 1) % directions.Length;

            GreenDirection = directions[currentDirectionIndex];

            State = LightState.Green;
            RemainingTime = GreenDuration;
        }
    }

    public void Display()
    {
        Console.WriteLine("===== TRAFFIC LIGHT =====");
        Console.WriteLine($"Чиглэл: {GreenDirection}");
        Console.WriteLine($"Төлөв: {State}");
        Console.WriteLine($"Үлдсэн хугацаа: {RemainingTime} секунд");
    }
}
