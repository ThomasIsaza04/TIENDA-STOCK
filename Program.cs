using InventarioApp.Data;
using InventarioApp.Models;
using InventarioApp.Services;
using InventarioApp.Utils;

// ── Instancias de servicios ───────────────────────────────────────────────
InventarioService inventarioSvc = new();
VentaService      ventaSvc      = new();
ReporteService    reporteSvc    = new();
JsonExporter      exporter      = new();

// ── Variables globales de configuración ──────────────────────────────────
int    umbralStockBajo = 5;       // configurable por el usuario
bool   appActiva       = true;    // controla el bucle principal

// ── Inicialización ────────────────────────────────────────────────────────
Console.OutputEncoding = System.Text.Encoding.UTF8;
MostrarBienvenida();

// ════════════════════════════════════════════════════════════════════════════
//  BUCLE PRINCIPAL  →  Estructura cíclica (while)
// ════════════════════════════════════════════════════════════════════════════
while (appActiva)
{
    MostrarMenuPrincipal();

    // Estructura de decisión: switch sobre la opción elegida
    string opcion = Console.ReadLine()?.Trim() ?? "";

    switch (opcion)
    {
        case "1": MenuGestionInventario(); break;
        case "2": MenuRegistrarVenta();    break;
        case "3": MenuConsultarProducto(); break;
        case "4": MenuVerVentas();         break;
        case "5": MenuCierreDiario();      break;
        case "6": MenuConfiguracion();     break;
        case "0":
            appActiva = false;
            Console.WriteLine("\n ¡Hasta pronto! Cerrando sistema...\n");
            break;
        default:
            MostrarError("Opción no válida. Por favor elige entre 0 y 6.");
            break;
    }
}

// ════════════════════════════════════════════════════════════════════════════
//  MENÚS — Métodos locales (programación estructurada)
// ════════════════════════════════════════════════════════════════════════════

// ── Menú 1: Gestión de inventario ────────────────────────────────────────
void MenuGestionInventario()
{
    bool continuar = true;
    while (continuar)
    {
        Console.Clear();
        Console.WriteLine("║       GESTIÓN DE INVENTARIO          ║");
        Console.WriteLine("  1. Ver todos los productos");
        Console.WriteLine("  2. Registrar producto físico");
        Console.WriteLine("  3. Registrar producto digital");
        Console.WriteLine("  4. Actualizar precio");
        Console.WriteLine("  5. Reabastecer stock");
        Console.WriteLine("  6. Desactivar producto");
        Console.WriteLine("  7. Exportar inventario a JSON");
        Console.WriteLine("  0. Volver al menú principal");
        Console.Write("\n  Opción: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": ListarProductos();           break;
            case "2": RegistrarProductoFisico();   break;
            case "3": RegistrarProductoDigital();  break;
            case "4": ActualizarPrecio();          break;
            case "5": ReabastecerStock();          break;
            case "6": DesactivarProducto();        break;
            case "7":
                string ruta = exporter.ExportarInventario("Reports");
                MostrarExito($"Inventario exportado: {ruta}");
                Pausa();
                break;
            case "0": continuar = false;           break;
            default: MostrarError("Opción inválida."); break;
        }
    }
}

// ── Listar productos ──────────────────────────────────────────────────────
void ListarProductos()
{
    Console.Clear();
    Console.WriteLine("  LISTA DE PRODUCTOS ACTIVOS\n");
    var productos = inventarioSvc.ListarTodos();

    if (productos.Count == 0)
    {
        Console.WriteLine("  (No hay productos registrados.)");
    }
    else
    {
        // Estructura cíclica: foreach
        foreach (var p in productos)
            Console.WriteLine($"  {p}");
    }

    Console.WriteLine($"\n  Total: {productos.Count} producto(s).");
    Pausa();
}

// ── Registrar producto físico ─────────────────────────────────────────────
void RegistrarProductoFisico()
{
    Console.Clear();
    Console.WriteLine("  REGISTRAR PRODUCTO FÍSICO\n");

    try
    {
        string nombre      = LeerTexto("Nombre del producto");
        string descripcion = LeerTexto("Descripción");
        decimal precio     = LeerDecimal("Precio");
        int stock          = LeerEntero("Stock inicial");
        string categoria   = LeerTexto("Categoría");
        double peso        = LeerDouble("Peso en kg");
        string proveedor   = LeerTexto("Proveedor");
        string ubicacion   = LeerTexto("Ubicación en tienda");

        var prod = inventarioSvc.RegistrarProductoFisico(
            nombre, descripcion, precio, stock, categoria,
            peso, proveedor, ubicacion);

        MostrarExito($"Producto registrado con ID: {prod.Id}");
        Console.WriteLine("\n" + prod.MostrarDetalle());  // POLIMORFISMO en acción
    }
    catch (Exception ex)
    {
        MostrarError(ex.Message);
    }
    Pausa();
}

// ── Registrar producto digital ────────────────────────────────────────────
void RegistrarProductoDigital()
{
    Console.Clear();
    Console.WriteLine("REGISTRAR PRODUCTO DIGITAL\n");

    try
    {
        string nombre      = LeerTexto("Nombre del producto");
        string descripcion = LeerTexto("Descripción");
        decimal precio     = LeerDecimal("Precio");
        string categoria   = LeerTexto("Categoría");
        string url         = LeerTexto("URL de descarga");
        string formato     = LeerTexto("Formato (PDF, MP4, ZIP…)");

        Console.Write("  ¿Stock ilimitado? (s/n): ");
        bool ilimitado = (Console.ReadLine()?.Trim().ToLower() == "s");
        int stock = 0;
        if (!ilimitado) stock = LeerEntero("Stock de licencias");

        var prod = inventarioSvc.RegistrarProductoDigital(
            nombre, descripcion, precio, stock, categoria,
            url, formato, ilimitado);

        MostrarExito($"Producto digital registrado con ID: {prod.Id}");
        Console.WriteLine("\n" + prod.MostrarDetalle());
    }
    catch (Exception ex)
    {
        MostrarError(ex.Message);
    }
    Pausa();
}

// ── Actualizar precio ─────────────────────────────────────────────────────
void ActualizarPrecio()
{
    Console.Clear();
    Console.WriteLine("ACTUALIZAR PRECIO\n");
    int id          = LeerEntero("ID del producto");
    decimal precio  = LeerDecimal("Nuevo precio");

    bool ok = inventarioSvc.ActualizarPrecio(id, precio);
    if (ok) MostrarExito("Precio actualizado correctamente.");
    else    MostrarError("Producto no encontrado.");
    Pausa();
}

// ── Reabastecer stock ─────────────────────────────────────────────────────
void ReabastecerStock()
{
    Console.Clear();
    Console.WriteLine("REABASTECER STOCK\n");
    int id       = LeerEntero("ID del producto");
    int cantidad = LeerEntero("Cantidad a agregar");

    bool ok = inventarioSvc.ReabastecerStock(id, cantidad);
    if (ok) MostrarExito("Stock actualizado correctamente.");
    else    MostrarError("Producto no encontrado.");
    Pausa();
}

// ── Desactivar producto ───────────────────────────────────────────────────
void DesactivarProducto()
{
    Console.Clear();
    Console.WriteLine("DESACTIVAR PRODUCTO\n");
    int id = LeerEntero("ID del producto a desactivar");
    Console.Write("  ¿Confirmas la desactivación? (s/n): ");
    if (Console.ReadLine()?.Trim().ToLower() == "s")
    {
        bool ok = inventarioSvc.DesactivarProducto(id);
        if (ok) MostrarExito("Producto desactivado.");
        else    MostrarError("Producto no encontrado.");
    }
    Pausa();
}

// ── Menú 2: Registrar venta ───────────────────────────────────────────────
void MenuRegistrarVenta()
{
    Console.Clear();
    Console.WriteLine("REGISTRAR VENTA\n");

    // Mostrar productos disponibles
    var prods = inventarioSvc.ListarTodos();
    Console.WriteLine("  Productos disponibles:");
    foreach (var p in prods)
        Console.WriteLine($"  {p}");

    Console.WriteLine();

    try
    {
        int     prodId    = LeerEntero("ID del producto");
        int     cantidad  = LeerEntero("Cantidad");
        decimal descuento = LeerDecimal("Descuento % (0 si no aplica)");
        string  notas     = LeerTexto("Notas (Enter para omitir)", opcional: true);

        var venta = ventaSvc.RegistrarVenta(prodId, cantidad, descuento, notas);

        MostrarExito("✅ Venta registrada exitosamente.");
        Console.WriteLine($"\n  {venta}");

        // Alerta si stock quedó bajo
        var prodActualizado = inventarioSvc.BuscarPorId(prodId);
        if (prodActualizado != null && prodActualizado.Stock <= umbralStockBajo)
            MostrarAdvertencia($"Stock bajo para '{prodActualizado.Nombre}': {prodActualizado.Stock} uds.");
    }
    catch (Exception ex)
    {
        MostrarError(ex.Message);
    }
    Pausa();
}

// ── Menú 3: Consultar producto ────────────────────────────────────────────
void MenuConsultarProducto()
{
    Console.Clear();
    Console.WriteLine(" CONSULTAR PRODUCTO\n");
    Console.WriteLine("  1. Buscar por ID");
    Console.WriteLine("  2. Buscar por nombre");
    Console.Write("\n  Opción: ");

    string op = Console.ReadLine()?.Trim() ?? "";

    // Estructura de decisión: if/else
    if (op == "1")
    {
        int id       = LeerEntero("ID del producto");
        var producto = inventarioSvc.BuscarPorId(id);

        if (producto != null)
        {
            Console.WriteLine();
            Console.WriteLine(producto.MostrarDetalle());  // POLIMORFISMO
        }
        else
        {
            MostrarError("Producto no encontrado.");
        }
    }
    else if (op == "2")
    {
        string texto = LeerTexto("Texto a buscar");
        var resultados = inventarioSvc.BuscarPorNombre(texto);

        if (resultados.Count == 0)
        {
            MostrarError("No se encontraron productos con ese nombre.");
        }
        else
        {
            Console.WriteLine($"\n  Se encontraron {resultados.Count} resultado(s):\n");
            foreach (var p in resultados)
            {
                Console.WriteLine(p.MostrarDetalle());   // POLIMORFISMO
            }
        }
    }
    else
    {
        MostrarError("Opción inválida.");
    }
    Pausa();
}

// ── Menú 4: Ver ventas ────────────────────────────────────────────────────
void MenuVerVentas()
{
    Console.Clear();
    Console.WriteLine(" VENTAS REGISTRADAS\n");
    var ventas = ventaSvc.ObtenerVentasDeHoy();

    if (ventas.Count == 0)
    {
        Console.WriteLine("  No hay ventas registradas hoy.");
    }
    else
    {
        // Estructura cíclica: for
        for (int i = 0; i < ventas.Count; i++)
            Console.WriteLine($"  {ventas[i]}");

        Console.WriteLine($"\n  TOTAL DEL DÍA: ${ventaSvc.CalcularTotalVendido():F2}");
    }
    Pausa();
}

// ── Menú 5: Cierre diario ─────────────────────────────────────────────────
void MenuCierreDiario()
{
    Console.Clear();
    var cierre = reporteSvc.GenerarCierreDiario(umbralStockBajo);
    reporteSvc.ImprimirCierre(cierre);

    Console.Write("\n  ¿Exportar cierre a JSON? (s/n): ");
    if (Console.ReadLine()?.Trim().ToLower() == "s")
    {
        string ruta = exporter.ExportarCierre(cierre, "Reports");
        MostrarExito($"Cierre exportado en: {ruta}");
    }
    Pausa();
}

// ── Menú 6: Configuración ─────────────────────────────────────────────────
void MenuConfiguracion()
{
    Console.Clear();
    Console.WriteLine("  CONFIGURACIÓN\n");
    Console.WriteLine($"  Umbral stock bajo actual: {umbralStockBajo} unidades");
    int nuevo = LeerEntero("Nuevo umbral de stock bajo");
    umbralStockBajo = nuevo;
    MostrarExito($"Umbral actualizado a {umbralStockBajo} unidades.");
    Pausa();
}

// ════════════════════════════════════════════════════════════════════════════
//  MÉTODOS AUXILIARES  →  Programación estructurada reutilizable
// ════════════════════════════════════════════════════════════════════════════

void MostrarBienvenida()
{
    Console.Clear();
    Console.WriteLine("║        GESTOR DE INVENTARIO - EMPRENDIMIENTO     ║");
    Console.WriteLine("║                  Versión 1.0                     ║");
    Console.WriteLine($"  Bienvenido. Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"  Umbral stock bajo configurado: {umbralStockBajo} uds.\n");
    Pausa();
}

void MostrarMenuPrincipal()
{
    Console.Clear();
    Console.WriteLine("║              MENÚ PRINCIPAL                      ║");
    Console.WriteLine("  1. Gestión de Inventario");
    Console.WriteLine("  2. Registrar Venta");
    Console.WriteLine("  3. Consultar Producto");
    Console.WriteLine("  4. Ver Ventas del Día");
    Console.WriteLine("  5. Generar Cierre Diario");
    Console.WriteLine("  6. Configuración");
    Console.WriteLine("  0. Salir");
    Console.Write("\n  Elige una opción: ");
}

// ── Leer entradas con validación ──────────────────────────────────────────
string LeerTexto(string etiqueta, bool opcional = false)
{
    string valor;
    do
    {
        Console.Write($"  {etiqueta}: ");
        valor = Console.ReadLine()?.Trim() ?? "";
        if (opcional) return valor;
        if (string.IsNullOrEmpty(valor))
            MostrarError("Este campo es obligatorio.");
    } while (string.IsNullOrEmpty(valor));
    return valor;
}

decimal LeerDecimal(string etiqueta)
{
    decimal valor;
    while (true)
    {
        Console.Write($"  {etiqueta}: ");
        if (decimal.TryParse(Console.ReadLine()?.Trim(), out valor) && valor >= 0)
            return valor;
        MostrarError("Ingresa un número decimal válido y no negativo.");
    }
}

int LeerEntero(string etiqueta)
{
    int valor;
    while (true)
    {
        Console.Write($"  {etiqueta}: ");
        if (int.TryParse(Console.ReadLine()?.Trim(), out valor) && valor >= 0)
            return valor;
        MostrarError("Ingresa un número entero válido y no negativo.");
    }
}

double LeerDouble(string etiqueta)
{
    double valor;
    while (true)
    {
        Console.Write($"  {etiqueta}: ");
        if (double.TryParse(Console.ReadLine()?.Trim(), out valor) && valor >= 0)
            return valor;
        MostrarError("Ingresa un número decimal válido.");
    }
}

// ── Mensajes de consola con color ─────────────────────────────────────────
void MostrarExito(string msg)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  ✔ {msg}");
    Console.ResetColor();
}

void MostrarError(string msg)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n  ❌ {msg}");
    Console.ResetColor();
}

void MostrarAdvertencia(string msg)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"  {msg}");
    Console.ResetColor();
}

void Pausa()
{
    Console.Write("\n  Presiona Enter para continuar...");
    Console.ReadLine();
}