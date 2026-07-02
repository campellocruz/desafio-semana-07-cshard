Dictionary<string, double> produtos = new Dictionary<string, double>();

produtos.Add("Mouse", 80);
produtos.Add("Teclado", 120);
produtos.Add("Monitor", 900);

Console.Write("Digite o nome do produto: ");
string produto = Console.ReadLine();

if (produtos.ContainsKey(produto))
{
    Console.WriteLine($"O preço do {produto} é R$ {produtos[produto]}");
}
else
{
    Console.WriteLine("Produto não encontrado.");
}