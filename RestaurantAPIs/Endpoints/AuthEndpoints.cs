using RestaurantAPIs.Models;
using RestaurantAPIs.Services;

namespace RestaurantAPIs.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/login", (LoginRequest request, AuthService authService) =>
        {
            var token = authService.Authenticate(request);
            return token is not null
                ? Results.Ok(new { token })
                : Results.Unauthorized();
        });
    }
}