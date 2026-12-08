namespace Task_12;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Square(3));
        Console.WriteLine(Square(10));
    }

    static int Square(int numbers)
    {
        return numbers * numbers;
    }
}