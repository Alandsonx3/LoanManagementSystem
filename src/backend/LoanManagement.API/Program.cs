using LoanManagement.Application.Interface;
using LoanManagement.Application.Services;
using LoanManagement.Infrastructure.Data;
using LoanManagement.Infrastructure.Migrations;
using LoanManagement.Infrastructure.Repositories.Implement;
using LoanManagement.Infrastructure.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using FluentMigrator.Runner;
using System.Reflection;
using LoanManagement.API.Configuration;


var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogConfig();

// Add services to the container.

builder.Services.AddControllers();

var connectionString = builder.Configuration["MSSQLServerSQLConnection:MSSQLServerSQLConnectionString"];

// Add dbcontext EF
builder.Services.AddDbContext<SqlContext>(options => 
    options.UseSqlServer(connectionString));

// Connect fluent migrator on database sqlserver
builder.Services.AddFluentMigratorCore().ConfigureRunner(options =>
{
    options.AddSqlServer()
    .WithGlobalConnectionString(connectionString)
    .ScanIn(Assembly.Load("LoanManagement.Infrastructure")).For.All();
});

builder.Services.AddScoped<IServiceEquipment, ServiceEquipment>();
builder.Services.AddScoped<IServiceOrder, ServiceOrder>();
builder.Services.AddScoped<IServiceUpdateOrder, ServiceUpdateOrder>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

var app = builder.Build();

// Configuration migration database with fluent migrator
var serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
builder.Services.Migrate(builder.Configuration, serviceScope.ServiceProvider);

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run(); 