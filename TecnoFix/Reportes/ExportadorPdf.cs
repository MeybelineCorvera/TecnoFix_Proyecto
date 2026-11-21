using System;
using System.Linq;
using System.Windows.Forms;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace TecnoFix.Reportes
{
    public class ExportadorPdf
    {
        public void ExportarDesdeGrid(DataGridView dgv, string tituloReporte, string resumen, string rutaArchivo)
        {
            Document doc = new Document();
            doc.Info.Title = $"TecnoFix - {tituloReporte}";

            Section seccion = doc.AddSection();
            seccion.PageSetup = doc.DefaultPageSetup.Clone();
            seccion.PageSetup.Orientation = MigraDoc.DocumentObjectModel.Orientation.Landscape;
            seccion.PageSetup.PageFormat = PageFormat.Letter;
            seccion.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            seccion.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);
            seccion.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            seccion.PageSetup.RightMargin = Unit.FromCentimeter(1.5);

            // Título del reporte
            Paragraph pTitulo = seccion.AddParagraph($"TecnoFix - {tituloReporte}");
            pTitulo.Format.Font.Name = "Segoe UI";
            pTitulo.Format.Font.Size = 14;
            pTitulo.Format.Font.Bold = true;
            pTitulo.Format.Font.Color = Color.FromRgb(33, 37, 41);
            pTitulo.Format.SpaceAfter = Unit.FromPoint(4);

            // Fecha de generación
            Paragraph pFecha = seccion.AddParagraph($"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}");
            pFecha.Format.Font.Name = "Segoe UI";
            pFecha.Format.Font.Size = 9;
            pFecha.Format.Font.Color = Colors.Gray;
            pFecha.Format.SpaceAfter = Unit.FromPoint(12);

            // Tabla
            var columnasVisibles = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
            Table tabla = seccion.AddTable();
            tabla.Borders.Width = 0.5;
            tabla.Borders.Color = Color.FromRgb(200, 205, 210);
            tabla.TopPadding = 4;
            tabla.BottomPadding = 4;
            tabla.LeftPadding = 5;
            tabla.RightPadding = 5;

            double anchoTotalCm = 24.9;
            double anchoColumnaCm = anchoTotalCm / columnasVisibles.Count;

            foreach (var col in columnasVisibles)
            {
                Column columnaPdf = tabla.AddColumn(Unit.FromCentimeter(anchoColumnaCm));
                columnaPdf.Format.Alignment = ParagraphAlignment.Left;
            }

            // Fila de encabezados
            Row filaHeader = tabla.AddRow();
            filaHeader.HeadingFormat = true;
            filaHeader.Format.Font.Name = "Segoe UI";
            filaHeader.Format.Font.Size = 9;
            filaHeader.Format.Font.Bold = true;
            filaHeader.Format.Font.Color = Colors.White;
            filaHeader.Shading.Color = Color.FromRgb(45, 62, 80);
            filaHeader.VerticalAlignment = VerticalAlignment.Center;

            for (int i = 0; i < columnasVisibles.Count; i++)
            {
                filaHeader.Cells[i].AddParagraph(columnasVisibles[i].HeaderText);
                filaHeader.Cells[i].Format.Alignment = ParagraphAlignment.Center;
            }

            // Filas de datos
            bool alterna = false;
            foreach (DataGridViewRow filaGrid in dgv.Rows)
            {
                if (filaGrid.IsNewRow) continue;

                Row filaPdf = tabla.AddRow();
                filaPdf.Format.Font.Name = "Segoe UI";
                filaPdf.Format.Font.Size = 9;
                filaPdf.VerticalAlignment = VerticalAlignment.Center;

                if (alterna)
                {
                    filaPdf.Shading.Color = Color.FromRgb(245, 247, 250);
                }

                for (int i = 0; i < columnasVisibles.Count; i++)
                {
                    int colIndex = columnasVisibles[i].Index;
                    string valor = filaGrid.Cells[colIndex].Value?.ToString() ?? "";
                    filaPdf.Cells[i].AddParagraph(valor);
                }

                alterna = !alterna;
            }

            // Resumen al pie
            Paragraph pResumen = seccion.AddParagraph(resumen);
            pResumen.Format.Font.Name = "Segoe UI";
            pResumen.Format.Font.Size = 10;
            pResumen.Format.Font.Bold = true;
            pResumen.Format.SpaceBefore = Unit.FromPoint(12);

            PdfDocumentRenderer renderer = new PdfDocumentRenderer();
            renderer.Document = doc;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(rutaArchivo);
        }
    }
}