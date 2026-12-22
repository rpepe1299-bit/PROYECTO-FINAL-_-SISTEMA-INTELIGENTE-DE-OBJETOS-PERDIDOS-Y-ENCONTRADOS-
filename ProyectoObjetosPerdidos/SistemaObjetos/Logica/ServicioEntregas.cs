using System;
using System.Collections.Generic;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    /// <summary>
    /// Una entrega se registra primero (pendiente) y luego se confirma.
    /// Al confirmarla, los objetos pasan a "Entregado" y ya no se pueden modificar.
    /// </summary>
    public static class ServicioEntregas
    {
        private static DatosSistema D { get { return DatosSistema.Actual; } }

        public static List<Entrega> Listar()
        {
            return D.Entregas.OrderByDescending(e => e.Fecha).ThenByDescending(e => e.Id).ToList();
        }

        public static Entrega Registrar(int idEncontrado, int idPropietario, int idExtraviado)
        {
            ObjetoEncontrado f = D.Encontrados.FirstOrDefault(x => x.Id == idEncontrado);
            if (f == null) throw new ReglaNegocioException("Elige el objeto encontrado que se va a entregar.");
            if (f.Estado == EstadoObjeto.Entregado) throw new ReglaNegocioException("Ese objeto ya fue entregado.");
            if (D.Entregas.Any(e => e.IdObjeto == idEncontrado && !e.Confirmada))
                throw new ReglaNegocioException("Ya hay una entrega pendiente para este objeto. Confírmala o elimínala.");

            if (ServicioPropietarios.Buscar(idPropietario) == null)
                throw new ReglaNegocioException("Elige quién recibe el objeto. Si no está en la lista, regístralo en Propietarios.");

            if (idExtraviado > 0)
            {
                ObjetoExtraviado e = D.Extraviados.FirstOrDefault(x => x.Id == idExtraviado);
                if (e == null || e.Estado != EstadoObjeto.Perdido)
                    throw new ReglaNegocioException("El reporte de pérdida ya no está disponible.");
                if (e.IdPropietario != idPropietario)
                    throw new ReglaNegocioException("Ese reporte de pérdida pertenece a otra persona.");
            }

            Entrega entrega = new Entrega
            {
                Id = DatosSistema.SiguienteId(D.Entregas.Select(x => x.Id)),
                IdObjeto = idEncontrado,
                IdExtraviado = idExtraviado,
                IdPropietario = idPropietario,
                IdEncargado = Sesion.Actual != null ? Sesion.Actual.Id : 0,
                Fecha = DateTime.Now,
                Confirmada = false
            };
            D.Entregas.Add(entrega);
            ServicioHistorial.Registrar("Entrega registrada", idEncontrado, f.Descripcion, Catalogos.Texto(f.Estado));
            D.Guardar();
            return entrega;
        }

        public static void Confirmar(int idEntrega)
        {
            Entrega entrega = D.Entregas.FirstOrDefault(x => x.Id == idEntrega);
            if (entrega == null) throw new ReglaNegocioException("Elige una entrega de la lista.");
            if (entrega.Confirmada) throw new ReglaNegocioException("Esta entrega ya está confirmada.");

            ObjetoEncontrado f = D.Encontrados.FirstOrDefault(x => x.Id == entrega.IdObjeto);
            if (f == null) throw new ReglaNegocioException("El objeto de esta entrega ya no existe.");

            // Regla: solo pasa a "Entregado" si ya tiene dueño y una entrega registrada
            f.Estado = EstadoObjeto.Entregado;
            ServicioHistorial.Registrar("Entrega confirmada", f.Id, f.Descripcion, "Entregado");

            ObjetoExtraviado e = D.Extraviados.FirstOrDefault(x => x.Id == entrega.IdExtraviado);
            if (e != null)
            {
                e.Estado = EstadoObjeto.Entregado;
                ServicioHistorial.Registrar("Entrega confirmada", e.Id, e.Descripcion, "Entregado");
            }

            entrega.Confirmada = true;
            entrega.Fecha = DateTime.Now;
            D.Guardar();
        }

        public static void EliminarPendiente(int idEntrega)
        {
            Entrega entrega = D.Entregas.FirstOrDefault(x => x.Id == idEntrega);
            if (entrega == null) return;
            if (entrega.Confirmada)
                throw new ReglaNegocioException("Una entrega confirmada no se puede modificar ni eliminar.");
            D.Entregas.Remove(entrega);
            ServicioHistorial.Registrar("Entrega cancelada", entrega.IdObjeto, "Entrega #" + entrega.Id, "");
            D.Guardar();
        }
    }
}
