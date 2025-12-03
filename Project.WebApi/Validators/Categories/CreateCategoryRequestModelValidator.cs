using FluentValidation;
using Project.WebApi.Models.RequestModels.Categories;

namespace Project.WebApi.Validators.Categories
{
    public class CreateCategoryRequestModelValidator : AbstractValidator<CreateCategoryRequestModel>
    {
        public CreateCategoryRequestModelValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("Kategori adı boş olamaz")
                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
        }
    }
}

