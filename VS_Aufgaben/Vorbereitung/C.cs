Console.WriteLine("Anzahl Zeilen: ");
int amount = int.Parse(Console.ReadLine());
for (int i = 1; i <= amount; i++)
{
    for (int empty = 1; empty <= amount - i; empty++)
    {
       Console.Write(" "); 
    }
    for (int star = 1; star <= i; star++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}