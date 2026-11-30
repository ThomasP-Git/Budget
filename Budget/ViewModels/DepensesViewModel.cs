using System;
using System.Collections.Generic;
using Budget.Models;
using Budget.Services;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;


namespace Budget.ViewModels
{
    public partial class DepensesViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        public ObservableCollection<Depense> Depenses { get; } = new();

        [ObservableProperty] private decimal total;

        public DepensesViewModel(DatabaseService db) => _db = db;

        [RelayCommand]
        private async Task Charger()
        {
            Depenses.Clear();
            foreach (var d in await _db.GetAll()) Depenses.Add(d);
            Total = Depenses.Sum(d => d.Montant);
        }

        public List<string> Categories { get; } =
            new() { "Courses", "Transport", "Loisirs", "Logement", "Autre" };

        [ObservableProperty] private string montantTexte = "";
        [ObservableProperty] private string categorie = "Courses";
        [ObservableProperty] private string note = "";

        [RelayCommand]
        private async Task Ajouter()
        {
            if (!decimal.TryParse(MontantTexte.Replace(',', '.'),
                NumberStyles.Number, CultureInfo.InvariantCulture, out var montant)
                || montant <= 0 )
            {
                await Shell.Current.DisplayAlertAsync("Erreur", "Montant invalide", "OK");
                return;
            }

            await _db.Save(new Depense { Montant = montant, Categorie = Categorie, Note = Note });
            MontantTexte = "";
            Note = "";
            await Charger();
        }

        [RelayCommand]
        private async Task Supprimer(Depense d)
        {
            await _db.Delete(d);
            await Charger();
        }
    }
}
