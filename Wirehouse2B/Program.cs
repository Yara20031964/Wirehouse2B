using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Domain;
using Wirehouse2B.Data;
using Wirehouse2B.Repositories;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services;
using Wirehouse2B.Services.Interfaces;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Implementations;
using Wirehouse2B.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// DbContext - LocalDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=WarehouseDb;Trusted_Connection=True;"));

// Repositories
builder.Services.AddScoped<IPickingRepository, PickingRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<ITransferRepository, TransferRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IBoxRepository, BoxRepository>();
builder.Services.AddScoped<ILotRepository, LotRepository>();


// Services
builder.Services.AddScoped<IPickingService, PickingService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<ITransferService, TransferService>();
builder.Services.AddScoped<IBoxService, BoxService>();
builder.Services.AddScoped<ILotService, LotService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
     });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// create DB + seed small warehouses list if empty
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    db.Database.Migrate(); // run migrations (ensure migrations exist)

    if (!db.Warehouses.Any())
    {
        db.Warehouses.AddRange(new List<Warehouse>
        {
            new Warehouse { name = "Main Warehouse" },
            new Warehouse { name = "Secondary Warehouse" },
            new Warehouse { name = "Cairo Branch" },
            new Warehouse { name = "Alexandria Branch" }
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
