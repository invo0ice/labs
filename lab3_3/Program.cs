Console.Write("Введите x: ");
double x = double.Parse(Console.ReadLine()!);
Console.Write("Введите количество членов n: ");
int n = int.Parse(Console.ReadLine()!);
double S = 0;
if (n <= 0)
{
    Console.WriteLine("Количество членов должно быть больше нуля!");
}
else
{
    for (int i = 0; i < n; i++)
    {
        double f = 1;

        for (int j = 1; j <= i; j++)
        {
            f *= j;
        }

        S += Math.Pow(x, i) / f;
    }
    Console.WriteLine($"Сумма S = {S:F2}");
}
