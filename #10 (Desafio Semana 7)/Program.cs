Console.Write("Digite o cargo (Admin, Gerente ou Funcionário): ");
string cargo = Console.ReadLine();

switch (cargo)
{
    case "Admin":
        Console.WriteLine("Permissão: Acesso total ao sistema.");
        break;

    case "Gerente":
        Console.WriteLine("Permissão: Acesso aos relatórios e gerenciamento da equipe.");
        break;

    case "Funcionário":
        Console.WriteLine("Permissão: Acesso às funções básicas do sistema.");
        break;

    default:
        Console.WriteLine("Cargo inválido.");
        break;
}
