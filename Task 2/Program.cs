namespace Task_2;

class Program
{
    static void Main(string[] args)
    {
        Greet("Maria");
        Greet("Ivan");
    }
    
    static void Greet(string name)
    {
        Console.WriteLine("Hello, " + name);
    }
}