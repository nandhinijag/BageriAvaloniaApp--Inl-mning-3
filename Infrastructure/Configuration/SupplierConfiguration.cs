using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
       builder.ToTable("suppliers");

                builder.Property(s => s.Id)
                        .HasColumnName("id");

                builder.Property(s => s.SupplierName)
                        .HasColumnName("suppliername")
                        .HasMaxLength(80)
                        .IsUnicode(false)
                        .IsRequired();

                builder.HasIndex(s => s.SupplierName).IsUnique();

                builder.Property(s => s.ContactPerson)
                        .HasColumnName("contactperson")
                        .HasMaxLength(80)
                        .IsUnicode(false)
                        .IsRequired();
                builder.Property(s => s.Email)
                        .HasColumnName("email")
                        .HasMaxLength(128)
                        .IsUnicode(false)
                        .IsRequired();
                builder.HasIndex(s => s.Email).IsUnique();
                builder
                        .Property(s => s.Phone)
                        .HasColumnName("phone");

                builder
                    .HasMany(s => s.RawMaterials)
                    .WithOne(s => s.Supplier)
                    .HasForeignKey(f => f.SupplierId)
                    .OnDelete(DeleteBehavior.SetNull);

                
}
}
