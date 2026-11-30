using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecnoFix.Clases;

namespace TecnoFix.Reportes
{
    public class ReporteTiempoEntrega : IReporte
    {
        public string Titulo => "4. Tiempo de entrega";

        public ResultadoReporte Ejecutar(List<OrdenDetalle> ordenes, List<Estado> estados)
        {
            var datos = ordenes
                .Where(o => o.Estado.Equals("Entregado", StringComparison.OrdinalIgnoreCase) && o.FechaEntrega.HasValue)
                .Select(o => new
                {
                    Folio = o.Id,
                    Cliente = o.Cliente,
                    Tecnico = o.Tecnico,
                    Ingreso = o.FechaIngreso.ToShortDateString(),
                    Entrega = o.FechaEntrega.Value.ToShortDateString(),
                    DiasEntrega = Math.Max(0, (o.FechaEntrega.Value.Date - o.FechaIngreso.Date).Days)
                })
                .ToList();

            double promedio = datos.Any() ? datos.Average(x => x.DiasEntrega) : 0;

            return new ResultadoReporte
            {
                Datos = datos,
                Resumen = $"Órdenes entregadas: {datos.Count} | Tiempo promedio de entrega: {promedio:F1} días"
            };
        }
    }
}