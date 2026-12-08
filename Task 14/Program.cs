namespace Task_14;

class Program
{
    static void Main(string[] args)
    {
        char letter = GetFirstLetter("Sofia");
        Console.WriteLine(letter);
    }

    static char GetFirstLetter(string name)
    {
        return name[0];
    }
}