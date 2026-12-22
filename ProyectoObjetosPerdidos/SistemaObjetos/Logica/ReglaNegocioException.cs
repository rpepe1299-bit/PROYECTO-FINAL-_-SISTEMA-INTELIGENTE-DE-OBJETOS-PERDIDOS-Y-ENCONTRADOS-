using System;

namespace SistemaObjetos.Logica
{
    /// <summary>Error que se muestra tal cual al usuario (explica qué pasó y cómo corregirlo).</summary>
    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string mensaje) : base(mensaje) { }
    }
}
