namespace Exercicio14;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"a média das notas é = {CalcularMedia(7.5, 8.0, 6.0):F2}");
    }
    public static double CalcularMedia(double nota1, double nota2, double nota3)
    {
        double resultado = (nota1 + nota2 + nota3) / 3;
        return resultado;
    }
}