// Das Programm gibt: 
// In der Funktion: 10
// 5
// 3 m
// 10 cm
int x = 5;
Verdopple(x);
Console.WriteLine(x);
Zeige(3, "m");
Zeige(10, "cm");

void Verdopple(int zahl)
{
    zahl = zahl * 2;
    Console.WriteLine("In der Funktion: " + zahl);
}

void Zeige(int wert, string einheit)
{
    Console.WriteLine(wert + " " + einheit);
}