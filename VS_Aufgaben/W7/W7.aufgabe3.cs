Console.WriteLine("Tag: ");
int t = int.Parse(Console.ReadLine());
Console.WriteLine("Monat: ");
int m = int.Parse(Console.ReadLine());
Console.WriteLine("Jahr: ");
int j = int.Parse(Console.ReadLine());
string datum = t + "." + m + "." + j;
if (m <= 2)
{
    m = m + 10;
    j = j - 1;
}
else
{
    m = m - 2;
}

int c = j/100;
j = j % 100;
int h = (((26*m-2)/10)+t+j+j/4+c/4-2*c);
h = h % 7;

if (h < 0)
{
    h = h + 7;
}
else
{
    string wochentag;
    switch (h)
    {
        case 0: wochentag = "Sonntag"; break;
      case 1: wochentag = "Montag"; break;
      case 2: wochentag = "Dienstag"; break;
      case 3: wochentag = "Mittwoch"; break;
      case 4: wochentag = "Donnerstag"; break;
      case 5: wochentag = "Freitag"; break;
      case 6: wochentag = "Samstag"; break;
      default: wochentag = "unbekannt"; break;
    }

  Console.WriteLine("Der " + datum + " ist ein " + wochentag);

}