using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LibertyQuotePlatform.Domain.Interfaces;
using LibertyQuotePlatform.Domain.Models;
using LibertyQuotePlatform.Domain.Handlers;
using LibertyQuotePlatform.Infrastructure.Opa;
using LibertyQuotePlatform.Infrastructure.Kafka;

using LibertyQuotePlatform.Api.Pipeline;
using LibertyQuotePlatform.Api.Validations;
using LibertyQuotePlatform.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<CorrelationTrackingFilter>();
    options.Filters.Add<ValidatorGuardFilter>();
    options.Filters.Add<ExceptionInterceptorFilter>();
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();