var nomealuno1 = "Jhonatan";
var nota1 = 8.5;
var nota2 = 4.0;

void CalcularMedia(double nota1, double nota2)
{ 
    var media = (nota1 + nota2) / 2;
    Console.WriteLine($"A média do aluno {nomealuno1} é: {media}");
}

CalcularMedia(nota1, nota2);

void VerificarAprovacao(double media)
{
    if (media >= 7)
    {
        Console.WriteLine($"O aluno {nomealuno1} foi aprovado.");
    }
    else
    {
        Console.WriteLine($"O aluno {nomealuno1} foi reprovado.");
    }
}

VerificarAprovacao(nota2);