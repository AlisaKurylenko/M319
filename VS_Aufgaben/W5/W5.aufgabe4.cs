decimal geld = 20.0m;
decimal preis = 3.20m;

// 1. Anzahl Riegel berechnen und mit Math.Floor abrunden
decimal anzahlRiegel = Math.Floor(geld / preis); 

// 2. Restgeld mit Modulo (%) berechnen
decimal restGeld = geld % preis;

// 3. Ausgabe
Console.WriteLine("Anzahl Riegel: " + anzahlRiegel);
Console.WriteLine("Restgeld: " + Math.Round(restGeld, 2) + " Franken");