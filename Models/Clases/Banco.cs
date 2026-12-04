namespace GestionBancaria.Models.Clases;

public class Banco
{
    public required string Nombre { get; init; }
    public required CuentaBancaria[] Cuentas { get; init; }

    public CuentaBancaria ObtenerCuenta(int id)
    {
        foreach (var cuenta in Cuentas)
        {
            if (cuenta.Id == id)
            {
                return cuenta;
            }
        }

        throw new KeyNotFoundException($"No se encontró ninguna cuenta con el ID {id}.");
    }

    public void Ingresar(int id, decimal cantidad)
    {
        var cuenta = ObtenerCuenta(id);
        cuenta.IngresarDinero(cantidad);
    }

    public void Retirar(int id, decimal cantidad)
    {
        var cuenta = ObtenerCuenta(id);
        cuenta.RetirarDinero(cantidad);
    }
    
    public bool SonCuentasIguales(int idPrimera, int idSegunda)
    {
        var primera = ObtenerCuenta(idPrimera);
        var segunda = ObtenerCuenta(idSegunda);

        return primera.Equals(segunda);
    }
    
    public CuentaBancaria[] OrdenarCuentasPorSaldo(bool ascendente = true)
    {
        var copia = (CuentaBancaria[])Cuentas.Clone();
        var n = copia.Length;

        for (var i = 0; i < n - 1; i++)
        {
            var hayIntercambio = false;

            for (var j = 0; j < n - 1 - i; j++)
            {
                var debeIntercambiar = ascendente
                    ? copia[j].Saldo > copia[j + 1].Saldo
                    : copia[j].Saldo < copia[j + 1].Saldo;

                if (!debeIntercambiar) continue;
                (copia[j], copia[j + 1]) = (copia[j + 1], copia[j]);
                hayIntercambio = true;
            }

            if (!hayIntercambio) break;
        }

        return copia;
    }
}