ZeichneLinie(5, "*");
Begruesse("Alisa", 17);
GibRechteckAus(6, 10);

void ZeichneLinie(int laenge, string zeichen)
{
    for (int i = 0; i < laenge; i++)
    {
        Console.Write(zeichen);
    }
    Console.WriteLine();
}
void Begruesse(string name, int alter)
{
    Console.WriteLine("Hallo, " + name + " du bist " + alter + " alt");
}
void GibRechteckAus(int breite, int hoehe)
{
    for (int z = 1; z <= hoehe; z++)
    {
        ZeichneLinie(breite, "*");
    }
    Console.WriteLine();
}