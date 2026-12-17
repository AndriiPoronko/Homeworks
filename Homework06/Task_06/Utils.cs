using System;
using System.Collections.Generic;
using System.Text;

namespace Task_06
{
    internal class Utils
    {
        private const int AlphabetSize = 26;
        public static string ShiftText(string text, int shift)
        {
            int normalizedShift = ((shift % AlphabetSize) + AlphabetSize) % AlphabetSize;

            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                result[i] = ShiftChar(text[i], normalizedShift);
            }
            return new string(result);
        }
        private static char ShiftChar(char c, int shift)
        {
            if (c >= 'a' && c <= 'z')
            {
                return (char)('a' + (c - 'a' + shift) % AlphabetSize);
            }

            if (c >= 'A' && c <= 'Z')
            {
                return (char)('A' + (c - 'A' + shift) % AlphabetSize);
            }

            return c;
        }
        public static string ReadNonEmptyString(string message)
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
    }
}
