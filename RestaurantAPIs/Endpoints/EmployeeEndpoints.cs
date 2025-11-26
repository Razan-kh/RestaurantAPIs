using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using RestaurantReservation.Db.Repositories;

namespace RestaurantAPIs;

public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/employees").WithTags("Employees");

        // GET /api/employees/managers - List all managers
        group.MapGet("/managers", async (EmployeeRepository repo) =>
        {
            var managers = await repo.ListManagers();
            return Results.Ok(managers);
        }).WithName("ListManagers");

        // GET /api/employees/{employeeId}/average-order-amount
        group.MapGet("/{employeeId:int}/average-order-amount", async (int employeeId, EmployeeRepository repo) =>
        {
            var average = await repo.CalculateAverageOrderAmount(employeeId);
            return Results.Ok(new
            {
                EmployeeId = employeeId,
                AverageOrderAmount = average
            });
        }).WithName("CalculateAverageOrderAmount");
    }
}