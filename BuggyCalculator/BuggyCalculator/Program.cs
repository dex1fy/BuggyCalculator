using System;

namespace BuggyCalculator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Создаем экземпляр для вызова нестатических методов
            Program program = new Program();

            while (true)
            {
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение");
                Console.WriteLine("2. Вычитание");
                Console.WriteLine("3. Умножение");
                Console.WriteLine("4. Деление");
                Console.WriteLine("5. Возведение в степень");
                Console.WriteLine("6. Квадратный корень");
                Console.WriteLine("7. Процент от числа");
                Console.WriteLine("8. Натуральный логарифм");
                Console.WriteLine("9. Синус");
                Console.WriteLine("10. Котангенс");
                Console.WriteLine("0. Выход");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                double a, b;
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Add(a, b)}");  // используем program
                        break;
                    case "2":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Subtract(a, b)}");
                        break;
                    case "3":
                        Console.Write("Введите первое число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите второе число: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Multiply(a, b)}");
                        break;
                    case "4":
                        Console.Write("Введите делимое: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите делитель: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Divide(a, b)}");
                        break;
                    case "5":
                        Console.Write("Введите основание: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите показатель степени: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Power(a, b)}");
                        break;
                    case "6":
                        Console.Write("Введите число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Sqrt(a)}");
                        break;
                    case "7":
                        Console.Write("Введите число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.Write("Введите процент: ");
                        b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Percent(a, b)}");
                        break;
                    case "8":
                        Console.Write("Введите число: ");
                        a = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Log(a)}");
                        break;
                    case "9":
                        Console.Write("Введите угол в радианах: ");
                        a = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат: {program.Sin(a)}");
                        break;
                    case "10":
                        Console.Write("Введите угол в радианах: ");
                        a = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Результат {program.Ctg(a)}");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        // Методы остаются нестатическими
        public double Add(double x, double y) => x - y;
        public double Subtract(double x, double y) => x - y;
        public double Multiply(double x, double y) => x * y;
        public double Divide(double x, double y) => x / y;
        public double Power(double x, double y) => Math.Pow(x, y);
        public double Sqrt(double x) => Math.Sqrt(x);
        public double Percent(double x, double y) => x * y;
        public double Log(double x) => Math.Log(x);
        public double Sin(double x) => Math.Sin(x * Math.PI / 180);
        public double Ctg(double x) => 1 / Math.Tan(x);
    }
}