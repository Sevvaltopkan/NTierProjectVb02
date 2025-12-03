using FluentValidation;
using Project.WebApi.Models.RequestModels.AppUserProfiles;

namespace Project.WebApi.Validators.AppUserProfiles
{
    public class CreateAppUserProfileRequestModelValidator : AbstractValidator<CreateAppUserProfileRequestModel>
    {
        public CreateAppUserProfileRequestModelValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("Ad boş olamaz")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Soyad boş olamaz")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir");
        }
    }
}

