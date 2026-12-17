namespace Task_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = ReadNonEmptyString("Введіть ім'я працівника:");
            double baseRate = ReadPositiveDouble("Введіть базову ставку:");
            int experienceYears = ReadNonNegativeInt("Введіть стаж роботи (повних років):");

            Console.WriteLine("Введіть назви проєктів через кому (або просто Enter, якщо проєктів не було):");
            string line = Console.ReadLine() ?? "";
            string[] projects = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            SalaryCalculator.ApplySeniorityBonus(ref baseRate, experienceYears);
            SalaryCalculator.CalculateTaxes(baseRate, out double incomeTax, out double militaryTax);
            double totalTaxes = incomeTax + militaryTax;
            double netPay = SalaryCalculator.CalculateNetPay(baseRate, incomeTax, militaryTax);

            Console.WriteLine();
            Console.WriteLine($"Працівник: {name}");
            Console.WriteLine(SalaryCalculator.BuildProjectsReport(projects));
            Console.WriteLine($"Ставка з урахуванням бонуса: {baseRate:F2}");
            Console.WriteLine($"Утримано податків (ПДФО + військовий збір): {totalTaxes:F2}");
            Console.WriteLine($"Сума на руки: {netPay:F2}");
        }
        static string ReadNonEmptyString(string message)
        {
            Console.WriteLine(message);
            string value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Значення не може бути порожнім. Спробуйте ще раз:");
                value = Console.ReadLine();
            }
            return value.Trim();
        }
        static double ReadPositiveDouble(string message)
        {
            double value;
            Console.WriteLine(message);
            while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
            {
                Console.WriteLine("Потрібно ввести число більше нуля. Спробуйте ще раз:");
            }
            return value;
        }
        static int ReadNonNegativeInt(string message)
        {
            int value;
            Console.WriteLine(message);
            while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Потрібно ввести ціле число, не менше нуля. Спробуйте ще раз:");
            }
            return value;
        }
    }
}
