using System.Data;
using Microsoft.Data.SqlClient;
using Vehiculo3CapasAN.Models;

namespace Vehiculo3CapasAN.Datos
{
    public class VehiculoRepositorio
    {
        private readonly string _cadenaConexion;

        public VehiculoRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("ConexionVehiculo")
                ?? throw new InvalidOperationException("No se encontró la conexión ConexionVehiculo en appsettings.json");
        }

        private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

        private static Vehiculo LeerVehiculo(SqlDataReader lector) => new Vehiculo
        {
            Id = lector.GetInt32(0),
            Placa = lector.GetString(1),
            Marca = lector.GetString(2),
            Modelo = lector.GetString(3),
            Anio = lector.GetInt32(4),
            Kilometraje = lector.GetInt32(5)
        };

        private static void AgregarParametros(SqlCommand comando, Vehiculo vehiculo)
        {
            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 10).Value = vehiculo.Placa;
            comando.Parameters.Add("@Marca", SqlDbType.NVarChar, 100).Value = vehiculo.Marca;
            comando.Parameters.Add("@Modelo", SqlDbType.NVarChar, 100).Value = vehiculo.Modelo;
            comando.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = vehiculo.Kilometraje;
        }

        public List<Vehiculo> ObtenerTodos()
        {
            var vehiculos = new List<Vehiculo>();
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM dbo.Vehiculos ORDER BY Id",
                conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                vehiculos.Add(LeerVehiculo(lector));
            return vehiculos;
        }

        public Vehiculo? BuscarPorId(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM dbo.Vehiculos WHERE Id = @Id",
                conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerVehiculo(lector) : null;
        }

        public bool ExistePlaca(string placa, int exceptoId = 0)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.Vehiculos WHERE Placa = @Placa AND Id <> @ExceptoId",
                conexion);
            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 10).Value = placa;
            comando.Parameters.Add("@ExceptoId", SqlDbType.Int).Value = exceptoId;
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public void Agregar(Vehiculo vehiculo)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                """
                INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
                OUTPUT INSERTED.Id
                VALUES (@Placa, @Marca, @Modelo, @Anio, @Kilometraje)
                """,
                conexion);

            AgregarParametros(comando, vehiculo);
            conexion.Open();
            vehiculo.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        public bool Actualizar(Vehiculo vehiculo)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                """
                UPDATE dbo.Vehiculos
                SET Placa = @Placa, Marca = @Marca, Modelo = @Modelo, Anio = @Anio, Kilometraje = @Kilometraje
                WHERE Id = @Id
                """,
                conexion);

            AgregarParametros(comando, vehiculo);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool TieneMantenimientos(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.Mantenimientos WHERE IdVehiculo = @Id", conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }

        public bool Eliminar(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(
                "DELETE FROM dbo.Vehiculos WHERE Id = @Id",
                conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }
}
