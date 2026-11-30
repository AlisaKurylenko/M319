Console.WriteLine("Jahr: ");
int year = int.Parse(Console.ReadLine());
int m = (8*(year/100) + 13) / 25 -2;
int s = year/100 - year/400 - 2;
int m = (15 + s - m) % 30;
int n = (6 + s) % 7;
int a = year % 19;
int b = year % 4;
int c = year % 7;
int d = (19 * a + m) % 30;
if (d == 29 )
{
    d = 28;
}
else
{
    
}
Falls d gleich 29 ist, setze d auf 28. Andernfalls: falls d=28 und a >= 11 ist, setze d = 27;
e = (2 * b + 4 * c + 6 * d + n) % 7;