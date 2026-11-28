# TP ASP.NET Core + .NET MAUI — Solution POOAspEntity

TP réalisé dans le cadre du cours .NET — Chapitre 8 : Entity Framework Core et bases de données.

---

## Structure de la solution

```
POOAspEntity/
├── P5AspEntity/     → API minimale ASP.NET Core + Entity Framework Core
└── P8Maui/          → Application mobile .NET MAUI
```

---

## P5AspEntity — API minimale + EF Core

API REST minimaliste qui expose des opérations CRUD sur des pizzas, persistées dans une base SQLite via Entity Framework Core.

### Prérequis

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

### Lancement

```bash
cd P5AspEntity
dotnet run --launch-profile http
```

L'API démarre sur **http://localhost:5000**.

### Endpoints

| Méthode | Route                  | Description                    |
|---------|------------------------|--------------------------------|
| GET     | `/pizzas`              | Lister toutes les pizzas       |
| GET     | `/pizzas/{id}`         | Obtenir une pizza par son id   |
| GET     | `/pizzas/glutenfree`   | Lister les pizzas sans gluten  |
| POST    | `/pizzas`              | Créer une nouvelle pizza       |
| PUT     | `/pizzas/{id}`         | Modifier une pizza existante   |
| DELETE  | `/pizzas/{id}`         | Supprimer une pizza            |

### Exemple de corps JSON (POST / PUT)

```json
{
  "name": "Margherita",
  "isGlutenFree": false
}
```

### Architecture

```
P5AspEntity/
├── Models/
│   └── Pizza.cs        → Entité EF Core
├── Data/
│   └── PizzaDb.cs      → DbContext SQLite
└── Program.cs          → Configuration et endpoints
```

La base de données `pizzas.db` est créée automatiquement au premier démarrage.

---

## P8Maui — Application mobile .NET MAUI

Application multiplateforme (Android, iOS, Windows) qui consomme l'API P5AspEntity pour gérer une liste de pizzas.

### Prérequis

- Visual Studio 2022+ avec la charge de travail **.NET MAUI**
- P5AspEntity lancé sur le port 5000

### Lancement

Ouvrir `POOAspEntity.slnx` dans Visual Studio, définir **P8Maui** comme projet de démarrage, choisir la cible (Windows Machine, Android Emulator…) et lancer.

### Fonctionnalités

- Affichage de la liste des pizzas chargée depuis l'API
- Ajout d'une pizza via un formulaire (nom + option sans gluten)
- Suppression d'une pizza avec confirmation
- Bouton d'actualisation manuelle
- Gestion des erreurs réseau (message si l'API est inaccessible)

### Architecture

```
P8Maui/
├── Models/
│   └── Pizza.cs            → Modèle de données côté client
├── Services/
│   └── PizzaService.cs     → Appels HTTP vers P5AspEntity
├── MainPage.xaml           → Interface utilisateur
└── MainPage.xaml.cs        → Logique de la page
```

---

## Tester les deux projets ensemble

1. Démarrer **P5AspEntity** : `dotnet run --launch-profile http` dans `P5AspEntity/`
2. Lancer **P8Maui** depuis Visual Studio
3. L'app charge automatiquement les pizzas depuis l'API au démarrage
