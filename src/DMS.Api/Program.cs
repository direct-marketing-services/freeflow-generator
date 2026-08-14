using DMS.Api.Configuration;
using DMS.Api.Validation;
using DMS.DocumentGeneration;
using DMS.Printing;
using FluentValidation;
using FluentValidation.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

ConnectionStringSecurityValidator.ValidateConfiguration(builder.Configuration);

builder.Host.UseSerilog(LogBootstrap.ConfigureLogging);

builder.Services.AddDocumentGeneration();
builder.Services.AddPrinting(options => builder.Configuration.GetSection("Printing").Bind(options));

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<GenerationRequestValidator>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.ContentSecurityPolicy = "default-src 'self'";
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
