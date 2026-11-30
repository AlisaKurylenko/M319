//Das Programm gibt:
//A
//2
//1
//3
//B
Console.WriteLine("A");
Zwei();
Console.WriteLine("B");

void Eins()
{
    Console.WriteLine("1");
}

void Zwei()
{
    Console.WriteLine("2");
    Eins();
    Console.WriteLine("3");
}