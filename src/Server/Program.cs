using Microsoft.EntityFrameworkCore;
using Shared;

var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetValue<string>("DB_CONNECTION") 
    ?? "Server=localhost,1433;Database=master;User Id=sa;Password=Your_password123;TrustServerCertificate=true;";
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseSqlServer(connString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opts => opts.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors();

app.MapGet("/api/products", async (AppDbContext db) =>
    Results.Ok(await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync()));

app.MapGet("/api/products/{id:int}", async (int id, AppDbContext db) =>
{
    var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return p is null ? Results.NotFound() : Results.Ok(p);
});

app.MapPost("/api/products", async (Product p, AppDbContext db) =>
{
    db.Products.Add(p);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{p.Id}", p);
});

app.MapPut("/api/products/{id:int}", async (int id, Product updated, AppDbContext db) =>
{
    var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
    if (p is null) return Results.NotFound();
    p.Name = updated.Name; p.Price = updated.Price; p.Stock = updated.Stock;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/products/{id:int}", async (int id, AppDbContext db) =>
{
    var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
    if (p is null) return Results.NotFound();
    db.Remove(p);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();