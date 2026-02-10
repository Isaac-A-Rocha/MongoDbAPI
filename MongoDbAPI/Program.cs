using Microsoft.AspNetCore.Cors.Infrastructure;
using MongoDbAPI.Data;
using MongoDbAPI.Domain.Contracts;
using MongoDbAPI.Extensions;
using MongoDbAPI.Service;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureCors(builder.Configuration);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<AppDbContext>();
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection
    ("MongoDB"));
builder.Services.AddScoped<IProdutoService, ProdutoService>();

var app = builder.Build();
app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
