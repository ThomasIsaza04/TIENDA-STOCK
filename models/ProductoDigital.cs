// ============================================================
//  Models/ProductoDigital.cs
//  HERENCIA + POLIMORFISMO
// ============================================================
namespace InventarioApp.Models
{
    /// <summary>
    /// Producto digital: e-books, cursos, licencias de software, etc.
    /// El stock puede ser "ilimitado" (-1) o con licencias contadas.
    /// HERENCIA: extiende Producto con propiedades digitales.
    /// POLIMORFISMO: MostrarDetalle() con comportamiento distinto.
    /// </summary>
    public class ProductoDigital : Producto
    {
        // ── Propiedades específicas ───────────────────────────────────────
        public string UrlDescarga    { get; set; } = string.Empty;
        public string FormatoArchivo { get; set; } = string.Empty;  // PDF, MP4, ZIP…
        public bool   StockIlimitado { get; set; } = true;

        // ── Constructor ───────────────────────────────────────────────────
        public ProductoDigital(int id, string nombre, string descripcion,
                               decimal precio, int stock, string categoria,
                               string urlDescarga, string formatoArchivo,
                               bool stockIlimitado = true)
            : base(id, nombre, descripcion, precio, stock, categoria)
        {
            UrlDescarga    = urlDescarga;
            FormatoArchivo = formatoArchivo;
            StockIlimitado = stockIlimitado;
        }

        /// <summary>
        /// Los digitales con stock ilimitado nunca se agotan.
        /// Sobreescribimos el comportamiento del descuento.
        /// </summary>
        public new bool DescontarStock(int cantidad)
        {
            if (StockIlimitado) return true;   // no descuenta
            return base.DescontarStock(cantidad);
        }

        // ── POLIMORFISMO: implementación concreta de MostrarDetalle ───────
        public override string MostrarDetalle() =>
            $"DIGITAL | {Nombre}\n" +
            $"   Descripción : {Descripcion}\n" +
            $"   Precio      : ${Precio:F2}\n" +
            $"   Stock       : {(StockIlimitado ? "Ilimitado" : Stock.ToString())}\n" +
            $"   Categoría   : {Categoria}\n" +
            $"   Formato     : {FormatoArchivo}\n" +
            $"   Descarga    : {UrlDescarga}\n" +
            $"   Estado      : {(Activo ? "Activo" : "Inactivo")}";
    }
}