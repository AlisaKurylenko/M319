int anzahl = 1;
double wert1 = 0, wert2 = 0, wert3=0, max= 0;
Console.Write("Wert " + Convert.ToString(anzahl++)  );
wert1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Wert " + Convert.ToString(anzahl++));
wert2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Wert " + Convert.ToString(anzahl++));
wert3 = Convert.ToDouble(Console.ReadLine());
if (wert1 > wert2 && wert1 > wert3) // Hier war die Fehler (wert1 > wert3)
max = wert1;
else
{
     if (wert2 > wert3)
         max = wert2;
    else if (wert3 > wert2)
        max = wert3;

}
Console.WriteLine("Der grösste Wert ist:"+ Convert.ToString(max));