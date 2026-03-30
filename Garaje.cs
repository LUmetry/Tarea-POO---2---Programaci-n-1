public class Garaje
{
    private Coche? cocheActual;
    private string? nombreAveria;
    private int cochesAtendidos;
    private static readonly Random rnd = new Random();

    public Garaje()
    {
        cocheActual = null;
        nombreAveria = null;
        cochesAtendidos = 0;
    }

    //getters
    public Coche? GetCocheActual() => cocheActual;
    public string? GetNombreAveria() => nombreAveria;
    public int GetCochesAtendidos() => cochesAtendidos;

    //-----------------------------------------------------------------------
    public bool AceptarCoche(Coche coche, string averia)
    {
        if (cocheActual != null)
        {
            Console.WriteLine($"  Ocupado. No se puede aceptar {coche.GetMarca()} {coche.GetModelo()}.");
            return false;
        }

        cocheActual = coche;
        nombreAveria = averia;
        cochesAtendidos++;
        Console.WriteLine($"  Aceptado: {coche.GetMarca()} {coche.GetModelo()} — Avería: {averia}");
        return true;
    }

    //-----------------------------------------------------------------------
    public void DevolverCoche()
    {
        if (cocheActual == null)
        {
            Console.WriteLine("  No hay ningún coche en el garaje.");
            return;
        }

        double coste = Math.Round(77 + rnd.NextDouble() * 500, 2);
        cocheActual.AcumularAveria(coste);


        if (nombreAveria?.ToLower() == "aceite")
        {
            Motor motor = cocheActual.GetMotor();
            motor.SetLitrosDeAceite(motor.GetLitrosDeAceite() + 10);
            Console.WriteLine($"  Aceite añadido. Litros actuales: {motor.GetLitrosDeAceite()} L");
        }

        Console.WriteLine($"  Devuelto: {cocheActual.GetMarca()} {cocheActual.GetModelo()} — Coste avería: {coste:F2} €");

        cocheActual = null;
        nombreAveria = null;
    }
}
