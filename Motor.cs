public class Motor
{
    private int litros_de_aceite;
    private int potencia;

    public Motor(int potencia)
    {
        this.potencia = potencia;
        litros_de_aceite = 0;
    }

    //getters y setters
    public int GetLitrosDeAceite() => litros_de_aceite;
    public int GetPotencia() => potencia;

    public void SetLitrosDeAceite(int litros) => litros_de_aceite = litros;
    public void SetPotencia(int potencia) => this.potencia = potencia;
}
