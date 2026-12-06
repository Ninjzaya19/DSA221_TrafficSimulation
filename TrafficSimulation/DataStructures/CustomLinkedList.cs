
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.DataStructures;

public class CustomLinkedList
{
    private class Node
    {
        public Car Data;
        public Node Next;

        public Node(Car data)
        {
            Data = data;
            Next = null!;
        }
    }

    private Node head;
    private int count;

    public CustomLinkedList()
    {
        head = null!;
        count = 0;
    }

    // Жагсаалтын төгсгөлд машин нэмэх
    public void AddLast(Car car)
    {
        if (car == null)
            throw new ArgumentNullException(nameof(car));

        Node newNode = new Node(car);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            Node current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
        }

        count++;
    }

    public void AddFirst(Car car)
    {
        if (car == null)
            throw new ArgumentNullException(nameof(car));

        Node newNode = new Node(car);
        newNode.Next = head;
        head = newNode;

        count++;
    }

    // Машины ID-аар хайх
    public Car Search(int id)
    {
        Node current = head;

        while (current != null)
        {
            if (current.Data.Id == id)
                return current.Data;

            current = current.Next;
        }

        return null!;
    }

    // Машиныг ID-аар устгах
    public bool Remove(int id)
    {
        if (head == null)
            return false;

        if (head.Data.Id == id)
        {
            head = head.Next;
            count--;
            return true;
        }

        Node current = head;

        while (current.Next != null)
        {
            if (current.Next.Data.Id == id)
            {
                current.Next = current.Next.Next;
                count--;
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    // Жагсаалтыг хэвлэх
    public void Display()
    {
        if (head == null)
        {
            Console.WriteLine("Жагсаалт хоосон байна.");
            return;
        }

        Node current = head;

        Console.WriteLine("===== МАШИНЫ ЖАГСААЛТ =====");

        while (current != null)
        {
            Console.WriteLine(current.Data);
            current = current.Next;
        }
    }

    public int Count()
    {
        return count;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }
}
