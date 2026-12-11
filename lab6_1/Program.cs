double DoFunc(int a, int b)
{
    return (Math.Sqrt(a) + b) / (Math.Sqrt(b) + a);
}

double x = DoFunc(8, 15) + DoFunc(6, 12) + DoFunc(7, 21);

Console.WriteLine($"x = {x:F2}");