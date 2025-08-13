namespace Exercicio8;

internal class Program
{
    static void Main(string[] args)
    {
        double nota = 7.9;
        string conceito;

        if (nota >= 9.0)
        {
            conceito = "A";
        }
        else if (nota >= 8.0)
        {
            conceito = "B";
        }
        else if (nota >= 7.0)
        {
            conceito = "C";
        }
        else if (nota >= 6.0)
        {
            conceito = "D";
        }
        else
        {
            conceito = "F";
        }

        Console.WriteLine($"Nota: {nota}");
        Console.WriteLine($"Conceito: {conceito}");
    }
}
