using System.Data;
using Microsoft.Data.SqlClient;
using Vehiculo3CapasAN.Models;

namespace Vehiculo3CapasAN.Datos
{
    public class TipoMantenimientoRepositorio
    {
        private readonly string _cadenaConexion;

        public TipoMantenimientoRepositorio(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("ConexionVehiculo")
                ?? throw new InvalidOperationException("No se encontró la conexión ConexionVehiculo en appsettings.json");
        }

        public List<TipoMantenimiento> ObtenerTodos()
        {
            var tipos = new List<TipoMantenimiento>();
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(
                "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento ORDER BY Nombre",
                conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                tipos.Add(new TipoMantenimiento
                {
                    Id = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
                });
            }
            return tipos;
        }

        public bool Existe(int id)
        {
            using var conexion = new SqlConnection(_cadenaConexion);
            using var comando = new SqlCommand(
                "SELECT COUNT(1) FROM dbo.TiposMantenimiento WHERE Id = @Id", conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }
}
