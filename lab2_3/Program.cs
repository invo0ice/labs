Console.Write("Введите номер темы (1-3):");
int thems = int.Parse(Console.ReadLine()!);
Console.Write("Введите вариант (a b c):");
char var = char.Parse(Console.ReadLine()!);
if (thems >= 1 && thems <= 3 && (var == 'a' || var == 'b' || var == 'c'))
{
    if (thems == 1)
        Console.Write($"Новогодние, вариант {var}" );
    else if (thems == 2)
        Console.Write($"С Днем Рождения, вариант {var}");
    else
        Console.Write($"С Днем Защитника Отечества, вариант {var}");
}
else
{
    Console.WriteLine("неправильный номер темы и/или вариант");
}
