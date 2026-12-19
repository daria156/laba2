using System;
using System.IO;

class Task1
{
    public static void Run()
    {
        Console.WriteLine("Введите количество контактов:");
        int n = Convert.ToInt32(Console.ReadLine());

        using (StreamWriter writer = new StreamWriter("contacts.csv"))
        {
            writer.WriteLine("name;contact");

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Введите название контакта:");
                string name = Console.ReadLine();

                Console.WriteLine("Введите контакт:");
                string contact = Console.ReadLine();

                writer.WriteLine(name + ";" + contact);
            }
        }

        Console.WriteLine("Контакты успешно записаны в файл!");
    }
}
