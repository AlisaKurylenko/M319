Console.WriteLine("Rows: ");
int rows = int.Parse(Console.ReadLine());
Console.WriteLine("Columns: ");
int columns = int.Parse(Console.ReadLine());

for (int i = 1; i <= rows; i++)
{
    for (int star = 1; star <= columns; star++)
    {
    Console.Write("*");
    }
    Console.WriteLine();
}