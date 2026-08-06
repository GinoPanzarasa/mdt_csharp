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
            deudor = true;
        }
        return deudor;
    }


    public double getSaldo()
    {
        return saldo;

    }

    public string setInfoVend(string aliasVend, string apellidoVend, string nombreVend)
    {
        this.alias = aliasVend;
        this.apellido = apellidoVend;
        this.nombre = nombreVend;
        return "Alias: " + alias + "\n Apellido: " + apellido + "\n Nombre: " + nombre;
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