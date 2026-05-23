using Microsoft.AspNetCore.Mvc;
using BibliON.Web.Modelos;
using BibliON.Web.Services;

namespace BibliON.Web.Controllers
{
    public class ContaController : Controller
    {
        private readonly BibliotecaService _bibliotecaService;

        public ContaController(BibliotecaService bibliotecaService)
        {
            _bibliotecaService = bibliotecaService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                TempData["Mensagem"] = "Informe o e-mail e a senha para acessar o sistema.";
                return RedirectToAction("Login");
            }

            HttpContext.Session.SetString("UsuarioNome", "Usuário BibliON");
            HttpContext.Session.SetString("UsuarioEmail", email);
            HttpContext.Session.SetString("UsuarioMatricula", "2026001");

            TempData["Mensagem"] = "Login realizado com sucesso! Bem-vindo ao BibliON.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(string nome, string email, string senha)
        {
            if (string.IsNullOrWhiteSpace(nome) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(senha))
            {
                TempData["Mensagem"] = "Preencha todos os campos para realizar o cadastro.";
                return RedirectToAction("Cadastro");
            }

            string matricula = DateTime.Now.ToString("yyyyMMddHHmmss");

            HttpContext.Session.SetString("UsuarioNome", nome);
            HttpContext.Session.SetString("UsuarioEmail", email);
            HttpContext.Session.SetString("UsuarioMatricula", matricula);

            TempData["Mensagem"] = $"Cadastro realizado com sucesso, {nome}!";
            return RedirectToAction("Perfil");
        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();

            TempData["Mensagem"] = "Você saiu da sua conta.";
            return RedirectToAction("Login", "Conta");
        }
        public IActionResult Perfil()
        {
            var nome = HttpContext.Session.GetString("UsuarioNome") ?? "Usuário BibliON";
            var email = HttpContext.Session.GetString("UsuarioEmail") ?? "usuario@biblion.com";
            var matricula = HttpContext.Session.GetString("UsuarioMatricula") ?? "2026001";

            var usuario = new Usuario(nome, email, matricula);

            ViewBag.TotalReservas = _bibliotecaService.ListarReservas().Count;
            ViewBag.TipoPerfil = "Usuário comum";

            return View(usuario);
        }
    }
}