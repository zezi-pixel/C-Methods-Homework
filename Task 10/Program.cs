namespace Task_10;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 9, 4, 6 };
        Console.WriteLine(GetFirst(numbers));
    }
    static int GetFirst(int[] numbers)
    {
        return numbers[0];
    }
}