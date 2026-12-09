using Ecommerce.Application.Data;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Ecommerce.API.Repositories.Interfaces;
using Ecommerce.API.Repositories.Implementations;
using Ecommerce.API.Services.Interfaces;
using Ecommerce.API.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Test database connection
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ECommerceDbContext>();

    Console.WriteLine(
        $"Database Connected: {dbContext.Database.CanConnect()}");
}

// Configure HTTP request pipeline
app.MapOpenApi();
app.MapScalarApiReference();
app.UseCors("AllowAngular");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();