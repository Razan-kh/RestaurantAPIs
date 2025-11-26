using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace RestaurantAPIs.Endpoints;

public static class ReservationEndpoints
{
    public static void MapReservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reservations").RequireAuthorization().WithTags("Reservations");

        // Get all reservations
        group.MapGet("/", async (ReservationRepository repo) =>
        {
            var reservations = await repo.GetAllReservations().ToListAsync();
            return Results.Ok(reservations);
        }).WithName("GetAllReservations");

        // Get reservation by ID
        group.MapGet("/{id:int}", async (int id, ReservationRepository repo) =>
        {
            var reservation = await repo.GetReservationByIdAsync(id);
            return reservation is not null ? Results.Ok(reservation) : Results.NotFound(new { message = "Reservation not found." });
        }).WithName("GetReservationById");

        // Get all reservations by customer
        group.MapGet("/by-customer/{customerId:int}", async (int customerId, ReservationRepository repo) =>
        {
            var reservations = await repo.GetReservationsByCustomer(customerId);
            return Results.Ok(reservations);
        }).WithName("GetReservationsByCustomer");

        // Create a new reservation
        group.MapPost("/", async (Reservation reservation, ReservationRepository repo) =>
        {
            try
            {
                await repo.AddReservationAsync(reservation);
                return Results.Created($"/api/reservations/{reservation.ReservationID}", reservation);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }).WithName("CreateReservation");

        // Update a reservation
        group.MapPut("/{id:int}", async (int id, Reservation reservation, ReservationRepository repo) =>
        {
            if (id != reservation.ReservationID)
                return Results.BadRequest(new { message = "Reservation ID mismatch." });

            try
            {
                await repo.UpdateReservationAsync(reservation);
                return Results.Ok(reservation);
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("UpdateReservation");

        // Delete a reservation
        group.MapDelete("/{id:int}", async (int id, ReservationRepository repo) =>
        {
            try
            {
                await repo.DeleteReservationAsync(id);
                return Results.NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("DeleteReservation");

        group.MapGet("/{reservationId:int}/orders", async (int reservationId, OrderRepository repo) =>
        {
            var orders = await repo.ListOrdersAndMenuItems(reservationId);

            if (orders == null || !orders.Any())
                return Results.NotFound(new { message = "No orders found for this reservation." });

            return Results.Ok(orders);
        }).WithName("ListOrdersAndMenuItems");

        group.MapGet("/{reservationId:int}/menu-items", async (int reservationId, MenuItemRepository repo) =>
        {
            var menuItems = await repo.ListOrderedMenuItems(reservationId);

            if (menuItems == null || !menuItems.Any())
                return Results.NotFound(new { message = "No menu items found for this reservation." });

            return Results.Ok(menuItems);
        })
        .WithName("ListOrderedMenuItems")
        .WithSummary("List all ordered menu items for a specific reservation")
        .WithDescription("Returns a list of menu items that were ordered under the given reservation ID.");
    }
}