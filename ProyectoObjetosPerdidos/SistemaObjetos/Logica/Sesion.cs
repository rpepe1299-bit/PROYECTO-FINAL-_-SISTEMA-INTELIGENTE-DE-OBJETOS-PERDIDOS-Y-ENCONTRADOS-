using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    /// <summary>Usuario que tiene la sesión abierta.</summary>
    public static class Sesion
    {
        public static Usuario Actual { get; private set; }

        public static bool EsAdministrador
        {
            get { return Actual != null && Actual.Rol == Rol.Administrador; }
        }

        public static void Iniciar(Usuario u) { Actual = u; }
        public static void Cerrar() { Actual = null; }

        public static void ExigirAdministrador()
        {
            if (!EsAdministrador)
                throw new ReglaNegocioException("Solo el administrador puede eliminar registros.");
        }
    }
}
