Console.WriteLine("Geben Sie ein Zahl: ");
string zahl = Console.ReadLine();
int number = int.Parse(zahl);
if (number != 0)
{
    if (number > 0)
    {
        Console.WriteLine("Der Zahl ist positiv");
    }
    else 
    {
        Console.WriteLine("Der Zahl ist negativ");
    }
}
else 
{
    Console.WriteLine("Der Zahl ist 0");
}
