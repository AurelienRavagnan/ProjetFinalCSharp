using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WarhammerAOS.Data
{
    public class Warscroll : INotifyPropertyChanged
    {
        // private fields
        private string _name;
        private int _points;
        private int _numberFigs;
        private DateTime _upDate;
        private string _imagePath;
        private Faction? _faction;
        private ObservableCollection<ProfilAttaque> _profils;

        // public properties
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public int Points
        {
            get => _points;
            set { _points = value; OnPropertyChanged(); }
        }

        public int NumberFigs
        {
            get => _numberFigs;
            set { _numberFigs = value; OnPropertyChanged(); }
        }

        public DateTime UpDate
        {
            get => _upDate;
            set { _upDate = value; OnPropertyChanged(); }
        }

        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(); }
        }

        [JsonIgnore]
        public Faction? FactionParents
        {
            get => _faction;
            set { _faction = value; OnPropertyChanged(); }
        }


        public ObservableCollection<ProfilAttaque> Profils
        {
            get => _profils;
            set { _profils = value; OnPropertyChanged(); }
        }

        // Constructors

        public Warscroll()
        {
            _name = string.Empty;
            _points = 0;
            _numberFigs = 1;
            _upDate = DateTime.Now;
            _imagePath = string.Empty;
            _faction = null;
            _profils = new ObservableCollection<ProfilAttaque>();
        }

        public Warscroll(string nom, int points, int tailleRegiment, string imagePath, Faction faction)
        {
            _name = nom;
            _points = points;
            _numberFigs = tailleRegiment;
            _upDate = DateTime.Now;
            _imagePath = imagePath;
            _faction = faction;
            _profils = new ObservableCollection<ProfilAttaque>();
        }

        // Methods

        public void AjouterProfil(ProfilAttaque profil)
        {
            if (profil == null) throw new ArgumentNullException(nameof(profil));
            _profils.Add(profil);
        }

        public void SupprimerProfil(ProfilAttaque profil)
        {
            if (profil == null) throw new ArgumentNullException(nameof(profil));
            _profils.Remove(profil);
        }

        public override string ToString()
        {
            return $"{_name} — {_points} pts ({_numberFigs} fig.) — {_profils.Count} arme(s)";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}