using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TecnoFix.Clases;
using TecnoFix.Repositorios;
using TecnoFix.Reportes;

namespace TecnoFix.Formularios
{
    public partial class frmReportes : Form
    {
        private List<OrdenDetalle> _ordenes;
        private List<Estado> _estados;
        private List<IReporte> _reportes;
        private ExportadorPdf _exportadorPdf;

        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {
            if (!Sesion.VeTodo)
            {
                MessageBox.Show("Acceso denegado. Solo el administrador y el tecnico jefe pueden ver los reportes.",
                    "TecnoFix", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            try
            {
                var ordenRepo = new OrdenServicioRepositorio();
                var estadoRepo = new EstadoRepositorio();

                _ordenes = ordenRepo.ObtenerDetalle();
                _estados = estadoRepo.ObtenerTodos();
                _exportadorPdf = new ExportadorPdf();

                _reportes = new List<IReporte>
                {
                    new ReporteOrdenesPorEstado(),
                    new ReporteCargaPorTecnico(),
                    new ReporteOrdenesPendientes(),
                    new ReporteTiempoEntrega()
                };

                cboReporte.Items.Clear();
                foreach (var reporte in _reportes)
                {
                    cboReporte.Items.Add(reporte.Titulo);
                }

                cboReporte.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos de reportes: " + ex.Message,
                    "TecnoFix", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_reportes == null || cboReporte.SelectedIndex < 0) return;

            IReporte reporteSeleccionado = _reportes[cboReporte.SelectedIndex];
            ResultadoReporte resultado = reporteSeleccionado.Ejecutar(_ordenes, _estados);

            dgvReporte.DataSource = resultado.Datos;
            lblResumen.Text = resultado.Resumen;
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay registros disponibles para exportar en este reporte.",
                    "TecnoFix", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            IReporte reporteActual = _reportes[cboReporte.SelectedIndex];
            // Limpia el título para sugerir un nombre de archivo válido (ej. "Ordenes_por_estado")
            string nombreLimpio = reporteActual.Titulo
                .Substring(reporteActual.Titulo.IndexOf('.') + 1)
                .Trim()
                .Replace(" ", "_");

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf";
                sfd.Title = "Guardar reporte en PDF";
                sfd.FileName = $"TecnoFix_{nombreLimpio}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _exportadorPdf.ExportarDesdeGrid(dgvReporte, reporteActual.Titulo, lblResumen.Text, sfd.FileName);

                        MessageBox.Show("El reporte se exportó a PDF correctamente.",
                            "TecnoFix", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ocurrió un error al generar el PDF: " + ex.Message,
                            "TecnoFix", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}