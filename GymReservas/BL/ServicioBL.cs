using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using GymReservas.DAL;
using GymReservas.Entities;

namespace GymReservas.BL
{
    public class ServicioBL
    {
        private readonly IServicioRepository _repo = RepositoryFactory.CrearServicios();

        /// <summary>Todos los servicios (admin) o solo los activos (cliente).</summary>
        public List<Servicio> Listar(bool soloActivos)
        {
            if (!soloActivos && !Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede ver los servicios inactivos.");
            return _repo.Listar(soloActivos);
        }

        public void Guardar(Servicio s)
        {
            RequiereAdmin();
            if (string.IsNullOrWhiteSpace(s.Nombre)) throw new ApplicationException("El nombre es obligatorio.");
            if (s.Precio < 0) throw new ApplicationException("El precio no puede ser negativo.");
            if (s.Duracion <= 0) throw new ApplicationException("La duracion debe ser mayor que cero (minutos).");
            s.Nombre = s.Nombre.Trim();
            s.Descripcion = string.IsNullOrWhiteSpace(s.Descripcion) ? null : s.Descripcion.Trim();

            if (s.IdServicio == 0) _repo.Insertar(s); else _repo.Actualizar(s);
        }

        public void Eliminar(int idServicio)
        {
            RequiereAdmin();
            try { _repo.Eliminar(idServicio); }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new ApplicationException("El servicio tiene reservas asociadas y no se puede eliminar. Desactivelo en su lugar.");
            }
        }

        private static void RequiereAdmin()
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede realizar esta accion.");
        }
    }
}
