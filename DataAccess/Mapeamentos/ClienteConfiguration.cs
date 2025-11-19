using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio;

namespace DataAccess;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes").HasKey(cliente => cliente.Id);

        builder.Property(cliente => cliente.Id).HasColumnName("ClienteID");
        builder.Property(cliente => cliente.Nome).HasColumnName("Nome");
        builder.Property(cliente => cliente.Email).HasColumnName("Email");
    }
}