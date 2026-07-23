using System.Reflection;

class Vendedora
{
    public Vendedora(string aliasVend, string apellidoVend, string nombreVend)
    {
        this.alias = aliasVend;
        this.apellido = apellidoVend;
        this.nombre = nombreVend;
        saldo = 0;
        deudor = false;
    }

    public bool Debe()
    {
        if (saldo < 1000)
        {
            return deuda;
        }
        deuda = true;
        return deuda;
    }


    public int getSaldo()
    {
        return saldo;

    }

    public string getInfoVend()
    {
        return "Alias: " + alias + "\n Apellido: " + apellido + "\n Nombre: " + nombre;
    }
    private string alias;
    private string apellido;
    private string nombre;
    private double saldo;
    private bool deudor;
}