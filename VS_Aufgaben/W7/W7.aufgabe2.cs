// a) Note 1 = 4.2, Note 2 = 3.5
//double schnitt = (4.2 + 3.5) / 2; = 3.85
// else
// Console.WriteLine("-----");
//if (note1 >= 4 || note2 >= 4)
// Console.WriteLine("Typ 1");
//Antwort: Typ 1

// b) Note 1 = 5.2, Note 2 = 5.8 
//double schnitt = (5.2 + 5.8) / 2; = 5.5
//if (schnitt >= 4)
//Console.WriteLine("*****");
//int durchschnitt = (int)(5.5 * 2); = 11
//durchschnitt = (11 + 1) / 2; = 6
//else
//else
// Console.WriteLine("Typ 4");
//Antwort: Typ 4

// c) Note 1 = 3.8, Note 2 = 3.3
//double schnitt = (3.8 + 3.3) / 2; = 3.55
//else
//Console.WriteLine("-----");
//else
//Console.WriteLine("Typ 0");
//Antwort: Typ 0;
int anzahl = 0;
double note1 = 0.0, note2 = 0.0;
Console.Write("Note 1:");
note1 = Convert.ToDouble(Console.ReadLine());
anzahl+=1;
Console.Write("Note 2:");
note2 = Convert.ToDouble(Console.ReadLine());
anzahl++;
double schnitt = (note1 + note2) / anzahl;
if (schnitt >= 4)
{
    Console.WriteLine("*****");
    int durchschnitt = (int)(schnitt * 2);
    durchschnitt = (durchschnitt + 1) / 2;
    if (durchschnitt == 4)
        Console.WriteLine("Typ 2");
    else
    {
        if (durchschnitt == 5)
            Console.WriteLine("Typ 3");
        else
            Console.WriteLine("Typ 4");
    }
}
else
{
    Console.WriteLine("-----");
    if (note1 >= 4 || note2 >= 4)
        Console.WriteLine("Typ 1");
    else
        Console.WriteLine("Typ 0");
}