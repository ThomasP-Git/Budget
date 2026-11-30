# 💰 Budget étudiant

Application mobile de **suivi des dépenses** pour étudiants, développée en **C# avec .NET MAUI**.
Elle permet d'ajouter ses dépenses par catégorie, de les supprimer et de voir le total dépensé.

## ✨ Fonctionnalités
- Ajouter une dépense (montant, catégorie, note) avec vérification du montant
- Catégories : Courses, Transport, Loisirs, Logement, Autre
- Liste des dépenses triées de la plus récente à la plus ancienne
- Suppression d'une dépense
- Calcul automatique du total
- Données enregistrées localement dans une base **SQLite** (elles restent après fermeture de l'app)

## 🛠️ Technologies
| | |
|---|---|
| Langage | C# |
| Framework | .NET 10 / .NET MAUI (Android, Windows, iOS, macOS) |
| Architecture | **MVVM** (Model – View – ViewModel) |
| MVVM | CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`) |
| Base de données | SQLite (`sqlite-net-pcl`), accès asynchrone (`async/await`) |
| Requêtes | LINQ (`OrderByDescending`, `Sum`) |

## 📁 Structure
```
Budget/
├── Models/Depense.cs              → la donnée (une dépense = une ligne SQLite)
├── Services/DatabaseService.cs    → lecture / ajout / modification / suppression en base
├── ViewModels/DepensesViewModel.cs→ logique de l'écran (commandes, total, validation)
├── MainPage.xaml                  → l'interface
└── MauiProgram.cs                 → injection de dépendances (service + ViewModel)
```

## ▶️ Lancer le projet
1. Installer **Visual Studio 2026** avec la charge de travail *.NET Multi-platform App UI*
2. Cloner le dépôt : `git clone https://github.com/ThomasP-Git/Budget.git`
3. Ouvrir `Budget.slnx`, choisir *Windows Machine* ou un émulateur Android, puis ▶️

## 🚀 Prochaines étapes
- [ ] Filtrer par catégorie et par mois
- [ ] Graphique des dépenses par catégorie
- [ ] API **ASP.NET Core** + Entity Framework Core pour synchroniser les données
- [ ] Version web (front qui consomme l'API)

## 👤 Auteur
**Thomas Perez** — étudiant en Bachelor informatique à Genève · [GitHub](https://github.com/ThomasP-Git) · [LinkedIn](https://www.linkedin.com/in/thomas-perez-fr/)
