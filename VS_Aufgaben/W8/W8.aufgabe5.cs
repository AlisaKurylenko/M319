int age = 0;

do
{
    Console.Write("Bitte gib dein Alter [in Jahren] ein: ");
    age = int.Parse(Console.ReadLine());

    if (age < 0 || age > 120 )
    {
        Console.WriteLine("Deine Eingabe war ungültig.");
    }
}
while (age < 0 || age > 120);

Console.WriteLine($"Gratuliere! Du bist {age} Jahre alt.");