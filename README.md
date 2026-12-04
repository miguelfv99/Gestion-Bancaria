## Enunciado

Desarrolla una aplicación de consola de gestión bancaria utilizando Programación Orientada a Objetos en C#. El programa debe modelar una clase `CuentaBancaria` con identificador autonumérico, fecha de apertura inmutable, titular, DNI, saldo y estado (`Operativa` o `Bloqueada`), gestionada por una clase `Banco` mediante arrays e inicializada con una semilla de 8 cuentas. La aplicación debe permitir listar cuentas, ingresar y retirar dinero por ID, ordenar las cuentas por saldo mediante el algoritmo de la burbuja y comparar si dos cuentas son iguales (mismo DNI y mismo saldo), formateando la salida localizada al español (`es-ES`).

## Conceptos Clave

* Clase `CuentaBancaria` con encapsulación mediante propiedades de solo lectura (`Id`, `FechaApertura`), `required`, `init` y `private set`
* Identificador autonumérico mediante contador estático privado (`_contadorId`) y fecha de creación inmutable (`DateTime.Now`)
* Clase `Banco` que gestiona la colección de cuentas mediante arrays (`CuentaBancaria[]`) y delega las reglas de negocio en cada cuenta
* Clase estática `BancoSeeder` para generar el array inicial de 8 cuentas (combinando cuentas operativas, bloqueadas y titulares con varias cuentas)
* Clase utilitaria estática `Formateador` (`Utils`) con `CultureInfo.GetCultureInfo("es-ES")` para formato de moneda (`C2`), fecha (`dd/MM/yyyy HH:mm`) y DNI
* Algoritmo de ordenación de la burbuja (*Bubble Sort*) sobre una copia del array (`Clone()`) para ordenar por saldo sin alterar el orden original
* Sobrescritura de `Equals()` y `GetHashCode()` para comprobar igualdad por DNI (`StringComparison.OrdinalIgnoreCase`) y `Saldo`
* Enums: `EstadoCuenta` (`Operativa`, `Bloqueada`) y `OpcionesMenu`
* Tipo `decimal` para manejo financiero con precisión y lanzamiento de excepciones (`ArgumentException`, `InvalidOperationException`, `KeyNotFoundException`)

## Solución

**Inicialización:**

1. Instanciar el objeto `Banco` cargando el array de 8 cuentas iniciales desde `BancoSeeder.ObtenerCuentasIniciales()`.
2. Asignar automáticamente a cada cuenta su `Id` secuencial (`1` al `8`) y su `FechaApertura` al crearse.
3. Configurar `Console.OutputEncoding = Encoding.UTF8` para visualizar correctamente el símbolo `€`.

**Bucle principal del menú:**

1. Mostrar las opciones enumeradas mediante `OpcionesMenu`.
2. Leer la entrada del usuario y convertirla a entero con `int.TryParse`.
3. Ejecutar la acción seleccionada dentro de un bloque `try-catch` diferenciado:
   * **ListarCuentas (`1`):** Recorrer el array `banco.Cuentas` e imprimir cada cuenta llamando a `ToString()` (delegado en `Formateador.FormatearCuenta`).
   * **IngresarDinero (`2`):** Solicitar ID de cuenta e importe positivo, validar que la cuenta exista y esté operativa, y sumar al saldo.
   * **RetirarDinero (`3`):** Solicitar ID de cuenta e importe positivo, comprobar existencia, estado `Operativa` y saldo suficiente antes de restar.
   * **OrdenarPorSaldo (`4`):** Obtener una copia ordenada de mayor a menor saldo mediante el método de la burbuja (`ObtenerCuentasOrdenadasPorSaldo`) y mostrarla por consola.
   * **CompararCuentas (`5`):** Pedir dos ID y evaluar mediante `Equals()` si ambas cuentas tienen el mismo DNI y el mismo saldo.
   * **Salir (`6`):** Finalizar el bucle `do-while`.

**Métodos auxiliares y utilidades:**

* `Formateador` (`Utils/Formateador.cs`) : Centraliza `FormatearMoneda`, `FormatearFecha`, `FormatearDni` y `FormatearCuenta` con cultura `es-ES`.
* `ValidarOperacion` (`CuentaBancaria.cs`) : Método privado que verifica que el importe sea mayor que cero y la cuenta esté `Operativa`.
* `PedirId` y `PedirCantidad` (`Program.cs`) : Funciones auxiliares de consola para validar enteros positivos y normalizar decimales aceptando punto o coma.
