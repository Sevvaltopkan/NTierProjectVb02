using FluentValidation;
using Project.WebApi.Models.RequestModels.OrderDetails;

namespace Project.WebApi.Validators.OrderDetails
{
    public class CreateOrderDetailRequestModelValidator : AbstractValidator<CreateOrderDetailRequestModel>
    {
        public CreateOrderDetailRequestModelValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Sipariş Id 0'dan büyük olmalıdır");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Ürün Id 0'dan büyük olmalıdır");
        }
    }
}

