namespace Task_11;

class Program
{
    static void Main(string[] args)
    {
        PrintAge("Maria", 15);
        PrintAge("Ivan", 40);
    }

    static void PrintAge(string name, int age)
    {
        Console.WriteLine(name + "is" + age);
    }
}