//Sredniy. Number7
public class Node
{
    public int Data;
    public Node Next;
    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}
public class OurLinkedList
{
    Node head;
    Node tail;
    public void Add(int data)
    {
        Node node = new Node(data);
        if (head == null)
            head = node;
        else
            tail.Next = node;
        tail = node;
    }
    public void RemoveEvenOnOddPosition()
    {
        if (head == null) return;
        Node current = head;
        Node previous = null;
        int position = 1;
        while (current != null)
        {
            if (position % 2 != 0 && current.Data % 2 == 0)
            {
                if (previous == null)
                {
                    head = head.Next;
                    if (head == null)
                        tail = null;
                }
                else
                {
                    previous.Next = current.Next;

                    if (current.Next == null)
                        tail = previous;
                }
                return;
            }
            previous = current;
            current = current.Next;
            position++;
        }
    }
    public void Print()
    {
        Node current = head;
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}
class Program
{
    static void Main()
    {
        OurLinkedList list = new OurLinkedList();
        Random random = new Random();
        for (int i = 0; i < 10; i++)
        {
            list.Add(random.Next(1, 100));
        }
        Console.WriteLine("Исходный список:");
        list.Print();
        list.RemoveEvenOnOddPosition();
        Console.WriteLine("После удаления:");
        list.Print();
    }
}