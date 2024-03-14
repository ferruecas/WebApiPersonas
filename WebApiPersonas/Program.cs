using Microsoft.EntityFrameworkCore;
using System;
using WebApiPersonas.Models;
using WebApiPersonas.Service;

var builder = WebApplication.CreateBuilder(args);


// crear variable para la cadena de conexion
var connectionString = builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<PruebaTecnicaContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<IPersonaService, PersonaService>();

//cords
builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica",
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();

                      });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("NuevaPolitica");

app.UseAuthorization();

app.MapControllers();

app.Run();
