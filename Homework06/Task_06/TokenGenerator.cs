using System;
using System.Collections.Generic;
using System.Text;

namespace Task_06
{
    internal class TokenGenerator
    {
        private static readonly Random random = new Random();

        public static void Run()
        {
            string login = Utils.ReadNonEmptyString("Введіть логін:");
            string password = Utils.ReadNonEmptyString("Введіть пароль:");

            string token = GenerateToken(login, password);
            Console.WriteLine($"Токен: {token}");
        }

        public static string GenerateToken(string login, string password)
        {
            string combined = login + password;

            int key = login.Length;
            string encrypted = Utils.ShiftText(combined, key);

            return MaskWithRandomDigits(encrypted);
        }
        public static string MaskWithRandomDigits(string text)
        {
            StringBuilder sb = new StringBuilder(text.Length * 2);

            foreach (char c in text)
            {
                sb.Append(c);
                sb.Append(random.Next(0, 10));
            }

            return sb.ToString();
        }
    }
}
