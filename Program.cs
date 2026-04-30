using Microsoft.EntityFrameworkCore;
using test.Automapper;
using test.Context;
using test.DTOs;
using test.Models;
using test.Repository;
using test.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddKeyedScoped<ICommunService<ProductDto, ProductInsertDto, ProductUpdateDto>, ProductService>("productService");
builder.Services.AddScoped<IRepository<Product>, ProductRepository>();

//Mapper

builder.Services.AddAutoMapper(typeof(MappingProfile));

//Entity
builder.Services.AddControllers();

builder.Services.AddDbContext<StoreContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection"));
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
