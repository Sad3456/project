using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите ваше имя: ");
        string name = Console.ReadLine()!;

        Console.Write("Введите ваш возраст: ");
        int age = int.Parse(Console.ReadLine()!);

        // Дополнительная переменная по заданию
        string specialty = "Программное обеспечение";

        Console.WriteLine("=== РЕЗУЛЬТАТ ===");
        Console.WriteLine("Привет, " + name);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("Специальность: " + specialty);
    }
}
