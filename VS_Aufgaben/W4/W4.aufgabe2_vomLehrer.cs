// Aufgabe 2.1

// Eingabe
Console.WriteLine("What is your name?: ");
string name = Console.ReadLine ();
// Verarbeitung
string greeting = "Hello, " + name + ".";
// Ausgabe
Console.WriteLine(greeting);

// Aufgabe 2.2
// Eingabe
Console.WriteLine("Choose number: ");
string input1 = Console.ReadLine ();
Console.WriteLine("Choose number: ");
string input2 = Console.ReadLine ();

// Verarbeitung
int number1 = int.Parse(input1);
int number2 = int.Parse(input2);

// Ausgabe
int sum = number1 + number2;
Console.WriteLine(sum);