using BobCorn.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobCorn.Infrastructure.Mapping;

public class OrderEfMapping : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(x => x.OrderId);
        builder.Property(x => x.OrderId).ValueGeneratedOnAdd();
        builder.HasMany(x=> x.Lines).WithOne(x=> x.Order).HasForeignKey(x=> x.OrderId);
        builder.ToTable("Order");
    }
}