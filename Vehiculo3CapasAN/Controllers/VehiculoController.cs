using Microsoft.AspNetCore.Mvc;
using Vehiculo3CapasAN.Models;
using Vehiculo3CapasAN.Negocio;

namespace Vehiculo3CapasAN.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly VehiculoServicio _servicio;

        public VehiculoController(VehiculoServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public IActionResult Index(int? idEditar)
        {
            ViewBag.Lista = _servicio.Listar();

            if (idEditar.HasValue)
            {
                var encontrado = _servicio.Buscar(idEditar.Value);
                if (encontrado is null) return NotFound();
                return View(encontrado);
            }

            return View(new Vehiculo { Anio = DateTime.Now.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                string? error = _servicio.Guardar(vehiculo);
                if (error is null)
                {
                    TempData["Mensaje"] = "Vehículo guardado correctamente";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, error);
            }

            ViewBag.Lista = _servicio.Listar();
            return View("Index", vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            string? error = _servicio.Eliminar(id);
            if (error is null) TempData["Mensaje"] = "Vehículo eliminado correctamente";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }
    }
}
