using BobCorn.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobCorn.Infrastructure.Mapping;

public class OrderLineEfMapping : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.HasKey(x => new { x.LineId, x.OrderId });
        builder.Property(x => x.LineId).ValueGeneratedOnAdd();
        builder.HasOne(x => x.Order).WithMany(x=> x.Lines).HasForeignKey(x => x.OrderId);
        builder.ToTable("OrderLine");
    }
}
