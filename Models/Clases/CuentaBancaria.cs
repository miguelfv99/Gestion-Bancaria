using GestionBancaria.Models.Enums;
using GestionBancaria.Utils;

namespace GestionBancaria.Models.Clases;

public class CuentaBancaria
{
    private static int _contadorId = 1;

    public int Id { get; } = _contadorId++;
    
    public required string Titular { get; init; } = string.Empty;

    public required string DniTitular { get; init; } = string.Empty;
    
    public DateTime FechaApertura { get; } = DateTime.Now;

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
    
    public override string ToString() => Formateador.FormatearCuenta(this);
    
    public override bool Equals(object? obj)
    {
        return obj is CuentaBancaria otraCuenta && otraCuenta.DniTitular == DniTitular && otraCuenta.Saldo == Saldo;
    }

    public override int GetHashCode()
    {
        return DniTitular.ToUpperInvariant().GetHashCode();
    }
}