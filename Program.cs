using System;
using System.Collections.Generic;
using DataAccess;
using Dominio;

class Program
{
    static void Main(string[] args)
    {
        using (var contexto = new Contexto())
        {
            var clienteRepositorio = new ClienteRepositorio(contexto);
            var pedidoRepositorio = new PedidoRepositorio(contexto);

            var cliente = new Cliente();
            var pedido = new Pedido();
            var nomeCliente = string.Empty;

            int opcao = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== Sistema de Clientes e Pedidos ===");
                Console.WriteLine("1 - Cadastrar cliente");
                Console.WriteLine("2 - Buscar cliente por nome");
                Console.WriteLine("3 - Atualizar cliente");
                Console.WriteLine("4 - Remover cliente");
                Console.WriteLine("5 - Cadastrar pedido para cliente");
                Console.WriteLine("6 - Listar pedidos de um cliente");
                Console.WriteLine("7 - Atualizar pedido");
                Console.WriteLine("8 - Remover pedido");
                Console.WriteLine("9 - Sair");
                Console.Write("Escolha uma opção: ");

                var entrada = Console.ReadLine();
                int.TryParse(entrada, out opcao);

                Console.Clear();

                switch (opcao)
                {
                    case 1:
                        // Cadastrar cliente
                        Console.WriteLine("=== Cadastro de Cliente ===");
                        Console.Write("Digite o nome do cliente: ");
                        cliente.Nome = Console.ReadLine();

                        Console.Write("Digite o email do cliente: ");
                        cliente.Email = Console.ReadLine();

                        clienteRepositorio.AdicionarCliente(cliente);
                        Console.WriteLine($"Cliente salvo com Id: {cliente.Id}");
                        break;

                    case 2:
                        // Buscar cliente por nome
                        Console.WriteLine("=== Buscar Cliente por Nome ===");
                        Console.Write("Digite o nome do cliente: ");
                        nomeCliente = Console.ReadLine();

                        var clienteEncontrado = clienteRepositorio.ObterClientePorNome(nomeCliente);

                        if (clienteEncontrado == null)
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }
                        else
                        {
                            Console.WriteLine($"Id: {clienteEncontrado.Id}");
                            Console.WriteLine($"Nome: {clienteEncontrado.Nome}");
                            Console.WriteLine($"Email: {clienteEncontrado.Email}");
                        }
                        break;

                    case 3:
                        // Atualizar cliente
                        Console.WriteLine("=== Atualizar Cliente ===");
                        Console.Write("Digite o nome do cliente que deseja atualizar: ");
                        nomeCliente = Console.ReadLine();

                        var clienteParaAtualizar = clienteRepositorio.ObterClientePorNome(nomeCliente);

                        if (clienteParaAtualizar == null)
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }
                        else
                        {
                            Console.Write($"Novo nome (atual: {clienteParaAtualizar.Nome}): ");
                            var novoNome = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(novoNome))
                                clienteParaAtualizar.Nome = novoNome;

                            Console.Write($"Novo email (atual: {clienteParaAtualizar.Email}): ");
                            var novoEmail = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(novoEmail))
                                clienteParaAtualizar.Email = novoEmail;

                            clienteRepositorio.AtualizarCliente(clienteParaAtualizar);
                            Console.WriteLine("Cliente atualizado com sucesso.");
                        }
                        break;

                    case 4:
                        // Remover cliente
                        Console.WriteLine("=== Remover Cliente ===");
                        Console.Write("Digite o nome do cliente que deseja remover: ");
                        nomeCliente = Console.ReadLine();

                        var clienteParaRemover = clienteRepositorio.ObterClientePorNome(nomeCliente);

                        if (clienteParaRemover == null)
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }
                        else
                        {
                            clienteRepositorio.RemoverCliente(clienteParaRemover);
                            Console.WriteLine("Cliente removido com sucesso.");
                        }
                        break;

                    case 5:
                        // Cadastrar pedido para cliente
                        Console.WriteLine("=== Cadastrar Pedido para Cliente ===");
                        Console.Write("Digite o nome do cliente: ");
                        nomeCliente = Console.ReadLine();

                        var clienteDoPedido = clienteRepositorio.ObterClientePorNome(nomeCliente);

                        if (clienteDoPedido == null)
                        {
                            Console.WriteLine("Cliente não encontrado. Não é possível cadastrar pedido.");
                        }
                        else
                        {
                            pedido = new Pedido();
                            pedido.ClienteId = clienteDoPedido.Id;

                            pedido.Nome = DateTime.Now; // sua propriedade Nome = Data do pedido

                            Console.Write("Digite o valor total do pedido: ");
                            var valorDigitado = Console.ReadLine();
                            if (!decimal.TryParse(valorDigitado, out var valorTotal))
                            {
                                Console.WriteLine("Valor inválido. Pedido não cadastrado.");
                            }
                            else
                            {
                                pedido.ValorTotal = valorTotal;
                                pedidoRepositorio.AdicionarPedido(pedido);
                                Console.WriteLine($"Pedido salvo com Id: {pedido.Id} para o cliente {clienteDoPedido.Nome}.");
                            }
                        }
                        break;

                    case 6:
                        // Listar pedidos de um cliente
                        Console.WriteLine("=== Listar Pedidos de um Cliente ===");
                        Console.Write("Digite o nome do cliente: ");
                        nomeCliente = Console.ReadLine();

                        var clientePedidos = clienteRepositorio.ObterClientePorNome(nomeCliente);

                        if (clientePedidos == null)
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }
                        else
                        {
                            var pedidosDoCliente = pedidoRepositorio.ListarPedidosPorCliente(clientePedidos.Id);

                            Console.WriteLine($"Pedidos do cliente {clientePedidos.Nome}:");

                            bool temPedidos = false;
                            foreach (var p in pedidosDoCliente)
                            {
                                temPedidos = true;
                                Console.WriteLine("-------------------------------");
                                Console.WriteLine($"Id do Pedido: {p.Id}");
                                Console.WriteLine($"Data (Nome): {p.Nome}");
                                Console.WriteLine($"Valor Total: {p.ValorTotal}");
                            }

                            if (!temPedidos)
                            {
                                Console.WriteLine("Nenhum pedido encontrado para esse cliente.");
                            }
                        }
                        break;

                    case 7:
                        // Atualizar pedido
                        Console.WriteLine("=== Atualizar Pedido ===");
                        Console.Write("Digite o Id do pedido que deseja atualizar: ");
                        var idPedidoTexto = Console.ReadLine();

                        if (!int.TryParse(idPedidoTexto, out var idPedidoAtualizar))
                        {
                            Console.WriteLine("Id inválido.");
                            break;
                        }

                        var pedidoParaAtualizar = pedidoRepositorio.ObterPedidoPorId(idPedidoAtualizar);

                        if (pedidoParaAtualizar == null)
                        {
                            Console.WriteLine("Pedido não encontrado.");
                        }
                        else
                        {
                            Console.Write($"Novo valor total (atual: {pedidoParaAtualizar.ValorTotal}): ");
                            var novoValorTexto = Console.ReadLine();

                            if (decimal.TryParse(novoValorTexto, out var novoValor))
                            {
                                pedidoParaAtualizar.ValorTotal = novoValor;
                                pedidoRepositorio.AtualizarPedido(pedidoParaAtualizar);
                                Console.WriteLine("Pedido atualizado com sucesso.");
                            }
                            else
                            {
                                Console.WriteLine("Valor inválido. Pedido não foi atualizado.");
                            }
                        }
                        break;

                    case 8:
                        // Remover pedido
                        Console.WriteLine("=== Remover Pedido ===");
                        Console.Write("Digite o Id do pedido que deseja remover: ");
                        var idPedidoRemoverTexto = Console.ReadLine();

                        if (!int.TryParse(idPedidoRemoverTexto, out var idPedidoRemover))
                        {
                            Console.WriteLine("Id inválido.");
                            break;
                        }

                        var pedidoParaRemover = pedidoRepositorio.ObterPedidoPorId(idPedidoRemover);

                        if (pedidoParaRemover == null)
                        {
                            Console.WriteLine("Pedido não encontrado.");
                        }
                        else
                        {
                            pedidoRepositorio.RemoverPedido(pedidoParaRemover);
                            Console.WriteLine("Pedido removido com sucesso.");
                        }
                        break;

                    case 9:
                        Console.WriteLine("Saindo do sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();

            } while (opcao != 9);
        }

        Console.ReadKey();
    }
}
