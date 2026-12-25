using System;
using Core.Entities;
using Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class BageriAppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<SupplierAddress> SupplierAddresses { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<PostalCode> PostalCodes { get; set; }
    public DbSet<RawMaterial> RawMaterials { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

     protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AddressConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierAddressConfiguration());
        modelBuilder.ApplyConfiguration(new CityConfiguration());
        modelBuilder.ApplyConfiguration(new PostalCodeConfiguration());
        modelBuilder.ApplyConfiguration(new RawMaterialConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierConfiguration());
        
    }
}

