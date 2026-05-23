using System;

namespace BibliON.Web.Modelos
{
    // Classe bibliotecario também herda da classe Pessoa
    public class Bibliotecario : Pessoa
    {
       
        public string RegistroFuncionario { get; private set; }

       
        public Bibliotecario(string nome, string email, string registroFuncionario)
            : base(nome, email)
        {
            RegistroFuncionario = registroFuncionario;
        }

        // Aqui também usamos polimorfismo,
        // porque sobrescrevemos o método ExibirPerfil da classe Pessoa
        public override void ExibirPerfil()
        {
            Console.WriteLine($"Bibliotecário: {Nome} | E-mail: {Email} | Registro: {RegistroFuncionario}");
        }
    }
}