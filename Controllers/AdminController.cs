using Microsoft.AspNetCore.Mvc;
using BibliON.Web.Services;

namespace BibliON.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly BibliotecaService _bibliotecaService;

        public AdminController(BibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        public IActionResult Painel()
        {
            ViewBag.Livros = _bibliotecaService.ListarLivros();
            ViewBag.Reservas = _bibliotecaService.ListarReservas();
            ViewBag.TotalLivros = _bibliotecaService.TotalLivros();
            ViewBag.TotalDisponiveis = _bibliotecaService.TotalLivrosDisponiveis();
            ViewBag.TotalReservados = _bibliotecaService.TotalLivrosReservados();
            ViewBag.TotalReservas = _bibliotecaService.TotalReservasAtivas();

            return View();
        }

        [HttpPost]
        public IActionResult CadastrarLivro(string titulo, string autor, string categoria)
        {
            if (string.IsNullOrWhiteSpace(titulo) ||
                string.IsNullOrWhiteSpace(autor) ||
                string.IsNullOrWhiteSpace(categoria))
            {
                TempData["Mensagem"] = "Preencha todos os campos para cadastrar o livro.";
                return RedirectToAction("Painel");
            }

            _bibliotecaService.CadastrarLivro(titulo, autor, categoria);

            TempData["Mensagem"] = "Livro cadastrado com sucesso!";
            return RedirectToAction("Painel");
        }
    }
}