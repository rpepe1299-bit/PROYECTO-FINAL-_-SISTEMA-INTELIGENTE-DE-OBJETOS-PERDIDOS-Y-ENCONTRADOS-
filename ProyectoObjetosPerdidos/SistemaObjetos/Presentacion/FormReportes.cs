using System;
using System.ComponentModel;
using System.Windows.Forms;
using SistemaObjetos.Logica;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Resumen general y exportación a CSV (se abre con Excel).</summary>
    public partial class FormReportes : Form
    {
        public FormReportes()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            ResumenGeneral r = ServicioReportes.Resumen();
            lblDatos.Text = "Total de objetos registrados:  " + r.TotalObjetos
                + "\nObjetos perdidos sin resolver:  " + r.Perdidos
                + "\nObjetos encontrados en custodia:  " + r.Encontrados
                + "\nObjetos devueltos a su dueño:  " + r.Entregados
                + "\nPorcentaje de objetos devueltos:  " + r.PorcentajeDevuelto.ToString("0.#") + " %"
                + "\nObjetos con más de " + ServicioReportes.DiasAlerta + " días sin reclamar:  " + r.Alertas;
        }

        private void btnObjetos_Click(object sender, EventArgs e)
        {
            Exportar("objetos", ServicioReportes.ExportarObjetos);
        }

        private void btnEntregas_Click(object sender, EventArgs e)
        {
            Exportar("entregas", ServicioReportes.ExportarEntregas);
        }

        private void Exportar(string nombre, Action<string> exportar)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Guardar reporte de " + nombre;
                dlg.Filter = "Archivo CSV (Excel)|*.csv";
                dlg.FileName = "reporte_" + nombre + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    exportar(dlg.FileName);
                    Estilo.Info("Reporte guardado en:\n" + dlg.FileName);
                }
                catch (System.IO.IOException)
                {
                    Estilo.Error("No se pudo guardar el archivo. Si lo tienes abierto en Excel, ciérralo e inténtalo de nuevo.");
                }
            }
        }
    }
}
