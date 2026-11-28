namespace P8Maui.Models;

// Représente une pizza reçue depuis l'API P5AspEntity
public class Pizza
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsGlutenFree { get; set; }
}
