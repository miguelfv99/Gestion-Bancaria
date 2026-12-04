using GestionBancaria.Models.Enums;
namespace GestionBancaria.Models.Clases;

public static class BancoSemilla
{
    public static CuentaBancaria[] ObtenerCuentasIniciales()
    {
        CuentaBancaria[] cuentas =
        [
            new() { Titular = "Marta Díaz",      DniTitular = "12345678Z" }, 
            new() { Titular = "Marta Díaz",      DniTitular = "12345678Z" }, 
            new() { Titular = "Carlos Ruiz",     DniTitular = "87654321X", Estado = EstadoCuenta.Bloqueada }, 
            new() { Titular = "Íker Jiménez",    DniTitular = "11223344A" }, 
            new() { Titular = "Javier Morales",  DniTitular = "55667788B" }, 
            new() { Titular = "Cristobal Soria", DniTitular = "99887766C", Estado = EstadoCuenta.Bloqueada }, 
            new() { Titular = "Paco González",   DniTitular = "44332211D" },
            new() { Titular = "John Romero",    DniTitular =  "45941832E"}
        ];

        cuentas[0].IngresarDinero(1250.75m);
        cuentas[1].IngresarDinero(1250.75m);
        cuentas[3].IngresarDinero(4890.20m);
        cuentas[4].IngresarDinero(150.00m);
        cuentas[6].IngresarDinero(920.50m);
        cuentas[7].IngresarDinero(3333.55m);

        return cuentas;
    }
}