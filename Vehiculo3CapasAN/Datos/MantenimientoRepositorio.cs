using System.Data;
using Microsoft.Data.SqlClient;
using Vehiculo3CapasAN.Models;

namespace Vehiculo3CapasAN.Datos
{
    public class MantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        // Consulta base con JOIN para mostrar placa y nombre del tipo en el listado
        private const string ConsultaBase = """
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones, v.Placa, t.Nombre
            FROM dbo.Mantenimientos m
            INNER JOIN dbo.Vehiculos v ON v.Id = m.IdVehiculo
            INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
            """;

        public MantenimientoRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("ConexionVehiculo")
                ?? throw new InvalidOperationException("No se encontró la conexión ConexionVehiculo en appsettings.json");
        }

        private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

        private static Mantenimiento Leer(SqlDataReader r) => new Mantenimiento
        {
            Id = r.GetInt32(0),
            IdVehiculo = r.GetInt32(1),
            IdTipoMantenimiento = r.GetInt32(2),
            Fecha = r.GetDateTime(3),
            Hora = r.GetTimeSpan(4),
            Kilometraje = r.GetInt32(5),
            Estado = r.GetString(6),
            Observaciones = r.IsDBNull(7) ? null : r.GetString(7),
            PlacaVehiculo = r.GetString(8),
            NombreTipo = r.GetString(9)
        };

        private static void AgregarParametros(SqlCommand c, Mantenimiento m)
        {
            c.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            c.Parameters.Add("@IdTipo", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            c.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha!.Value.Date;
            c.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora!.Value;
            c.Parameters.Add("@Km", SqlDbType.Int).Value = m.Kilometraje!.Value;
            c.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = m.Estado;
            c.Parameters.Add("@Obs", SqlDbType.NVarChar, 500).Value = (object?)m.Observaciones ?? DBNull.Value;
        }

        public List<Mantenimiento> ObtenerTodos()
        {
            var lista = new List<Mantenimiento>();
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                ConsultaBase + " ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                lista.Add(Leer(lector));
            return lista;
        }

        public Mantenimiento? BuscarPorId(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(ConsultaBase + " WHERE m.Id = @Id", conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? Leer(lector) : null;
        }

        public void Agregar(Mantenimiento m)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                """
                INSERT INTO dbo.Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                OUTPUT INSERTED.Id
                VALUES (@IdVehiculo, @IdTipo, @Fecha, @Hora, @Km, @Estado, @Obs)
                """,
                conexion);
            AgregarParametros(comando, m);
            conexion.Open();
            m.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        public bool Actualizar(Mantenimiento m)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                """
                UPDATE dbo.Mantenimientos
                SET IdVehiculo = @IdVehiculo, IdTipoMantenimiento = @IdTipo, Fecha = @Fecha,
                    Hora = @Hora, Kilometraje = @Km, Estado = @Estado, Observaciones = @Obs
                WHERE Id = @Id
                """,
                conexion);
            AgregarParametros(comando, m);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool ActualizarEstado(int id, string estado)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id", conexion);
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = estado;
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("DELETE FROM dbo.Mantenimientos WHERE Id = @Id", conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }
}
