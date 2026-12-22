using System;
using System.Collections.Generic;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    /// <summary>Registra qué cambió, quién lo hizo y cuándo; y genera las alertas.</summary>
    public static class ServicioHistorial
    {
        public static void Registrar(string accion, int idObjeto, string detalle, string estado)
        {
            DatosSistema d = DatosSistema.Actual;
            Historial h = new Historial
            {
                Id = DatosSistema.SiguienteId(d.Historiales.Select(x => x.Id)),
                IdObjeto = idObjeto,
                Accion = accion,
                IdUsuario = Sesion.Actual != null ? Sesion.Actual.Id : 0,
                Detalle = detalle,
                EstadoObjeto = estado,
                Fecha = DateTime.Now
            };
            d.Historiales.Add(h);
            string quien = Sesion.Actual != null ? Sesion.Actual.NombreUsuario : "-";
            d.Bitacora.Escribir(quien + " | " + accion + " | " + detalle);
        }

        public static List<Historial> Ultimos(int cantidad)
        {
            return DatosSistema.Actual.Historiales
                .Where(h => h.IdObjeto > 0)
                .OrderByDescending(h => h.Fecha).Take(cantidad).ToList();
        }

        public static string NombreUsuario(int idUsuario)
        {
            Usuario u = DatosSistema.Actual.Usuarios.FirstOrDefault(x => x.Id == idUsuario);
            return u == null ? "-" : u.NombreUsuario;
        }

        /// <summary>Objetos encontrados que llevan muchos días sin que nadie los reclame.</summary>
        public static List<Alerta> GenerarAlertas(int diasLimite)
        {
            DatosSistema d = DatosSistema.Actual;
            d.Alertas.Clear();
            int n = 1;
            foreach (ObjetoEncontrado o in d.Encontrados.Where(x => x.Estado != EstadoObjeto.Entregado))
            {
                int dias = (DateTime.Today - o.Fecha.Date).Days;
                if (dias >= diasLimite)
                    d.Alertas.Add(new Alerta
                    {
                        Id = n++,
                        IdObjeto = o.Id,
                        Mensaje = "\"" + o.Descripcion + "\" lleva " + dias + " días sin reclamar."
                    });
            }
            return d.Alertas;
        }
    }
}
