// Das Programm gibt: 30
// i = 2 --> summe = 0 + 2 = 2
// i = 4 --> summe = 2 + 4 = 6
// i = 6 --> summe = 6 + 6 = 12
// i = 8 --> summe = 12 + 8 = 20
// i = 10 --> summe = 20 + 10 = 30
int summe = 0;
for (int i = 2; i <= 10; i += 2)
    summe += i;
Console.WriteLine(summe);