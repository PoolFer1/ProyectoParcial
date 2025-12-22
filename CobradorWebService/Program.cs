using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configurar CORS para permitir acceso desde navegador
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Habilitar archivos estáticos (para el cliente HTML)
app.UseStaticFiles();

Console.WriteLine("==============================================");
Console.WriteLine("WebService de Cobradores iniciado correctamente");
Console.WriteLine("==============================================");
Console.WriteLine("Endpoints disponibles:");
Console.WriteLine("   GET    http://localhost:5000/api/cobradores");
Console.WriteLine("   GET    http://localhost:5000/api/cobradores/{id}");
Console.WriteLine("   POST   http://localhost:5000/api/cobradores");
Console.WriteLine("   PUT    http://localhost:5000/api/cobradores/{id}");
Console.WriteLine("   DELETE http://localhost:5000/api/cobradores/{id}");
Console.WriteLine("==============================================");

app.Run();