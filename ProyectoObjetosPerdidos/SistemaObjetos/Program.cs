using System;
using System.Windows.Forms;
using SistemaObjetos.Datos;
using SistemaObjetos.Presentacion;

namespace SistemaObjetos
{
    /// <summary>Punto de entrada de la aplicación.</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // El bloque using garantiza que, al salir, se cierre la bitácora
            // y se guarden los datos (IDisposable).
            using (DatosSistema datos = DatosSistema.Iniciar())
            {
                try
                {
                    using (FormLogin login = new FormLogin())
                    {
                        if (login.ShowDialog() != DialogResult.OK) return;
                    }
                    using (FormPrincipal principal = new FormPrincipal())
                    {
                        Application.Run(principal);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error inesperado y el programa se cerrará.\n\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
