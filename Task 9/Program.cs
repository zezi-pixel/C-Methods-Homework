namespace Task_9;

class Program
{
    static void Main(string[] args)
    {
        string message = MakeGreeting("Petar");
        Console.WriteLine(message);
    }

    static string MakeGreeting(string name)
    {
        return "Hi, " + name;
    }
}