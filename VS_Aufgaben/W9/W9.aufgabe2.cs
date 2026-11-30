Console.WriteLine("Ihre Zahl: ");
int number = int.Parse(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{
    int mult = number * i;
    Console.WriteLine(number + "*" + i + " = " + mult);
}
