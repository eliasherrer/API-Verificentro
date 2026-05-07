using Microsoft.EntityFrameworkCore;

using Test2.Context;
using Test2.DTOs;
using Test2.Mappers;
using Test2.Models;
using Test2.Repository;
using Test2.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Mapper
builder.Services.AddAutoMapper(typeof(MappingProfile));
//Entity
builder.Services.AddDbContext<VerificentroContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("AutoConnection"));
});

//Servicios 

builder.Services.AddKeyedScoped<ICommunService<PagoDto, PagoInsertDto, PagoUpdateDto>, PagoService>("PagoService");
builder.Services.AddKeyedScoped<ICommunService<AutoDto, AutoInsertDto, AutoUpdateDto>, AutoService>("AutoService");
builder.Services.AddScoped<IRepository<Pago>, PagoRepository>();
builder.Services.AddScoped<IRepository<Auto>, AutoRepository>();

//builder.Services.AddScoped<VerificentroContext, >();

builder.Services.AddControllers();


//builder.Services.AddKeyedScoped<ICommunService<ProductDto, ProductInsertDto, ProductUpdateDto>, ProductService>("productService");
//builder.Services.AddScoped<IRepository<Product>, ProductRepository>();

////Mapper

//builder.Services.AddAutoMapper(typeof(MappingProfile));

////Entity
//builder.Services.AddControllers();

//builder.Services.AddDbContext<StoreContext>(options =>
//{
//    options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection"));
//});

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
