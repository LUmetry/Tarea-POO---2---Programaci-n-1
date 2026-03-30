public class Coche
{
    private Motor motor;
    private string marca;
    private string modelo;
    private double precioAverias;

    public Coche(string marca, string modelo)
    {
        this.marca = marca;
        this.modelo = modelo;
        motor = new Motor(0);
        precioAverias = 0;
    }

    public Motor GetMotor() => motor;
    public string GetMarca() => marca;
    public string GetModelo() => modelo;
    public double GetPrecioAverias() => precioAverias;

    public void AcumularAveria(double importe)
    {
        precioAverias += importe;
    }

}
