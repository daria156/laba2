using System;
using System.IO;

class Task2
{
    public static void Run()
    {
        string[] lines = File.ReadAllLines("table.csv");

        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
    }
}