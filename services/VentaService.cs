// ============================================================
//  Services/VentaService.cs
//  SERVICIO DE VENTAS  →  Lógica de venta + actualización de stock
// ============================================================
using InventarioApp.Data;
using InventarioApp.Models;

namespace InventarioApp.Services
{
    /// <summary>
    /// Gestiona el registro de ventas y aplica el descuento de stock
    /// de forma automática al confirmar cada venta.
    /// </summary>
    public class VentaService
    {
        private readonly DataStore        _store    = DataStore.Instancia;
        private readonly InventarioService _invSvc  = new();

        // ── 3. REGISTRAR VENTA ────────────────────────────────────────────
        /// <summary>
        /// Registra una nueva venta:
        /// 1. Valida existencia del producto.
        /// 2. Valida stock disponible.
        /// 3. Descuenta el stock (ACTUALIZACIÓN AUTOMÁTICA).
        /// 4. Persiste la venta en la lista.
        /// </summary>
        /// <param name="productoId">ID del producto a vender.</param>
        /// <param name="cantidad">Cantidad de unidades vendidas.</param>
        /// <param name="descuentoPct">Descuento en porcentaje (0-100).</param>
        /// <param name="notas">Observaciones opcionales.</param>
        /// <returns>La venta registrada, o lanza excepción si falla.</returns>
        public Venta RegistrarVenta(int productoId, int cantidad,
                                    decimal descuentoPct = 0m, string notas = "")
        {
            // ── Validaciones ──────────────────────────────────────────────
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");

            if (descuentoPct < 0 || descuentoPct > 100)
                throw new ArgumentException("El descuento debe estar entre 0 y 100.");

            var producto = _invSvc.BuscarPorId(productoId)
                ?? throw new KeyNotFoundException($"Producto ID {productoId} no encontrado.");

            if (!producto.Activo)
                throw new InvalidOperationException("El producto está inactivo.");

            // ── Validación de stock (polimorfismo: digital puede ser ilimitado) ──
            if (producto is ProductoDigital digital && digital.StockIlimitado)
            {
                // stock ilimitado, no descontamos
            }
            else if (producto.Stock < cantidad)
            {
                throw new InvalidOperationException(
                    $"Stock insuficiente. Disponible: {producto.Stock}, Solicitado: {cantidad}.");
            }

            // ── 4. ACTUALIZACIÓN AUTOMÁTICA DE STOCK ─────────────────────
            if (!(producto is ProductoDigital dig2 && dig2.StockIlimitado))
                producto.DescontarStock(cantidad);

            // ── Crear y registrar la venta ────────────────────────────────
            int idVenta = _store.SiguienteIdVenta();
            var venta   = new Venta(idVenta, productoId, producto.Nombre,
                                    cantidad, producto.Precio, descuentoPct, notas);
            _store.Ventas.Add(venta);

            return venta;
        }

        // ── LISTAR VENTAS DEL DÍA ─────────────────────────────────────────
        public List<Venta> ObtenerVentasDeHoy()
        {
            var hoy = DateTime.Today;
            return _store.Ventas
                         .Where(v => v.FechaHora.Date == hoy)
                         .OrderBy(v => v.FechaHora)
                         .ToList();
        }

        // ── LISTAR TODAS LAS VENTAS ───────────────────────────────────────
        public List<Venta> ObtenerTodasLasVentas() =>
            _store.Ventas.OrderBy(v => v.FechaHora).ToList();

        // ── TOTAL VENDIDO ─────────────────────────────────────────────────
        public decimal CalcularTotalVendido() =>
            _store.Ventas.Sum(v => v.Total);
    }
}