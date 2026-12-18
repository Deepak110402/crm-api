namespace Crm.Api.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Sales = "Sales";
}

public enum CustomerStatus { Lead, Active, Inactive }

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public required string Role { get; set; }
}

public class Customer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public CustomerStatus Status { get; set; } = CustomerStatus.Lead;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
