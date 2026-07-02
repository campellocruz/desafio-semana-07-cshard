Stack<string> historico = new Stack<string>();

historico.Push("Home");
historico.Push("Produtos");
historico.Push("Carrinho");

Console.WriteLine("Histórico de navegação:");

foreach (string pagina in historico)
{
    Console.WriteLine(pagina);
}

Console.WriteLine();

Console.WriteLine($"Voltando da página: {historico.Pop()}");
Console.WriteLine($"Página atual: {historico.Peek()}");