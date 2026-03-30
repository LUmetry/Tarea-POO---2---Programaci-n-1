class PracticaPOO
{
    static void Main(string[] args)
    {
        //garaje
        Garaje garaje = new Garaje();

        Coche coche1 = new Coche("Porsche", "911");
        Coche coche2 = new Coche("Audi", "Q8");

        //potencia
        coche1.GetMotor().SetPotencia(500);
        coche2.GetMotor().SetPotencia(300);

        Console.WriteLine("\nJornada del garaje\n");

        //1ra vuelta
        Console.WriteLine("1");

        garaje.AceptarCoche(coche1, "frenos");
        garaje.DevolverCoche();

        garaje.AceptarCoche(coche2, "aceite");
        garaje.DevolverCoche();

        //2da vuelta
        Console.WriteLine("\n2");

        garaje.AceptarCoche(coche2, "motor");

        garaje.AceptarCoche(coche1, "ruedas");
        garaje.DevolverCoche();

        garaje.AceptarCoche(coche1, "aceite");
        garaje.DevolverCoche();


        Console.WriteLine("\nResumen");
        Console.WriteLine($"Coches atendidos en total: {garaje.GetCochesAtendidos()}\n");
        Console.WriteLine(coche1.ToString());
        Console.WriteLine();
        Console.WriteLine(coche2.ToString());
    }
}
