using Application.Commands.CreateReport;
using FluentValidation;

namespace Application.Validators;

public class CreateReportCommandValidator : AbstractValidator<CreateReportCommand>
{
    public CreateReportCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than 0");
        
        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than 0");
        
        RuleFor(x => x.PeriodFrom)
            .LessThan(x => x.PeriodTo)
            .WithMessage("PeriodFrom must be less than PeriodTo");
        
        RuleFor(x => x.PeriodTo)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("PeriodTo cannot be in the future");
        
        RuleFor(x => x.PeriodFrom)
            .GreaterThan(DateTime.UtcNow.AddYears(-1))
            .WithMessage("Cannot request reports older than 1 year");
    }
}