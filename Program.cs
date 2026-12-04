using System.Globalization;
using System.Text;
using GestionBancaria.Enums;
using GestionBancaria.Models.Clases;
using GestionBancaria.Utils;

Console.OutputEncoding = Encoding.UTF8;

var banco = new Banco
{
    Nombre = "Banco DAW",
    Cuentas = BancoSemilla.ObtenerCuentasIniciales()
};

int opcion;

do
{
    Console.WriteLine($"\n=== {banco.Nombre.ToUpper()} ===");
    Console.WriteLine($"{(int)OpcionesMenu.ListarCuentas}. Listar cuentas");
    Console.WriteLine($"{(int)OpcionesMenu.IngresarDinero}. Ingresar dinero");
    Console.WriteLine($"{(int)OpcionesMenu.RetirarDinero}. Retirar dinero");
    Console.WriteLine($"{(int)OpcionesMenu.OrdenarCuentasSaldo}. Ordenar cuentas por saldo");
    Console.WriteLine($"{(int)OpcionesMenu.CompararCuentas}. Compara si las cuentas son iguales (Mismo titular y Saldo)");
    Console.WriteLine($"{(int)OpcionesMenu.Salir}. Salir");
    Console.Write("\nElige una opción: ");

    string inputOpcion = (Console.ReadLine() ?? string.Empty).Trim();
    int.TryParse(inputOpcion, out opcion);
    Console.WriteLine();

    try
    {
        switch ((OpcionesMenu)opcion)
        {
            case OpcionesMenu.ListarCuentas:
                foreach (var cuenta in banco.Cuentas)
                {
                    Console.WriteLine(cuenta);
                }
                break;

            case OpcionesMenu.IngresarDinero:
                int idIngreso = PedirId("Introduce el ID de la cuenta: ");
                decimal ingreso = PedirCantidad("Cantidad a ingresar (€): ");
                banco.Ingresar(idIngreso, ingreso);
                Console.WriteLine($"Ingreso realizado. Nuevo saldo: {Formateador.FormatearMoneda(banco.ObtenerCuenta(idIngreso).Saldo)}");
                break;

            case OpcionesMenu.RetirarDinero:
                int idRetirada = PedirId("Introduce el ID de la cuenta: ");
                decimal retirada = PedirCantidad("Cantidad a retirar (€): ");
                banco.Retirar(idRetirada, retirada);
                Console.WriteLine($"Ingreso realizado. Nuevo saldo: {Formateador.FormatearMoneda(banco.ObtenerCuenta(idRetirada).Saldo)}");                break;
            
            case OpcionesMenu.OrdenarCuentasSaldo:
                Console.WriteLine("--- Cuentas ordenadas por saldo (mayor a menor) ---");
                foreach (var cuenta in banco.OrdenarCuentasPorSaldo(ascendente: false))
                {
                    Console.WriteLine(cuenta);
                }
                break;
            
            case OpcionesMenu.CompararCuentas:
                int id1 = PedirId("Introduce el ID de la primera cuenta: ");
                int id2 = PedirId("Introduce el ID de la segunda cuenta: ");

                bool iguales = banco.SonCuentasIguales(id1, id2);
                Console.WriteLine(iguales
                    ? $"Las cuentas {id1} y {id2} son IGUALES (mismo DNI y mismo saldo)."
                    : $"Las cuentas {id1} y {id2} son DIFERENTES.");
                break;
            
            case OpcionesMenu.Salir:
                Console.WriteLine("Cerrando App...");
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine($"[Cuenta no encontrada]: {ex.Message}");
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

static int PedirId(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine()?.Trim(), out int id) && id > 0)
        {
            return id;
        }
        Console.WriteLine("ID inválido. Introduce un número entero mayor que 0.");
    }
}

static decimal PedirCantidad(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine()?.Trim().Replace(',', '.');

        if (decimal.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cantidad))
        {
            return cantidad;
        }
        Console.WriteLine("Formato inválido. Introduce un número válido (ej. 30,50 o 30.50).");
    }
}

