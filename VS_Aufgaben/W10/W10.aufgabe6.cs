Rechteck(4, 2, "*"); // Hier war falsche Rheinfolge, Sterne muss am Ende stehen 
Rechteck(3, 2, "*"); // Hier fehlt Sterne am Ende

void Rechteck(int breite, int hoehe, string zeichen)
{
    for (int z = 0; z < hoehe; z++)
      {
          for (int s = 0; s < breite; s++) // Hier fehlt figure Klammern
          {
              Console.Write(zeichen);
          }
          Console.WriteLine();
      }
}