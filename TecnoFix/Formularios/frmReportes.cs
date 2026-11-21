using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TecnoFix.Clases;
using TecnoFix.Repositorios;

namespace TecnoFix.Formularios
{
    public partial class frmReportes : Form
    {
        private List<OrdenDetalle> _ordenes = new List<OrdenDetalle>();
        private List<Estado> _estados = new List<Estado>();

        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
            {
                MessageBox.Show("Acceso denegado. Solo los administradores pueden ingresar a los reportes.",
                                "Acceso Restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            cboReporte.Items.Add("1. Órdenes por estado");
            cboReporte.Items.Add("2. Carga de trabajo por técnico");
            cboReporte.Items.Add("3. Órdenes pendientes");
            cboReporte.Items.Add("4. Tiempo de entrega");

            var ordenRepo = new OrdenServicioRepositorio();
            var estadoRepo = new EstadoRepositorio();

            _ordenes = ordenRepo.ObtenerDetalle();
            _estados = estadoRepo.ObtenerTodos();

            if (cboReporte.Items.Count > 0)
            {
                cboReporte.SelectedIndex = 0;
            }
        }

        private void cboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private void GenerarReporte()
        {
            if (_ordenes == null || cboReporte.SelectedIndex == -1) return;

            switch (cboReporte.SelectedIndex)
            {
                case 0:
                    var repEstados = (from est in _estados
                                      join ord in _ordenes on est.Id equals ord.IdEstado into grupo
                                      select new
                                      {
                                          Estado = est.Nombre,
                                          Cantidad = grupo.Count()
                                      }).ToList();

                    dgvReporte.DataSource = repEstados;
                    double promedioPorEstado = repEstados.Any() ? repEstados.Average(x => x.Cantidad) : 0;
                    lblResumen.Text = $"Total de órdenes: {_ordenes.Count} | Promedio por estado: {promedioPorEstado:F1}";
                    break;

                case 1:
                    var repTecnicos = _ordenes
                        .GroupBy(o => string.IsNullOrWhiteSpace(o.Tecnico) ? "Sin asignar" : o.Tecnico)
                        .Select(g => new
                        {
                            Tecnico = g.Key,
                            Total = g.Count(),
                            Pendientes = g.Count(x => x.IdEstado != EstadoOrden.Entregado),
                            Entregadas = g.Count(x => x.IdEstado == EstadoOrden.Entregado)
                        })
                        .OrderByDescending(t => t.Total)
                        .ToList();

                    dgvReporte.DataSource = repTecnicos;
                    double promedioPorTecnico = repTecnicos.Any() ? repTecnicos.Average(t => t.Total) : 0;
                    lblResumen.Text = $"Total técnicos: {repTecnicos.Count} | Promedio de carga: {promedioPorTecnico:F1} órdenes/técnico";
                    break;

                case 2:
                    var repPendientes = _ordenes
                        .Where(o => o.IdEstado != EstadoOrden.Entregado)
                        .Select(o => new
                        {
                            o.Id,
                            o.Cliente,
                            o.Equipo,
                            o.Estado,
                            Tecnico = string.IsNullOrWhiteSpace(o.Tecnico) ? "Sin asignar" : o.Tecnico,
                            FechaIngreso = o.FechaIngreso.ToShortDateString(),
                            DiasTranscurridos = (DateTime.Now.Date - o.FechaIngreso.Date).Days
                        })
                        .OrderByDescending(x => x.DiasTranscurridos)
                        .ToList();

                    dgvReporte.DataSource = repPendientes;
                    double promedioEspera = repPendientes.Any() ? repPendientes.Average(p => p.DiasTranscurridos) : 0;
                    lblResumen.Text = $"Total pendientes: {repPendientes.Count} | Promedio de espera: {promedioEspera:F1} días";
                    break;

                case 3:
                    var repEntregadas = _ordenes
                        .Where(o => o.IdEstado == EstadoOrden.Entregado && o.FechaEntrega.HasValue)
                        .Select(o => new
                        {
                            o.Id,
                            o.Cliente,
                            o.Equipo,
                            Tecnico = string.IsNullOrWhiteSpace(o.Tecnico) ? "Sin asignar" : o.Tecnico,
                            FechaIngreso = o.FechaIngreso.ToShortDateString(),
                            FechaEntrega = o.FechaEntrega.Value.ToShortDateString(),
                            DiasTardados = (o.FechaEntrega.Value.Date - o.FechaIngreso.Date).Days
                        })
                        .ToList();

                    dgvReporte.DataSource = repEntregadas;
                    double promedioEntrega = repEntregadas.Any() ? repEntregadas.Average(e => e.DiasTardados) : 0;
                    lblResumen.Text = $"Total entregadas: {repEntregadas.Count} | Tiempo promedio de entrega: {promedioEntrega:F1} días";
                    break;
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la tabla para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo CSV (*.csv)|*.csv";
                sfd.Title = "Guardar reporte como CSV";
                sfd.FileName = $"Reporte_{cboReporte.SelectedIndex + 1}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        var encabezados = dgvReporte.Columns
                            .Cast<DataGridViewColumn>()
                            .Select(c => $"\"{c.HeaderText}\"");
                        sb.AppendLine(string.Join(",", encabezados));

                        foreach (DataGridViewRow fila in dgvReporte.Rows)
                        {
                            if (!fila.IsNewRow)
                            {
                                var celdas = fila.Cells
                                    .Cast<DataGridViewCell>()
                                    .Select(c => $"\"{(c.Value?.ToString() ?? "").Replace("\"", "\"\"")}\"");
                                sb.AppendLine(string.Join(",", celdas));
                            }
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                        MessageBox.Show("Reporte exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ocurrió un error al guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}