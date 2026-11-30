ZeichneLinie();
Console.WriteLine("Titel");
ZeigeMenue();
ZeichneLinie();

void ZeigeMenue()
{
    Console.WriteLine("1) Neues Spiel");
    Console.WriteLine("2) Einstellungen");
    Console.WriteLine("0) Beenden");
}
void ZeichneLinie()
{
    for (int i = 0; i < 20; i++)
    {
        Console.Write("-");
    }
    Console.WriteLine();
}
