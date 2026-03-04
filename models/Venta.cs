// ============================================================
//  Models/Venta.cs
//  CLASE DE ENTIDAD  →  Encapsulamiento + Estructuras de datos
// ============================================================
namespace InventarioApp.Models
{
    /// <summary>
    /// Representa una venta registrada en el sistema.
    /// Encapsula todos los datos necesarios para el cierre diario.
    /// </summary>
    public class Venta
    {
        // ── Propiedades ───────────────────────────────────────────────────
        public int       Id              { get; set; }
        public int       ProductoId      { get; set; }
        public string    NombreProducto  { get; set; } = string.Empty;
        public int       Cantidad        { get; set; }
        public decimal   PrecioUnitario  { get; set; }
        public decimal   Descuento       { get; set; }   // porcentaje 0-100
        public DateTime  FechaHora       { get; set; }
        public string    NotasVenta      { get; set; } = string.Empty;

        // ── Propiedad calculada (solo lectura) ────────────────────────────
        public decimal SubTotal      => PrecioUnitario * Cantidad;
        public decimal MontoDescuento => SubTotal * (Descuento / 100m);
        public decimal Total         => SubTotal - MontoDescuento;

        // ── Constructor ───────────────────────────────────────────────────
        public Venta(int id, int productoId, string nombreProducto,
                     int cantidad, decimal precioUnitario,
                     decimal descuento = 0m, string notas = "")
        {
            Id             = id;
            ProductoId     = productoId;
            NombreProducto = nombreProducto;
            Cantidad       = cantidad;
            PrecioUnitario = precioUnitario;
            Descuento      = descuento;
            FechaHora      = DateTime.Now;
            NotasVenta     = notas;
        }

        // ── Representación en consola ─────────────────────────────────────
        public override string ToString() =>
            $"Venta #{Id:D4} | {NombreProducto} x{Cantidad} | " +
            $"Subtotal: ${SubTotal:F2} | Desc: {Descuento}% | Total: ${Total:F2} | " +
            $"{FechaHora:HH:mm:ss}";
    }
}