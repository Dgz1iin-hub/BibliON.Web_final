using System;

namespace BibliON.Web.Modelos
{
    // Classe Usuario herda da classe Pessoa
    public class Usuario : Pessoa
    {
        // Matrícula/RA próprio do usuário
        public string Matricula { get; private set; }

        // Construtor do usuário
        public Usuario(string nome, string email, string matricula)
            : base(nome, email)
        {
            Matricula = matricula;
        }

        // Aqui usamos polimorfismo, sobrescrevendo o método da classe Pessoa
        public override void ExibirPerfil()
        {
            Console.WriteLine($"Usuário: {Nome} | E-mail: {Email} | RA: {Matricula}");
        }
    }
}