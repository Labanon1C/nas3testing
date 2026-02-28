abstract class CcsDept
{
    public abstract void ASection();

    public static void BSection(string message)
    {
        Console.WriteLine($"Hi BS INFOTECH from Section B! {message}");
    }
}

class AStudent : CcsDept
{
    public override void ASection()
    {
        Console.WriteLine("Hi BS INFOTECH from Section A!");
    }

    public static void BSection(string message, string student)
    {
        Console.WriteLine($"{student} said: {message}");
    }
}

class BStudent : CcsDept
{
    public override void ASection()
    {
        Console.WriteLine("Hi BS INFOTECH from Section B!");
    }
}

class Program
{
    public static void Main(string[] args)
    {
        BStudent.BSection("Goodluck!");
        AStudent.BSection("Welcome BS INFOTECH 2C", "Hannah");

        AStudent aStudent = new AStudent();
        aStudent.ASection();

        BStudent bStudent = new BStudent();
        bStudent.ASection();
    }
}