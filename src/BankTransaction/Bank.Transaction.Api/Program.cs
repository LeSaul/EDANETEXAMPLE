
using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Application.Features.Process;
using Bank.Transaction.Api.External.ServiceBusReceive;
using Bank.Transaction.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SERVICES
builder.Services.AddDbContext<DatabaseService>(options =>
{
    options.UseSqlServer(builder.Configuration["TRANSACTIONSQLDBCONSTR"]);
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();
builder.Services.AddScoped<IProcessService, ProcessService>();
builder.Services.AddSingleton<IProcessService, ProcessService>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(MessageProcessingHandler).Assembly));
builder.Services.AddHostedService<ServiceBusReceiveService>();


var app = builder.Build();

app.Run();