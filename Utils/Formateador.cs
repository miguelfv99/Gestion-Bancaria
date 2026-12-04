using System.Globalization;
using GestionBancaria.Models.Clases;

namespace GestionBancaria.Utils;

public static class Formateador
{
    private static readonly CultureInfo CulturaEspana = CultureInfo.GetCultureInfo("es-ES");

    public static string FormatearMoneda(decimal cantidad)
    {
        return cantidad.ToString("C2", CulturaEspana);
    }

    private static string FormatearFecha(DateTime fecha)
    {
        return fecha.ToString("dd/MM/yyyy HH:mm", CulturaEspana);
    }

    private static string FormatearDni(string dni)
    {
        string limpio = dni.Trim().ToUpperInvariant();
        return limpio.Length == 9
            ? $"{limpio[..8]}-{limpio[8]}"
            : limpio;
    }

    public static string FormatearCuenta(CuentaBancaria cuenta)
    {
        return $"[ID: {cuenta.Id}] Titular: {cuenta.Titular} | DNI: {FormatearDni(cuenta.DniTitular)} | Saldo: {FormatearMoneda(cuenta.Saldo)} | Estado: {cuenta.Estado} | Apertura: {FormatearFecha(cuenta.FechaApertura)}";
    }
}