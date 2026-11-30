Console.WriteLine("Amount: ");
int amount = int.Parse(Console.ReadLine());

for (int i = 1; i <= amount; i++)
{
    // Внутренний цикл повторяется i раз
    for (int j = 1; j <= i; j++)
    {
        Console.Write(i); // Печатаем номер текущей строки!
    }
    Console.WriteLine();
}