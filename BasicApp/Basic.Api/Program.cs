using Basic.Business;
using Basic.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Start

// 🔹 Read connection string once
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 🔹 Register EF Core DbContext
builder.Services.AddDbContext<BasicDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(60);
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
    }));

// 🔹 Register Dapper Context (Hybrid Pattern)
builder.Services.AddScoped<DapperContext>();

// 🔹 Register Repository + Manager
builder.Services.AddScoped<IBasicRepository, BasicRepository>();
builder.Services.AddScoped<IBasicManager, BasicManager>();

// 🔹 Add Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// End

var app = builder.Build();

// Configure the HTTP request pipeline. (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
