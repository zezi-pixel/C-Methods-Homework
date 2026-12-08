namespace Task_15;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 9, 4, 6 };
        Console.WriteLine(GetLast(numbers));
        Console.WriteLine(GetLast(new int[] { 1, 2, 3, 4, 5 }));
    }

    static int GetLast(int[] numbers)
    {
        return numbers[numbers.Length - 1];
    }
}