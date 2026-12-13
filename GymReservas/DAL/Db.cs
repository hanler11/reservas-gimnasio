using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GymReservas.DAL
{
    /// <summary>
    /// Acceso a SQL Server. Solo ejecuta PROCEDIMIENTOS ALMACENADOS con parametros tipados.
    /// Cada operacion abre y cierra su propia conexion (no hay conexion global abierta).
    /// </summary>
    public static class Db
    {
        public static SqlConnection CrearConexion()
        {
            var cs = ConfigurationManager.ConnectionStrings["GymDb"];
            if (cs == null) throw new InvalidOperationException("Falta la cadena de conexion 'GymDb' en App.config.");
            return new SqlConnection(cs.ConnectionString);
        }

        public static DataTable Tabla(string sp, params SqlParameter[] parametros)
        {
            using (var cn = CrearConexion())
            using (var cmd = Comando(cn, sp, parametros))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static int Ejecutar(string sp, params SqlParameter[] parametros)
        {
            using (var cn = CrearConexion())
            using (var cmd = Comando(cn, sp, parametros))
            {
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static SqlCommand Comando(SqlConnection cn, string sp, SqlParameter[] parametros)
        {
            var cmd = new SqlCommand(sp, cn) { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
            if (parametros != null) cmd.Parameters.AddRange(parametros);
            return cmd;
        }

        // ---------- Fabrica de parametros tipados ----------
        public static SqlParameter Int(string nombre, int? valor)
        { return new SqlParameter(nombre, SqlDbType.Int) { Value = (object)valor ?? DBNull.Value }; }

        public static SqlParameter Texto(string nombre, string valor, int tam)
        { return new SqlParameter(nombre, SqlDbType.NVarChar, tam) { Value = (object)valor ?? DBNull.Value }; }

        public static SqlParameter Bit(string nombre, bool valor)
        { return new SqlParameter(nombre, SqlDbType.Bit) { Value = valor }; }

        public static SqlParameter Fecha(string nombre, DateTime? valor)
        { return new SqlParameter(nombre, SqlDbType.DateTime) { Value = (object)valor ?? DBNull.Value }; }

        public static SqlParameter Dinero(string nombre, decimal valor)
        { return new SqlParameter(nombre, SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = valor }; }

        public static SqlParameter SalidaInt(string nombre)
        { return new SqlParameter(nombre, SqlDbType.Int) { Direction = ParameterDirection.Output }; }
    }
}
