using BobCorn.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BobCorn.Infrastructure.Mapping
{
    public class ItemEfMapping : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.HasKey(x => x.ItemId);
            builder.Property(x => x.ItemId).ValueGeneratedOnAdd();
            builder.ToTable("Item");
            //Default item
            builder.HasData(new Item
            {
                ItemId = Guid.NewGuid(),
                Name = "Corn",
                PhotoUrl = "https://www.shutterstock.com/image-photo/fresh-corn-isolated-on-white-600nw-2567133877.jpg",
                Price  = 0.5
            });
        }
    }
}
