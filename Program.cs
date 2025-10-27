using Microsoft.EntityFrameworkCore;
using ApiProducto.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TodoContext>(opt =>
    // opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConexion")));
     opt.UseMySQL(builder.Configuration.GetConnectionString("DefaultConexion")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
     app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



//CONEXIONES:
  //Sql Server: Server=DESKTOP-6T7D4GS;Database=db_empresa; User=admin;Password=admin; TrustServerCertificate=true;
  //Mysql: Server=localhost; Database=db_empresa; User=root; Password=admin;Port=3306;
