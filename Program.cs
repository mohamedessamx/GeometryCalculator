using System;
using System.Globalization;

namespace GeometryCalculatorConsole;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "GeometryCalculatorConsole (.NET 8)";

        while (true)
        {
            PrintHeader();
            Console.WriteLine("1) Areas (2D)");
            Console.WriteLine("2) Volumes (3D)");
            Console.WriteLine("0) Exit");
            Console.Write("\nChoose: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RunAreas();
                    break;
                case "2":
                    RunVolumes();
                    break;
                case "0":
                    Console.WriteLine("\nBye! 👋");
                    return;
                default:
                    Pause("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void RunAreas()
    {
        while (true)
        {
            PrintHeader("Areas (2D)");
            Console.WriteLine("a) Rectangle   (w, h)");
            Console.WriteLine("b) Circle      (r)");
            Console.WriteLine("c) Triangle    (base, height)");
            Console.WriteLine("d) Square      (side)");
            Console.WriteLine("e) Parallelogram (base, height)");
            Console.WriteLine("bck) Back");
            Console.Write("\nPick shape: ");
            var s = Console.ReadLine();
            if (string.Equals(s, "bck", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                double area = s?.ToLowerInvariant() switch
                {
                    "a" => RectArea(
                        AskDouble("Width"),
                        AskDouble("Height")),
                    "b" => CircleArea(AskDouble("Radius")),
                    "c" => TriangleArea(
                        AskDouble("Base"),
                        AskDouble("Height")),
                    "d" => SquareArea(AskDouble("Side")),
                    "e" => ParallelogramArea(
                        AskDouble("Base"),
                        AskDouble("Height")),
                    _   => throw new Exception("Unknown shape.")
                };

                Console.WriteLine($"\nArea = {area}");
                Pause();
            }
            catch (Exception ex)
            {
                Pause($"Error: {ex.Message}");
            }
        }
    }

    static void RunVolumes()
    {
        while (true)
        {
            PrintHeader("Volumes (3D)");
            Console.WriteLine("a) Cube        (side)");
            Console.WriteLine("b) Cuboid      (length, width, height)");
            Console.WriteLine("c) Sphere      (radius)");
            Console.WriteLine("d) Cylinder    (radius, height)");
            Console.WriteLine("e) Cone        (radius, height)");
            Console.WriteLine("bck) Back");
            Console.Write("\nPick shape: ");
            var s = Console.ReadLine();
            if (string.Equals(s, "bck", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                double volume = s?.ToLowerInvariant() switch
                {
                    "a" => CubeVolume(AskDouble("Side")),
                    "b" => CuboidVolume(
                        AskDouble("Length"),
                        AskDouble("Width"),
                        AskDouble("Height")),
                    "c" => SphereVolume(AskDouble("Radius")),
                    "d" => CylinderVolume(
                        AskDouble("Radius"),
                        AskDouble("Height")),
                    "e" => ConeVolume(
                        AskDouble("Radius"),
                        AskDouble("Height")),
                    _   => throw new Exception("Unknown solid.")
                };

                Console.WriteLine($"\nVolume = {volume}");
                Pause();
            }
            catch (Exception ex)
            {
                Pause($"Error: {ex.Message}");
            }
        }
    }

    // === Area formulas ===
    static double RectArea(double w, double h) => CheckNonNeg(w) * CheckNonNeg(h);
    static double SquareArea(double s) => Math.Pow(CheckNonNeg(s), 2);
    static double CircleArea(double r) { r = CheckNonNeg(r); return Math.PI * r * r; }
    static double TriangleArea(double b, double h) => 0.5 * CheckNonNeg(b) * CheckNonNeg(h);
    static double ParallelogramArea(double b, double h) => CheckNonNeg(b) * CheckNonNeg(h);

    // === Volume formulas ===
    static double CubeVolume(double s) => Math.Pow(CheckNonNeg(s), 3);
    static double CuboidVolume(double l, double w, double h) => CheckNonNeg(l) * CheckNonNeg(w) * CheckNonNeg(h);
    static double SphereVolume(double r) { r = CheckNonNeg(r); return (4.0/3.0) * Math.PI * Math.Pow(r, 3); }
    static double CylinderVolume(double r, double h) { r = CheckNonNeg(r); h = CheckNonNeg(h); return Math.PI * r * r * h; }
    static double ConeVolume(double r, double h) { r = CheckNonNeg(r); h = CheckNonNeg(h); return (Math.PI * r * r * h) / 3.0; }

    // === Helpers ===
    static double AskDouble(string label)
    {
        Console.Write($"{label}: ");
        var s = Console.ReadLine();
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
            return v;
        throw new Exception($"Invalid number for {label}. Use digits and dot '.' for decimals.");
    }

    static double CheckNonNeg(double x)
    {
        if (x < 0) throw new Exception("Negative numbers are not allowed.");
        return x;
    }

    static void PrintHeader(string? title = null)
    {
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine("     GeometryCalculatorConsole (.NET 8)       ");
        Console.WriteLine("==============================================");
        if (!string.IsNullOrWhiteSpace(title))
            Console.WriteLine($"[{title}]");
        Console.WriteLine();
    }

    static void Pause(string message = "Press Enter to continue...")
    {
        Console.WriteLine($"\n{message}");
        Console.ReadLine();
    }
}
