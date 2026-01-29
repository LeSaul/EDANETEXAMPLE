using Bank.Notification.Api.Application.Database;
using Bank.Notification.Api.Domain.Entities.Notification;
using Bank.Transfer.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

app.Run();