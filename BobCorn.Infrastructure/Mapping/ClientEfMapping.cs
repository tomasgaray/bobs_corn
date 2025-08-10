using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BobCorn.Domain.Entities;


namespace BobCorn.Infrastructure.Mapping;

public class ClientEfMapping : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(x => x.ClientId);
        builder.Property(x => x.ClientId).ValueGeneratedOnAdd();
        builder.HasIndex(x=> x.Email).IsUnique();
        builder.ToTable("Client");
    }
}
