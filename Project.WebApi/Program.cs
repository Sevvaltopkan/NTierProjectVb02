using FluentValidation.AspNetCore;
using Project.Bll.DependencyResolvers;
using Project.WebApi.MapperResolvers;
using Project.WebApi.Validators.Categories;
using Project.WebApi.Validators.AppUsers;
using Project.WebApi.Validators.AppUserProfiles;
using Project.WebApi.Validators.Products;
using Project.WebApi.Validators.Orders;
using Project.WebApi.Validators.OrderDetails;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddFluentValidation(fv =>
{
    fv.RegisterValidatorsFromAssemblyContaining<CreateCategoryRequestModelValidator>();
    fv.RegisterValidatorsFromAssemblyContaining<CreateAppUserRequestModelValidator>();
    fv.RegisterValidatorsFromAssemblyContaining<CreateAppUserProfileRequestModelValidator>();
    fv.RegisterValidatorsFromAssemblyContaining<CreateProductRequestModelValidator>();
    fv.RegisterValidatorsFromAssemblyContaining<CreateOrderRequestModelValidator>();
    fv.RegisterValidatorsFromAssemblyContaining<CreateOrderDetailRequestModelValidator>();
    fv.AutomaticValidationEnabled = true;
});

builder.Services.AddDbContextService(builder.Configuration); //Context class'ının middleware'e eklenmesi
builder.Services.AddRepositoryService(); //Repository servisinin middleware'e eklenmesi
builder.Services.AddManagerService(); //Manager servisinin middleware'e eklenmesi
builder.Services.AddDtoMapperService(); //Dto mapper servisinin middleware'e eklenmesi
builder.Services.AddVmMapperService(); //Vm Mapper servisinin middleware'e eklenmesi

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
