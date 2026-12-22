using System;
using System.IO;

namespace SistemaObjetos.Datos
{
    /// <summary>
    /// Registro de actividad en un archivo de texto. Mantiene el archivo abierto,
    /// por eso implementa IDisposable para liberarlo al terminar.
    /// </summary>
    public class Bitacora : IDisposable
    {
        private StreamWriter _escritor;
        private readonly object _candado = new object();
        private bool _liberado;

        public Bitacora(string ruta)
        {
            _escritor = new StreamWriter(ruta, true) { AutoFlush = true };
        }

        public void Escribir(string mensaje)
        {
            lock (_candado)
            {
                if (_liberado) return;
                _escritor.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + mensaje);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool liberarAdministrados)
        {
            if (_liberado) return;
            if (liberarAdministrados && _escritor != null)
            {
                _escritor.Dispose();
                _escritor = null;
            }
            _liberado = true;
        }
    }
}
