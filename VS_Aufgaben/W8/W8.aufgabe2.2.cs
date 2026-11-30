// Das Programm gibt:
// Schritt 1: b = 0 + 10 = 10; a = 10 - 3 = 7;
// Schritt 2: b = 10 + 7 = 17; a = 7 - 3 = 4;
// Schritt 3: b = 17 + 4 = 21; a = 4 - 3 = 1;
// Schritt 4: b = 21 + 1 = 22; a = 1 - 3 = -2;
// Ausgabe: a = -2, b = 22

int a = 10;
int b = 0;
while (a > 0)
{
    b += a;
    a -= 3;
}
Console.WriteLine("a = " + a + ", b = " + b);