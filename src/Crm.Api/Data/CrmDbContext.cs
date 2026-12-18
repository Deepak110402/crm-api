using Crm.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Data;

public class CrmDbContext(DbContextOptions<CrmDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasIndex(u => u.Email).IsUnique();
        model.Entity<Customer>().HasIndex(c => c.Email).IsUnique();
    }

    /// <summary>Creates the database and the first users. Passwords come from configuration.</summary>
    public void Seed(IConfiguration config)
    {
        Database.EnsureCreated();
        if (Users.Any()) return;

        AddUser("admin@crm.local", Roles.Admin, config["Seed:AdminPassword"]);
        AddUser("sales@crm.local", Roles.Sales, config["Seed:SalesPassword"]);
        SaveChanges();
    }

    private void AddUser(string email, string role, string? password)
    {
        if (string.IsNullOrWhiteSpace(password)) return;
        var user = new User { Email = email, Role = role };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
        Users.Add(user);
    }
}
