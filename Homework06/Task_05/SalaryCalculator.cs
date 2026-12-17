using System;
using System.Collections.Generic;
using System.Text;

namespace Task_05
{
    internal class SalaryCalculator
    {
        private const int BonusYearsThreshold = 5;
        private const double SeniorityBonus = 0.20;
        private const double IncomeTaxRate = 0.18;
        private const double MilitaryTaxRate = 0.015;

        public static void ApplySeniorityBonus(ref double baseRate, int experienceYears)
        {
            if (experienceYears >= BonusYearsThreshold)
            {
                baseRate = baseRate * (1 + SeniorityBonus);
            }
        }
        public static void CalculateTaxes(double rate, out double incomeTax, out double militaryTax)
        {
            incomeTax = rate * IncomeTaxRate;
            militaryTax = rate * MilitaryTaxRate;
        }
        public static double CalculateNetPay(double rate, double incomeTax, double militaryTax)
        {
            return rate - incomeTax - militaryTax;
        }
        public static string BuildProjectsReport(params string[] projects)
        {
            if (projects.Length == 0)
            {
                return "Проєктів за місяць не виконано.";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Виконано проєктів: {projects.Length}");
            for (int i = 0; i < projects.Length; i++)
            {
                sb.AppendLine($"  {i + 1}. {projects[i]}");
            }
            return sb.ToString().TrimEnd();
        }
    }
}
