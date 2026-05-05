using System;
using Serilog;

namespace triangle
{

    class Program
    {
        static void Main(string[] args)
        {
            // настройка логирования
            string outputTemplate = "{Timestamp:HH:mm:ss} | [{Level:u3}] | {Message:lj}{NewLine}{Exception}";
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: outputTemplate)
                .WriteTo.File("logs/file_.txt", outputTemplate: outputTemplate, rollingInterval: RollingInterval.Day)
                .CreateLogger();
            Log.Information("приложение запущено для выхода введите exit");

            while (true)
            {
                Console.WriteLine("\nвведите длины трёх сторон (через пробел или по отдельности):");
                Console.Write("сторона A: ");
                var sideA = Console.ReadLine();
                if (sideA == "exit") break;

                Console.Write("сторона B: ");
                var sideB = Console.ReadLine();
                if (sideB == "exit") break;

                Console.Write("сторона C: ");
                var sideC = Console.ReadLine();
                if (sideC == "exit") break;

                var (type, x1, y1, x2, y2, x3, y3) = ProcessTriangle(sideA, sideB, sideC);

                Console.WriteLine("тип треугольника: " + type);
                Console.WriteLine("координаты вершин:");
                Console.WriteLine($"вершина 1: ({x1}, {y1})");
                Console.WriteLine($"вершина 2: ({x2}, {y2})");
                Console.WriteLine($"вершина 3: ({x3}, {y3})");
                Console.WriteLine();
            }
        }

        static (string type, int x1, int y1, int x2, int y2, int x3, int y3) ProcessTriangle(
            string sideA, string sideB, string sideC)
        {
            Log.Debug($"получены стороны: {sideA}, {sideB}, {sideC}");

            // парсинг с учётом возможной запятой
            float a, b, c;
            bool aOk = float.TryParse(sideA.Replace(',', '.'), out a);
            bool bOk = float.TryParse(sideB.Replace(',', '.'), out b);
            bool cOk = float.TryParse(sideC.Replace(',', '.'), out c);

            if (!aOk || !bOk || !cOk)
            {
                Log.Warning("ошибка: введены не числа");
                return ("", -2, -2, -2, -2, -2, -2);
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Log.Warning("ошибка: стороны должны быть положительными");
                return ("не треугольник", -1, -1, -1, -1, -1, -1);
            }

            // проверка неравенства треугольника
            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Log.Warning("ошибка: треугольник не существует (нарушено неравенство)");
                return ("не треугольник", -1, -1, -1, -1, -1, -1);
            }

            const float eps = 0.000001f;
            bool abEq = Math.Abs(a - b) < eps;
            bool bcEq = Math.Abs(b - c) < eps;
            bool acEq = Math.Abs(a - c) < eps;

            string triangleType;
            if (abEq && bcEq)
                triangleType = "равносторонний";
            else if (abEq || bcEq || acEq)
                triangleType = "равнобедренный";
            else
                triangleType = "разносторонний";

            // вычисление координат (A в начале координат, B на оси X)
            float ax = 0, ay = 0;
            float bx = c, by = 0;
            float cx = (b * b + c * c - a * a) / (2 * c);
            float cy = (float)Math.Sqrt(b * b - cx * cx);

            float minX = Math.Min(ax, Math.Min(bx, cx));
            float maxX = Math.Max(ax, Math.Max(bx, cx));
            float minY = Math.Min(ay, Math.Min(by, cy));
            float maxY = Math.Max(ay, Math.Max(by, cy));

            // предотвращение деления на ноль в масштабировании
            if (Math.Abs(maxX - minX) < 0.0001f) maxX = minX + 1;
            if (Math.Abs(maxY - minY) < 0.0001f) maxY = minY + 1;

            static int ToPixel(float value, float min, float max)
            {
                float normalized = (value - min) / (max - min);
                int pixel = (int)Math.Round(normalized * 100);
                return Math.Clamp(pixel, 0, 100);
            }

            int x1 = ToPixel(ax, minX, maxX);
            int y1 = ToPixel(ay, minY, maxY);
            int x2 = ToPixel(bx, minX, maxX);
            int y2 = ToPixel(by, minY, maxY);
            int x3 = ToPixel(cx, minX, maxX);
            int y3 = ToPixel(cy, minY, maxY);

            Log.Information(
                $"успех: {triangleType} ({a}, {b}, {c}) -> ({x1},{y1}) ({x2},{y2}) ({x3},{y3})");

            return (triangleType, x1, y1, x2, y2, x3, y3);
        }
    }

}
