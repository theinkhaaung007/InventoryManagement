using InventoryManagement.DataAccess;
using InventoryManagement.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddScoped<IDbContext, DatabaseContext>();
builder.Services.AddDbContext<DatabaseContext>(option =>
{
    option.UseSqlServer(ConfigManager.GetConnection()).UseLazyLoadingProxies();
});

var types = Assembly.Load("InventoryManagement").GetTypes();
var interfaces = types.Where(x => x.IsInterface && !x.Name.Equals("IReadWriteRepositoryBase")).ToList();
foreach(var iFace in interfaces)
{
    var repository = types.Where(x => iFace.IsAssignableFrom(x) && !x.IsInterface).FirstOrDefault();
    if(repository != null)
    {
        builder.Services.AddScoped(iFace, repository);
    }
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
