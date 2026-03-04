// ============================================================
//  Data/DataStore.cs
//  ESTRUCTURAS DE DATOS  →  List<T> y Dictionary<K,V>
// ============================================================
using InventarioApp.Models;

namespace InventarioApp.Data
{
    /// <summary>
    /// Almacén central de datos en memoria.
    /// Usa LIST para ventas (orden cronológico) y
    /// DICTIONARY para productos (acceso O(1) por ID).
    /// Patrón: Singleton (una sola instancia en toda la app).
    /// </summary>
    public class DataStore
    {
        // ── Singleton ─────────────────────────────────────────────────────
        private static DataStore? _instancia;
        public static DataStore Instancia => _instancia ??= new DataStore();

        // ── Estructuras de datos principales ─────────────────────────────
        /// <summary>
        /// Diccionario de productos: Key = ProductoId, Value = Producto
        /// Acceso rápido por ID en O(1).
        /// </summary>
        public Dictionary<int, Producto> Productos { get; private set; } = new();

        /// <summary>
        /// Lista de ventas del día en orden de registro.
        /// </summary>
        public List<Venta> Ventas { get; private set; } = new();

        // ── Contadores auto-incrementales ─────────────────────────────────
        private int _ultimoIdProducto = 0;
        private int _ultimoIdVenta    = 0;

        public int SiguienteIdProducto() => ++_ultimoIdProducto;
        public int SiguienteIdVenta()    => ++_ultimoIdVenta;

        // ── Constructor privado (Singleton) ───────────────────────────────
        private DataStore()
        {
            CargarDatosDemostracion();
        }

        // ── Datos de ejemplo para demostración ───────────────────────────
        private void CargarDatosDemostracion()
        {
            // Productos físicos
            var p1 = new ProductoFisico(
                SiguienteIdProducto(), "Camiseta Estampada", "Camiseta algodón 100%",
                25_000m, 50, "Ropa", 0.3, "TextilesCo", "Estante A-1");

            var p2 = new ProductoFisico(
                SiguienteIdProducto(), "Taza Personalizada", "Taza cerámica 350ml",
                18_000m, 30, "Hogar", 0.4, "CeramicStore", "Estante B-2");

            var p3 = new ProductoFisico(
                SiguienteIdProducto(), "Bolsa de Tela", "Bolsa ecológica reutilizable",
                12_000m, 100, "Accesorios", 0.2, "EcoBags", "Estante A-3");

            var p4 = new ProductoFisico(
                SiguienteIdProducto(), "Agenda 2025", "Agenda de cuero sintético A5",
                35_000m, 15, "Papelería", 0.5, "PaperWorld", "Estante C-1");

            // Producto digital
            var p5 = new ProductoDigital(
                SiguienteIdProducto(), "Curso Emprendimiento", "Video curso 8 horas",
                79_000m, 999, "Cursos", "https://cursos.ejemplo.com/emp01", "MP4", true);

            // Registrar en diccionario
            foreach (var p in new Producto[] { p1, p2, p3, p4, p5 })
                Productos[p.Id] = p;
        }
    }
}