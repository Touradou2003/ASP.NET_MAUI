using Microsoft.EntityFrameworkCore;
using P5AspEntity.Data;
using P5AspEntity.Models;

var builder = WebApplication.CreateBuilder(args);

// Enregistrer le DbContext avec SQLite (fichier local pizzas.db)
builder.Services.AddDbContext<PizzaDb>(opt =>
    opt.UseSqlite("Data Source=pizzas.db"));

builder.Services.AddOpenApi();

var app = builder.Build();

// Créer automatiquement la base de données au démarrage
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PizzaDb>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();

// --- Endpoints CRUD pour les pizzas ---

// GET /pizzas : lister toutes les pizzas
app.MapGet("/pizzas", async (PizzaDb db) =>
    await db.Pizzas.ToListAsync());

// GET /pizzas/{id} : obtenir une pizza par son identifiant
app.MapGet("/pizzas/{id}", async (int id, PizzaDb db) =>
    await db.Pizzas.FindAsync(id) is Pizza pizza
        ? Results.Ok(pizza)
        : Results.NotFound());

// GET /pizzas/glutenfree : lister uniquement les pizzas sans gluten
app.MapGet("/pizzas/glutenfree", async (PizzaDb db) =>
    await db.Pizzas.Where(p => p.IsGlutenFree).ToListAsync());

// POST /pizzas : créer une nouvelle pizza
app.MapPost("/pizzas", async (Pizza pizza, PizzaDb db) =>
{
    db.Pizzas.Add(pizza);
    await db.SaveChangesAsync();
    return Results.Created($"/pizzas/{pizza.Id}", pizza);
});

// PUT /pizzas/{id} : mettre à jour une pizza existante
app.MapPut("/pizzas/{id}", async (int id, Pizza inputPizza, PizzaDb db) =>
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null) return Results.NotFound();

    pizza.Name = inputPizza.Name;
    pizza.IsGlutenFree = inputPizza.IsGlutenFree;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE /pizzas/{id} : supprimer une pizza
app.MapDelete("/pizzas/{id}", async (int id, PizzaDb db) =>
{
    if (await db.Pizzas.FindAsync(id) is Pizza pizza)
    {
        db.Pizzas.Remove(pizza);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
    return Results.NotFound();
});

app.Run();
