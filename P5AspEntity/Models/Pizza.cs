namespace P5AspEntity.Models;

// Entité Pizza persistée en base de données via EF Core
public class Pizza
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsGlutenFree { get; set; }
}
