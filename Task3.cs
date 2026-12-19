using System;
using System.IO;
using System.Text;

class Task3
{
    public static void Run()
    {
        Console.WriteLine("Введите имя исходного файла:");
        string fileName = Console.ReadLine();

        Console.WriteLine("Введите новую кодировку (UTF8 или Unicode):");
        string code = Console.ReadLine();
        Console.WriteLine("Введите новый разделитель:");
        string separator = Console.ReadLine();
        Console.WriteLine("Введите имя нового файла:");
        string newFileName = Console.ReadLine();
        Encoding encoding = Encoding.UTF8;
        if (code == "Unicode")
        {
            encoding = Encoding.Unicode;
        }

        StreamReader reader = new StreamReader("table.csv");
        StreamWriter writer = new StreamWriter(newFileName, false, encoding);
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            writer.WriteLine(line.Replace(";", separator));
        }
        reader.Close();
        writer.Close();
        Console.WriteLine("Готово!");
    }

}

