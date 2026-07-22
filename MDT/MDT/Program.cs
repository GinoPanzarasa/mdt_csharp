using System.Reflection;

class Vendedora
{
    public Vendedora(string alias, string apellido, string nombre)
    {
        this.alias = aliasVend;
        this.apellido = apellidoVend;
        this.nombre = nombreVend;
        saldo = 0;
        deudor = false;


        public bool debe()
        {
            if (saldo >= 1000)
            {
                deuda = true;
            }
            return deuda;
        }
    }

    string alias;
    string apellido;
    string nombre;
    double saldo;
    bool deudor;
}