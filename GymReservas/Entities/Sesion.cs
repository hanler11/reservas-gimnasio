using System;

namespace GymReservas.Entities
{
    /// <summary>
    /// Patron SINGLETON: una unica sesion activa en toda la aplicacion.
    /// (No mantiene conexiones SQL abiertas; solo guarda al usuario autenticado.)
    /// </summary>
    public sealed class Sesion
    {
        private static readonly Lazy<Sesion> _instancia = new Lazy<Sesion>(() => new Sesion());
        public static Sesion Instancia { get { return _instancia.Value; } }

        private Sesion() { }

        public Usuario Usuario { get; private set; }
        public bool EstaAutenticado { get { return Usuario != null; } }
        public bool EsAdministrador { get { return Usuario != null && Usuario.EsAdministrador; } }

        public void Iniciar(Usuario usuario) { Usuario = usuario; }
        public void Cerrar() { Usuario = null; }
    }
}
