Console.Write("Wie alt bist du? ");
string alter = Console.ReadLine();
int naechstesJahr = int.Parse(alter);
naechstesJahr += 1;
Console.WriteLine("Nächstes Jahr bist du " + naechstesJahr);