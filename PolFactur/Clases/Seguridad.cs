using System;
using System.Security.Cryptography;

namespace PolFactur.Clases
{
    public class Seguridad
    {
        private const int Iteraciones = 10000;
        private const int TamanoSalt = 16;
        private const int TamanoHash = 32;

        public static string GenerarSalt()
        {
            byte[] salt = new byte[TamanoSalt];

            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            return Convert.ToBase64String(salt);
        }

        public static string GenerarHash(string contrasena, string saltBase64)
        {
            byte[] salt = Convert.FromBase64String(saltBase64);

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones))
            {
                byte[] hash = pbkdf2.GetBytes(TamanoHash);
                return Convert.ToBase64String(hash);
            }
        }

        public static bool VerificarContrasena(string contrasena, string saltBase64, string hashGuardado)
        {
            string hashCalculado = GenerarHash(contrasena, saltBase64);
            return hashCalculado == hashGuardado;
        }
    }
}