using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

namespace RestaurantAPIs.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers").RequireAuthorization().WithTags("Customers");

        group.MapGet("/", async (CustomerRepository repo) =>
        {
            var customers = await repo.GetAllCustomersAsync();
            return Results.Ok(customers);
        })
        .WithName("GetAllCustomers");

        group.MapGet("/{id:int}", async (int id, CustomerRepository repo) =>
        {
            var customer = await repo.GetCustomerByIdAsync(id);
            return customer is not null ? Results.Ok(customer) : Results.NotFound(new { message = "Customer not found." });
        }).WithName("GetCustomerById");

        group.MapPost("/", async (Customer customer, CustomerRepository repo) =>
        {
            if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.LastName))
                return Results.BadRequest(new { message = "First name and last name are required." });

            await repo.AddCustomerAsync(customer);
            return Results.Created($"/api/customers/{customer.CustomerID}", customer);
        }).WithName("CreateCustomer");

        group.MapPut("/{id:int}", async (int id, Customer customer, CustomerRepository repo) =>
        {
            if (id != customer.CustomerID)
                return Results.BadRequest(new { message = "Customer ID mismatch." });

            var existing = await repo.GetCustomerByIdAsync(id);
            if (existing is null)
                return Results.NotFound(new { message = "Customer not found." });

            await repo.UpdateCustomerAsync(customer);
            return Results.Ok(customer);
        }).WithName("UpdateCustomer");

        group.MapDelete("/{id:int}", async (int id, CustomerRepository repo) =>
        {
            var existing = await repo.GetCustomerByIdAsync(id);
            if (existing is null)
                return Results.NotFound(new { message = "Customer not found." });

            await repo.DeleteCustomerAsync(id);
            return Results.NoContent();
        }).WithName("DeleteCustomer");
    }
}