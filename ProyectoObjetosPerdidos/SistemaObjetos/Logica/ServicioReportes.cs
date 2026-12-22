using System;
using System.IO;
using System.Linq;
using System.Text;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    public class ResumenGeneral
    {
        public int Perdidos;
        public int Encontrados;
        public int Coincidencias;
        public int EntregasMes;
        public int Alertas;
        public int TotalObjetos;
        public int Entregados;
        public double PorcentajeDevuelto;
    }

    public static class ServicioReportes
    {
        public const int DiasAlerta = 30;

        public static ResumenGeneral Resumen()
        {
            DatosSistema d = DatosSistema.Actual;
            ResumenGeneral r = new ResumenGeneral();
            r.Perdidos = d.Extraviados.Count(x => x.Estado == EstadoObjeto.Perdido);
            r.Encontrados = d.Encontrados.Count(x => x.Estado != EstadoObjeto.Entregado);
            r.Coincidencias = ServicioCoincidencias.Buscar(ServicioCoincidencias.MinimoSugerido).Count;
            DateTime hoy = DateTime.Today;
            r.EntregasMes = d.Entregas.Count(x => x.Confirmada && x.Fecha.Year == hoy.Year && x.Fecha.Month == hoy.Month);
            r.Alertas = ServicioHistorial.GenerarAlertas(DiasAlerta).Count;
            r.TotalObjetos = d.Extraviados.Count + d.Encontrados.Count;
            r.Entregados = d.Encontrados.Count(x => x.Estado == EstadoObjeto.Entregado);
            r.PorcentajeDevuelto = d.Encontrados.Count == 0 ? 0 : 100.0 * r.Entregados / d.Encontrados.Count;
            return r;
        }

        private static string Csv(string s)
        {
            return "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
        }

        /// <summary>Guarda todos los objetos en un CSV (se abre con Excel).</summary>
        public static void ExportarObjetos(string ruta)
        {
            DatosSistema d = DatosSistema.Actual;
            // using cierra el archivo aunque falle la escritura
            using (StreamWriter w = new StreamWriter(ruta, false, new UTF8Encoding(true)))
            {
                w.WriteLine("Tipo;Id;Descripcion;Categoria;Color;Marca;Lugar;Fecha;Estado");
                foreach (ObjetoExtraviado o in d.Extraviados.OrderBy(x => x.Id))
                    w.WriteLine(string.Join(";", "Perdido", o.Id, Csv(o.Descripcion), Csv(o.Categoria), Csv(o.Color),
                        Csv(o.Marca), Csv(o.Lugar), o.Fecha.ToString("dd/MM/yyyy"), Catalogos.Texto(o.Estado)));
                foreach (ObjetoEncontrado o in d.Encontrados.OrderBy(x => x.Id))
                    w.WriteLine(string.Join(";", "Encontrado", o.Id, Csv(o.Descripcion), Csv(o.Categoria), Csv(o.Color),
                        Csv(o.Marca), Csv(o.Lugar), o.Fecha.ToString("dd/MM/yyyy"), Catalogos.Texto(o.Estado)));
            }
            d.Bitacora.Escribir("Reporte de objetos exportado: " + ruta);
        }

        public static void ExportarEntregas(string ruta)
        {
            DatosSistema d = DatosSistema.Actual;
            using (StreamWriter w = new StreamWriter(ruta, false, new UTF8Encoding(true)))
            {
                w.WriteLine("Id;Objeto;Recibe;CI;Entregado por;Fecha;Confirmada");
                foreach (Entrega e in d.Entregas.OrderBy(x => x.Id))
                {
                    ObjetoEncontrado f = d.Encontrados.FirstOrDefault(x => x.Id == e.IdObjeto);
                    Propietario p = ServicioPropietarios.Buscar(e.IdPropietario);
                    w.WriteLine(string.Join(";", e.Id, Csv(f == null ? "" : f.Descripcion),
                        Csv(p == null ? "" : p.NombreCompleto()), Csv(p == null ? "" : p.CI),
                        Csv(ServicioHistorial.NombreUsuario(e.IdEncargado)),
                        e.Fecha.ToString("dd/MM/yyyy HH:mm"), e.Confirmada ? "Si" : "No"));
                }
            }
            d.Bitacora.Escribir("Reporte de entregas exportado: " + ruta);
        }
    }
}
