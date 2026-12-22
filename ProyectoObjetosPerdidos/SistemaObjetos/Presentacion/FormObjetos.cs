using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SistemaObjetos.Datos;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Presentacion
{
    /// <summary>
    /// Un solo formulario sirve para los dos módulos: objetos perdidos (encontrados = false)
    /// y objetos encontrados (encontrados = true). El diseño está en FormObjetos.Designer.cs.
    /// </summary>
    public partial class FormObjetos : Form
    {
        private bool _enc;
        private bool _iniciado;
        private bool _cargando;
        private int _idActual;
        private string _fotoActual = "";   // nombre del archivo ya guardado
        private string _fotoNueva;         // ruta elegida por el usuario, aún sin copiar

        public FormObjetos()
        {
            InitializeComponent();
        }

        public FormObjetos(bool encontrados) : this()
        {
            _enc = encontrados;
            Configurar();
            _iniciado = true;
            ActualizarLista();
            Nuevo();
        }

        /// <summary>Muestra u oculta lo que depende del tipo de objeto.</summary>
        private void Configurar()
        {
            Text = _enc ? "Objetos encontrados" : "Objetos perdidos";
            lblFecha.Text = _enc ? "Fecha hallazgo" : "Fecha pérdida";
            dtpFecha.MaxDate = DateTime.Today;
            btnEliminar.Enabled = Sesion.EsAdministrador;   // solo el administrador elimina

            if (_enc)
            {
                lblProp.Visible = false; cmbProp.Visible = false; colProp.Visible = false;
            }
            else
            {
                Estilo.LlenarCombo(cmbFiltroEstado, new[] { "Perdido", "Entregado" }, "(Todos)");
                cmbEstado.Items.Clear();
                cmbEstado.Items.Add("Perdido");
                cmbEstado.SelectedIndex = 0;
                cmbEstado.Enabled = false;
                lblFoto.Visible = false; pnlFoto.Visible = false;
                tlpDetalle.RowStyles[4].Height = 0;
                tlpRaiz.RowStyles[2].Height = 240;
            }
        }

        // ------------------------------------------------------------ lista
        private void Filtros_Changed(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void ActualizarLista()
        {
            if (!_iniciado) return;
            _cargando = true;
            int seleccionado = _idActual;
            grid.Rows.Clear();

            string cat = cmbFiltroCat.SelectedIndex > 0 ? cmbFiltroCat.Text : null;
            EstadoObjeto? est = cmbFiltroEstado.SelectedIndex > 0 ? Catalogos.ParseEstado(cmbFiltroEstado.Text) : null;
            DateTime? desde = dtpDesde.Checked ? (DateTime?)dtpDesde.Value : null;
            DateTime? hasta = dtpHasta.Checked ? (DateTime?)dtpHasta.Value : null;

            if (_enc)
            {
                foreach (ObjetoEncontrado o in ServicioObjetos.ListarEncontrados(txtBuscar.Text, cat, est, desde, hasta))
                    grid.Rows.Add(o.Id, o.Descripcion, o.Categoria, o.Color, o.Marca, o.Lugar,
                        o.Fecha.ToString("dd/MM/yyyy"), Catalogos.Texto(o.Estado), "");
            }
            else
            {
                foreach (ObjetoExtraviado o in ServicioObjetos.ListarExtraviados(txtBuscar.Text, cat, est, desde, hasta))
                {
                    Propietario p = ServicioPropietarios.Buscar(o.IdPropietario);
                    grid.Rows.Add(o.Id, o.Descripcion, o.Categoria, o.Color, o.Marca, o.Lugar,
                        o.Fecha.ToString("dd/MM/yyyy"), Catalogos.Texto(o.Estado), p == null ? "" : p.NombreCompleto());
                }
            }

            grid.ClearSelection();
            foreach (DataGridViewRow r in grid.Rows)
                if ((int)r.Cells["colId"].Value == seleccionado) { r.Selected = true; break; }
            _cargando = false;
        }

        private void CargarPropietarios()
        {
            cmbProp.Items.Clear();
            foreach (Propietario p in ServicioPropietarios.Listar(""))
                cmbProp.Items.Add(p);
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_iniciado && !_cargando) CargarSeleccion();
        }

        // ------------------------------------------------------------ acciones
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Nuevo();
        }

        private void Nuevo()
        {
            _idActual = 0; _fotoActual = ""; _fotoNueva = null;
            txtDesc.Clear(); txtMarca.Clear(); txtLugar.Clear(); txtFoto.Clear();
            cmbCat.SelectedIndex = -1; cmbColor.SelectedIndex = -1; cmbColor.Text = "";
            dtpFecha.Value = DateTime.Today;
            if (!_enc) CargarPropietarios();
            cmbProp.SelectedIndex = -1;
            PonerEstado(_enc ? EstadoObjeto.Encontrado : EstadoObjeto.Perdido);
            LiberarFoto();
            btnGuardar.Enabled = true;
            grid.ClearSelection();
            txtDesc.Focus();
        }

        private void CargarSeleccion()
        {
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected) return;
            int id = (int)grid.CurrentRow.Cells["colId"].Value;
            ObjetoBase o = _enc
                ? (ObjetoBase)DatosSistema.Actual.Encontrados.FirstOrDefault(x => x.Id == id)
                : DatosSistema.Actual.Extraviados.FirstOrDefault(x => x.Id == id);
            if (o == null) return;

            _idActual = o.Id;
            txtDesc.Text = o.Descripcion; txtMarca.Text = o.Marca; txtLugar.Text = o.Lugar;
            cmbCat.SelectedItem = o.Categoria;
            int posColor = cmbColor.FindStringExact(o.Color);
            if (posColor >= 0) cmbColor.SelectedIndex = posColor; else cmbColor.Text = o.Color;
            dtpFecha.Value = o.Fecha.Date > dtpFecha.MaxDate ? dtpFecha.MaxDate : (o.Fecha.Date < dtpFecha.MinDate ? dtpFecha.MinDate : o.Fecha.Date);
            PonerEstado(o.Estado);

            if (_enc)
            {
                ObjetoEncontrado f = (ObjetoEncontrado)o;
                _fotoActual = f.Foto ?? ""; _fotoNueva = null;
                txtFoto.Text = _fotoActual;
                MostrarFoto(ServicioObjetos.RutaFoto(_fotoActual));
            }
            else
            {
                CargarPropietarios();
                ObjetoExtraviado ex = (ObjetoExtraviado)o;
                foreach (object it in cmbProp.Items)
                    if (((Propietario)it).Id == ex.IdPropietario) { cmbProp.SelectedItem = it; break; }
            }
            // Un objeto entregado ya no se modifica
            btnGuardar.Enabled = o.Estado != EstadoObjeto.Entregado;
        }

        private void PonerEstado(EstadoObjeto e)
        {
            string texto = Catalogos.Texto(e);
            if (!cmbEstado.Items.Contains(texto)) cmbEstado.Items.Add(texto);
            cmbEstado.SelectedItem = texto;
            // "Entregado" solo se asigna confirmando una entrega
            if (_enc) cmbEstado.Enabled = e != EstadoObjeto.Entregado;
        }

        private void btnGuardar_Click(object sender, EventArgs ev)
        {
            try
            {
                if (_enc)
                {
                    ObjetoEncontrado o = new ObjetoEncontrado { Id = _idActual, Foto = _fotoActual };
                    LeerCampos(o);
                    o.Estado = Catalogos.ParseEstado(cmbEstado.Text) ?? EstadoObjeto.Encontrado;
                    ServicioObjetos.GuardarEncontrado(o, _fotoNueva);
                }
                else
                {
                    ObjetoExtraviado o = new ObjetoExtraviado { Id = _idActual };
                    LeerCampos(o);
                    Propietario p = cmbProp.SelectedItem as Propietario;
                    o.IdPropietario = p == null ? 0 : p.Id;
                    ServicioObjetos.GuardarExtraviado(o);
                }
                Estilo.Info("El registro se guardó correctamente.");
                _idActual = 0;
                ActualizarLista();
                Nuevo();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }

        private void LeerCampos(ObjetoBase o)
        {
            o.Descripcion = txtDesc.Text;
            o.Categoria = cmbCat.SelectedItem == null ? "" : cmbCat.SelectedItem.ToString();
            o.Color = cmbColor.Text;
            o.Marca = txtMarca.Text;
            o.Lugar = txtLugar.Text;
            o.Fecha = dtpFecha.Value.Date;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idActual == 0) { Estilo.Error("Primero elige un registro de la lista."); return; }
            if (!Estilo.Preguntar("¿Eliminar este registro? Esta acción no se puede deshacer.")) return;
            try
            {
                if (_enc) ServicioObjetos.EliminarEncontrado(_idActual);
                else ServicioObjetos.EliminarExtraviado(_idActual);
                _idActual = 0;
                ActualizarLista();
                Nuevo();
            }
            catch (ReglaNegocioException ex) { Estilo.Error(ex.Message); }
        }

        // ------------------------------------------------------------ foto
        private void btnFoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Elige la foto del objeto";
                dlg.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    MostrarFoto(dlg.FileName);
                    _fotoNueva = dlg.FileName;
                    txtFoto.Text = Path.GetFileName(dlg.FileName);
                }
                catch (Exception)
                {
                    Estilo.Error("No se pudo abrir esa imagen. Elige un archivo JPG, PNG o BMP válido.");
                }
            }
        }

        /// <summary>Carga la imagen sin dejar el archivo bloqueado (using libera el flujo).</summary>
        private void MostrarFoto(string ruta)
        {
            LiberarFoto();
            if (string.IsNullOrEmpty(ruta) || !File.Exists(ruta)) return;
            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
            using (Image original = Image.FromStream(fs))
            {
                picFoto.Image = new Bitmap(original);
            }
        }

        /// <summary>Las imágenes ocupan memoria no administrada: hay que liberarlas con Dispose.</summary>
        private void LiberarFoto()
        {
            if (picFoto.Image != null)
            {
                picFoto.Image.Dispose();
                picFoto.Image = null;
            }
        }

        private void FormObjetos_FormClosed(object sender, FormClosedEventArgs e)
        {
            LiberarFoto();
        }
    }
}
