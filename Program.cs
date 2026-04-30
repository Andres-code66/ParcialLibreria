using Microsoft.EntityFrameworkCore;
using ParcialLibreria.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("LibreriaDB"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Parcial Libreria -ANDRES",
        Version = "v1",
        Description = "API de gestion de libros y librerias"
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Parcial Libreria v1");
    c.RoutePrefix = "swagger";
});

app.MapControllers();
app.Run("http://localhost:5000");
