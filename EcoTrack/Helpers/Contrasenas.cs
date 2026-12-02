using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace EcoTrack.Helpers
{
    /// <summary>Guarda contraseñas de forma segura: hash PBKDF2 con una sal aleatoria por usuario.</summary>
    public static class Contrasenas
    {
        private const int Iteraciones = 100_000;
        private const int LongitudHash = 32;

        public static (string Hash, string Sal) Crear(string clave)
        {
            var sal = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, LongitudHash);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(sal));
        }

        public static bool Verificar(string clave, string hash, string sal)
        {
            var esperado = Convert.FromBase64String(hash);
            var calculado = Rfc2898DeriveBytes.Pbkdf2(
                clave, Convert.FromBase64String(sal), Iteraciones, HashAlgorithmName.SHA256, esperado.Length);

            // Comparación de tiempo constante: no revela cuántos bytes coinciden
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
    }
}
