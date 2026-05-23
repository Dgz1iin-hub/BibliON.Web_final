namespace BibliON.Web.Modelos
{
    public class Livro
    {
        public string Titulo { get; private set; }
        public string Autor { get; private set; }
        public string Categoria { get; private set; }
        public bool Disponivel { get; private set; }
        public string ImagemUrl { get; private set; }
        public string Descricao { get; private set; }

        public Livro(
            string titulo,
            string autor,
            string categoria,
            string imagemUrl = "/img/capas/livro-padrao.png",
            string descricao = "Obra disponível no acervo digital do BibliON para consulta e reserva.")
        {
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            Disponivel = true;
            ImagemUrl = imagemUrl;
            Descricao = descricao;
        }

        public void Reservar()
        {
            Disponivel = false;
        }

        public void Devolver()
        {
            Disponivel = true;
        }
    }
}