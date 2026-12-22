using System;
using System.ComponentModel;
using System.Windows.Forms;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Registrar, buscar, modificar y eliminar propietarios. Diseño en FormPropietarios.Designer.cs.</summary>
    public partial class FormPropietarios : Form
    {
        private int _idActual;
        private bool _cargando;
        private readonly bool _iniciado;

        public FormPropietarios()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            btnEliminar.Enabled = Sesion.EsAdministrador;
            _iniciado = true;
            ActualizarLista();
            Nuevo();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void ActualizarLista()
        {
            if (!_iniciado) return;
            _cargando = true;
            int sel = _idActual;
            grid.Rows.Clear();
            foreach (Propietario p in ServicioPropietarios.Listar(txtBuscar.Text))
                grid.Rows.Add(p.Id, p.CI, p.Nombre, p.Apellido, p.Telefono);
            grid.ClearSelection();
            foreach (DataGridViewRow r in grid.Rows)
                if ((int)r.Cells["colId"].Value == sel) { r.Selected = true; break; }
            _cargando = false;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Nuevo();
        }

        private void Nuevo()
        {
            _idActual = 0;
            txtCI.Clear(); txtNombre.Clear(); txtApellido.Clear(); txtTelefono.Clear();
            grid.ClearSelection();
            txtCI.Focus();
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!_iniciado || _cargando) return;
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected) return;
            Propietario p = ServicioPropietarios.Buscar((int)grid.CurrentRow.Cells["colId"].Value);
            if (p == null) return;
            _idActual = p.Id;
            txtCI.Text = p.CI; txtNombre.Text = p.Nombre; txtApellido.Text = p.Apellido; txtTelefono.Text = p.Telefono;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Propietario p = new Propietario
                {
                    Id = _idActual, CI = txtCI.Text, Nombre = txtNombre.Text,
                    Apellido = txtApellido.Text, Telefono = txtTelefono.Text
                };
                ServicioPropietarios.Guardar(p);
                Estilo.Info("El propietario se guardó correctamente.");
                _idActual = 0;
                ActualizarLista();
                Nuevo();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idActual == 0) { Estilo.Error("Primero elige un propietario de la lista."); return; }
            if (!Estilo.Preguntar("¿Eliminar este propietario?")) return;
            try
            {
                ServicioPropietarios.Eliminar(_idActual);
                _idActual = 0;
                ActualizarLista();
                Nuevo();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }
    }
}
