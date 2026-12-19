using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите задание:");
        Console.WriteLine("1 - Запись контактов в CSV");
        Console.WriteLine("2 - Вывод таблицы из CSV");
        Console.WriteLine("3 - Изменение формата CSV");

        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            Task1.Run();
        }
        else if (choice == 2)
        {
            Task2.Run();
        }
        else if (choice == 3)
        {
            Task3.Run();
        }
    }
}