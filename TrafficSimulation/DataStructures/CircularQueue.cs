
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.DataStructures;

public class CircularQueue
{
    private Car[] items;
    private int front;
    private int rear;
    private int count;
    private int capacity;

    public CircularQueue(int size)
    {
        if (size <= 0)
        {
            throw new ArgumentException("Хэмжээ 0-ээс их байх ёстой.");
        }

        capacity = size;
        items = new Car[capacity];

        front = 0;
        rear = -1;
        count = 0;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    public bool IsFull()
    {
        return count == capacity;
    }

    public void Enqueue(Car car)
    {
        if (car == null)
        {
            throw new ArgumentNullException(nameof(car));
        }

        if (IsFull())
        {
            throw new InvalidOperationException("Дараалал дүүрсэн байна.");
        }

        rear = (rear + 1) % capacity;
        items[rear] = car;
        count++;
    }

    public Car Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Дараалал хоосон байна.");
        }

        Car removedCar = items[front];
        items[front] = null!;

        front = (front + 1) % capacity;
        count--;

        return removedCar;
    }

    public Car Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Дараалал хоосон байна.");
        }

        return items[front];
    }

    public int Count()
    {
        return count;
    }

    public void Display()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Дараалал хоосон байна.");
            return;
        }

        Console.WriteLine("===== МАШИНЫ ДАРААЛАЛ =====");

        for (int i = 0; i < count; i++)
        {
            int index = (front + i) % capacity;
            Console.WriteLine(items[index]);
        }
    }
}
