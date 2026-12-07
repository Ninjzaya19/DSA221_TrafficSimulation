using System;
using DSA221_TrafficSimulation.Models;

namespace DSA221_TrafficSimulation.DataStructures;

public class BinarySearchTree
{
    private class Node
    {
        public Car Data;
        public Node Left;
        public Node Right;
        public int Height;

        public Node(Car data)
        {
            Data = data;
            Height = 1;
        }
    }

    private Node root;
    private int count;

    // Машиныг модонд нэмэх. Ижил ID-тай машиныг дахин нэмэхгүй.
    public void Insert(Car car)
    {
        if (car == null)
            throw new ArgumentNullException(nameof(car));

        root = InsertNode(root, car);
    }

    private Node InsertNode(Node current, Car car)
    {
        if (current == null)
        {
            count++;
            return new Node(car);
        }

        if (car.Id < current.Data.Id)
            current.Left = InsertNode(current.Left, car);
        else if (car.Id > current.Data.Id)
            current.Right = InsertNode(current.Right, car);
        else
            return current;

        return Balance(current);
    }

    // Машиныг ID-аар хайх. Олдохгүй бол null буцаана.
    public Car Search(int id)
    {
        Node current = root;

        while (current != null)
        {
            if (id == current.Data.Id)
                return current.Data;

            current = id < current.Data.Id ? current.Left : current.Right;
        }

        return null;
    }

    // Машинуудыг ID-ийн өсөх дарааллаар хэвлэх
    public void InOrder()
    {
        InOrderTraversal(root);
    }

    private static void InOrderTraversal(Node current)
    {
        if (current == null)
            return;

        InOrderTraversal(current.Left);
        Console.WriteLine(current.Data);
        InOrderTraversal(current.Right);
    }

    // Модонд бүртгэлтэй машины тоо
    public int Count() => count;

    // Модны өндөр (тэнцвэржилтийг шалгахад ашиглана)
    public int Height() => HeightOf(root);

    private static int HeightOf(Node node) => node?.Height ?? 0;

    private static int BalanceFactor(Node node) =>
        HeightOf(node.Left) - HeightOf(node.Right);

    private static void UpdateHeight(Node node)
    {
        node.Height = 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));
    }

    // Баруун эргүүлэг
    private static Node RotateRight(Node y)
    {
        Node x = y.Left!;
        Node middle = x.Right;

        x.Right = y;
        y.Left = middle;

        UpdateHeight(y);
        UpdateHeight(x);
        return x;
    }

    // Зүүн эргүүлэг
    private static Node RotateLeft(Node x)
    {
        Node y = x.Right!;
        Node middle = y.Left;

        y.Left = x;
        x.Right = middle;

        UpdateHeight(x);
        UpdateHeight(y);
        return y;
    }

    // Тэнцвэргүй болсон зангилааг эргүүлгээр засах
    private static Node Balance(Node node)
    {
        UpdateHeight(node);
        int balance = BalanceFactor(node);

        // Зүүн тал хэт жинтэй (LL эсвэл LR тохиолдол)
        if (balance > 1)
        {
            if (BalanceFactor(node.Left!) < 0)
                node.Left = RotateLeft(node.Left!);

            return RotateRight(node);
        }

        // Баруун тал хэт жинтэй (RR эсвэл RL тохиолдол)
        if (balance < -1)
        {
            if (BalanceFactor(node.Right!) > 0)
                node.Right = RotateRight(node.Right!);

            return RotateLeft(node);
        }

        return node;
    }
}
