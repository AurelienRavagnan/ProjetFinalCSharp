using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using WarhammerAOS.Data;
using WarhammerAOS.Registry;

namespace WarhammerAOS.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // ── Champs privés ────────────────────────────────────────────
        private ObservableCollection<Faction> _factions;
        private Faction? _selectedFaction;
        private Warscroll? _selectedWarscroll;
        private MyAppParamManager _params;

        // ── Propriétés publiques ─────────────────────────────────────
        public ObservableCollection<Faction> Factions
        {
            get => _factions;
            set { _factions = value; OnPropertyChanged(); }
        }

        public Faction? SelectedFaction
        {
            get => _selectedFaction;
            set { _selectedFaction = value; OnPropertyChanged(); }
        }

        public Warscroll? SelectedWarscroll
        {
            get => _selectedWarscroll;
            set { _selectedWarscroll = value; OnPropertyChanged(); }
        }

        // ── Constructeur ─────────────────────────────────────────────
        public MainViewModel(MyAppParamManager appParams)
        {
            _params = appParams;
            _factions = new ObservableCollection<Faction>();

            ChargerDonnees();
        }

        // ── Méthodes publiques ───────────────────────────────────────

        /// <summary>
        /// Charge les factions depuis le fichier JSON.
        /// Si le fichier n'existe pas, on démarre avec une collection vide.
        /// </summary>
        public void ChargerDonnees()
        {
            string path = Path.Combine(_params.DataFolderPath, "factions.json");

            if (!File.Exists(path))
                return;

            try
            {
                string json = File.ReadAllText(path);
                var factions = JsonSerializer.Deserialize<ObservableCollection<Faction>>(json);
                if (factions != null)
                    Factions = factions;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement : {ex.Message}");
            }
        }

        /// <summary>
        /// Sauvegarde toutes les factions dans le fichier JSON.
        /// Crée le dossier si il n'existe pas encore.
        /// </summary>
        public void SauvegarderDonnees()
        {
            try
            {
                if (!Directory.Exists(_params.DataFolderPath))
                    Directory.CreateDirectory(_params.DataFolderPath);

                string path = Path.Combine(_params.DataFolderPath, "factions.json");

                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
                };

                string json = JsonSerializer.Serialize(_factions, options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde : {ex.Message}",
                                "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>Ajoute une nouvelle faction à la collection.</summary>
        public void AjouterFaction(Faction faction)
        {
            if (faction == null) throw new ArgumentNullException(nameof(faction));
            _factions.Add(faction);
        }

        /// <summary>Supprime la faction sélectionnée.</summary>
        public void SupprimerFaction()
        {
            if (_selectedFaction == null) return;
            _factions.Remove(_selectedFaction);
            SelectedFaction = null;
        }

        /// <summary>Supprime le warscroll sélectionné de sa faction.</summary>
        public void SupprimerWarscroll()
        {
            if (_selectedWarscroll == null || _selectedFaction == null) return;
            _selectedFaction.SupprimerUnite(_selectedWarscroll!);
            SelectedWarscroll = null;
        }

        // ── INotifyPropertyChanged ───────────────────────────────────
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}