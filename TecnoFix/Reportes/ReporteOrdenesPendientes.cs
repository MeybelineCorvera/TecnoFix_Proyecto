using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecnoFix.Clases;

namespace TecnoFix.Reportes
{
    public class ReporteOrdenesPendientes : IReporte
    {
        public string Titulo => "3. Órdenes pendientes";

        public ResultadoReporte Ejecutar(List<OrdenDetalle> ordenes, List<Estado> estados)
        {
            var datos = ordenes
                .Where(o => !o.Estado.Equals("Entregado", StringComparison.OrdinalIgnoreCase))
                .Select(o => new
                {
                    Folio = o.Id,
                    Cliente = o.Cliente,
                    Equipo = o.Equipo,
                    Tecnico = o.Tecnico,
                    Estado = o.Estado,
                    FechaIngreso = o.FechaIngreso.ToShortDateString(),
                    DiasTranscurridos = (DateTime.Now.Date - o.FechaIngreso.Date).Days
                })
                .OrderByDescending(x => x.DiasTranscurridos)
                .ToList();

            return new ResultadoReporte
            {
                Datos = datos,
                Resumen = $"Total de órdenes pendientes: {datos.Count}"
            };
        }
    }
}