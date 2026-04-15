using EcommerceAPI.Database;
using EcommerceAPI.Repositories;

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Ecommerce API",
        Version = "v1",
        Description = "REST API untuk sistem e-commerce sederhana. Mencakup operasi CRUD untuk Customers, Products, dan Orders.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Muhammad Ilham Fajri",
            Email = "ifajri653@gmail.com"
        }
    });
});

// DbContext
builder.Services.AddSingleton<DbContext>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<OrderRepository>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();