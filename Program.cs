using System;
namespace PracticaGitJoseAlejandroGonzalez 
{


    class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Jose Alejandro",35);
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);
            Console.ReadLine();
        }
    }
}
