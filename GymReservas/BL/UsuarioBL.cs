using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using GymReservas.DAL;
using GymReservas.Entities;

namespace GymReservas.BL
{
    public class UsuarioBL
    {
        private readonly IUsuarioRepository _repo = RepositoryFactory.CrearUsuarios();

        /// <summary>Valida credenciales. Devuelve el usuario o lanza una excepcion con el motivo.</summary>
        public Usuario Autenticar(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(contrasena))
                throw new ApplicationException("Ingrese su correo y contrasena.");

            Usuario u = _repo.ObtenerPorCorreo(correo.Trim());
            if (u == null || u.Contrasena != Seguridad.Hash(contrasena))
                throw new ApplicationException("Correo o contrasena incorrectos.");
            if (!u.Estado)
                throw new ApplicationException("Su usuario esta desactivado. Contacte al administrador.");
            return u;
        }

        public List<Usuario> Listar()
        {
            RequiereAdmin();
            return _repo.Listar();
        }

        /// <summary>Registro rapido desde el login: siempre crea un Cliente activo.</summary>
        public void RegistrarCliente(string nombre, string correo, string contrasena)
        {
            Guardar(new Usuario { Nombre = nombre, Correo = correo, Rol = "Cliente", Estado = true }, contrasena, false);
        }

        /// <summary>Crea o edita un usuario (solo administrador). En edicion, contrasena vacia = conservar.</summary>
        public void GuardarAdmin(Usuario u, string contrasena)
        {
            RequiereAdmin();
            Guardar(u, contrasena, true);
        }

        private void Guardar(Usuario u, string contrasena, bool permiteRol)
        {
            bool nuevo = u.IdUsuario == 0;
            if (string.IsNullOrWhiteSpace(u.Nombre)) throw new ApplicationException("El nombre es obligatorio.");
            if (!Seguridad.CorreoValido(u.Correo)) throw new ApplicationException("Ingrese un correo valido.");
            if (u.Rol != "Administrador" && u.Rol != "Cliente") throw new ApplicationException("Seleccione un rol valido.");
            if (nuevo && (contrasena == null || contrasena.Length < 6))
                throw new ApplicationException("La contrasena debe tener al menos 6 caracteres.");
            if (!nuevo && !string.IsNullOrEmpty(contrasena) && contrasena.Length < 6)
                throw new ApplicationException("La contrasena debe tener al menos 6 caracteres.");

            u.Nombre = u.Nombre.Trim();
            u.Correo = u.Correo.Trim();
            u.Contrasena = string.IsNullOrEmpty(contrasena) ? null : Seguridad.Hash(contrasena);

            try
            {
                if (nuevo) _repo.Insertar(u); else _repo.Actualizar(u);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ApplicationException("Ya existe un usuario con ese correo.");
            }
        }

        private static void RequiereAdmin()
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede realizar esta accion.");
        }
    }
}
