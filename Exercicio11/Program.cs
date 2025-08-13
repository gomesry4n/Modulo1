namespace Exercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCompra = 0.0;

            char continuarComprando = 's';

            while (continuarComprando == 's')
            {
                Console.Write("Digite o preço do item: ");
                double precoItem = Convert.ToDouble(Console.ReadLine());

                totalCompra = totalCompra + precoItem;

                Console.Write("Deseja adicionar outro item? (s/n): ");
                continuarComprando = Console.ReadLine().ToLower()[0];
            }

            Console.WriteLine($"Total da compra: R$ {totalCompra:F2}");
        }
    }
}
