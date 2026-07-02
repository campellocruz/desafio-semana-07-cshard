Queue<string> fila = new Queue<string>();

fila.Enqueue("Maria");
fila.Enqueue("João");
fila.Enqueue("Pedro");

string atendido = fila.Dequeue();

Console.WriteLine($"Paciente atendido: {atendido}");

Console.WriteLine("Pacientes aguardando:");

foreach (string paciente in fila)
{
    Console.WriteLine(paciente);
}