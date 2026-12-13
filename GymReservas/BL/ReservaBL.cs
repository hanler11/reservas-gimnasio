using System;
using System.Data;
using Microsoft.Data.SqlClient;
using GymReservas.DAL;
using GymReservas.Entities;

namespace GymReservas.BL
{
    public class ReservaBL
    {
        private readonly IReservaRepository _repo = RepositoryFactory.CrearReservas();
        private readonly CorreoBL _correo = new CorreoBL();

        /// <summary>Admin: todas las reservas. Cliente: solo las suyas.</summary>
        public DataTable Listar()
        {
            int? id = Sesion.Instancia.EsAdministrador ? (int?)null : Sesion.Instancia.Usuario.IdUsuario;
            return _repo.Listar(id);
        }

        /// <summary>Registra una reserva. Devuelve un aviso (ej. fallo de correo) o null si todo salio bien.</summary>
        public string Registrar(int idUsuario, int idServicio, DateTime fechaHora)
        {
            // El cliente solo puede reservar para si mismo.
            if (!Sesion.Instancia.EsAdministrador) idUsuario = Sesion.Instancia.Usuario.IdUsuario;
            if (fechaHora < DateTime.Now) throw new ApplicationException("No se puede reservar en una fecha u hora pasada.");

            int id = Ejecutar(() => _repo.Registrar(idUsuario, idServicio, fechaHora));
            return Notificar(id, "confirmada");
        }

        public string Reprogramar(int idReserva, DateTime nuevaFechaHora)
        {
            VerificarPropiedad(idReserva);
            if (nuevaFechaHora < DateTime.Now) throw new ApplicationException("No se puede reprogramar a una fecha u hora pasada.");
            Ejecutar(() => { _repo.Modificar(idReserva, nuevaFechaHora, null); return 0; });
            return Notificar(idReserva, "reprogramada");
        }

        public string Cancelar(int idReserva)
        {
            VerificarPropiedad(idReserva);
            Ejecutar(() => { _repo.Modificar(idReserva, null, "Cancelada"); return 0; });
            return Notificar(idReserva, "cancelada");
        }

        public void Completar(int idReserva)
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede marcar una reserva como completada.");
            Ejecutar(() => { _repo.Modificar(idReserva, null, "Completada"); return 0; });
        }

        public DataTable Reporte(int? idUsuario, DateTime desde, DateTime hasta, string estado)
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede ver los reportes globales.");
            if (hasta.Date < desde.Date) throw new ApplicationException("La fecha final no puede ser anterior a la inicial.");
            return _repo.Reporte(idUsuario, desde, hasta, string.IsNullOrEmpty(estado) ? null : estado);
        }

        // ---------------------------------------------------------------
        private void VerificarPropiedad(int idReserva)
        {
            Reserva r = _repo.Obtener(idReserva);
            if (r == null) throw new ApplicationException("La reserva no existe.");
            if (!Sesion.Instancia.EsAdministrador && r.IdUsuario != Sesion.Instancia.Usuario.IdUsuario)
                throw new UnauthorizedAccessException("Solo puede modificar sus propias reservas.");
        }

        private string Notificar(int idReserva, string accion)
        {
            Reserva r = _repo.Obtener(idReserva);
            string error = _correo.EnviarReserva(r, accion);
            return error == null ? null : "La reserva se guardo, pero no se pudo enviar el correo: " + error;
        }

        /// <summary>Convierte los errores controlados de SQL (THROW 5xxxx) en mensajes para el usuario.</summary>
        private static T Ejecutar<T>(Func<T> accion)
        {
            try { return accion(); }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
