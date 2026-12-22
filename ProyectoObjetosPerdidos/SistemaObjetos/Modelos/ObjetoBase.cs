using System;

namespace SistemaObjetos.Modelos
{
    /// <summary>Datos comunes a un objeto extraviado y a uno encontrado.</summary>
    public abstract class ObjetoBase
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Color { get; set; }
        public string Marca { get; set; }
        public string Lugar { get; set; }
        public DateTime Fecha { get; set; }
        public EstadoObjeto Estado { get; set; }

        protected ObjetoBase()
        {
            Descripcion = ""; Categoria = ""; Color = ""; Marca = ""; Lugar = "";
            Fecha = DateTime.Today;
        }

        /// <summary>Devuelve el mensaje de error si falta un dato obligatorio; si todo está bien, null.</summary>
        public string Validar()
        {
            if (string.IsNullOrWhiteSpace(Descripcion)) return "Escribe una descripción del objeto.";
            if (string.IsNullOrWhiteSpace(Categoria)) return "Elige una categoría.";
            if (string.IsNullOrWhiteSpace(Lugar)) return "Indica el lugar donde se perdió o se encontró.";
            if (Fecha.Date > DateTime.Today) return "La fecha no puede ser posterior a hoy.";
            return null;
        }

        public override string ToString()
        {
            return "#" + Id + "  " + Descripcion + " (" + Lugar + ")";
        }
    }

    /// <summary>Reporte de un objeto que una persona perdió.</summary>
    public class ObjetoExtraviado : ObjetoBase
    {
        public int IdPropietario { get; set; }
        public ObjetoExtraviado() { Estado = EstadoObjeto.Perdido; }
    }

    /// <summary>Objeto que alguien encontró y está guardado en recepción.</summary>
    public class ObjetoEncontrado : ObjetoBase
    {
        /// <summary>Nombre del archivo de la foto (dentro de Datos\Fotos).</summary>
        public string Foto { get; set; }
        public ObjetoEncontrado() { Estado = EstadoObjeto.Encontrado; Foto = ""; }
    }
}
