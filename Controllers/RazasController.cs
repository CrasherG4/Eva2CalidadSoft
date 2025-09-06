using Microsoft.AspNetCore.Mvc;
using RazasPerrosApp.Servicios;

namespace RazasPerrosApp.Controllers
{
    public class RazasController : Controller
    {
        private readonly ClientePerrosApi _api;
        public RazasController(ClientePerrosApi api) => _api = api;

        public async Task<IActionResult> Indice(int pag = 1, int tam = 10)
        {
            var lista = await _api.ObtenerRazasAsync(pag, tam);
            return View(lista);
        }

        public async Task<IActionResult> Detalle(string id)
        {
            var raza = await _api.ObtenerRazaAsync(id);
            if (raza == null) return NotFound();
            return View(raza);
        }
    }
}
