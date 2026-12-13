using System;

namespace GymReservas.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contrasena { get; set; }   // hash SHA-256
        public string Rol { get; set; }          // Administrador | Cliente
        public bool Estado { get; set; }

        public bool EsAdministrador { get { return Rol == "Administrador"; } }
    }

    public class Servicio
    {
        public int IdServicio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Duracion { get; set; }        // minutos
        public bool Estado { get; set; }

        public override string ToString() { return Nombre; }
    }

    public class Reserva
    {
        public int IdReserva { get; set; }
        public int IdUsuario { get; set; }
        public int IdServicio { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }       // Confirmada | Cancelada | Completada

        // Datos de apoyo (vienen del JOIN)
        public string Cliente { get; set; }
        public string Correo { get; set; }
        public string Servicio { get; set; }
        public int Duracion { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaFin { get { return FechaHora.AddMinutes(Duracion); } }
    }
}
