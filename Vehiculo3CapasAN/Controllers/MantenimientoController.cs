using Microsoft.AspNetCore.Mvc;
using Vehiculo3CapasAN.Models;
using Vehiculo3CapasAN.Negocio;

namespace Vehiculo3CapasAN.Controllers
{
    public class MantenimientoController : Controller
    {
        private readonly MantenimientoServicio _servicio;

        public MantenimientoController(MantenimientoServicio servicio)
        {
            _servicio = servicio;
        }

        // Carga el listado y los catálogos de los combobox desde la BD
        private void CargarDatos()
        {
            ViewBag.Lista = _servicio.Listar();
            ViewBag.Vehiculos = _servicio.ListarVehiculos();
            ViewBag.Tipos = _servicio.ListarTipos();
        }

        [HttpGet]
        public IActionResult Index(int? idEditar)
        {
            CargarDatos();

            if (idEditar.HasValue)
            {
                var encontrado = _servicio.Buscar(idEditar.Value);
                if (encontrado is null) return NotFound();
                return View(encontrado);
            }

            return View(new Mantenimiento { Fecha = DateTime.Today, Estado = "Pendiente" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Mantenimiento mantenimiento)
        {
            if (ModelState.IsValid)
            {
                string? error = _servicio.Guardar(mantenimiento);
                if (error is null)
                {
                    TempData["Mensaje"] = "Mantenimiento guardado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, error);
            }

            // Si hay errores, se vuelven a cargar los catálogos
            CargarDatos();
            return View("Index", mantenimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (_servicio.Eliminar(id)) TempData["Mensaje"] = "Mantenimiento eliminado correctamente";
            else TempData["Error"] = "No se encontró el mantenimiento";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id)
        {
            string? error = _servicio.AvanzarEstado(id);
            if (error is null) TempData["Mensaje"] = "Estado actualizado correctamente";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }
    }
}
