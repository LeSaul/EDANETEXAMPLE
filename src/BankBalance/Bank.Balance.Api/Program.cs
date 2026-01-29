using Bank.Balance.Api.Application.Database;
using Bank.Balance.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<DatabaseService>(options => options.UseSqlServer(builder.Configuration["BALANCESQLDBCONSTR"]));
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

app.Run();