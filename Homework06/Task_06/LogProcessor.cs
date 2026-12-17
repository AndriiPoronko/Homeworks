using System;
using System.Collections.Generic;
using System.Text;

namespace Task_06
{
    internal class LogProcessor
    {
        public static void Run()
        {
            Console.WriteLine("Введіть лог-рядок (наприклад: User:Sphfs;Code:1020;Level:1):");
            string line = Console.ReadLine() ?? "";

            if (!TryParseLog(line, out string encryptedName, out string code, out int shift))
            {
                Console.WriteLine("Помилка: некоректний формат лог-рядка.");
                return;
            }

            Console.WriteLine(BuildReport(encryptedName, code, shift));
        }

        public static bool TryParseLog(string line, out string encryptedName, out string code, out int shift)
        {
            encryptedName = "";
            code = "";
            shift = 0;

            bool hasUser = false;
            bool hasCode = false;
            bool hasLevel = false;

            string[] fields = line.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (string field in fields)
            {
                string[] pair = field.Split(':', 2, StringSplitOptions.TrimEntries);
                if (pair.Length != 2)
                {
                    return false;
                }

                string key = pair[0];
                string value = pair[1];

                switch (key.ToLower())
                {
                    case "user":
                        encryptedName = value;
                        hasUser = value.Length > 0;
                        break;
                    case "code":
                        code = value;
                        hasCode = IsDigitsOnly(value);
                        break;
                    case "level":
                        hasLevel = int.TryParse(value, out shift);
                        break;
                }
            }

            return hasUser && hasCode && hasLevel;
        }

        public static string DecryptName(string encryptedName, int shift)
        {
            return Utils.ShiftText(encryptedName, -shift);
        }
        public static int CalculateDigitSum(string code)
        {
            int sum = 0;
            foreach (char c in code)
            {
                sum += c - '0';
            }
            return sum;
        }

        public static string GetStatus(int digitSum)
        {
            if (digitSum % 2 == 0)
            {
                return "Valid";
            }
            return "Warning";
        }

        public static string BuildReport(string encryptedName, string code, int shift)
        {
            string name = DecryptName(encryptedName, shift);
            int digitSum = CalculateDigitSum(code);
            string status = GetStatus(digitSum);

            return $"{name} (ID: {code}) -> Status: {status}";
        }

        private static bool IsDigitsOnly(string text)
        {
            if (text.Length == 0)
            {
                return false;
            }

            foreach (char c in text)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}
