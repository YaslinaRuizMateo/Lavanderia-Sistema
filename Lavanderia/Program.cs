using Lavanderia.Data;
using Lavanderia.Modules.Clientes;
using Lavanderia.Modules.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(option => {
    option.UseNpgsql(builder.Configuration.GetConnectionString("postgresConnection"));
});

builder.Services.AddClienteModule();
builder.Services.AddServicioModule();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

app.Run("http://localhost:3000");