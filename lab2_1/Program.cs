Console.Write("Введите число N: ");
int N = int.Parse(Console.ReadLine()!);
bool result = (N % 2 == 0) &&
              (N % 3 != 0) &&
              (N % 7 == 0) &&
              (N % 5 == 0 || N % 4 != 0) &&
              (N % 8 != 0 || N % 11 == 0);
Console.WriteLine(result);
