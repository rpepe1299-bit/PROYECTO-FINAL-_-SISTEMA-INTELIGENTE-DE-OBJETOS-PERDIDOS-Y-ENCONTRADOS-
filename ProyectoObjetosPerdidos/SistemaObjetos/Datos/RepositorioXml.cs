using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace SistemaObjetos.Datos
{
    /// <summary>Lee y guarda listas en archivos XML.</summary>
    public static class RepositorioXml
    {
        public static List<T> Leer<T>(string ruta)
        {
            if (!File.Exists(ruta)) return new List<T>();
            XmlSerializer serializador = new XmlSerializer(typeof(List<T>));
            // using: el archivo se cierra siempre, aunque ocurra un error
            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
            {
                return (List<T>)serializador.Deserialize(fs);
            }
        }

        /// <summary>
        /// Escribe primero en un archivo temporal y luego lo reemplaza, así
        /// el archivo anterior no se daña si el programa se cierra de golpe.
        /// </summary>
        public static void Guardar<T>(string ruta, List<T> lista)
        {
            string temporal = ruta + ".tmp";
            XmlSerializer serializador = new XmlSerializer(typeof(List<T>));
            using (FileStream fs = new FileStream(temporal, FileMode.Create, FileAccess.Write))
            {
                serializador.Serialize(fs, lista);
            }
            File.Copy(temporal, ruta, true);
            File.Delete(temporal);
        }
    }
}
