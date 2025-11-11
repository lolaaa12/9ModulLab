using System;

namespace Lab09_StructuralPatterns
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите задание:");
            Console.WriteLine("1 - Фасад (Домашний кинотеатр)");
            Console.WriteLine("2 - Компоновщик (Файловая система)");

            Console.Write("\nВаш выбор: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    FacadeTask.Run();
                    break;
                case "2":
                    CompositeTask.Run();
                    break;
                default:
                    Console.WriteLine("Некорректный выбор.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

