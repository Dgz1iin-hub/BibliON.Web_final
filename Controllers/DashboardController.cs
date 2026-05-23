using Microsoft.AspNetCore.Mvc;
using BibliON.Web.Services;

namespace BibliON.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly BibliotecaService _bibliotecaService;

        public DashboardController(BibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        public IActionResult Index()
        {
            ViewBag.TotalLivros = _bibliotecaService.TotalLivros();
            ViewBag.TotalDisponiveis = _bibliotecaService.TotalLivrosDisponiveis();
            ViewBag.TotalReservados = _bibliotecaService.TotalLivrosReservados();
            ViewBag.TotalReservas = _bibliotecaService.TotalReservasAtivas();
            ViewBag.CategoriaMaisPresente = _bibliotecaService.CategoriaMaisPresente();
            ViewBag.Recomendacoes = _bibliotecaService.RecomendarLivros();

            return View();
        }
    }
}