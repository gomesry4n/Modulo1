namespace Exercicio7;

internal class Program
{
    static void Main(string[] args)
    {
        string senhaCorreta = "aulaCsharp";
        string senhaDigitada = "aulaCsharp";

        if (senhaDigitada == senhaCorreta)
        {
            Console.WriteLine(senhaDigitada);

        }
        else
        {
            Console.WriteLine(senhaDigitada);
            Console.WriteLine("Senha incorreta! Acesso negado.");
        }
    }
}
