// ============================================================
//  Models/Producto.cs
//  CLASE ABSTRACTA BASE  →  Abstracción + Encapsulamiento
// ============================================================
namespace InventarioApp.Models
{
    /// <summary>
    /// Clase abstracta que define la estructura común de todo producto.
    /// Aplica ABSTRACCIÓN: define el "qué" sin el "cómo" en MostrarDetalle().
    /// Aplica ENCAPSULAMIENTO: propiedades con get/set controlados.
    /// </summary>
    public abstract class Producto
    {
        // ── Propiedades encapsuladas ──────────────────────────────────────
        public int    Id          { get; set; }
        public string Nombre      { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio     { get; private set; }   // solo se cambia via método
        public int    Stock       { get; private set; }
        public string Categoria   { get; set; } = string.Empty;
        public bool   Activo      { get; set; } = true;

        // ── Constructor ───────────────────────────────────────────────────
        protected Producto(int id, string nombre, string descripcion,
                           decimal precio, int stock, string categoria)
        {
            Id          = id;
            Nombre      = nombre;
            Descripcion = descripcion;
            Categoria   = categoria;
            EstablecerPrecio(precio);
            EstablecerStock(stock);
        }

        // ── Métodos de negocio (encapsulamiento del estado) ───────────────

        /// <summary>Actualiza el precio validando que sea positivo.</summary>
        public void EstablecerPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            Precio = nuevoPrecio;
        }

        /// <summary>Establece el stock inicial o lo reinicia.</summary>
        public void EstablecerStock(int cantidad)
        {
            if (cantidad < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
            Stock = cantidad;
        }

        /// <summary>Descuenta unidades del stock al realizar una venta.</summary>
        public bool DescontarStock(int cantidad)
        {
            if (cantidad <= 0 || cantidad > Stock) return false;
            Stock -= cantidad;
            return true;
        }

        /// <summary>Agrega unidades al stock (reabastecimiento).</summary>
        public void AgregarStock(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");
            Stock += cantidad;
        }

        // ── Método abstracto → POLIMORFISMO ──────────────────────────────
        /// <summary>
        /// Cada subclase implementa su propio detalle.
        /// POLIMORFISMO: el comportamiento cambia según el tipo concreto.
        /// </summary>
        public abstract string MostrarDetalle();

        // ── Override de ToString ──────────────────────────────────────────
        public override string ToString() =>
            $"[{Id}] {Nombre} | ${Precio:F2} | Stock: {Stock} | {Categoria}";
    }
}