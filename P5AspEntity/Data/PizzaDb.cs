using Microsoft.EntityFrameworkCore;
using P5AspEntity.Models;

namespace P5AspEntity.Data;

// Contexte EF Core qui gère la table Pizzas dans SQLite
public class PizzaDb : DbContext
{
    public PizzaDb(DbContextOptions<PizzaDb> options) : base(options) { }

    public DbSet<Pizza> Pizzas => Set<Pizza>();
}
