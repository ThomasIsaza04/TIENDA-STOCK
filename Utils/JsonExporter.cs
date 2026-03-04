// ============================================================
//  Utils/JsonExporter.cs
//  EXPORTADOR JSON  →  Valor agregado (requerimiento 6)
// ============================================================
using System.Text.Json;
using System.Text.Json.Serialization;
using InventarioApp.Data;
using InventarioApp.Models;
using InventarioApp.Services;

namespace InventarioApp.Utils
{
    /// <summary>
    /// Exporta el cierre diario acumulando todos los registros
    /// en un único archivo cierre_ejemplo.json.
    /// </summary>
    public class JsonExporter
    {
        // ── Opciones de serialización ─────────────────────────────────────
        private static readonly JsonSerializerOptions _opciones = new()
        {
            WriteIndented          = true,
            PropertyNamingPolicy   = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // ── 6. EXPORTAR CIERRE A JSON ─────────────────────────────────────
        /// <summary>
        /// Acumula todos los cierres exportados en un único archivo cierre_ejemplo.json.
        /// Si el archivo ya existe, lee los cierres anteriores y agrega el nuevo al final.
        /// Nunca se genera un archivo nuevo — todo queda en uno solo.
        /// </summary>
        public string ExportarCierre(CierreDiario cierre, string carpetaReports = "Reports")
        {
            Directory.CreateDirectory(carpetaReports);

            string nombreArchivo = "cierre_ejemplo.json";
            string rutaCompleta  = Path.Combine(carpetaReports, nombreArchivo);

            // ── Construir el nuevo cierre a agregar ───────────────────────
            var nuevoCierre = new
            {
                fechaExportacion   = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                fecha              = cierre.Fecha.ToString("yyyy-MM-dd"),
                totalTransacciones = cierre.TotalTransacciones,
                resumenFinanciero  = new
                {
                    totalBruto      = cierre.TotalVendidoBruto,
                    totalDescuentos = cierre.TotalDescuentosOtorgados,
                    totalNeto       = cierre.TotalVendidoNeto
                },
                top3MasVendidos = cierre.Top3MasVendidos.Select(r => new
                {
                    productoId       = r.ProductoId,
                    nombre           = r.Nombre,
                    unidadesVendidas = r.UnidadesVendidas,
                    totalGenerado    = r.TotalGenerado
                }),
                productosStockBajo = cierre.ProductosStockBajo,
                umbralStockBajo    = cierre.UmbralStockBajo,
                ventasPorCategoria = cierre.VentasPorCategoria
            };

            // ── Leer cierres anteriores si el archivo ya existe ───────────
            var listaCierres = new List<JsonElement>();

            if (File.Exists(rutaCompleta))
            {
                try
                {
                    string contenidoActual = File.ReadAllText(rutaCompleta);
                    var documento = JsonSerializer.Deserialize<JsonElement>(contenidoActual);

                    if (documento.TryGetProperty("cierres", out JsonElement arreglo))
                    {
                        foreach (var elemento in arreglo.EnumerateArray())
                            listaCierres.Add(elemento.Clone());
                    }
                }
                catch
                {
                    listaCierres.Clear();
                }
            }

            // ── Serializar el nuevo cierre como JsonElement y agregarlo ───
            string nuevoJson      = JsonSerializer.Serialize(nuevoCierre, _opciones);
            JsonElement nuevoElem = JsonSerializer.Deserialize<JsonElement>(nuevoJson);
            listaCierres.Add(nuevoElem);

            // ── Construir el objeto final con TODOS los cierres ───────────
            var objetoFinal = new
            {
                metadatos = new
                {
                    ultimaActualizacion   = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    totalCierresGuardados = listaCierres.Count,
                    version               = "1.0",
                    sistema               = "InventarioApp"
                },
                cierres = listaCierres
            };

            string json = JsonSerializer.Serialize(objetoFinal, _opciones);
            File.WriteAllText(rutaCompleta, json);
            return rutaCompleta;
        }

        // ── EXPORTAR INVENTARIO COMPLETO A JSON ───────────────────────────
        /// <summary>
        /// Exporta el estado actual del inventario a inventario.json.
        /// Siempre sobreescribe con el estado más reciente.
        /// </summary>
        public string ExportarInventario(string carpetaReports = "Reports")
        {
            Directory.CreateDirectory(carpetaReports);

            string nombreArchivo = "inventario.json";
            string rutaCompleta  = Path.Combine(carpetaReports, nombreArchivo);

            var store    = DataStore.Instancia;
            var productos = store.Productos.Values.Select(p => new
            {
                id          = p.Id,
                nombre      = p.Nombre,
                descripcion = p.Descripcion,
                precio      = p.Precio,
                stock       = p.Stock,
                categoria   = p.Categoria,
                activo      = p.Activo,
                tipo        = p is ProductoDigital ? "Digital" : "Físico",
                detalleExtra = p is ProductoFisico pf
                    ? (object)new { pf.PesoKg, pf.Proveedor, pf.Ubicacion }
                    : p is ProductoDigital pd
                        ? (object)new { pd.UrlDescarga, pd.FormatoArchivo, pd.StockIlimitado }
                        : null
            });

            var objetoExport = new
            {
                fechaExportacion = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalProductos   = store.Productos.Count,
                productos
            };

            string json = JsonSerializer.Serialize(objetoExport, _opciones);
            File.WriteAllText(rutaCompleta, json);
            return rutaCompleta;
        }
    }
}