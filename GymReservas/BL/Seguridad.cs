using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace GymReservas.BL
{
    public static class Seguridad
    {
        /// <summary>SHA-256 en hexadecimal mayusculas (igual al HASHBYTES del script SQL).</summary>
        public static string Hash(string texto)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto ?? ""));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public static bool CorreoValido(string correo)
        {
            return !string.IsNullOrWhiteSpace(correo) &&
                   Regex.IsMatch(correo.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
