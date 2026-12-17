using System.Text;
using TriangleApp;

namespace Task01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Triangle triangle1 = new Triangle();
            Console.WriteLine("Трикутник 1 (за замовчуванням):");
            PrintTriangleInfo(triangle1);

            Triangle triangle2 = new Triangle(5, 6, 7);
            Console.WriteLine("Трикутник 2 (з параметрами):");
            PrintTriangleInfo(triangle2);

            try
            {
                Triangle invalidTriangle = new Triangle(1, 2, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка створення трикутника: {ex.Message}");
            }
        }
        static void PrintTriangleInfo(Triangle triangle)
        {
            triangle.PrintSides();
            Console.WriteLine($"Периметр: {triangle.GetPerimeter()}");
            Console.WriteLine($"Площа: {triangle.GetArea():F2}\n");
        }
    }
}
