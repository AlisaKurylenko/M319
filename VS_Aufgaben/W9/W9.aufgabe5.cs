// Äussere Schleife kontrolliert die Zeilen (Faktor 1)
for (int zeile = 1; zeile <= 10; zeile++)
{
    // Innere Schleife kontrolliert die Spalten (Faktor 2)
    for (int spalte = 1; spalte <= 10; spalte++)
    {
        // Berechne das Produkt für die aktuelle Zelle
        int produkt = zeile * spalte;

        // Ausgabe des Wertes, rechtsbündig ausgerichtet auf 4 Zeichen
                Console.Write(produkt.ToString().PadLeft(4));
    }

    // Am Ende jeder Zeile springen wir in die nächste Zeile
    Console.WriteLine();
}