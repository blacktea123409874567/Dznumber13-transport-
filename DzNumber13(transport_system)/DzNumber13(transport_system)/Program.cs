using DzNumber13_transport_system_;


class Program
{
    static void Main(string[] args)
    {
        Transport[] transports =
        {
            new Car("jigul", 2000000000, false),
            new Bicycle("ModelT", 2000000000, true),
            new Car("modelT", 180, true),
            new Bicycle("Terros28.2V", 30, false)
        };



        AllHonk(transports);
        Console.WriteLine();
        FindBasket(transports);
        Console.WriteLine();
        DoorInfo(transports);


    }
   





    static void AllHonk(Transport[] transports)
    {
        foreach (var transport in transports) 
        {
            if (transport.GetType() == typeof(Car)) 
            {
                ((Car)transport).Honk();
            }
        }
    }

    static void FindBasket(Transport[] transports)
    {
        foreach (var transport in transports)
        {
            if (
                transport.GetType() == typeof(Bicycle) &&
                ((Bicycle)transport).HasBasket
               )
            {
                Console.WriteLine((Bicycle)transport);
            }
        }
    } 

    static void DoorInfo(Transport[] transports)
    {
        foreach (var transport in transports)
        {
            if (transport.GetType() == typeof(Car))
            {
                Console.WriteLine(((Car)transport).Door ? "There is" : "There isn't ");
            }
        }
    }
}
