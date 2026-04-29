using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WarhammerAOS.Data
{
    public class SimulationResult : INotifyPropertyChanged
    {
        // Private fields
        private DateTime _simulationDate;
        private string _weaponName;
        private int _numberDiceRolled;
        private double _moyenne;
        private int _min;
        private int _max;
        private ProfilAttaque? _profilAttaque;

        // Public properties

        public DateTime SimulationDate
        {
            get => _simulationDate;
            set { _simulationDate = value; OnPropertyChanged(); }
        }

        public string WeaponName
        {
            get => _weaponName;
            set { _weaponName = value; OnPropertyChanged(); }
        }

        public int NumberDiceRolled
        {
            get => _numberDiceRolled;
            set { _numberDiceRolled = value; OnPropertyChanged(); }
        }

        public double Moyenne
        {
            get => _moyenne;
            set { _moyenne = value; OnPropertyChanged(); }
        }

        public int Min
        {
            get => _min;
            set { _min = value; OnPropertyChanged(); }
        }

        public int Max
        {
            get => _max;
            set { _max = value; OnPropertyChanged(); }
        }

        [JsonIgnore]
        public ProfilAttaque? ProfilAttaque
        {
            get => _profilAttaque;
            set { _profilAttaque = value; OnPropertyChanged(); }
        }

        // Constructor

        public SimulationResult()
        {
            _simulationDate = DateTime.Now;
            _weaponName = "Unknown";
            _numberDiceRolled = 0;
            _moyenne = 0.0;
            _min = 0;
            _max = 0;
            _profilAttaque = new ProfilAttaque();
        }

        public SimulationResult(string weaponName, int numberDiceRolled, double moyenne, int min, int max, ProfilAttaque? profilAttaque = null)
        {
            _simulationDate = DateTime.Now;
            _weaponName = weaponName;
            _numberDiceRolled = numberDiceRolled;
            _moyenne = moyenne;
            _min = min;
            _max = max;
            _profilAttaque = profilAttaque;
        }

        // public Methods

        public override string ToString()
        {
            return $"{_weaponName} — Moy: {_moyenne:F1} | Min: {_min} | Max: {_max} — {_simulationDate:dd/MM/yyyy}";
        }

        // INotifyPropertyChanged implementation

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
