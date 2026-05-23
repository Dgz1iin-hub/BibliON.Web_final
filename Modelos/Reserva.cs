using System;

namespace BibliON.Web.Modelos
{
    // classe que representa uma reserva feita por um usuário
    public class Reserva
    {
        public Usuario Usuario { get; private set; }
        public Livro Livro { get; private set; }
        public DateTime DataReserva { get; private set; }
        public string Status { get; private set; }

        public Reserva(Usuario usuario, Livro livro)
        {
            Usuario = usuario;
            Livro = livro;
            DataReserva = DateTime.Now;
            Status = "Ativa";
        }

        public void Cancelar()
        {
            Status = "Cancelada";
        }

        public void ExibirReserva(int indice)
        {
            Console.WriteLine($"{indice} - Livro: {Livro.Titulo} | Usuário: {Usuario.Nome} | Data: {DataReserva:dd/MM/yyyy HH:mm} | Status: {Status}");
        }
    }
}