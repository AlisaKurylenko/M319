// Das Programm gibt: 1 2 4 5 7 8
for (int i = 1; i <= 10; i++)
{
    if (i % 3 == 0) // Programm verpasst 3, weil es true ist --> continue
        continue;
    if (i > 8)
        break;
    Console.Write(i + " ");
}
