using Crm.Api.Data;
using Crm.Api.Models;
using Crm.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuth(this IEndpointRouteBuilder app) =>
        app.MapPost("/api/auth/login", async (LoginRequest request, CrmDbContext db, TokenService tokens) =>
        {
            var user = await db.Users.SingleOrDefaultAsync(u => u.Email == request.Email);
            if (user is null) return Results.Unauthorized();

            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
            return result == PasswordVerificationResult.Failed
                ? Results.Unauthorized()
                : Results.Ok(new LoginResponse(tokens.Create(user), user.Email, user.Role));
        });
}
