using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TecnoFix.Clases;

namespace TecnoFix.Reportes
{
    public class ReporteCargaPorTecnico : IReporte
    {
        public string Titulo => "2. Carga de trabajo por técnico";

        public ResultadoReporte Ejecutar(List<OrdenDetalle> ordenes, List<Estado> estados)
        {
            var datos = ordenes
                .GroupBy(o => string.IsNullOrWhiteSpace(o.Tecnico) ? "Sin asignar" : o.Tecnico)
                .Select(g => new
                {
                    Tecnico = g.Key,
                    TotalAsignadas = g.Count(),
                    Pendientes = g.Count(x => !x.Estado.Equals("Entregado", StringComparison.OrdinalIgnoreCase)),
                    Entregadas = g.Count(x => x.Estado.Equals("Entregado", StringComparison.OrdinalIgnoreCase))
                })
                .OrderByDescending(x => x.TotalAsignadas)
                .ToList();

            return new ResultadoReporte
            {
                Datos = datos,
                Resumen = $"Técnicos con órdenes registradas: {datos.Count}"
            };
        }
    }
}