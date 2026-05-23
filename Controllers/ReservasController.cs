using Microsoft.AspNetCore.Mvc;
using BibliON.Web.Services;

namespace BibliON.Web.Controllers
{
    public class ReservasController : Controller
    {
        private readonly BibliotecaService _bibliotecaService;

        public ReservasController(BibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        public IActionResult MinhasReservas()
        {
            var reservas = _bibliotecaService.ListarReservas();
            return View(reservas);
        }

        public IActionResult Cancelar(string titulo)
        {
            bool sucesso = _bibliotecaService.CancelarReserva(titulo);

            if (sucesso)
            {
                TempData["Mensagem"] = "Reserva cancelada e livro devolvido com sucesso!";
            }
            else
            {
                TempData["Mensagem"] = "Não foi possível cancelar a reserva.";
            }

            return RedirectToAction("MinhasReservas");
        }
    }
}