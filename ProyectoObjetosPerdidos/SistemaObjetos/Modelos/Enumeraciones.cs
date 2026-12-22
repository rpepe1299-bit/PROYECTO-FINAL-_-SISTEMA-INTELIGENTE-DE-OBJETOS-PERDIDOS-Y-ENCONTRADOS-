using System;

namespace SistemaObjetos.Modelos
{
    /// <summary>Estados posibles de un objeto (uno solo a la vez).</summary>
    public enum EstadoObjeto { Perdido, Encontrado, EnCustodia, Entregado }

    /// <summary>Roles de usuario del sistema.</summary>
    public enum Rol { Administrador, Encargado }

    /// <summary>Listas fijas que usan los formularios.</summary>
    public static class Catalogos
    {
        public static readonly string[] Categorias =
        {
            "Electrónico", "Documento", "Billetera", "Llaves", "Mochila o bolso",
            "Ropa", "Útiles", "Botella", "Otro"
        };

        public static readonly string[] Colores =
        {
            "Negro", "Blanco", "Gris", "Azul", "Rojo", "Verde", "Amarillo", "Café", "Otro"
        };

        public static string Texto(EstadoObjeto e)
        {
            return e == EstadoObjeto.EnCustodia ? "En custodia" : e.ToString();
        }

        public static EstadoObjeto? ParseEstado(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return null;
            foreach (EstadoObjeto e in Enum.GetValues(typeof(EstadoObjeto)))
                if (Texto(e) == texto) return e;
            return null;
        }
    }
}
