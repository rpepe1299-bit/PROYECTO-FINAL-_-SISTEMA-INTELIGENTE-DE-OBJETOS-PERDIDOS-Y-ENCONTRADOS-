using System;
using System.Xml.Serialization;

namespace SistemaObjetos.Modelos
{
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public string NombreCompleto { get; set; }
        /// <summary>La contraseña nunca se guarda: solo su hash con sal.</summary>
        public string Sal { get; set; }
        public string ClaveHash { get; set; }
        public Rol Rol { get; set; }
        public bool Activo { get; set; }

        public Usuario()
        {
            NombreUsuario = ""; NombreCompleto = ""; Sal = ""; ClaveHash = "";
            Activo = true;
        }
    }

    public class Propietario
    {
        public int Id { get; set; }
        public string CI { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }

        public Propietario() { CI = ""; Nombre = ""; Apellido = ""; Telefono = ""; }

        public string NombreCompleto() { return (Nombre + " " + Apellido).Trim(); }

        public override string ToString() { return CI + " - " + NombreCompleto(); }
    }

    public class Entrega
    {
        public int Id { get; set; }
        /// <summary>Objeto encontrado que se entrega.</summary>
        public int IdObjeto { get; set; }
        /// <summary>Reporte de pérdida relacionado (0 si no hay).</summary>
        public int IdExtraviado { get; set; }
        public int IdPropietario { get; set; }
        public int IdEncargado { get; set; }
        public DateTime Fecha { get; set; }
        /// <summary>Una entrega confirmada ya no se puede modificar.</summary>
        public bool Confirmada { get; set; }
        public Entrega() { Fecha = DateTime.Now; }
    }

    public class Historial
    {
        public int Id { get; set; }
        public int IdObjeto { get; set; }
        public string Accion { get; set; }
        public int IdUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public string Detalle { get; set; }
        public string EstadoObjeto { get; set; }
        public Historial() { Accion = ""; Detalle = ""; EstadoObjeto = ""; Fecha = DateTime.Now; }
    }

    public class Alerta
    {
        public int Id { get; set; }
        public int IdObjeto { get; set; }
        public string Mensaje { get; set; }
        public DateTime Fecha { get; set; }
        public Alerta() { Mensaje = ""; Fecha = DateTime.Today; }
    }

    /// <summary>Posible pareja entre un objeto perdido y uno encontrado.</summary>
    public class Coincidencia
    {
        public int IdExtraviado { get; set; }
        public int IdEncontrado { get; set; }
        public double Porcentaje { get; set; }

        [XmlIgnore] public ObjetoExtraviado Extraviado { get; set; }
        [XmlIgnore] public ObjetoEncontrado Encontrado { get; set; }

        public Coincidencia() { }

        public Coincidencia(ObjetoExtraviado e, ObjetoEncontrado f)
        {
            Extraviado = e; Encontrado = f;
            IdExtraviado = e.Id; IdEncontrado = f.Id;
            Porcentaje = CalcularPorcentaje();
        }

        /// <summary>
        /// Suma puntos por cada dato parecido: categoría 30, color 20, marca 20,
        /// lugar 15 y cercanía de fechas 15 (máximo 100).
        /// </summary>
        public double CalcularPorcentaje()
        {
            if (Extraviado == null || Encontrado == null) return 0;
            double p = 0;
            p += Puntos(Extraviado.Categoria, Encontrado.Categoria, 30, false);
            p += Puntos(Extraviado.Color, Encontrado.Color, 20, false);
            p += Puntos(Extraviado.Marca, Encontrado.Marca, 20, true);
            p += Puntos(Extraviado.Lugar, Encontrado.Lugar, 15, true);

            int dias = Math.Abs((Encontrado.Fecha.Date - Extraviado.Fecha.Date).Days);
            if (dias <= 1) p += 15;
            else if (dias <= 3) p += 10;
            else if (dias <= 7) p += 5;
            return p;
        }

        // Igual = puntos completos; si uno contiene al otro y se permite, la mitad.
        private static double Puntos(string a, string b, double maximo, bool permitirParcial)
        {
            string x = Texto.Normalizar(a), y = Texto.Normalizar(b);
            if (x == "" || y == "") return 0;
            if (x == y) return maximo;
            if (permitirParcial && (x.Contains(y) || y.Contains(x))) return maximo / 2;
            return 0;
        }
    }
}
