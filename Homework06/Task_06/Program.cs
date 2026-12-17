namespace Task_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("=== Меню ===");
                Console.WriteLine("1 - Аналіз лог-рядка");
                Console.WriteLine("2 - Генерація токена");
                Console.WriteLine("0 - Вихід");
                Console.WriteLine("Оберіть номер завдання:");

                // Читаємо як рядок, а не число: тоді будь-який ввід (літери, порожній рядок) безпечний.
                string choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1":
                        LogProcessor.Run();
                        break;
                    case "2":
                        TokenGenerator.Run();
                        break;
                    case "0":
                        Console.WriteLine("До побачення!");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Некоректний вибір. Введіть 1, 2 або 0.");
                        break;
                }
            }
        }
    }
}
