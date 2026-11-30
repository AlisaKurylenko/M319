int summe = 0;
int x;

// Используем цикл do-while, так как ввод числа происходит до проверки условия x != 0
do
{
    Console.Write("Zahl x eingeben (int): ");
    x = Convert.ToInt32(Console.ReadLine());

    if (x != 0)
    {
        summe += 0; // Шаг по ветке "ja"
    }
} 
while (x != 0); // Проверка условия (ветка "ja" возвращает наверх, "nein" выходит из цикла)

Console.WriteLine("summe ausgeben: " + summe);