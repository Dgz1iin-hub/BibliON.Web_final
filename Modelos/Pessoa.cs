using System;

namespace BibliON.Web.Modelos
{
    // classe pessoa do sistema
    public class Pessoa
    {
       
        public string Nome { get; protected set; }
        public string Email { get; protected set; }

      
        public Pessoa(string nome, string email)
        {
            Nome = nome;
            Email = email;
        }

        
        public virtual void ExibirPerfil()
        {
            Console.WriteLine($"Nome: {Nome} | E-mail: {Email}");
        }
    }
}