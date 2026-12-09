using Lavanderia.Data;
using Lavanderia.Modules.Lavanderia;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(option => {
    option.UseNpgsql(builder.Configuration.GetConnectionString("postgresConnection"));
});

builder.Services.AddLavanderiaModule();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

app.Run("http://localhost:3000");