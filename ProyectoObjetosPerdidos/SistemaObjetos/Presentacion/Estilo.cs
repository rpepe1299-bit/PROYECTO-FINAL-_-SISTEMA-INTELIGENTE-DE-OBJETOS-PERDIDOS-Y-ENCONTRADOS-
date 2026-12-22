using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaObjetos.Presentacion
{
    /// <summary>Colores de la paleta (3.2.3) para usar desde el código, y mensajes al usuario.
    /// El aspecto de cada pantalla se edita en el diseñador de Visual Studio.</summary>
    public static class Estilo
    {
        /// <summary>Carga el logo institucional (recurso incrustado Recursos\logo_upds.jpg).
        /// El que lo recibe es responsable de liberarlo (Dispose).</summary>
        public static Image CargarLogo()
        {
            using (System.IO.Stream f = System.Reflection.Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("logo_upds.jpg"))
            {
                if (f == null) return null;
                using (Image original = Image.FromStream(f)) return new Bitmap(original);
            }
        }

        public static readonly Color Azul = ColorTranslator.FromHtml("#1B3F94");
        public static readonly Color Verde = ColorTranslator.FromHtml("#2E9E4F");
        public static readonly Color Rojo = ColorTranslator.FromHtml("#D32F2F");
        public static readonly Color Gris = ColorTranslator.FromHtml("#F2F4F7");
        public static readonly Color AzulClaro = ColorTranslator.FromHtml("#D6E0F5");

        public static readonly Font Fuente = new Font("Segoe UI", 10F);
        public static readonly Font FuenteNegrita = new Font("Segoe UI", 10F, FontStyle.Bold);

        public static void Info(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de objetos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string mensaje)
        {
            MessageBox.Show(mensaje, "No se pudo completar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Preguntar(string mensaje)
        {
            return MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Rellena un combo con opciones; si conTodos, agrega primero "(Todos)".</summary>
        public static void LlenarCombo(ComboBox c, string[] opciones, string primero)
        {
            c.Items.Clear();
            if (primero != null) c.Items.Add(primero);
            c.Items.AddRange(opciones);
            if (c.Items.Count > 0) c.SelectedIndex = 0;
        }
    }
}
