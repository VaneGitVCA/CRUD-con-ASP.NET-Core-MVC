using Microsoft.AspNetCore.Mvc;

namespace ProyectoEjemploMVC.Controllers
{
    public class EjemploController : Controller
    {
        public IActionResult Index()
        {
            return Content("Esta es la acción Index");
        }

        public IActionResult Detalle(int id)
        {
            return Content($"Detall recibido con id: {id}");
        }
    }
}
