
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.DataStructures;

public class BinarySearchTree
{
    private class Node
    {
        public Car Data;
        public Node Left;
        public Node Right;

        public Node(Car data)
        {
            Data = data;
            Left = null!;
            Right = null!;
        }
    }

    private Node root;

    public BinarySearchTree()
    {
        root = null!;
    }

    // Машиныг модонд нэмэх
    private Node InsertNode(Node current, Car car)
    {
        if (current == null)
            return new Node(car);

        if (car.Id < current.Data.Id)
            current.Left = InsertNode(current.Left, car);
        else if (car.Id > current.Data.Id)
            current.Right = InsertNode(current.Right, car);

        return current;
    }

    public void Insert(Car car)
    {
        if (car == null)
            throw new ArgumentNullException(nameof(car));

        root = InsertNode(root, car);
    }

    // Машины ID-аар хайх
    public Car Search(int id)
    {
        Node current = root;

        while (current != null)
        {
            if (id == current.Data.Id)
                return current.Data;

            if (id < current.Data.Id)
                current = current.Left;
            else
                current = current.Right;
        }

        return null!;
    }

    // Өсөх дарааллаар хэвлэх
    private void InOrderTraversal(Node current)
    {
        if (current == null)
            return;

        InOrderTraversal(current.Left);
        Console.WriteLine(current.Data);
        InOrderTraversal(current.Right);
    }

    public void InOrder()
    {
        InOrderTraversal(root);
    }

    // Модны элементийн тоо
    private int CountNodes(Node current)
    {
        if (current == null)
            return 0;

        return 1 + CountNodes(current.Left)
                 + CountNodes(current.Right);
    }

    public int Count()
    {
        return CountNodes(root);
    }
}
