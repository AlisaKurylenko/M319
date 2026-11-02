Console.WriteLine("Geben Sie Ihre Geschlecht (f/m): ");
string geschlecht = Console.ReadLine();
Console.WriteLine("Geben Sie Ihre Gewicht: ");
double gewicht = double.Parse(Console.ReadLine());
if (geschlecht == "f")
{
    if (gewicht <= 48 )
    {
        Console.WriteLine("Gewichtklasse: Fliegengewicht");
    }
    else if (gewicht <= 55)
    {
        Console.WriteLine("Gewichtklasse: Leichtgewicht");
    }
    else if (gewicht <= 63)
    {
        Console.WriteLine("Gewichtklasse: Mittelgewicht");
    }
    else
    {
        Console.WriteLine("Gewichtklasse: Schwergewicht");
    }
}
else if (geschlecht == "m")
{
    if (gewicht <= 55 )
    {
       Console.WriteLine("Gewichtklasse: Fliegengewicht"); 
    }
    else if (gewicht <= 66)
    {
        Console.WriteLine("Gewichtklasse: Leichtgewicht");
    }
    else if (gewicht <= 84)
    {
        Console.WriteLine("Gewichtklasse: Mittelgewicht");
    }
    else
    {
        Console.WriteLine("Gewichtklasse: Schwergewicht");
    }
}
else
{
   Console.WriteLine("Es gibt keine solche Geschlecht"); 
}