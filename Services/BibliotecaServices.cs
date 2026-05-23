using BibliON.Web.Modelos;


namespace BibliON.Web.Services
{
    public class BibliotecaService
    {
        private static List<Livro> livros = new List<Livro>();
        private static List<Reserva> reservas = new List<Reserva>();

        public BibliotecaService()
        {
            if (!livros.Any())
            {
                livros.Add(new Livro(
    "Dom Casmurro",
    "Machado de Assis",
    "Literatura Brasileira",
    "/img/capas/dom-casmurro.png",
    "Clássico da literatura brasileira que apresenta a narrativa de Bentinho, abordando memória, ciúme, dúvida e relações humanas em uma das obras mais marcantes de Machado de Assis."
));

                livros.Add(new Livro(
                    "O Cortiço",
                    "Aluísio Azevedo",
                    "Literatura Brasileira",
                    "/img/capas/o-cortico.png",
                    "Romance naturalista que retrata a vida coletiva em um cortiço, explorando desigualdades sociais, relações humanas e o ambiente urbano brasileiro do século XIX."
                ));

                livros.Add(new Livro(
                    "Introdução ao C#",
                    "Casa do Código",
                    "Tecnologia",
                    "/img/capas/csharp.png",
                    "Material introdutório voltado ao aprendizado da linguagem C#, abordando conceitos de programação, estrutura de código e desenvolvimento de aplicações."
                ));

                livros.Add(new Livro(
                    "HTML e CSS",
                    "Jon Duckett",
                    "Desenvolvimento Web",
                    "/img/capas/html-css.png",
                    "Obra voltada ao desenvolvimento web, apresentando conceitos de estruturação de páginas com HTML e estilização visual com CSS."
                ));

                livros.Add(new Livro(
                    "Engenharia de Software",
                    "Ian Sommerville",
                    "Tecnologia",
                    "/img/capas/engenharia-software.png",
                    "Livro voltado aos princípios da engenharia de software, incluindo levantamento de requisitos, projeto, desenvolvimento, testes e manutenção de sistemas."
                ));

                livros.Add(new Livro(
                    "Clean Code",
                    "Robert C. Martin",
                    "Programação",
                    "/img/capas/clean-code.png",
                    "Obra relacionada a boas práticas de programação, organização de código, legibilidade, manutenção e qualidade no desenvolvimento de software."
                ));

                livros.Add(new Livro(
                    "Algoritmos",
                    "Thomas H. Cormen",
                    "Computação",
                    "/img/capas/algoritmos.png",
                    "Livro voltado ao estudo de algoritmos e estruturas de dados, abordando lógica, eficiência, resolução de problemas e fundamentos da computação."
                ));

                livros.Add(new Livro(
                    "Banco de Dados",
                    "Carlos Alberto Heuser",
                    "Banco de Dados",
                    "/img/capas/banco-dados.png",
                    "Obra voltada à modelagem e organização de dados, abordando entidades, relacionamentos, tabelas e conceitos essenciais para sistemas de informação."
                ));

                livros.Add(new Livro(
                    "UX Design",
                    "Russ Unger",
                    "UX/UI",
                    "/img/capas/ux-design.png",
                    "Livro relacionado à experiência do usuário, com foco em usabilidade, prototipação, organização de interfaces e criação de soluções digitais centradas no usuário."
                ));

                livros.Add(new Livro(
                    "Machine Learning",
                    "Aurélien Géron",
                    "Inteligência Artificial",
                    "/img/capas/machine-learning.png",
                    "Obra voltada aos fundamentos de aprendizado de máquina, análise de dados, modelos preditivos e aplicações de inteligência artificial."
                ));

                livros.Add(new Livro(
                    "O Pequeno Príncipe",
                    "Antoine de Saint-Exupéry",
                    "Literatura",
                    "/img/capas/pequeno-principe.png",
                    "Obra literária de caráter poético e filosófico, que aborda amizade, imaginação, responsabilidade e a forma como enxergamos o mundo."
                ));

                livros.Add(new Livro(
                    "A Revolução dos Bichos",
                    "George Orwell",
                    "Literatura",
                    "/img/capas/revolucao-dos-bichos.png",
                    "Narrativa alegórica e satírica que utiliza animais de uma fazenda para refletir sobre poder, política, manipulação e organização social."
                ));
            }
        }

        public Livro? BuscarLivroExato(string titulo)
        {
            return livros.FirstOrDefault(l =>
                l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));
        }
        public void CadastrarLivro(string titulo, string autor, string categoria)
        {
            var novoLivro = new Livro(titulo, autor, categoria);
            livros.Add(novoLivro);
        }


        public List<Livro> ListarLivros()
        {
            return livros;
        }

        public List<Reserva> ListarReservas()
        {
            return reservas;
        }

        public Livro? BuscarLivroPorTitulo(string titulo)
        {
            return livros.FirstOrDefault(l =>
                l.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase));
        }

        public List<Livro> FiltrarPorCategoria(string categoria)
        {
            return livros
                .Where(l => l.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool ReservarLivro(string titulo, Usuario usuario)
        {
            var livro = BuscarLivroPorTitulo(titulo);

            if (livro == null || !livro.Disponivel)
            {
                return false;
            }

            livro.Reservar();

            var reserva = new Reserva(usuario, livro);
            reservas.Add(reserva);

            return true;
        }

        public bool DevolverLivro(string titulo)
        {
            var livro = BuscarLivroPorTitulo(titulo);

            if (livro == null)
            {
                return false;
            }

            livro.Devolver();
            return true;
        }
        public bool CancelarReserva(string titulo)
        {
            var reserva = reservas.FirstOrDefault(r =>
                r.Livro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (reserva == null)
            {
                return false;
            }

            reserva.Livro.Devolver();
            reservas.Remove(reserva);

            return true;
        }
            public int TotalLivros()
        {
            return livros.Count;
        }

        public int TotalLivrosDisponiveis()
        {
            return livros.Count(l => l.Disponivel);
        }

        public int TotalLivrosReservados()
        {
            return livros.Count(l => !l.Disponivel);
        }

        public int TotalReservasAtivas()
        {
            return reservas.Count;
        }

        public string CategoriaMaisPresente()
        {
            if (!livros.Any())
            {
                return "Nenhuma categoria cadastrada";
            }

            return livros
                .GroupBy(l => l.Categoria)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;
        }

        public List<Livro> RecomendarLivros()
        {
            string categoria = CategoriaMaisPresente();

            return livros
                .Where(l => l.Categoria == categoria && l.Disponivel)
                .Take(3)
                .ToList();
        }
        public List<Livro> PesquisarLivros(string? termo, string? categoria)
        {
            var resultado = livros.AsQueryable();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                resultado = resultado.Where(l =>
                    l.Titulo.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    l.Autor.Contains(termo, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
            {
                resultado = resultado.Where(l =>
                    l.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));
            }

            return resultado.ToList();
        }

        public List<string> ListarCategorias()
        {
            return livros
                .Select(l => l.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }
    }
    
    
}