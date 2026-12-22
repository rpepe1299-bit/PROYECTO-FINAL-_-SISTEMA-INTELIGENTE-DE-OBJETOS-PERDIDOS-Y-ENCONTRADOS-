using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaObjetos.Datos;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Pantalla principal: menú lateral, tarjetas de totales y últimos movimientos.</summary>
    public partial class FormPrincipal : Form
    {
        private const int MinutosInactividad = 10;
        private readonly FiltroInactividad filtro = new FiltroInactividad();

        public FormPrincipal()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            picLogo.Image = Estilo.CargarLogo();

            // Cierre automático de sesión por inactividad
            Application.AddMessageFilter(filtro);
            ActualizarUsuario();
            Refrescar();
        }

        // ------------------------------------------------------------ menú
        private void btnPerdidos_Click(object sender, EventArgs e) { Abrir(new FormObjetos(false)); }
        private void btnEncontrados_Click(object sender, EventArgs e) { Abrir(new FormObjetos(true)); }
        private void btnPropietarios_Click(object sender, EventArgs e) { Abrir(new FormPropietarios()); }
        private void btnEntregas_Click(object sender, EventArgs e) { Abrir(new FormEntregas()); }
        private void btnCoincidencias_Click(object sender, EventArgs e) { Abrir(new FormCoincidencias()); }
        private void btnReportes_Click(object sender, EventArgs e) { Abrir(new FormReportes()); }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (Estilo.Preguntar("¿Seguro que quieres salir del sistema?")) Close();
        }

        private void Abrir(Form f)
        {
            using (f) { f.ShowDialog(this); }
            Refrescar();
        }

        private void ActualizarUsuario()
        {
            if (Sesion.Actual != null)
                lblUsuario.Text = Sesion.Actual.NombreCompleto + "  (" + Sesion.Actual.Rol + ")";
        }

        /// <summary>Vuelve a calcular las tarjetas, la tabla y la franja de alertas.</summary>
        public void Refrescar()
        {
            ResumenGeneral r = ServicioReportes.Resumen();
            lblPerdidos.Text = r.Perdidos.ToString();
            lblEncontrados.Text = r.Encontrados.ToString();
            lblCoincidencias.Text = r.Coincidencias.ToString();
            lblEntregas.Text = r.EntregasMes.ToString();

            gridMov.Rows.Clear();
            foreach (Historial h in ServicioHistorial.Ultimos(10))
                gridMov.Rows.Add(h.Detalle, h.Accion, h.Fecha.ToString("dd-MM-yy HH:mm"), h.EstadoObjeto);

            if (r.Alertas > 0)
            {
                lblAlerta.BackColor = Estilo.Rojo; lblAlerta.ForeColor = Color.White;
                lblAlerta.Text = "⚠  " + r.Alertas + " objeto(s) llevan más de " + ServicioReportes.DiasAlerta
                    + " días sin reclamar. " + DatosSistema.Actual.Alertas[0].Mensaje;
            }
            else
            {
                lblAlerta.BackColor = Estilo.Gris; lblAlerta.ForeColor = Estilo.Verde;
                lblAlerta.Text = "✔  No hay objetos esperando demasiado tiempo.";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picLogo.Image != null) { picLogo.Image.Dispose(); picLogo.Image = null; }
            timerInactividad.Stop();
            Application.RemoveMessageFilter(filtro);
            ServicioAutenticacion.CerrarSesion();
            base.OnFormClosed(e);
        }

        // ------------------------------------------------------------ inactividad
        private void timerInactividad_Tick(object sender, EventArgs e)
        {
            if ((DateTime.Now - filtro.UltimaActividad).TotalMinutes < MinutosInactividad) return;

            timerInactividad.Stop();
            foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                if (f != this) f.Close();
            BeginInvoke(new Action(ReiniciarSesion));
        }

        private void ReiniciarSesion()
        {
            ServicioAutenticacion.CerrarSesion();
            Hide();
            using (FormLogin login = new FormLogin("Tu sesión se cerró por estar inactiva. Ingresa de nuevo."))
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Show();
                    ActualizarUsuario();
                    Refrescar();
                    filtro.UltimaActividad = DateTime.Now;
                    timerInactividad.Start();
                }
                else
                {
                    Close();
                }
            }
        }

        /// <summary>Anota la hora de la última tecla o clic del usuario.</summary>
        private class FiltroInactividad : IMessageFilter
        {
            public DateTime UltimaActividad = DateTime.Now;

            public bool PreFilterMessage(ref Message m)
            {
                // 0x100 tecla, 0x200 mover mouse, 0x201 clic
                if (m.Msg == 0x0100 || m.Msg == 0x0200 || m.Msg == 0x0201)
                    UltimaActividad = DateTime.Now;
                return false;
            }
        }
    }
}
