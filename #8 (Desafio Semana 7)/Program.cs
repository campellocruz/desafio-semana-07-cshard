Console.Write("Digite o valor da compra: R$ ");
double valorCompra = Convert.ToDouble(Console.ReadLine());

double CalcularFrete(double valor)
{
    if (valor >= 300)
    {
        return 0;
    }
    else if (valor >= 200)
    {
        return 15;
    }
    else
    {
        return 30;
    }
}

double frete = CalcularFrete(valorCompra);
double valorFinal = valorCompra + frete;

Console.WriteLine($"Valor da compra: R$ {valorCompra}");
Console.WriteLine($"Frete: R$ {frete}");
Console.WriteLine($"Valor final: R$ {valorFinal}");