using System.ComponentModel.DataAnnotations;

{ Console.WriteLine("\nExercize 1");
    Console.WriteLine("Enter leg a: ");
    double a = double.Parse(Console.ReadLine());
    Console.WriteLine("Enter leg b: ");
    double b = double.Parse(Console.ReadLine());
    double c = Math.Sqrt(a * a + b * b);
    double perimeter = a + b + c;
    double areaTriangle = (a * b) / 2;
    double areaCircle = Math.Sqrt(areaTriangle / Math.PI);
    Console.WriteLine("\n---Results---");
    Console.WriteLine($"Hypotenuese: {c:F2}");
    Console.WriteLine($"Perimeter: {perimeter:F2}");
    Console.WriteLine($"Triangle Area: {areaTriangle:F2}");
    Console.WriteLine($"Circle Area: {areaCircle:F2}");
    Console.WriteLine("\nPressany key to exit...");
    Console.ReadKey();

}

{ Console.WriteLine("\n------------------");
    Console.WriteLine("\nExercize 2");
    Console.WriteLine("Enter leg a: ");
    double a = double.Parse(Console.ReadLine());
    Console.WriteLine("Enter leg b: ");
    double b = double.Parse(Console.ReadLine());
    Console.WriteLine("Enter leg c: ");
    double c = double.Parse(Console.ReadLine());
    double max = 0;
    double min = 0;
    if (a >= b && a >= c)
    {
        max = a;
    } else if (b >= a && b >= c)
    {
        max = b;
    } else if (c >= a && c >= b)
    {
        max = c;
    }
    if (a <= b && a <= c)
    {
        min = a;
    } else if (b <= a && b <= c)
    {
        min = b;
    } else if (c <= a && c <= b)
    {
        min = c;
    }
    double mid = a + b + c - max - min;
    double DiffMaxMin = max - min;
    double SumMidMin = mid + min;
    if (DiffMaxMin > SumMidMin) {
        Console.WriteLine("\nResult: Difference is larger than Sum ");
    } else if (DiffMaxMin < SumMidMin)
    {
        Console.WriteLine("\nResult: Sum is larger  than Difference");
    } else
    {
        Console.WriteLine("\nResult: They are equal");
    }
    Console.WriteLine("\nPressany key to exit...");
    Console.ReadKey();
}
