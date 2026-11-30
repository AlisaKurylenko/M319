Console.WriteLine("Ihre Zahl: ");
int zahl = int.Parse(Console.ReadLine());
int fakt = 1;
for (int i = 1; i <= zahl; i++)
{
    fakt = fakt * i; 
}
Console.WriteLine(fakt);