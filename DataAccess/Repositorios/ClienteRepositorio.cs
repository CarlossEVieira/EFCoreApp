using System.Collections.Generic;
using System.Linq;
using DataAccess;
using Dominio;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly Contexto _contexto;

    public ClienteRepositorio(Contexto contexto)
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

    public void AdicionarCliente(Cliente cliente)
    {
        const string sql = @"
            INSERT INTO Clientes (Nome, Email)
            OUTPUT INSERTED.ClienteID
            VALUES (@Nome, @Email);";

        using var connection = CriarConexao();
        var idGerado = connection.QuerySingle<int>(sql, cliente);
        cliente.Id = idGerado;
    }

    public void AtualizarCliente(Cliente cliente)
    {
        const string sql = @"
            UPDATE Clientes
            SET
                Nome  = @Nome,
                Email = @Email
            WHERE ClienteID = @Id;";

        using var connection = CriarConexao();
        connection.Execute(sql, cliente);
    }

    public Cliente ObterClientePorNome(string nome)
    {
        const string sql = @"
            SELECT 
                ClienteID AS Id,
                Nome,
                Email
            FROM Clientes
            WHERE Nome = @Nome;";

        using var connection = CriarConexao();

        var cliente = connection.QuerySingleOrDefault<Cliente>(
            sql,
            new { Nome = nome }
        );

        return cliente;
    }

    public void RemoverCliente(Cliente cliente)
    {
        const string sql = @"
            DELETE FROM Clientes
            WHERE ClienteID = @Id;";

        using var connection = CriarConexao();
        connection.Execute(sql, new { Id = cliente.Id });
    }
}
