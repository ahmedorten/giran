using FluentValidation;
using Giran.Application.Dtos;

namespace Giran.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100)
            .Matches("[A-Za-z]").WithMessage("Password must contain at least one letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one number.");
        RuleFor(x => x.Role)
            .Must(role => string.IsNullOrWhiteSpace(role) ||
                          role.Equals("Resident", StringComparison.OrdinalIgnoreCase) ||
                          role.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Role must be Resident or Manager.");
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class CreateBuildingRequestValidator : AbstractValidator<CreateBuildingRequest>
{
    public CreateBuildingRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(250);
        RuleFor(x => x.City).MaximumLength(80);
        RuleFor(x => x.MonthlyFee).GreaterThanOrEqualTo(0).LessThan(1000000);
    }
}

public class UpdateBuildingRequestValidator : AbstractValidator<UpdateBuildingRequest>
{
    public UpdateBuildingRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(250);
        RuleFor(x => x.MonthlyFee).GreaterThanOrEqualTo(0).LessThan(1000000);
    }
}

public class CreateUnitRequestValidator : AbstractValidator<CreateUnitRequest>
{
    public CreateUnitRequestValidator()
    {
        RuleFor(x => x.Number).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Floor).InclusiveBetween(-3, 100);
        RuleFor(x => x.Rooms).InclusiveBetween(0, 50).When(x => x.Rooms.HasValue);
        RuleFor(x => x.MonthlyFeeOverride).GreaterThanOrEqualTo(0).When(x => x.MonthlyFeeOverride.HasValue);
    }
}

public class AddResidentRequestValidator : AbstractValidator<AddResidentRequest>
{
    public AddResidentRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(120);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.UnitId).NotEmpty();
    }
}

public class JoinBuildingRequestValidator : AbstractValidator<JoinBuildingRequest>
{
    public JoinBuildingRequestValidator()
    {
        RuleFor(x => x.JoinCode).NotEmpty().Length(4, 12);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(120);
    }
}

public class GenerateDuesRequestValidator : AbstractValidator<GenerateDuesRequest>
{
    public GenerateDuesRequestValidator()
    {
        RuleFor(x => x.Period)
            .Matches(@"^\d{4}-(0[1-9]|1[0-2])$")
            .When(x => !string.IsNullOrWhiteSpace(x.Period))
            .WithMessage("Period must use the yyyy-MM format.");
        RuleFor(x => x.AmountOverride).GreaterThan(0).When(x => x.AmountOverride.HasValue);
    }
}

public class RecordPaymentRequestValidator : AbstractValidator<RecordPaymentRequest>
{
    public RecordPaymentRequestValidator()
    {
        RuleFor(x => x.DueId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).LessThan(1000000);
        RuleFor(x => x.Method).NotEmpty();
    }
}

public class CreateExpenseRequestValidator : AbstractValidator<CreateExpenseRequest>
{
    public CreateExpenseRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Amount).GreaterThan(0).LessThan(10000000);
        RuleFor(x => x.Category).NotEmpty();
    }
}

public class CreateMaintenanceRequestValidator : AbstractValidator<CreateMaintenanceRequest>
{
    public CreateMaintenanceRequestValidator()
    {
        RuleFor(x => x.BuildingId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(5).MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(10).MaximumLength(2000);
    }
}

public class CreateAnnouncementRequestValidator : AbstractValidator<CreateAnnouncementRequest>
{
    public CreateAnnouncementRequestValidator()
    {
        RuleFor(x => x.BuildingId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(4).MaximumLength(150);
        RuleFor(x => x.Body).NotEmpty().MinimumLength(10).MaximumLength(4000);
    }
}
