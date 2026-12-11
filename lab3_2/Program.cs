Console.Write("Введите k: ");
int k = int.Parse(Console.ReadLine()!);
if (k < -2 || k >= 4)
{
    Console.WriteLine("неправильное значение k");
}
else
{
    double W = 0;

    for (int i = -2; i <= k; i++)
    {
        int f = 1;
        for (int j = 1; j <= i + 3; j++)
        {
            f *= j;
        }
        int znak;
        if (i % 2 == 0)
            znak = 1;
        else
            znak = -1;
        W += znak * f / (2.0 * (i - 4));
    }
    Console.WriteLine($"W = {W:F2}");
}
