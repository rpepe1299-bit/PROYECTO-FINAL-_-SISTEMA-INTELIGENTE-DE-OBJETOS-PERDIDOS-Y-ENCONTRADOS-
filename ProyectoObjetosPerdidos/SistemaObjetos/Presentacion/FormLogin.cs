using System;
using System.ComponentModel;
using System.Windows.Forms;
using SistemaObjetos.Logica;

namespace SistemaObjetos.Presentacion
{
    /// <summary>
    /// Pantalla de ingreso. El diseño está en FormLogin.Designer.cs
    /// (se edita con el diseñador de Visual Studio).
    /// </summary>
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            picLogo.Image = Estilo.CargarLogo();
        }

        /// <param name="aviso">Mensaje inicial (por ejemplo, cuando la sesión se cerró por inactividad).</param>
        public FormLogin(string aviso) : this()
        {
            lblMensaje.Text = aviso ?? "";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picLogo.Image != null) { picLogo.Image.Dispose(); picLogo.Image = null; }
            base.OnFormClosed(e);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                ServicioAutenticacion.IniciarSesion(txtUsuario.Text, txtClave.Text);
                DialogResult = DialogResult.OK;
            }
            catch (ReglaNegocioException ex)
            {
                lblMensaje.Text = ex.Message;
                txtClave.Clear();
                txtClave.Focus();
            }
        }
    }
}
