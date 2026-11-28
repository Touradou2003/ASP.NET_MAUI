using P8Maui.Models;
using P8Maui.Services;

namespace P8Maui;

public partial class MainPage : ContentPage
{
    private readonly PizzaService _pizzaService = new();

    public MainPage()
    {
        InitializeComponent();
    }

    // Charger la liste au premier affichage de la page
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPizzasAsync();
    }

    // Récupérer et afficher toutes les pizzas depuis l'API
    private async Task LoadPizzasAsync()
    {
        SetLoading(true);
        var pizzas = await _pizzaService.GetPizzasAsync();

        StatusLabel.Text = pizzas.Count == 0
            ? "Aucune pizza trouvée (vérifiez que P5AspEntity est lancé sur le port 5000)."
            : $"{pizzas.Count} pizza(s) chargée(s).";

        PizzaList.ItemsSource = pizzas;
        SetLoading(false);
    }

    // Ajouter une pizza via le formulaire
    private async void OnAddClicked(object? sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlertAsync("Erreur", "Veuillez saisir un nom de pizza.", "OK");
            return;
        }

        var newPizza = new Pizza { Name = name, IsGlutenFree = GlutenFreeCheck.IsChecked };

        SetLoading(true);
        var created = await _pizzaService.AddPizzaAsync(newPizza);
        SetLoading(false);

        if (created is null)
        {
            await DisplayAlertAsync("Erreur", "Impossible d'ajouter la pizza. L'API est-elle démarrée ?", "OK");
            return;
        }

        // Réinitialiser le formulaire et recharger la liste
        NameEntry.Text = string.Empty;
        GlutenFreeCheck.IsChecked = false;
        await LoadPizzasAsync();
    }

    // Supprimer la pizza dont le bouton X a été cliqué
    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Pizza pizza)
        {
            bool confirm = await DisplayAlertAsync(
                "Supprimer",
                $"Supprimer « {pizza.Name} » ?",
                "Oui", "Non");

            if (!confirm) return;

            SetLoading(true);
            bool ok = await _pizzaService.DeletePizzaAsync(pizza.Id);
            SetLoading(false);

            if (!ok)
                await DisplayAlertAsync("Erreur", "Impossible de supprimer la pizza.", "OK");
            else
                await LoadPizzasAsync();
        }
    }

    // Actualiser manuellement la liste
    private async void OnRefreshClicked(object? sender, EventArgs e)
        => await LoadPizzasAsync();

    private void SetLoading(bool loading)
    {
        LoadingIndicator.IsRunning = loading;
        LoadingIndicator.IsVisible = loading;
    }
}
