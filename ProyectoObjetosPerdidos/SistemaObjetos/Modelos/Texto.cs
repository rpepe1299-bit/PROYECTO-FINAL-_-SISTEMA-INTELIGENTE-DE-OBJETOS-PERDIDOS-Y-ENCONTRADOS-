using System.Globalization;
using System.Text;

namespace SistemaObjetos.Modelos
{
    /// <summary>Utilidad para comparar textos sin importar mayúsculas ni tildes.</summary>
    public static class Texto
    {
        public static string Normalizar(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            string d = s.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            return sb.ToString();
        }
    }
}
