using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Búsqueda inteligente: muestra qué objetos perdidos se parecen a los encontrados.</summary>
    public partial class FormCoincidencias : Form
    {
        private List<Coincidencia> _lista = new List<Coincidencia>();

        public FormCoincidencias()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Buscar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void Buscar()
        {
            _lista = ServicioCoincidencias.Buscar((double)numMinimo.Value);
            grid.Rows.Clear();
            foreach (Coincidencia c in _lista)
            {
                Propietario p = ServicioPropietarios.Buscar(c.Extraviado.IdPropietario);
                int i = grid.Rows.Add(c.Porcentaje.ToString("0") + " %", c.Extraviado.Descripcion,
                    p == null ? "" : p.NombreCompleto(), c.Encontrado.Descripcion,
                    c.Encontrado.Lugar, c.Encontrado.Fecha.ToString("dd/MM/yyyy"));
                DataGridViewCell celda = grid.Rows[i].Cells["colPct"];
                celda.Style.ForeColor = c.Porcentaje >= 75 ? Estilo.Verde : (c.Porcentaje >= 55 ? Estilo.Azul : Estilo.Rojo);
                celda.Style.Font = Estilo.FuenteNegrita;
            }
            lblInfo.Text = _lista.Count == 0
                ? "No hay coincidencias con ese porcentaje. Prueba con un valor más bajo."
                : _lista.Count + " posible(s) coincidencia(s).";
        }

        private void btnPreparar_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) { Estilo.Error("Elige una coincidencia de la lista."); return; }
            Coincidencia c = _lista[grid.CurrentRow.Index];
            try
            {
                ServicioEntregas.Registrar(c.Encontrado.Id, c.Extraviado.IdPropietario, c.Extraviado.Id);
                Estilo.Info("Entrega registrada como pendiente.\nPara terminarla, entra a ENTREGAS y presiona \"Confirmar entrega\".");
                Buscar();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }
    }
}
