using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RawMaterialConfiguration : IEntityTypeConfiguration<RawMaterial>
{
    public void Configure(EntityTypeBuilder<RawMaterial> builder)
    {
        builder.ToTable("rawmaterials");

        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.ItemNumber)
            .HasColumnName("itemnumber")
            .HasMaxLength(10)
            .IsRequired()
            .IsUnicode(false);
        builder.Property(r => r.ItemName)
            .HasColumnName("itemname")
            .HasMaxLength(15)
            .IsRequired()
            .IsUnicode(false);

        builder.Property(r => r.QuantityInStock).HasColumnName("quantityinstock");

        builder
            .Property(r => r.PricePerKg)
            .HasColumnName("priceperkg")
            .HasPrecision(18, 2)
            .IsRequired();
        builder
            .Property(r => r.SupplierId)
            .HasColumnName("supplier_id");

        builder.ToTable(r => r.HasCheckConstraint(
            "CK_RawMaterial_Price_NonNegative",
            "priceperkg >= 0"
        ));
    }
}
