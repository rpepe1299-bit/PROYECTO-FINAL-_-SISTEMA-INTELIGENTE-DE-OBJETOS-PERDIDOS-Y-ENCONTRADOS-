using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SistemaObjetos.Datos;
using SistemaObjetos.Modelos;

namespace SistemaObjetos.Logica
{
    /// <summary>Registrar, buscar, modificar y eliminar objetos extraviados y encontrados.</summary>
    public static class ServicioObjetos
    {
        private static DatosSistema D { get { return DatosSistema.Actual; } }

        // ---------- consultas con filtros (texto, categoría, estado, fechas) ----------
        private static bool Cumple(ObjetoBase o, string texto, string categoria,
            EstadoObjeto? estado, DateTime? desde, DateTime? hasta)
        {
            string t = Texto.Normalizar(texto);
            if (t != "" && !Texto.Normalizar(o.Descripcion + " " + o.Marca + " " + o.Lugar + " " + o.Color).Contains(t)) return false;
            if (!string.IsNullOrEmpty(categoria) && o.Categoria != categoria) return false;
            if (estado.HasValue && o.Estado != estado.Value) return false;
            if (desde.HasValue && o.Fecha.Date < desde.Value.Date) return false;
            if (hasta.HasValue && o.Fecha.Date > hasta.Value.Date) return false;
            return true;
        }

        public static List<ObjetoExtraviado> ListarExtraviados(string texto, string categoria,
            EstadoObjeto? estado, DateTime? desde, DateTime? hasta)
        {
            return D.Extraviados.Where(o => Cumple(o, texto, categoria, estado, desde, hasta))
                .OrderByDescending(o => o.Fecha).ThenByDescending(o => o.Id).ToList();
        }

        public static List<ObjetoEncontrado> ListarEncontrados(string texto, string categoria,
            EstadoObjeto? estado, DateTime? desde, DateTime? hasta)
        {
            return D.Encontrados.Where(o => Cumple(o, texto, categoria, estado, desde, hasta))
                .OrderByDescending(o => o.Fecha).ThenByDescending(o => o.Id).ToList();
        }

        // ---------- validaciones comunes ----------
        private static void Validar(ObjetoBase o)
        {
            string error = o.Validar();
            if (error != null) throw new ReglaNegocioException(error);
            o.Descripcion = o.Descripcion.Trim(); o.Lugar = o.Lugar.Trim();
            o.Marca = (o.Marca ?? "").Trim(); o.Color = (o.Color ?? "").Trim();
        }

        private static bool Repetido(ObjetoBase a, ObjetoBase b)
        {
            return Texto.Normalizar(a.Descripcion) == Texto.Normalizar(b.Descripcion)
                && Texto.Normalizar(a.Categoria) == Texto.Normalizar(b.Categoria)
                && Texto.Normalizar(a.Lugar) == Texto.Normalizar(b.Lugar)
                && a.Fecha.Date == b.Fecha.Date;
        }

        private static void Copiar(ObjetoBase destino, ObjetoBase origen)
        {
            destino.Descripcion = origen.Descripcion; destino.Categoria = origen.Categoria;
            destino.Color = origen.Color; destino.Marca = origen.Marca;
            destino.Lugar = origen.Lugar; destino.Fecha = origen.Fecha;
        }

        // ---------- objetos extraviados ----------
        public static void GuardarExtraviado(ObjetoExtraviado o)
        {
            Validar(o);
            if (ServicioPropietarios.Buscar(o.IdPropietario) == null)
                throw new ReglaNegocioException("Elige el propietario del objeto. Si no está en la lista, regístralo primero en Propietarios.");
            if (D.Extraviados.Any(x => x.Id != o.Id && Repetido(x, o)))
                throw new ReglaNegocioException("Este reporte parece repetido: ya existe otro igual (misma descripción, categoría, lugar y fecha).");

            bool nuevo = o.Id == 0;
            if (nuevo)
            {
                o.Id = DatosSistema.SiguienteId(D.Extraviados.Select(x => x.Id));
                o.Estado = EstadoObjeto.Perdido;
                D.Extraviados.Add(o);
            }
            else
            {
                ObjetoExtraviado original = D.Extraviados.FirstOrDefault(x => x.Id == o.Id);
                if (original == null) throw new ReglaNegocioException("El registro ya no existe.");
                if (original.Estado == EstadoObjeto.Entregado)
                    throw new ReglaNegocioException("Este objeto ya fue entregado y no se puede modificar.");
                Copiar(original, o);
                original.IdPropietario = o.IdPropietario;
                o = original;
            }
            ServicioHistorial.Registrar(nuevo ? "Registro perdido" : "Modificación", o.Id, o.Descripcion, Catalogos.Texto(o.Estado));
            D.Guardar();
        }

        public static void EliminarExtraviado(int id)
        {
            Sesion.ExigirAdministrador();
            ObjetoExtraviado o = D.Extraviados.FirstOrDefault(x => x.Id == id);
            if (o == null) return;
            if (o.Estado == EstadoObjeto.Entregado || D.Entregas.Any(e => e.IdExtraviado == id))
                throw new ReglaNegocioException("Este objeto tiene una entrega registrada y no se puede eliminar.");
            D.Extraviados.Remove(o);
            ServicioHistorial.Registrar("Eliminación", id, o.Descripcion, "Eliminado");
            D.Guardar();
        }

        // ---------- objetos encontrados ----------
        /// <param name="rutaFotoNueva">Archivo elegido por el usuario (o null si no cambia la foto).</param>
        public static void GuardarEncontrado(ObjetoEncontrado o, string rutaFotoNueva)
        {
            Validar(o);
            if (o.Estado != EstadoObjeto.Encontrado && o.Estado != EstadoObjeto.EnCustodia)
                throw new ReglaNegocioException("El estado solo puede ser Encontrado o En custodia. \"Entregado\" se asigna al confirmar una entrega.");
            if (D.Encontrados.Any(x => x.Id != o.Id && Repetido(x, o)))
                throw new ReglaNegocioException("Este objeto parece repetido: ya existe otro igual (misma descripción, categoría, lugar y fecha).");

            if (!string.IsNullOrEmpty(rutaFotoNueva))
                o.Foto = CopiarFoto(rutaFotoNueva);

            bool nuevo = o.Id == 0;
            if (nuevo)
            {
                o.Id = DatosSistema.SiguienteId(D.Encontrados.Select(x => x.Id));
                D.Encontrados.Add(o);
            }
            else
            {
                ObjetoEncontrado original = D.Encontrados.FirstOrDefault(x => x.Id == o.Id);
                if (original == null) throw new ReglaNegocioException("El registro ya no existe.");
                if (original.Estado == EstadoObjeto.Entregado)
                    throw new ReglaNegocioException("Este objeto ya fue entregado y no se puede modificar.");
                Copiar(original, o);
                original.Estado = o.Estado;
                original.Foto = o.Foto;
                o = original;
            }
            ServicioHistorial.Registrar(nuevo ? "Registro encontrado" : "Modificación", o.Id, o.Descripcion, Catalogos.Texto(o.Estado));
            D.Guardar();
        }

        public static void EliminarEncontrado(int id)
        {
            Sesion.ExigirAdministrador();
            ObjetoEncontrado o = D.Encontrados.FirstOrDefault(x => x.Id == id);
            if (o == null) return;
            if (o.Estado == EstadoObjeto.Entregado || D.Entregas.Any(e => e.IdObjeto == id))
                throw new ReglaNegocioException("Este objeto tiene una entrega registrada y no se puede eliminar.");
            D.Encontrados.Remove(o);
            ServicioHistorial.Registrar("Eliminación", id, o.Descripcion, "Eliminado");
            D.Guardar();
        }

        // ---------- fotos ----------
        private static string CopiarFoto(string origen)
        {
            if (!File.Exists(origen))
                throw new ReglaNegocioException("No se encontró el archivo de la foto. Elígelo de nuevo.");
            string nombre = Guid.NewGuid().ToString("N") + Path.GetExtension(origen).ToLowerInvariant();
            Directory.CreateDirectory(DatosSistema.CarpetaFotos);
            File.Copy(origen, Path.Combine(DatosSistema.CarpetaFotos, nombre));
            return nombre;
        }

        public static string RutaFoto(string nombre)
        {
            return string.IsNullOrEmpty(nombre) ? null : Path.Combine(DatosSistema.CarpetaFotos, nombre);
        }
    }
}
