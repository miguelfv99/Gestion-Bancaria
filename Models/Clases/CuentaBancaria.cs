using System.Globalization;
using GestionBancaria.Models.Enums;

namespace GestionBancaria.Models.Clases;

public class CuentaBancaria
{
    public required string Titular { get; init; } = string.Empty;

    public required string DniTitular { get; init; } = string.Empty;

    public decimal Saldo {
        get;
        private set {
            if(value < 0) {
                throw new ArgumentException("El saldo no puede ser negativo.");
            }
            field = value;
        }
    }
    
    public EstadoCuenta Estado { get; set; }

    public void IngresarDinero(decimal cantidad) {
        
        ValidarOperacion(cantidad);

        Saldo += cantidad;
    }
    
    public void RetirarDinero(decimal cantidad) {
        
        ValidarOperacion(cantidad);

        if (cantidad > Saldo)
        {

            throw new InvalidOperationException("No puedes retirar más dinero del que ya tienes");
        }

        Saldo -= cantidad;
    }

    private void ValidarOperacion(decimal cantidad)
    {
        if (cantidad <= 0){
            
            throw new ArgumentException("No puedes operar con un saldo de 0 o negativo");
            
        }
        if (Estado == EstadoCuenta.Bloqueada)
        {

            throw new InvalidOperationException ("La cuenta no puede estar bloqueada para retirar o ingresar dinero");
        }
    }
    
    public override string ToString()
    {
        var cultura = CultureInfo.GetCultureInfo("es-ES");
        var saldoFormateado = Saldo.ToString("C2", cultura);
        return $"Titular: {Titular} | DNI: {DniTitular} | Saldo: {saldoFormateado} | Estado: {Estado}";
    }
    
    public override bool Equals(object? obj)
    {
        return obj is CuentaBancaria otraCuenta && string.Equals(DniTitular, otraCuenta.DniTitular, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return DniTitular.ToUpperInvariant().GetHashCode();
    }
}