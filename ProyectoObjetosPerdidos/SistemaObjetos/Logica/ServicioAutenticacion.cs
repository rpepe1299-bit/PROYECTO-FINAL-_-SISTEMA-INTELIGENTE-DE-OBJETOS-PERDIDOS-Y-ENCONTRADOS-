using System;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    public static class ServicioAutenticacion
    {
        public static void EstablecerClave(Usuario u, string clave)
        {
            u.Sal = Seguridad.NuevaSal();
            u.ClaveHash = Seguridad.Hash(clave, u.Sal);
        }

        public static void IniciarSesion(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(clave))
                throw new ReglaNegocioException("Escribe tu usuario y tu contraseña.");

            Usuario u = DatosSistema.Actual.Usuarios.FirstOrDefault(x =>
                string.Equals(x.NombreUsuario, usuario.Trim(), StringComparison.OrdinalIgnoreCase));

            if (u == null || Seguridad.Hash(clave, u.Sal) != u.ClaveHash)
                throw new ReglaNegocioException("Usuario o contraseña incorrectos. Revisa que no esté activada la tecla Bloq Mayús.");
            if (!u.Activo)
                throw new ReglaNegocioException("Tu cuenta está desactivada. Pide al administrador que la active.");

            Sesion.Iniciar(u);
            ServicioHistorial.Registrar("Inicio de sesión", 0, u.NombreUsuario, "");
            DatosSistema.Actual.Guardar();
        }

        public static void CerrarSesion()
        {
            if (Sesion.Actual != null)
                DatosSistema.Actual.Bitacora.Escribir("Cierre de sesión: " + Sesion.Actual.NombreUsuario);
            Sesion.Cerrar();
        }
    }
}
