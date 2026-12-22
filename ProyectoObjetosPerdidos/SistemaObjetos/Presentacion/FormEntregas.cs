using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using SistemaObjetos.Datos;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Registrar, confirmar y consultar entregas de objetos a sus propietarios.</summary>
    public partial class FormEntregas : Form
    {
        public FormEntregas()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            CargarCombos();
            ActualizarLista();
        }

        private void CargarCombos()
        {
            cmbObjeto.Items.Clear();
            foreach (ObjetoEncontrado o in DatosSistema.Actual.Encontrados.Where(x => x.Estado != EstadoObjeto.Entregado)
                .Where(x => !DatosSistema.Actual.Entregas.Any(e => e.IdObjeto == x.Id && !e.Confirmada)))
                cmbObjeto.Items.Add(o);
            cmbProp.Items.Clear();
            foreach (Propietario p in ServicioPropietarios.Listar("")) cmbProp.Items.Add(p);
        }

        private void ActualizarLista()
        {
            grid.Rows.Clear();
            foreach (Entrega e in ServicioEntregas.Listar())
            {
                ObjetoEncontrado f = DatosSistema.Actual.Encontrados.FirstOrDefault(x => x.Id == e.IdObjeto);
                Propietario p = ServicioPropietarios.Buscar(e.IdPropietario);
                int i = grid.Rows.Add(e.Id, f == null ? "(eliminado)" : f.Descripcion,
                    p == null ? "" : p.NombreCompleto(), p == null ? "" : p.CI,
                    ServicioHistorial.NombreUsuario(e.IdEncargado), e.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    e.Confirmada ? "Confirmada" : "Pendiente");
                grid.Rows[i].Cells["colEstado"].Style.ForeColor = e.Confirmada ? Estilo.Verde : Estilo.Rojo;
            }
        }

        private int IdSeleccionado()
        {
            return grid.CurrentRow == null ? 0 : (int)grid.CurrentRow.Cells["colId"].Value;
        }

        private void btnRegistrar_Click(object sender, EventArgs ev)
        {
            try
            {
                ObjetoEncontrado f = cmbObjeto.SelectedItem as ObjetoEncontrado;
                Propietario p = cmbProp.SelectedItem as Propietario;
                if (f == null) throw new ReglaNegocioException("Elige el objeto hallado que se va a entregar.");
                if (p == null) throw new ReglaNegocioException("Elige quién recibe el objeto.");

                // Si el dueño tiene un reporte de pérdida parecido, se vincula automáticamente
                int idExtraviado = 0;
                double mejor = 0;
                foreach (Coincidencia c in ServicioCoincidencias.Buscar(0))
                    if (c.IdEncontrado == f.Id && c.Extraviado.IdPropietario == p.Id && c.Porcentaje > mejor)
                    { mejor = c.Porcentaje; idExtraviado = c.IdExtraviado; }

                ServicioEntregas.Registrar(f.Id, p.Id, idExtraviado);
                Estilo.Info("Entrega registrada como pendiente. Presiona \"Confirmar entrega\" cuando la persona reciba el objeto.");
                CargarCombos();
                ActualizarLista();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = IdSeleccionado();
                if (id == 0) throw new ReglaNegocioException("Elige una entrega de la lista.");
                if (!Estilo.Preguntar("Al confirmar, el objeto pasa a \"Entregado\" y ya no se podrá modificar. ¿Confirmar?")) return;
                ServicioEntregas.Confirmar(id);
                CargarCombos();
                ActualizarLista();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = IdSeleccionado();
                if (id == 0) throw new ReglaNegocioException("Elige una entrega de la lista.");
                ServicioEntregas.EliminarPendiente(id);
                CargarCombos();
                ActualizarLista();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }
    }
}
