using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierAddressConfiguration : IEntityTypeConfiguration<SupplierAddress>
{
        public void Configure(EntityTypeBuilder<SupplierAddress> builder)
        {
                builder.ToTable("supplieraddresses");

                builder.HasKey(sa => new
                {
                        sa.SupplierId,
                        sa.AddressId
                });
                builder.Property(sa => sa.SupplierId)
                        .HasColumnName("supplier_id")
                        .HasMaxLength(80)
                        .IsUnicode(false)
                        .IsRequired();
                builder.Property(sa => sa.AddressId)
                        .HasColumnName("address_id")
                        .HasMaxLength(80)
                        .IsUnicode(false)
                        .IsRequired();
                builder.HasOne(sa => sa.Supplier)
                       .WithMany(s => s.Addresses)
                       .HasForeignKey(sa => sa.SupplierId)
                       .OnDelete(DeleteBehavior.Cascade);

                builder.HasOne(sa => sa.Address)
                       .WithMany(a => a.Suppliers)
                      .HasForeignKey(sa => sa.AddressId)
                      .OnDelete(DeleteBehavior.Cascade);


        }
}
