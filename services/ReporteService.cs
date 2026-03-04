// ============================================================
//  Services/ReporteService.cs
//  CIERRE DIARIO  →  Consolidado + Top 3 + Stock bajo + JSON
// ============================================================
using InventarioApp.Data;
using InventarioApp.Models;

namespace InventarioApp.Services
{
    // ── DTO para el cierre (solo datos, sin lógica) ───────────────────────
    public record ResumenVentaProducto(
        int    ProductoId,
        string Nombre,
        int    UnidadesVendidas,
        decimal TotalGenerado);

    public record CierreDiario(
        DateTime Fecha,
        int      TotalTransacciones,
        decimal  TotalVendidoBruto,
        decimal  TotalDescuentosOtorgados,
        decimal  TotalVendidoNeto,
        List<ResumenVentaProducto> Top3MasVendidos,
        List<string>               ProductosStockBajo,
        int                        UmbralStockBajo,
        Dictionary<string, decimal> VentasPorCategoria);

    /// <summary>
    /// Genera el cierre diario y expone los datos para exportación.
    /// </summary>
    public class ReporteService
    {
        private readonly DataStore        _store  = DataStore.Instancia;
        private readonly VentaService     _vSvc   = new();
        private readonly InventarioService _iSvc  = new();

        // ── 5. GENERAR CIERRE DIARIO ──────────────────────────────────────
        public CierreDiario GenerarCierreDiario(int umbralStock = 5)
        {
            var ventas = _vSvc.ObtenerVentasDeHoy();

            // ── Totales ───────────────────────────────────────────────────
            decimal bruto      = ventas.Sum(v => v.SubTotal);
            decimal descuentos = ventas.Sum(v => v.MontoDescuento);
            decimal neto       = ventas.Sum(v => v.Total);

            // ── TOP 3 productos más vendidos (por unidades) ───────────────
            var top3 = ventas
                .GroupBy(v => v.ProductoId)
                .Select(g => new ResumenVentaProducto(
                    g.Key,
                    g.First().NombreProducto,
                    g.Sum(v => v.Cantidad),
                    g.Sum(v => v.Total)))
                .OrderByDescending(r => r.UnidadesVendidas)
                .Take(3)
                .ToList();

            // ── Productos con stock bajo ──────────────────────────────────
            var stockBajo = _iSvc.ProductosConStockBajo(umbralStock)
                                  .Select(p => $"{p.Nombre} (Stock: {p.Stock})")
                                  .ToList();

            // ── Ventas por categoría ──────────────────────────────────────
            var porCategoria = new Dictionary<string, decimal>();
            foreach (var v in ventas)
            {
                var prod = _iSvc.BuscarPorId(v.ProductoId);
                if (prod == null) continue;
                var cat = prod.Categoria;
                if (!porCategoria.ContainsKey(cat)) porCategoria[cat] = 0m;
                porCategoria[cat] += v.Total;
            }

            return new CierreDiario(
                DateTime.Today,
                ventas.Count,
                bruto,
                descuentos,
                neto,
                top3,
                stockBajo,
                umbralStock,
                porCategoria);
        }

        // ── IMPRIMIR CIERRE EN CONSOLA ────────────────────────────────────
        public void ImprimirCierre(CierreDiario cierre)
        {
            Console.WriteLine();
            Console.WriteLine("║          CIERRE DIARIO - INVENTARIO APP          ║");
            Console.WriteLine($"  Fecha         : {cierre.Fecha:dd/MM/yyyy}");
            Console.WriteLine($"  Transacciones : {cierre.TotalTransacciones}");
            Console.WriteLine($"  Total Bruto   : ${cierre.TotalVendidoBruto:F2}");
            Console.WriteLine($"  Descuentos    : ${cierre.TotalDescuentosOtorgados:F2}");
            Console.WriteLine($"  Total NETO    : ${cierre.TotalVendidoNeto:F2}");

            Console.WriteLine("\n  TOP 3 PRODUCTOS MÁS VENDIDOS:");
            if (cierre.Top3MasVendidos.Count == 0)
            {
                Console.WriteLine("     (Sin ventas registradas hoy)");
            }
            else
            {
                for (int i = 0; i < cierre.Top3MasVendidos.Count; i++)
                {
                    var r = cierre.Top3MasVendidos[i];
                    Console.WriteLine($"     {i + 1}. {r.Nombre} — {r.UnidadesVendidas} uds — ${r.TotalGenerado:F2}");
                }
            }

            Console.WriteLine($"\n  PRODUCTOS CON STOCK BAJO (≤ {cierre.UmbralStockBajo} uds):");
            if (cierre.ProductosStockBajo.Count == 0)
            {
                Console.WriteLine("     Todos los productos tienen stock suficiente.");
            }
            else
            {
                foreach (var p in cierre.ProductosStockBajo)
                    Console.WriteLine($"     • {p}");
            }

            Console.WriteLine("\n VENTAS POR CATEGORÍA:");
            if (cierre.VentasPorCategoria.Count == 0)
            {
                Console.WriteLine("     (Sin ventas)");
            }
            else
            {
                foreach (var kv in cierre.VentasPorCategoria)
                    Console.WriteLine($"     {kv.Key,-20} : ${kv.Value:F2}");
            }

            Console.WriteLine("══════════════════════════════════════════════════");
        }
    }
}