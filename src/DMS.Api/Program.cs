using DMS.Api.Configuration;
using DMS.DocumentGeneration;
using DMS.Printing;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(LogBootstrap.ConfigureLogging);

builder.Services.AddDocumentGeneration();
builder.Services.AddPrinting(options => builder.Configuration.GetSection("Printing").Bind(options));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
