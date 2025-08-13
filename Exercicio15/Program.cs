namespace Exercicio15;

internal class Program
{
    static void Main(string[] args)
    {
        double precoMaximo = 50.0;

        double preco1 = 45.0;
        Console.WriteLine($"verificando produto 1 ($ {preco1:F2} com máximo $ {precoMaximo:F2}):");
        if (VerificarPrecoPromo(preco1, precoMaximo))
        {
            Console.WriteLine("Está em promoçao!");
        }
        else
        {
            Console.WriteLine("Não está em promoção.");
        }

        Console.WriteLine();

        double preco2 = 55.0;
        Console.WriteLine($"verificando produto 2 ($ {preco2:F2} com máximo $ {precoMaximo:F2}):");
        if (VerificarPrecoPromo(preco2, precoMaximo))
        {
            Console.WriteLine("Está em promoçao!");
        }
        else
        {
            Console.WriteLine("Não está em promoção.");
        }
    }

    public static bool VerificarPrecoPromo(double precoProduto, double precoMaximo)
    {
        return precoProduto <= precoMaximo;
    }
}
