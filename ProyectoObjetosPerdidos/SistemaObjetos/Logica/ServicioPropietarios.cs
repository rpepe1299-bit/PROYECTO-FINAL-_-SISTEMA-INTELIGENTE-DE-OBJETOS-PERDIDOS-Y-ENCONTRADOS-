using System.Collections.Generic;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    public static class ServicioPropietarios
    {
        private static DatosSistema D { get { return DatosSistema.Actual; } }

        public static List<Propietario> Listar(string texto)
        {
            string t = Texto.Normalizar(texto);
            return D.Propietarios
                .Where(p => t == "" || Texto.Normalizar(p.CI + " " + p.Nombre + " " + p.Apellido).Contains(t))
                .OrderBy(p => p.Apellido).ThenBy(p => p.Nombre).ToList();
        }

        public static Propietario Buscar(int id)
        {
            return D.Propietarios.FirstOrDefault(p => p.Id == id);
        }

        public static void Guardar(Propietario p)
        {
            p.CI = (p.CI ?? "").Trim(); p.Nombre = (p.Nombre ?? "").Trim();
            p.Apellido = (p.Apellido ?? "").Trim(); p.Telefono = (p.Telefono ?? "").Trim();

            if (p.CI == "") throw new ReglaNegocioException("Escribe el CI del propietario.");
            if (p.Nombre == "") throw new ReglaNegocioException("Escribe el nombre del propietario.");
            if (p.Apellido == "") throw new ReglaNegocioException("Escribe el apellido del propietario.");
            if (p.Telefono != "" && !p.Telefono.All(c => char.IsDigit(c) || c == '+' || c == ' ' || c == '-'))
                throw new ReglaNegocioException("El teléfono solo puede tener números, espacios, + o -.");

            // Registro repetido: el CI debe ser único
            if (D.Propietarios.Any(x => x.Id != p.Id && Texto.Normalizar(x.CI) == Texto.Normalizar(p.CI)))
                throw new ReglaNegocioException("Ya existe un propietario con el CI " + p.CI + ". Búscalo en la lista para modificarlo.");

            bool nuevo = p.Id == 0;
            if (nuevo)
            {
                p.Id = DatosSistema.SiguienteId(D.Propietarios.Select(x => x.Id));
                D.Propietarios.Add(p);
            }
            else
            {
                Propietario original = Buscar(p.Id);
                if (original == null) throw new ReglaNegocioException("El propietario ya no existe.");
                original.CI = p.CI; original.Nombre = p.Nombre;
                original.Apellido = p.Apellido; original.Telefono = p.Telefono;
            }
            ServicioHistorial.Registrar(nuevo ? "Registro de propietario" : "Modificación de propietario", 0, p.ToString(), "");
            D.Guardar();
        }

        public static void Eliminar(int id)
        {
            Sesion.ExigirAdministrador();
            Propietario p = Buscar(id);
            if (p == null) return;
            if (D.Extraviados.Any(x => x.IdPropietario == id) || D.Entregas.Any(x => x.IdPropietario == id))
                throw new ReglaNegocioException("Este propietario tiene objetos o entregas registradas y no se puede eliminar.");
            D.Propietarios.Remove(p);
            ServicioHistorial.Registrar("Eliminación de propietario", 0, p.ToString(), "");
            D.Guardar();
        }
    }
}
