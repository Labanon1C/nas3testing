class Math
{
    public static int Add(int n1, int n2)
    {
        return n1 + n2;
    }
}

class Printer
{
    public void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }
}

class Program
{
    public static void Main(string[] args)
    {
        Printer printer = new Printer();
        printer.PrintMessage("Hello Everybody!");
        int result = Math.Add(8, 7); // Calling class method "ADD"
        Console.WriteLine($"result : {result}");
        Console.WriteLine(Math.Add(4, 2) + 6);
    }
}