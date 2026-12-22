using System;
using System.Security.Cryptography;

namespace SistemaObjetos.Logica
{
    /// <summary>Encriptación de contraseñas (PBKDF2 con sal).</summary>
    public static class Seguridad
    {
        public static string NuevaSal()
        {
            byte[] bytes = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string clave, string sal)
        {
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(
                clave, Convert.FromBase64String(sal), 100000, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(kdf.GetBytes(32));
            }
        }
    }
}
