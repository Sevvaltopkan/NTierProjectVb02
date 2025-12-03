using FluentValidation;
using Project.WebApi.Models.RequestModels.Orders;

namespace Project.WebApi.Validators.Orders
{
    public class UpdateOrderRequestModelValidator : AbstractValidator<UpdateOrderRequestModel>
    {
        public UpdateOrderRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id 0'dan büyük olmalıdır");

            RuleFor(x => x.ShippingAddress)
                .NotEmpty().WithMessage("Teslimat adresi boş olamaz")
                .MaximumLength(500).WithMessage("Teslimat adresi en fazla 500 karakter olabilir");
        }
    }
}

