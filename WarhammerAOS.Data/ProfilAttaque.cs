using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WarhammerAOS.Data
{
    public class ProfilAttaque : INotifyPropertyChanged
    {
        // private fields
        private string _weaponNames;
        private int _range;
        private string _attacks;
        private int _hit;
        private int _wound;
        private int _rend;
        private string _damage;
        private int _nombreFigurines;
        private Warscroll? _warscrollParent;

        // public properties
        public string WeaponNames
        {
            get => _weaponNames;
            set { _weaponNames = value; OnPropertyChanged(); }
        }

        public int Range
        {
            get => _range;
            set { _range = value; OnPropertyChanged(); }
        }

        public string Attacks
        {
            get => _attacks;
            set { _attacks = value; OnPropertyChanged(); }
        }

        public int Hit
        {
            get => _hit;
            set { _hit = value; OnPropertyChanged(); }
        }

        public int Wound
        {
            get => _wound;
            set { _wound = value; OnPropertyChanged(); }
        }

        public int Rend
        {
            get => _rend;
            set { _rend = value; OnPropertyChanged(); }
        }

        public string Damage
        {
            get => _damage;
            set { _damage = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Nombre de figurines de l'unité utilisant cette arme.
        /// Permet de gérer les unités avec plusieurs profils d'armes différents.
        /// </summary>
        public int NombreFigurines
        {
            get => _nombreFigurines;
            set { _nombreFigurines = value; OnPropertyChanged(); }
        }

        [JsonIgnore]
        public Warscroll? WarscrollParent
        {
            get => _warscrollParent;
            set { _warscrollParent = value; OnPropertyChanged(); }
        }

        // Constructors

        public ProfilAttaque()
        {
            _weaponNames = string.Empty;
            _range = 0;
            _attacks = "1";
            _hit = 4;
            _wound = 4;
            _rend = 0;
            _damage = "1";
            _nombreFigurines = 1;
            _warscrollParent = null;
        }

        public ProfilAttaque(string weaponNames, int range, string attacks,
                             int hit, int wound, int rend, string damage,
                             int nombreFigurines = 1, Warscroll? warscrollParent = null)
        {
            _weaponNames = weaponNames;
            _range = range;
            _attacks = attacks;
            _hit = hit;
            _wound = wound;
            _rend = rend;
            _damage = damage;
            _nombreFigurines = nombreFigurines;
            _warscrollParent = warscrollParent;
        }

        // Methods

        public override string ToString()
        {
            string porteeStr = _range == 0 ? "Mêlée" : $"{_range}\"";
            string rendStr = _rend == 0 ? "-" : _rend.ToString();

            return $"{_weaponNames} | Portée: {porteeStr} | Att: {_attacks} | " +
                   $"Touch: {_hit}+ | Blesse: {_wound}+ | " +
                   $"Rend: {rendStr} | Dégâts: {_damage} | Figs: {_nombreFigurines}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}