using Vehiculo3CapasAN.Datos;
using Vehiculo3CapasAN.Models;

namespace Vehiculo3CapasAN.Negocio
{
    public class MantenimientoServicio
    {
        private readonly MantenimientoRepositorio _mantenimientos;
        private readonly VehiculoRepositorio _vehiculos;
        private readonly TipoMantenimientoRepositorio _tipos;

        public MantenimientoServicio(
            MantenimientoRepositorio mantenimientos,
            VehiculoRepositorio vehiculos,
            TipoMantenimientoRepositorio tipos)
        {
            _mantenimientos = mantenimientos;
            _vehiculos = vehiculos;
            _tipos = tipos;
        }

        public List<Mantenimiento> Listar() => _mantenimientos.ObtenerTodos();
        public Mantenimiento? Buscar(int id) => _mantenimientos.BuscarPorId(id);

        // Catálogos para los combobox (siempre vienen de la base de datos)
        public List<Vehiculo> ListarVehiculos() => _vehiculos.ObtenerTodos();
        public List<TipoMantenimiento> ListarTipos() => _tipos.ObtenerTodos();

        // Devuelve null si guardó bien, o el mensaje de error
        public string? Guardar(Mantenimiento m)
        {
            if (m.Fecha is null) return "Ingrese la fecha del mantenimiento.";
            if (m.Hora is null) return "Ingrese la hora del mantenimiento.";
            if (m.Hora < TimeSpan.Zero || m.Hora >= TimeSpan.FromDays(1)) return "La hora no es válida.";
            if (m.Fecha.Value.Year < 2000) return "La fecha no es válida.";
            if (m.Kilometraje is null or < 0) return "El kilometraje no puede ser negativo.";
            if (!Mantenimiento.Estados.Contains(m.Estado)) return "Seleccione un estado válido.";

            if (m.Estado == "Completado" && m.Fecha.Value.Date.Add(m.Hora.Value) > DateTime.Now)
                return "Un mantenimiento con fecha futura no puede estar en estado Completado.";

            // Existencia de las claves foráneas
            if (_vehiculos.BuscarPorId(m.IdVehiculo) is null) return "El vehículo seleccionado no existe.";
            if (!_tipos.Existe(m.IdTipoMantenimiento)) return "El tipo de mantenimiento seleccionado no existe.";

            m.Observaciones = string.IsNullOrWhiteSpace(m.Observaciones) ? null : m.Observaciones.Trim();

            if (m.Id == 0)
                _mantenimientos.Agregar(m);
            else if (!_mantenimientos.Actualizar(m))
                return "No se encontró el mantenimiento para actualizar.";

            return null;
        }

        public bool Eliminar(int id) => _mantenimientos.Eliminar(id);

        // Pendiente -> En proceso -> Completado
        public string? AvanzarEstado(int id)
        {
            var m = _mantenimientos.BuscarPorId(id);
            if (m is null) return "No se encontró el mantenimiento.";

            int posicion = Array.IndexOf(Mantenimiento.Estados, m.Estado);
            if (posicion < 0 || posicion >= Mantenimiento.Estados.Length - 1)
                return "El mantenimiento ya está en el último estado.";

            _mantenimientos.ActualizarEstado(id, Mantenimiento.Estados[posicion + 1]);
            return null;
        }
    }
}
