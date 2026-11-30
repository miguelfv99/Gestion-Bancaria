## Enunciado

Desarrolla una aplicación de consola de gestión bancaria utilizando Programación Orientada a Objetos en C#. El programa debe modelar una clase `CuentaBancaria` con titular, DNI, saldo y estado (`Operativa` o `Bloqueada`), permitiendo ingresar y retirar dinero bajo reglas de negocio estrictas, mostrar la información de la cuenta localizada al español (`es-ES`), y comparar si dos cuentas pertenecen al mismo titular mediante su DNI.

## Conceptos Clave

* Clase `CuentaBancaria` con encapsulación mediante propiedades `required`, `init` y `private set` (usando respaldo `field` de C# 14)
* Enums: `EstadoCuenta` (`Operativa`, `Bloqueada`) y `OpcionesMenu`
* Tipo `decimal` para manejo financiero con precisión
* Validación de reglas de negocio y lanzamiento de excepciones (`ArgumentException`, `InvalidOperationException`)
* Sobrescritura de `ToString()` con `CultureInfo.GetCultureInfo("es-ES")` para formato moneda en euros (`C2`)
* Sobrescritura de `Equals()` y `GetHashCode()` para igualdad por DNI insensible a mayúsculas (`StringComparison.OrdinalIgnoreCase`)
* Expresiones regulares (`Regex`) para validar la opción del menú (`^[1-7]$`)
* Normalización de entrada numérica (`decimal.TryParse`) aceptando punto o coma decimal
* Manejo controlado de errores en consola mediante bloques `try-catch` diferenciados

## Solución

**Inicialización:**

1. Instanciar tres objetos `CuentaBancaria` de prueba:
   * Cuenta principal (`Operativa`) con ingreso inicial de `1250,75 €`.
   * Cuenta secundaria del mismo titular con DNI en minúscula (`12345678z`) e ingreso inicial de `300,00 €` para comprobar `Equals()`.
   * Cuenta inicializada directamente con estado `EstadoCuenta.Bloqueada` para verificar el bloqueo de operaciones.
2. Configurar `Console.OutputEncoding = Encoding.UTF8` para visualizar correctamente el símbolo `€`.

**Bucle principal del menú:**

1. Mostrar las opciones enumeradas mediante `OpcionesMenu`.
2. Leer la entrada del usuario y validarla con Regex `^[1-7]$`.
3. Ejecutar la acción dentro de un bloque `try-catch`:
   * **MostrarInfo (`1`):** Imprimir los datos de las tres cuentas llamando implícitamente a `ToString()`.
   * **IngresarDinero (`2`):** Leer importe positivo, validar que la cuenta esté operativa y sumar al saldo.
   * **RetirarDinero (`3`):** Leer importe positivo, comprobar que la cuenta esté operativa y que haya saldo suficiente antes de restar.
   * **CambiarEstado (`4`):** Alternar el estado de la cuenta principal entre `Operativa` y `Bloqueada`.
   * **ProbarOperacionBloqueada (`5`):** Intentar un ingreso de `100 €` sobre la cuenta bloqueada para disparar `InvalidOperationException`.
   * **CompararCuentas (`6`):** Evaluar `cuentaPrincipal.Equals(...)` frente a la cuenta secundaria y la bloqueada.
   * **Salir (`7`):** Finalizar el bucle `do-while`.

**Métodos auxiliares y de dominio:**

* `ValidarOperacion` : Método privado en `CuentaBancaria` que centraliza la comprobación de importe mayor que cero y estado `Operativa` antes de ingresar o retirar.
* `PedirCantidad` : Función auxiliar en `Program.cs` que reemplaza `.` por `,` y valida el número con `CultureInfo("es-ES")`.
