using FluentValidation;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Validators;

public class ReservationValidator : AbstractValidator<Reservation>
{
    public ReservationValidator()
    {
        RuleFor(r => r.CustomerID)
            .GreaterThan(0).WithMessage("Customer ID must be greater than zero.");

        RuleFor(r => r.RestaurantID)
            .GreaterThan(0).WithMessage("Restaurant ID must be greater than zero.");

        RuleFor(r => r.PartySize)
            .InclusiveBetween(1, 20).WithMessage("Party size must be between 1 and 20.");

        RuleFor(r => r.ReservationDate)
            .GreaterThan(DateTime.Now).WithMessage("Reservation date must be in the future.");
    }
}