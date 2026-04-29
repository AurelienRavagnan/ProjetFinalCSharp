using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WarhammerAOS.Data
{
    public class Faction : INotifyPropertyChanged
    {
        // Private fields
        private string _name;
        private string _allegiance;
        private string _logoPath;
        private DateTime _creationDate;
        private ObservableCollection<Warscroll> _units;

        // Public properties
        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(); }
        }

        public string Allegiance
        {
            get { return _allegiance; }
            set { _allegiance = value; OnPropertyChanged(); }
        }

        public string LogoPath
        {
            get { return _logoPath; }
            set { _logoPath = value; OnPropertyChanged(); }
        }

        public DateTime CreationDate
        {
            get { return _creationDate; }
            set { _creationDate = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Warscroll> Units
        {
            get { return _units; }
            set { _units = value; OnPropertyChanged(); }
        }

        // Constructors
        public Faction()
        {
            _name = "Unknown";
            _allegiance = "Neutral";
            _logoPath = "default_logo.png";
            _creationDate = DateTime.Now;
            _units = new ObservableCollection<Warscroll>();
        }

        public Faction(string name, string allegiance, string logoPath, DateTime creationDate)
        {
            _name = name;
            _allegiance = allegiance;
            _logoPath = logoPath;
            _creationDate = creationDate;
            _units = new ObservableCollection<Warscroll>();
        }

        // Methods
        public void AjouterUnite(Warscroll warscroll)
        {
            if (warscroll == null) throw new ArgumentNullException(nameof(warscroll));
            _units.Add(warscroll);
        }

        public void SupprimerUnite(Warscroll warscroll)
        {
            if (warscroll == null) throw new ArgumentNullException(nameof(warscroll));
            _units.Remove(warscroll);
        }

        public override string ToString()
        {
            return $"Faction: {Name}, Allegiance: {Allegiance}, Created on: {CreationDate.ToShortDateString()}";
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}