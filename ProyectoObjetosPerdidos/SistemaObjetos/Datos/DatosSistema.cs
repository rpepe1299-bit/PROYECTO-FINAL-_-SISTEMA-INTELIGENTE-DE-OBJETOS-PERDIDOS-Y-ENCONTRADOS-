using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SistemaObjetos.Logica;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Datos
{
    /// <summary>
    /// Guarda en memoria todas las listas del sistema (colecciones de tamaño
    /// variable) y las lee/escribe en disco. Se libera con IDisposable.
    /// </summary>
    public class DatosSistema : IDisposable
    {
        public static DatosSistema Actual { get; private set; }

        public List<Usuario> Usuarios { get; private set; }
        public List<Propietario> Propietarios { get; private set; }
        public List<ObjetoExtraviado> Extraviados { get; private set; }
        public List<ObjetoEncontrado> Encontrados { get; private set; }
        public List<Entrega> Entregas { get; private set; }
        public List<Historial> Historiales { get; private set; }
        // Se calculan al momento, no se guardan en disco
        public List<Coincidencia> Coincidencias { get; private set; }
        public List<Alerta> Alertas { get; private set; }

        public Bitacora Bitacora { get; private set; }

        private bool _liberado;

        public static string CarpetaDatos
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos"); }
        }

        public static string CarpetaFotos
        {
            get { return Path.Combine(CarpetaDatos, "Fotos"); }
        }

        private static string Ruta(string archivo) { return Path.Combine(CarpetaDatos, archivo); }

        private DatosSistema()
        {
            Usuarios = new List<Usuario>();
            Propietarios = new List<Propietario>();
            Extraviados = new List<ObjetoExtraviado>();
            Encontrados = new List<ObjetoEncontrado>();
            Entregas = new List<Entrega>();
            Historiales = new List<Historial>();
            Coincidencias = new List<Coincidencia>();
            Alertas = new List<Alerta>();
        }

        public static DatosSistema Iniciar()
        {
            DatosSistema d = new DatosSistema();
            d.Cargar();
            Actual = d;
            return d;
        }

        private void Cargar()
        {
            Directory.CreateDirectory(CarpetaDatos);
            Directory.CreateDirectory(CarpetaFotos);
            HacerRespaldo();
            Bitacora = new Bitacora(Ruta("bitacora.log"));

            Usuarios = RepositorioXml.Leer<Usuario>(Ruta("usuarios.xml"));
            Propietarios = RepositorioXml.Leer<Propietario>(Ruta("propietarios.xml"));
            Extraviados = RepositorioXml.Leer<ObjetoExtraviado>(Ruta("extraviados.xml"));
            Encontrados = RepositorioXml.Leer<ObjetoEncontrado>(Ruta("encontrados.xml"));
            Entregas = RepositorioXml.Leer<Entrega>(Ruta("entregas.xml"));
            Historiales = RepositorioXml.Leer<Historial>(Ruta("historial.xml"));

            if (Usuarios.Count == 0) CrearUsuariosIniciales();
            Bitacora.Escribir("Sistema iniciado");
        }

        public void Guardar()
        {
            RepositorioXml.Guardar(Ruta("usuarios.xml"), Usuarios);
            RepositorioXml.Guardar(Ruta("propietarios.xml"), Propietarios);
            RepositorioXml.Guardar(Ruta("extraviados.xml"), Extraviados);
            RepositorioXml.Guardar(Ruta("encontrados.xml"), Encontrados);
            RepositorioXml.Guardar(Ruta("entregas.xml"), Entregas);
            RepositorioXml.Guardar(Ruta("historial.xml"), Historiales);
        }

        /// <summary>Siguiente número libre para un nuevo registro.</summary>
        public static int SiguienteId(IEnumerable<int> idsExistentes)
        {
            int max = 0;
            foreach (int id in idsExistentes) if (id > max) max = id;
            return max + 1;
        }

        private void CrearUsuariosIniciales()
        {
            Usuario admin = new Usuario { Id = 1, NombreUsuario = "admin", NombreCompleto = "Administrador", Rol = Rol.Administrador };
            ServicioAutenticacion.EstablecerClave(admin, "Admin123");
            Usuario enc = new Usuario { Id = 2, NombreUsuario = "encargado", NombreCompleto = "Encargado de objetos", Rol = Rol.Encargado };
            ServicioAutenticacion.EstablecerClave(enc, "Encargado123");
            Usuarios.Add(admin);
            Usuarios.Add(enc);
            Guardar();
        }

        /// <summary>Copia los archivos de datos a Datos\Respaldos y conserva los 10 últimos.</summary>
        private void HacerRespaldo()
        {
            string[] archivos = Directory.GetFiles(CarpetaDatos, "*.xml");
            if (archivos.Length == 0) return;

            string raiz = Path.Combine(CarpetaDatos, "Respaldos");
            string destino = Path.Combine(raiz, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(destino);
            foreach (string a in archivos)
                File.Copy(a, Path.Combine(destino, Path.GetFileName(a)), true);

            string[] carpetas = Directory.GetDirectories(raiz);
            Array.Sort(carpetas);
            for (int i = 0; i < carpetas.Length - 10; i++)
                Directory.Delete(carpetas[i], true);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool liberarAdministrados)
        {
            if (_liberado) return;
            if (liberarAdministrados)
            {
                try { Guardar(); } catch (Exception) { /* al cerrar no interrumpimos */ }
                if (Bitacora != null)
                {
                    Bitacora.Escribir("Sistema cerrado");
                    Bitacora.Dispose();
                    Bitacora = null;
                }
            }
            _liberado = true;
        }
    }
}
