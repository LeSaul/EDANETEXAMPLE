using Bank.Transfer.Api.Application.Database;
using Bank.Transfer.Api.Persistence.Database;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DatabaseService>(options => options.UseSqlServer(builder.Configuration["TRANSFERDBCONSTR"]));
builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

app.Run();