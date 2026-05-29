using SistemaReservas;

List<Hotel> HoteisCadastrados = new List<Hotel>();

Hotel hotel01 = new Hotel("Grand Palace");
hotel01.AdicionarQuarto(new Quarto(101, "Single", 150.00m));
hotel01.AdicionarQuarto(new Quarto(102, "Double", 250.00m));
hotel01.AdicionarQuarto(new Quarto(201, "Suite", 500.00m));
hotel01.AdicionarQuarto(new Quarto(202, "Single", 150.00m));
HoteisCadastrados.Add(hotel01);

bool sistemaAtivo = true;

while (sistemaAtivo)
{
    // Ver menu do sistema de Reservas
    Console.WriteLine("Escolha qual opção deseja realizar:");
    Console.WriteLine("1 - Acessar um hotel \n2 - Cadastrar um hotel \n3 - Sair");
    int opcao = int.Parse(Console.ReadLine());

    if (opcao == 1)
    {
        if (HoteisCadastrados.Count == 0)
        {
            Console.WriteLine("Nenhum hotel cadastrado. Por favor, cadastre um hotel primeiro.");
            continue;
        }
        Console.WriteLine("Hoteis disponíveis:");
        for (int i = 0; i < HoteisCadastrados.Count; i++)
        {
            Console.WriteLine($"{i + 1} - {HoteisCadastrados[i].Nome}");
        }
        Console.WriteLine("0 - Voltar ao Menu Principal");
        int escolhaHotel = int.Parse(Console.ReadLine());
        if (escolhaHotel == 0)
        {
            continue;
        }
        if (escolhaHotel > 0 && escolhaHotel <= HoteisCadastrados.Count)
        {
            Hotel hotelSelecionado = HoteisCadastrados[escolhaHotel - 1];
            Console.WriteLine($"Bem-vindo ao {hotelSelecionado.Nome}!");
            Console.WriteLine("Escolha uma das opções desejadas: \n1 - Verificar quantidade de quartos \n2 - Verificar quartos disponíveis \n3 - Reservar quarto \n4 - Cancelar reserva \n5 - Cadastrar novo quarto \n6 - Sair");
            int opcaoHotel = int.Parse(Console.ReadLine());

            if (opcaoHotel == 1)
            {
                Console.WriteLine($"Total de quartos: {hotel01.Quartos.Count}");
            }
            else if (opcaoHotel == 2)
            {
                List<Quarto> disponiveis = hotel01.QuartosDisponiveis();
                Console.WriteLine($"Quartos disponíveis: {disponiveis.Count}");
                foreach (Quarto q in disponiveis)
                {
                    Console.WriteLine($"  Nº {q.Numero} | {q.Tipo} | R$ {q.Preco}");
                }
            }
            else if (opcaoHotel == 3)
            {
                Console.WriteLine("Digite o número do quarto que deseja reservar:");
                int numeroEscolhido = int.Parse(Console.ReadLine());
                if (hotel01.ReservarQuarto(numeroEscolhido))
                {
                    Console.WriteLine($"Quarto {numeroEscolhido} reservado com sucesso!");
                }
                else
                {
                    Console.WriteLine($"Quarto {numeroEscolhido} indisponível.");
                }
            }
            else if (opcaoHotel == 4)
            {
                Console.WriteLine("Digite o número do quarto que deseja cancelar a reserva:");
                int numeroEscolhido = int.Parse(Console.ReadLine());
                if (hotel01.CancelarReserva(numeroEscolhido))
                {
                    Console.WriteLine($"Reserva do quarto {numeroEscolhido} cancelada com sucesso!");
                }
                else
                {
                    Console.WriteLine($"Quarto {numeroEscolhido} não está reservado.");
                }
            }
            else if (opcaoHotel == 5)
            {
                Console.WriteLine("Digite o número do novo quarto:");
                int numeroNovoQuarto = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite o tipo do novo quarto:");
                string tipoNovoQuarto = Console.ReadLine();
                Console.WriteLine("Digite o preço do novo quarto:");
                decimal precoNovoQuarto = decimal.Parse(Console.ReadLine());
                hotel01.AdicionarQuarto(new Quarto(numeroNovoQuarto, tipoNovoQuarto, precoNovoQuarto));
                Console.WriteLine($"Quarto {numeroNovoQuarto} cadastrado com sucesso!");
            }
            else if (opcaoHotel == 6)
            {
                Console.WriteLine("Saindo do hotel. Até mais!");
            }
            else
            {
                Console.WriteLine("Opção inválida. Por favor, escolha entre 1 e 5.");
            }
        }
        else
        {
            Console.WriteLine("Opção inválida. Voltando ao menu principal.");
        }
    }
    else if (opcao == 2)
    {
        Console.WriteLine("Digite o nome do hotel:");
        string nomeHotel = Console.ReadLine();
        Hotel novoHotel = new Hotel(nomeHotel);
        Console.WriteLine($"Hotel {novoHotel.Nome} cadastrado com sucesso!");

        HoteisCadastrados.Add(novoHotel);
    }
    else if (opcao == 3)
    {
        Console.WriteLine("Saindo do sistema. Até mais!");
        sistemaAtivo = false;
    }
    else
    {
        Console.WriteLine("Opção inválida. Por favor, escolha 1, 2 ou 3.");
    }
}