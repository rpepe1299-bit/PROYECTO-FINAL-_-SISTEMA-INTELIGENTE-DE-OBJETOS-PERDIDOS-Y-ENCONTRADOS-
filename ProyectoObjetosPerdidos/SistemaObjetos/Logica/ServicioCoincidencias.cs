using System.Collections.Generic;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    /// <summary>Búsqueda inteligente: compara lo perdido con lo encontrado.</summary>
    public static class ServicioCoincidencias
    {
        public const double MinimoSugerido = 40;

        public static List<Coincidencia> Buscar(double minimo)
        {
            DatosSistema d = DatosSistema.Actual;
            List<Coincidencia> lista = new List<Coincidencia>();

            foreach (ObjetoExtraviado e in d.Extraviados.Where(x => x.Estado == EstadoObjeto.Perdido))
            {
                foreach (ObjetoEncontrado f in d.Encontrados.Where(x => x.Estado != EstadoObjeto.Entregado))
                {
                    Coincidencia c = new Coincidencia(e, f);
                    if (c.Porcentaje >= minimo) lista.Add(c);
                }
            }

            lista = lista.OrderByDescending(c => c.Porcentaje).ToList();
            d.Coincidencias.Clear();
            d.Coincidencias.AddRange(lista);
            return lista;
        }
    }
}
