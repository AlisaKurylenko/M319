Console.WriteLine("Amount: ");
int amount = int.Parse(Console.ReadLine());

for (int i = 1; i <= amount; i++)
{
    for (int number = 1; number <= i; number++)
    {
        Console.Write(number);
    }
    Console.WriteLine();
}