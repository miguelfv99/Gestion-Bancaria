using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using GestionBancaria.Models.Clases;
using GestionBancaria.Models.Enums;
using GestionBancaria.Enums;

Console.OutputEncoding = Encoding.UTF8;


var cuentaPrincipal = new CuentaBancaria
{
    Titular = "Laura Gómez",
    DniTitular = "12345678Z"
};
cuentaPrincipal.IngresarDinero(1250.75m);

var cuentaSecundaria = new CuentaBancaria
{
    Titular = "Laura Gómez",
    DniTitular = "12345678Z"
};
cuentaSecundaria.IngresarDinero(300m);

var cuentaBloqueada = new CuentaBancaria
{
    Titular = "Carlos Ruiz",
    DniTitular = "87654321X",
    Estado = EstadoCuenta.Bloqueada
};

int opcion;

do
{
    Console.WriteLine("\n=== GESTIÓN BANCARIA ===");
    Console.WriteLine($"{(int)OpcionesMenu.MostrarInfo}. Mostrar info de todas las cuentas");
    Console.WriteLine($"{(int)OpcionesMenu.IngresarDinero}. Ingresar dinero en cuenta principal");
    Console.WriteLine($"{(int)OpcionesMenu.RetirarDinero}. Retirar dinero de cuenta principal");
    Console.WriteLine($"{(int)OpcionesMenu.CambiarEstado}. Cambiar estado de cuenta principal (Operativa / Bloqueada)");
    Console.WriteLine($"{(int)OpcionesMenu.ProbarOperacionBloqueada}. Probar operación en cuenta bloqueada");
    Console.WriteLine($"{(int)OpcionesMenu.CompararCuentas}. Comparar titulares (por DNI)");
    Console.WriteLine($"{(int)OpcionesMenu.Salir}. Salir");
    Console.Write("\nElige una opción: ");

    var inputOpcion = (Console.ReadLine() ?? string.Empty).Trim();

    var patronOpcion = @"^[1-7]$";
    var regexOpcion = new Regex(patronOpcion);

    opcion = 0;
    if (regexOpcion.IsMatch(inputOpcion))
        opcion = int.Parse(inputOpcion);

    try
    {
        switch (opcion)
        {
            case (int)OpcionesMenu.MostrarInfo:
                Console.WriteLine($"[Principal]  {cuentaPrincipal}");
                Console.WriteLine($"[Secundaria] {cuentaSecundaria}");
                Console.WriteLine($"[Bloqueada]  {cuentaBloqueada}");
                break;

            case (int)OpcionesMenu.IngresarDinero:
                decimal ingreso = PedirCantidad("Cantidad a ingresar (€): ");
                cuentaPrincipal.IngresarDinero(ingreso);
                Console.WriteLine($"Ingreso realizado. Nuevo saldo: {cuentaPrincipal.Saldo:C2}");
                break;

            case (int)OpcionesMenu.RetirarDinero:
                decimal retirada = PedirCantidad("Cantidad a retirar (€): ");
                cuentaPrincipal.RetirarDinero(retirada);
                Console.WriteLine($"Retirada realizada. Nuevo saldo: {cuentaPrincipal.Saldo:C2}");
                break;

            case (int)OpcionesMenu.CambiarEstado:
                cuentaPrincipal.Estado = cuentaPrincipal.Estado == EstadoCuenta.Operativa
                    ? EstadoCuenta.Bloqueada
                    : EstadoCuenta.Operativa;
                Console.WriteLine($"Estado actualizado a: {cuentaPrincipal.Estado}");
                break;

            case (int)OpcionesMenu.ProbarOperacionBloqueada:
                Console.WriteLine("Intentando ingresar 100 € en la cuenta bloqueada...");
                cuentaBloqueada.IngresarDinero(100m);
                break;

            case (int)OpcionesMenu.CompararCuentas:
                bool mismaTitular = cuentaPrincipal.Equals(cuentaSecundaria);
                bool mismoCarlos = cuentaPrincipal.Equals(cuentaBloqueada);
                Console.WriteLine($"¿Principal y Secundaria son del mismo titular?: {mismaTitular}");
                Console.WriteLine($"¿Principal y Bloqueada son del mismo titular?: {mismoCarlos}");
                break;

            case (int)OpcionesMenu.Salir:
                Console.WriteLine("Cerrando App...");
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[Error de dato]: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[Operación denegada]: {ex.Message}");
    }
} while (opcion != (int)OpcionesMenu.Salir);

static decimal PedirCantidad(string mensaje)
{
    var culturaEspana = CultureInfo.GetCultureInfo("es-ES");

    while (true)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine()?.Replace('.', ',');

        if (decimal.TryParse(entrada, NumberStyles.Number, culturaEspana, out decimal cantidad))
        {
            return cantidad;
        }
        Console.WriteLine("Formato inválido. Introduce un número válido (ej. 30,50 o 30.50).");
    }
}