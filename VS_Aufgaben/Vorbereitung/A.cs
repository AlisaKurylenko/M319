Console.WriteLine("Anzahl Zeilen: ");
int amount = int.Parse(Console.ReadLine());
for (int i = 1; i <= amount; i++)
{
    for (int j = 1; j <= amount; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}