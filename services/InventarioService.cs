// ============================================================
//  Services/InventarioService.cs
//  SERVICIO DE INVENTARIO  →  Encapsulamiento + Lógica de negocio
// ============================================================
using InventarioApp.Data;
using InventarioApp.Models;

namespace InventarioApp.Services
{
    /// <summary>
    /// Gestiona todas las operaciones sobre productos:
    /// crear, consultar, actualizar stock y precio.
    /// Encapsula el acceso al DataStore.
    /// </summary>
    public class InventarioService
    {
        // ── Dependencia al almacén ────────────────────────────────────────
        private readonly DataStore _store = DataStore.Instancia;

        // ── 1. REGISTRAR PRODUCTO ─────────────────────────────────────────
        /// <summary>
        /// Agrega un producto físico al inventario.
        /// Valida nombre y precio antes de persistir.
        /// </summary>
        public Producto RegistrarProductoFisico(
            string nombre, string descripcion, decimal precio,
            int stock, string categoria, double pesoKg,
            string proveedor, string ubicacion)
        {
            ValidarNombreUnico(nombre);
            int id = _store.SiguienteIdProducto();
            var prod = new ProductoFisico(id, nombre, descripcion,
                                          precio, stock, categoria,
                                          pesoKg, proveedor, ubicacion);
            _store.Productos[id] = prod;
            return prod;
        }

        /// <summary>Agrega un producto digital al inventario.</summary>
        public Producto RegistrarProductoDigital(
            string nombre, string descripcion, decimal precio,
            int stock, string categoria, string urlDescarga,
            string formato, bool stockIlimitado)
        {
            ValidarNombreUnico(nombre);
            int id = _store.SiguienteIdProducto();
            var prod = new ProductoDigital(id, nombre, descripcion,
                                           precio, stock, categoria,
                                           urlDescarga, formato, stockIlimitado);
            _store.Productos[id] = prod;
            return prod;
        }

        // ── 2. CONSULTAR POR ID ───────────────────────────────────────────
        /// <summary>
        /// Busca un producto por su ID.
        /// Retorna null si no existe.
        /// </summary>
        public Producto? BuscarPorId(int id)
        {
            _store.Productos.TryGetValue(id, out var prod);
            return prod;
        }

        // ── 2. CONSULTAR POR NOMBRE ───────────────────────────────────────
        /// <summary>
        /// Busca productos cuyo nombre contiene el texto dado.
        /// Búsqueda insensible a mayúsculas/minúsculas.
        /// </summary>
        public List<Producto> BuscarPorNombre(string texto)
        {
            var termino = texto.ToLower();
            return _store.Productos.Values
                         .Where(p => p.Nombre.ToLower().Contains(termino) && p.Activo)
                         .ToList();
        }

        // ── LISTAR TODOS ──────────────────────────────────────────────────
        public List<Producto> ListarTodos() =>
            _store.Productos.Values.Where(p => p.Activo).ToList();

        // ── ACTUALIZAR PRECIO ─────────────────────────────────────────────
        public bool ActualizarPrecio(int id, decimal nuevoPrecio)
        {
            var prod = BuscarPorId(id);
            if (prod == null) return false;
            prod.EstablecerPrecio(nuevoPrecio);
            return true;
        }

        // ── REABASTECER STOCK ─────────────────────────────────────────────
        public bool ReabastecerStock(int id, int cantidad)
        {
            var prod = BuscarPorId(id);
            if (prod == null) return false;
            prod.AgregarStock(cantidad);
            return true;
        }

        // ── DESACTIVAR PRODUCTO ───────────────────────────────────────────
        public bool DesactivarProducto(int id)
        {
            var prod = BuscarPorId(id);
            if (prod == null) return false;
            prod.Activo = false;
            return true;
        }

        // ── STOCK BAJO ────────────────────────────────────────────────────
        /// <summary>
        /// Retorna productos cuyo stock es menor o igual al umbral.
        /// Umbral configurable (por defecto: 5 unidades).
        /// </summary>
        public List<Producto> ProductosConStockBajo(int umbral = 5) =>
            _store.Productos.Values
                  .Where(p => p.Activo && p.Stock <= umbral)
                  .OrderBy(p => p.Stock)
                  .ToList();

        // ── Validación privada ────────────────────────────────────────────
        private void ValidarNombreUnico(string nombre)
        {
            bool existe = _store.Productos.Values
                                .Any(p => p.Nombre.ToLower() == nombre.ToLower() && p.Activo);
            if (existe)
                throw new InvalidOperationException($"Ya existe un producto activo con el nombre '{nombre}'.");
        }
    }
}