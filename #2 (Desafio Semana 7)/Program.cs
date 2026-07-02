var produto = "Mouse Gamer";
var quantidade = 10;

void VerificarEstoque(int quantidade)
{
    if (quantidade <= 5)
    {
        Console.WriteLine($"O produto {produto} está em Estoque Crítico.");
    }
    if (quantidade > 5 && quantidade < 10)
    {
        Console.WriteLine($"O produto {produto} está em Estoque Baixo.");
    }
    if (quantidade >= 10)
    {
        Console.WriteLine($"O produto {produto} está em Estoque.");
    }
}

VerificarEstoque(quantidade);
  

