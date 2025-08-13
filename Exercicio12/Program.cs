namespace Exercicio12;

internal class Program
{
    static void Main(string[] args)
    {
        string usuarioCorreto = "aluno";
        string senhaCorreta = "1234";

        string usuarioDigitado = "";
        string senhaDigitada = "";

        do
        {
            Console.WriteLine("Digite seu usuário de login:");
            usuarioDigitado = Console.ReadLine();

            Console.WriteLine("Digite sua senha de login:");
            senhaDigitada = Console.ReadLine();
            Console.WriteLine();

            if (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta)
            {
                Console.WriteLine("Usuário ou senha invalidos. Tente novamente.");
            }

        } while (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta);

        Console.WriteLine($"Login efetuado com sucesso! Bem-vindo, {usuarioDigitado}.");
    }
}
