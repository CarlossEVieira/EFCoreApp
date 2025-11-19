using System.Collections.Generic;
using DataAccess;
using Dominio;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

public class PedidoRepositorio : IPedidoRepositorio
{
    private readonly Contexto _contexto;

    public PedidoRepositorio(Contexto contexto)
    {
        _contexto = contexto;
    }

    private SqlConnection CriarConexao()
    {
        var connectionString = _contexto.Database.GetConnectionString();

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("A string de conexão do Contexto está vazia ou nula.");

        return new SqlConnection(connectionString);
    }

    public void AdicionarPedido(Pedido pedido)
    {
        const string sql = @"
            INSERT INTO Pedidos (Data, ValorTotal, ClienteID)
            OUTPUT INSERTED.PedidoID
            VALUES (@Nome, @ValorTotal, @ClienteId);";

        using var connection = CriarConexao();
        var idGerado = connection.QuerySingle<int>(sql, pedido);
        pedido.Id = idGerado;
    }

    public void AtualizarPedido(Pedido pedido)
    {
        const string sql = @"
            UPDATE Pedidos
            SET
                Data       = @Nome,
                ValorTotal = @ValorTotal,
                ClienteID  = @ClienteId
            WHERE PedidoID = @Id;";

        using var connection = CriarConexao();
        connection.Execute(sql, pedido);
    }

    public Pedido ObterPedidoPorId(int id)
    {
        const string sql = @"
            SELECT 
                PedidoID  AS Id,
                Data      AS Nome,
                ValorTotal,
                ClienteID AS ClienteId
            FROM Pedidos
            WHERE PedidoID = @Id;";

        using var connection = CriarConexao();
        return connection.QuerySingleOrDefault<Pedido>(sql, new { Id = id });
    }

    public IEnumerable<Pedido> ListarPedidosPorCliente(int clienteId)
    {
        const string sql = @"
            SELECT 
                PedidoID  AS Id,
                Data      AS Nome,
                ValorTotal,
                ClienteID AS ClienteId
            FROM Pedidos
            WHERE ClienteID = @ClienteId;";

        using var connection = CriarConexao();
        return connection.Query<Pedido>(sql, new { ClienteId = clienteId });
    }

    public void RemoverPedido(Pedido pedido)
    {
        const string sql = @"
            DELETE FROM Pedidos
            WHERE PedidoID = @Id;";

        using var connection = CriarConexao();
        connection.Execute(sql, new { Id = pedido.Id });
    }
}
