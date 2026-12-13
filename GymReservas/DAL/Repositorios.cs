using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using GymReservas.Entities;

namespace GymReservas.DAL
{
    // =====================  PATRON REPOSITORY  =====================
    public interface IUsuarioRepository
    {
        Usuario ObtenerPorCorreo(string correo);
        List<Usuario> Listar();
        int Insertar(Usuario u);
        void Actualizar(Usuario u);   // u.Contrasena == null  => conserva la actual
    }

    public interface IServicioRepository
    {
        List<Servicio> Listar(bool soloActivos);
        int Insertar(Servicio s);
        void Actualizar(Servicio s);
        void Eliminar(int idServicio);
    }

    public interface IReservaRepository
    {
        int Registrar(int idUsuario, int idServicio, DateTime fechaHora);
        void Modificar(int idReserva, DateTime? nuevaFechaHora, string nuevoEstado);
        DataTable Listar(int? idUsuario);
        Reserva Obtener(int idReserva);
        DataTable Reporte(int? idUsuario, DateTime desde, DateTime hasta, string estado);
    }

    // ---------------------------------------------------------------
    public class UsuarioRepository : IUsuarioRepository
    {
        public Usuario ObtenerPorCorreo(string correo)
        {
            var dt = Db.Tabla("sp_Usuario_ObtenerPorCorreo", Db.Texto("@Correo", correo, 120));
            return dt.Rows.Count == 0 ? null : Mapear(dt.Rows[0]);
        }

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            foreach (DataRow r in Db.Tabla("sp_Usuario_Listar").Rows) lista.Add(Mapear(r));
            return lista;
        }

        public int Insertar(Usuario u)
        {
            var salida = Db.SalidaInt("@IdUsuario");
            Db.Ejecutar("sp_Usuario_Insertar",
                Db.Texto("@Nombre", u.Nombre, 100), Db.Texto("@Correo", u.Correo, 120),
                Db.Texto("@Contrasena", u.Contrasena, 256), Db.Texto("@Rol", u.Rol, 20),
                Db.Bit("@Estado", u.Estado), salida);
            return (int)salida.Value;
        }

        public void Actualizar(Usuario u)
        {
            Db.Ejecutar("sp_Usuario_Actualizar",
                Db.Int("@IdUsuario", u.IdUsuario), Db.Texto("@Nombre", u.Nombre, 100),
                Db.Texto("@Correo", u.Correo, 120), Db.Texto("@Contrasena", u.Contrasena, 256),
                Db.Texto("@Rol", u.Rol, 20), Db.Bit("@Estado", u.Estado));
        }

        private static Usuario Mapear(DataRow r)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(r["IdUsuario"]),
                Nombre = Convert.ToString(r["Nombre"]),
                Correo = Convert.ToString(r["Correo"]),
                Contrasena = Convert.ToString(r["Contrasena"]),
                Rol = Convert.ToString(r["Rol"]),
                Estado = Convert.ToBoolean(r["Estado"])
            };
        }
    }

    // ---------------------------------------------------------------
    public class ServicioRepository : IServicioRepository
    {
        public List<Servicio> Listar(bool soloActivos)
        {
            var lista = new List<Servicio>();
            var dt = Db.Tabla("sp_Servicio_Listar", Db.Bit("@SoloActivos", soloActivos));
            foreach (DataRow r in dt.Rows)
            {
                lista.Add(new Servicio
                {
                    IdServicio = Convert.ToInt32(r["IdServicio"]),
                    Nombre = Convert.ToString(r["Nombre"]),
                    Descripcion = r["Descripcion"] == DBNull.Value ? "" : Convert.ToString(r["Descripcion"]),
                    Precio = Convert.ToDecimal(r["Precio"]),
                    Duracion = Convert.ToInt32(r["Duracion"]),
                    Estado = Convert.ToBoolean(r["Estado"])
                });
            }
            return lista;
        }

        public int Insertar(Servicio s)
        {
            var salida = Db.SalidaInt("@IdServicio");
            Db.Ejecutar("sp_Servicio_Insertar",
                Db.Texto("@Nombre", s.Nombre, 100), Db.Texto("@Descripcion", s.Descripcion, 250),
                Db.Dinero("@Precio", s.Precio), Db.Int("@Duracion", s.Duracion),
                Db.Bit("@Estado", s.Estado), salida);
            return (int)salida.Value;
        }

        public void Actualizar(Servicio s)
        {
            Db.Ejecutar("sp_Servicio_Actualizar",
                Db.Int("@IdServicio", s.IdServicio), Db.Texto("@Nombre", s.Nombre, 100),
                Db.Texto("@Descripcion", s.Descripcion, 250), Db.Dinero("@Precio", s.Precio),
                Db.Int("@Duracion", s.Duracion), Db.Bit("@Estado", s.Estado));
        }

        public void Eliminar(int idServicio)
        {
            Db.Ejecutar("sp_Servicio_Eliminar", Db.Int("@IdServicio", idServicio));
        }
    }

    // ---------------------------------------------------------------
    public class ReservaRepository : IReservaRepository
    {
        public int Registrar(int idUsuario, int idServicio, DateTime fechaHora)
        {
            var salida = Db.SalidaInt("@IdReserva");
            Db.Ejecutar("sp_RegistrarReserva",
                Db.Int("@IdUsuario", idUsuario), Db.Int("@IdServicio", idServicio),
                Db.Fecha("@FechaHora", fechaHora), salida);
            return (int)salida.Value;
        }

        public void Modificar(int idReserva, DateTime? nuevaFechaHora, string nuevoEstado)
        {
            Db.Ejecutar("sp_ModificarReserva",
                Db.Int("@IdReserva", idReserva), Db.Fecha("@NuevaFechaHora", nuevaFechaHora),
                Db.Texto("@NuevoEstado", nuevoEstado, 20));
        }

        public DataTable Listar(int? idUsuario)
        {
            return Db.Tabla("sp_Reserva_Listar", Db.Int("@IdUsuario", idUsuario));
        }

        public Reserva Obtener(int idReserva)
        {
            var dt = Db.Tabla("sp_Reserva_Obtener", Db.Int("@IdReserva", idReserva));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Reserva
            {
                IdReserva = Convert.ToInt32(r["IdReserva"]),
                IdUsuario = Convert.ToInt32(r["IdUsuario"]),
                IdServicio = Convert.ToInt32(r["IdServicio"]),
                FechaHora = Convert.ToDateTime(r["FechaHora"]),
                Estado = Convert.ToString(r["Estado"]),
                Cliente = Convert.ToString(r["Cliente"]),
                Correo = Convert.ToString(r["Correo"]),
                Servicio = Convert.ToString(r["Servicio"]),
                Duracion = Convert.ToInt32(r["Duracion"]),
                Precio = Convert.ToDecimal(r["Precio"])
            };
        }

        public DataTable Reporte(int? idUsuario, DateTime desde, DateTime hasta, string estado)
        {
            return Db.Tabla("sp_ReporteReservas",
                Db.Int("@IdUsuario", idUsuario), Db.Fecha("@FechaInicio", desde.Date),
                Db.Fecha("@FechaFin", hasta.Date), Db.Texto("@Estado", estado, 20));
        }
    }

    // =====================  PATRON FACTORY  =====================
    /// <summary>Creacion centralizada de repositorios (la capa de negocio no conoce las clases concretas).</summary>
    public static class RepositoryFactory
    {
        public static IUsuarioRepository CrearUsuarios() { return new UsuarioRepository(); }
        public static IServicioRepository CrearServicios() { return new ServicioRepository(); }
        public static IReservaRepository CrearReservas() { return new ReservaRepository(); }
    }
}
