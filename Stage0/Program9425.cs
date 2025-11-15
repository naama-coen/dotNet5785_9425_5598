using System;

partial class Program
{
    private static void Main(string[] args)
    {
        Welcome9425();
        Welcome5598();
        Console.ReadKey();
    }
    static partial void Welcome5598();
    private static void Welcome9425()
    {
        Console.WriteLine("Enter your name: ");
        string name = Console.ReadLine();
        Console.WriteLine(name + ", welcome to my first console application");
    }
}