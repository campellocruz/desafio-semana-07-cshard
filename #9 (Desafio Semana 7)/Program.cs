Queue<string> chamados = new Queue<string>();

chamados.Enqueue("Impressora não funciona");
chamados.Enqueue("Computador lento");
chamados.Enqueue("Problema no e-mail");

string chamadoAtendido = chamados.Dequeue();

Console.WriteLine($"Chamado atendido: {chamadoAtendido}");

Console.WriteLine("\nChamados restantes:");

foreach (string chamado in chamados)
{
    Console.WriteLine(chamado);
}