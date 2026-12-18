using System.ComponentModel.DataAnnotations;
using Crm.Api.Data;
using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomers(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers").RequireAuthorization();

        group.MapGet("/", async (CrmDbContext db, string? search, int page = 1, int pageSize = 20) =>
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = db.Customers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.Name.Contains(search) || c.Email.Contains(search)
                                         || (c.Company != null && c.Company.Contains(search)));

            var total = await query.CountAsync();
            var items = await query.OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Results.Ok(new PagedResult<Customer>(items, total, page, pageSize));
        });

        group.MapGet("/summary", async (CrmDbContext db) => new Summary(
            await db.Customers.CountAsync(),
            await db.Customers.CountAsync(c => c.Status == CustomerStatus.Lead),
            await db.Customers.CountAsync(c => c.Status == CustomerStatus.Active),
            await db.Customers.CountAsync(c => c.Status == CustomerStatus.Inactive)));

        group.MapPost("/", async (CustomerRequest request, CrmDbContext db) =>
        {
            if (Validate(request) is { } errors) return Results.ValidationProblem(errors);
            if (await db.Customers.AnyAsync(c => c.Email == request.Email)) return Results.Conflict();

            var customer = new Customer { Name = request.Name, Email = request.Email };
            Apply(customer, request);
            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            return Results.Created($"/api/customers/{customer.Id}", customer);
        });

        group.MapPut("/{id:int}", async (int id, CustomerRequest request, CrmDbContext db) =>
        {
            if (Validate(request) is { } errors) return Results.ValidationProblem(errors);
            var customer = await db.Customers.FindAsync(id);
            if (customer is null) return Results.NotFound();
            if (await db.Customers.AnyAsync(c => c.Id != id && c.Email == request.Email)) return Results.Conflict();

            Apply(customer, request);
            await db.SaveChangesAsync();
            return Results.Ok(customer);
        });

        group.MapDelete("/{id:int}", async (int id, CrmDbContext db) =>
        {
            var deleted = await db.Customers.Where(c => c.Id == id).ExecuteDeleteAsync();
            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        }).RequireAuthorization(policy => policy.RequireRole(Roles.Admin));
    }

    private static void Apply(Customer customer, CustomerRequest request)
    {
        customer.Name = request.Name;
        customer.Email = request.Email;
        customer.Phone = request.Phone;
        customer.Company = request.Company;
        customer.Status = request.Status;
    }

    private static Dictionary<string, string[]>? Validate(CustomerRequest r)
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(r.Name) || r.Name.Length > 100)
            errors["name"] = ["Name is required (100 characters maximum)."];
        if (string.IsNullOrWhiteSpace(r.Email) || !new EmailAddressAttribute().IsValid(r.Email))
            errors["email"] = ["A valid email is required."];
        if (r.Phone?.Length > 20) errors["phone"] = ["Phone is too long."];
        if (r.Company?.Length > 100) errors["company"] = ["Company is too long."];
        return errors.Count == 0 ? null : errors;
    }
}
