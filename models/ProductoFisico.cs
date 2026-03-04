// ============================================================
//  Models/ProductoFisico.cs
//  HERENCIA + POLIMORFISMO
// ============================================================
namespace InventarioApp.Models
{
    /// <summary>
    /// Producto con existencia física (ropa, alimentos, accesorios, etc.).
    /// HERENCIA: extiende Producto y agrega propiedades propias.
    /// POLIMORFISMO: sobreescribe MostrarDetalle().
    /// </summary>
    public class ProductoFisico : Producto
    {
        // ── Propiedades específicas de producto físico ────────────────────
        public double PesoKg      { get; set; }
        public string Proveedor   { get; set; } = string.Empty;
        public string Ubicacion   { get; set; } = string.Empty;  // ej: "Estante B-3"

        // ── Constructor ───────────────────────────────────────────────────
        public ProductoFisico(int id, string nombre, string descripcion,
                              decimal precio, int stock, string categoria,
                              double pesoKg, string proveedor, string ubicacion)
            : base(id, nombre, descripcion, precio, stock, categoria)
        {
            PesoKg    = pesoKg;
            Proveedor = proveedor;
            Ubicacion = ubicacion;
        }

        // ── POLIMORFISMO: implementación concreta de MostrarDetalle ───────
        public override string MostrarDetalle() =>
            $"FÍSICO  | {Nombre}\n" +
            $"   Descripción : {Descripcion}\n" +
            $"   Precio      : ${Precio:F2}\n" +
            $"   Stock       : {Stock} unidades\n" +
            $"   Categoría   : {Categoria}\n" +
            $"   Peso        : {PesoKg} kg\n" +
            $"   Proveedor   : {Proveedor}\n" +
            $"   Ubicación   : {Ubicacion}\n" +
            $"   Estado      : {(Activo ? "Activo" : "Inactivo")}";
    }
}