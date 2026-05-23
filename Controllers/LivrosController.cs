using Microsoft.AspNetCore.Mvc;
using BibliON.Web.Services;
using BibliON.Web.Modelos;

namespace BibliON.Web.Controllers
{
    public class LivrosController : Controller
    {
        private readonly BibliotecaService _bibliotecaService;

        public LivrosController(BibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        public IActionResult Catalogo(string? termo, string? categoria)
        {
            var livros = _bibliotecaService.PesquisarLivros(termo, categoria);

            ViewBag.Termo = termo;
            ViewBag.CategoriaSelecionada = categoria;
            ViewBag.Categorias = _bibliotecaService.ListarCategorias();

            return View(livros);
        }

        public IActionResult Detalhes(string titulo)
        {
            var livro = _bibliotecaService.BuscarLivroExato(titulo);

            if (livro == null)
            {
                TempData["Mensagem"] = "Livro não encontrado.";
                return RedirectToAction("Catalogo");
            }

            ViewBag.Recomendacoes = _bibliotecaService
                .ListarLivros()
                .Where(l => l.Categoria == livro.Categoria && l.Titulo != livro.Titulo)
                .Take(3)
                .ToList();

            return View(livro);
        }
        public IActionResult Reservar(string titulo)
        {
            var usuario = new Usuario("Aluno BibliON", "aluno@biblion.com", "2026001");

            bool sucesso = _bibliotecaService.ReservarLivro(titulo, usuario);

            if (sucesso)
            {
                TempData["Mensagem"] = "Livro reservado com sucesso!";
            }
            else
            {
                TempData["Mensagem"] = "Não foi possível reservar o livro.";
            }

            return RedirectToAction("Catalogo");
        }
    }
}