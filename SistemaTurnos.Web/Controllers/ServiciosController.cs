using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaTurnos.Application.DTOs;
using SistemaTurnos.Web.Services;

namespace SistemaTurnos.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ServiciosController : Controller
    {
        private readonly IServicioService _servicioService;

        public ServiciosController(IServicioService servicioService)
        {
            _servicioService = servicioService;
        }

        public async Task<IActionResult> Index()
        {
            var servicios = await _servicioService.GetAllAsync();
            return View(servicios);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string descripcion, int duracion, decimal precio)
        {
            try
            {
                var dto = new ServicioCreateDto
                {
                    Nombre = nombre,
                    Descripcion = descripcion,
                    DuracionMinutos = duracion,
                    Precio = precio
                };
                await _servicioService.CrearAsync(dto);
                TempData["Success"] = "Servicio creado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al crear servicio: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string nombre, string descripcion, int duracion, decimal precio)
        {
             try
            {
                var dto = new ServicioUpdateDto
                {
                    Nombre = nombre,
                    Descripcion = descripcion,
                    DuracionMinutos = duracion,
                    Precio = precio
                };
                await _servicioService.ActualizarAsync(id, dto);
                TempData["Success"] = "Servicio actualizado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al actualizar servicio: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _servicioService.EliminarAsync(id);
                TempData["Success"] = "Servicio eliminado correctamente.";
            }
            catch (Exception ex)
            {
                 TempData["Error"] = "Error al eliminar servicio: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
