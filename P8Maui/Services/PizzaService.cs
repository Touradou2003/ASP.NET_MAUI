using System.Net.Http.Json;
using P8Maui.Models;

namespace P8Maui.Services;

// Service HTTP pour communiquer avec l'API ASP.NET Core P5AspEntity
public class PizzaService
{
    private readonly HttpClient _client;

    // URL de l'API locale (à adapter selon le port de lancement de P5AspEntity)
    private const string BaseUrl = "http://localhost:5000";

    public PizzaService()
    {
        _client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    // Récupérer toutes les pizzas
    public async Task<List<Pizza>> GetPizzasAsync()
    {
        try
        {
            return await _client.GetFromJsonAsync<List<Pizza>>("/pizzas") ?? [];
        }
        catch
        {
            return [];
        }
    }

    // Ajouter une nouvelle pizza
    public async Task<Pizza?> AddPizzaAsync(Pizza pizza)
    {
        var response = await _client.PostAsJsonAsync("/pizzas", pizza);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<Pizza>()
            : null;
    }

    // Supprimer une pizza par son identifiant
    public async Task<bool> DeletePizzaAsync(int id)
    {
        var response = await _client.DeleteAsync($"/pizzas/{id}");
        return response.IsSuccessStatusCode;
    }
}
