int preis1 = 10;
int preis2 = 13;
int preis3 = 18;
Console.WriteLine("Alt: ");
int alt = int.Parse(Console.ReadLine());
    if (alt >= 9 && alt < 12)
    {
    Console.WriteLine("Haben Sie in Begleitung einer erwachsenen Person?: ");
    string begleiter = Console.ReadLine();
        if (begleiter == "ja")
        {
        Console.WriteLine("Pres: " + preis1 + " CHF");
        }
        else
        {
        Console.WriteLine("Sie dürfen nicht den Film schauen");
        }
    }
    else if ()
    {
    
    }
    else
    {
   Console.WriteLine("Sie dürfen nicht den Film schauen"); 
    }