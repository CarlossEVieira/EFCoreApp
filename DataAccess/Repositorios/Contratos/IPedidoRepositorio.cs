using System.Collections.Generic;
using Dominio;

public interface IPedidoRepositorio
{
    void AdicionarPedido(Pedido pedido);
    Pedido ObterPedidoPorId(int id);
    IEnumerable<Pedido> ListarPedidosPorCliente(int clienteId);
    void AtualizarPedido(Pedido pedido);
    void RemoverPedido(Pedido pedido);
}
