Console.WriteLine("Amount: ");
int amount = int.Parse(Console.ReadLine());

for (int i = 1; i <= amount; i++) // это для строк
{
    for (int j = 1; j <= amount; j++) // это для колонок
    {
       if (i == 1 || i == amount || j == 1 || j == amount)
        {
            Console.Write("*"); // На краях рисуем звездочку
        }
        else
        {
            Console.Write(" "); // Внутри рисуем пробел
        }
    }
    Console.WriteLine(); 
}