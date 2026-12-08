using FluentValidation;

namespace mia3.Models.Validators
{
    public class MechanicValidator : AbstractValidator<Mechanic>
    {
        public MechanicValidator()
        {
            RuleFor(m => m.Name)
                .NotEmpty().WithMessage("Ім'я обов'язкове")
                // Regex: лише літери та пробіли
                .Matches(@"^[a-zA-Zа-яА-ЯіІїЇєЄ\s]+$").WithMessage("Ім'я повинно містити лише літери");

            RuleFor(m => m.HourlyRate)
                .GreaterThan(0).WithMessage("Ставка має бути більшою за нуль");
        }
    }

    public class RepairOrderValidator : AbstractValidator<RepairOrder>
    {
        public RepairOrderValidator()
        {
            RuleFor(o => o.ClientComplaints)
                .NotEmpty().WithMessage("Скарги клієнта мають бути зафіксовані");
        }
    }
}
