namespace Task_13;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(GetLength("cat"));
        Console.WriteLine(GetLength("programming"));
    }

    static int GetLength(string word)
    {
        return word.Length;
    }
}