

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Middlewares;
using UserManagementAPI.Repositories;
using UserManagementAPI.Auth;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

// Repo
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

// Token options from config
builder.Services.Configure<TokenAuthOptions>(builder.Configuration.GetSection("Auth"));

var app = builder.Build();

/*
 * Required order per your assignment:
 * 1) Error-handling (first)
 * 2) Authentication (next)
 * 3) Logging (last)
 */

// Error-handling middleware (catches everything after it)
app.UseMiddleware<ErrorHandlingMiddleware>();

// Authentication middleware (blocks unauthorized)
app.UseMiddleware<TokenAuthenticationMiddleware>();

// Logging middleware (audits method/path/status after pipeline runs)
app.UseMiddleware<RequestResponseLoggingMiddleware>();

// Swagger & remaining pipeline
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();



