List<double> gastos = new List<double>()
{
    150,
    250,
    400,
    80
};

double total = 0;

foreach (double gasto in gastos)
{
    total += gasto;
}

double media = total / gastos.Count;

Console.WriteLine($"Total gasto: R$ {total}");
Console.WriteLine($"Média de gastos: R$ {media}");

if (media > 200)
{
    Console.WriteLine("Gastos elevados.");
}
else
{
    Console.WriteLine("Gastos controlados.");
}