namespace Task_8;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(IsAdult(20));
        Console.WriteLine(IsAdult(12));
    }

    static bool IsAdult(int age)
    {
        if (age >= 18)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}