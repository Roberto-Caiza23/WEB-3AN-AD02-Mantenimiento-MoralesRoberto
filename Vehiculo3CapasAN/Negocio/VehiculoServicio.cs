using Vehiculo3CapasAN.Datos;
using Vehiculo3CapasAN.Models;

namespace Vehiculo3CapasAN.Negocio
{
    public class VehiculoServicio
    {
        private readonly VehiculoRepositorio _repositorio;

        public VehiculoServicio(VehiculoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Vehiculo> Listar()
        {
            return _repositorio.ObtenerTodos();
        }

        public Vehiculo? Buscar(int id) => _repositorio.BuscarPorId(id);

        public string? Guardar(Vehiculo vehiculo)
        {
            vehiculo.Placa = (vehiculo.Placa ?? "").Trim().ToUpperInvariant();
            vehiculo.Marca = (vehiculo.Marca ?? "").Trim();
            vehiculo.Modelo = (vehiculo.Modelo ?? "").Trim();

            if (_repositorio.ExistePlaca(vehiculo.Placa, vehiculo.Id))
                return "Ya existe otro vehículo con esa placa.";

            if (vehiculo.Anio > DateTime.Now.Year + 1)
                return "El año del vehículo no puede ser mayor que el próximo año.";

            if (vehiculo.Id == 0)
                _repositorio.Agregar(vehiculo);
            else if (!_repositorio.Actualizar(vehiculo))
                return "No se encontró el vehículo para actualizar.";

            return null;
        }

        public string? Eliminar(int id)
        {
            if (_repositorio.TieneMantenimientos(id))
                return "No se puede eliminar: el vehículo tiene mantenimientos registrados.";

            return _repositorio.Eliminar(id) ? null : "No se encontró el vehículo";
        }
    }
}
