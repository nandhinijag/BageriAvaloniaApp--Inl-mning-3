using System;
using System.Reflection;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Client.Factories;

public class DatabaseDesignTimeFactory : IDesignTimeDbContextFactory<BageriAppDbContext>
{
    public BageriAppDbContext CreateDbContext(string[] args)
    {
        var host = Host.CreateApplicationBuilder();
        host.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly());

        var connectionString = host.Configuration.GetConnectionString("pgsql");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'pgsql' was not found in Client User Secrets.");
        }

        var builder = new DbContextOptionsBuilder<BageriAppDbContext>();
        builder.UseNpgsql(connectionString);

        return new BageriAppDbContext(builder.Options);
    }

}
