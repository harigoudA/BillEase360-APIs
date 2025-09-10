using BillEase360.Application.Interfaces;
using BillEase360.Infrastructure.Persistence;
using BillEase360.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ?? Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ?? Register DbContext (replace connection string with yours)
builder.Services.AddDbContext<BillEase360Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ?? Register Application Services
builder.Services.AddScoped<IProductService, ProductRepository>();

var app = builder.Build();

// ?? Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
