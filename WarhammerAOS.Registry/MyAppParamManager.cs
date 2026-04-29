using Microsoft.Win32;

namespace WarhammerAOS.Registry
{
    public class MyAppParamManager
    {
        // Constants
        private const string REGISTRY_KEY = @"Software\WarhammerAOS";

        // Private fields
        private string _dataFolderPath;
        private string _language;
        private string _derniereFaction;

        // Public properties
        public string DataFolderPath
        {
            get => _dataFolderPath;
            set => _dataFolderPath = value;
        }

        public string Language
        {
            get => _language;
            set => _language = value;
        }

        public string DerniereFaction
        {
            get => _derniereFaction;
            set => _derniereFaction = value;
        }

        // Constructor

        public MyAppParamManager()
        {
            _dataFolderPath = @"C:\WarhammerAOS\Data";
            _language = "fr";
            _derniereFaction = string.Empty;

            LoadRegistryParams();
        }

        // Methods

        public void LoadRegistryParams()
        {
            using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(REGISTRY_KEY))
            {
                if (key == null)
                    return;

                _dataFolderPath = key.GetValue("DataFolderPath", _dataFolderPath) as string ?? _dataFolderPath;
                _language = key.GetValue("Language", _language) as string ?? _language;
                _derniereFaction = key.GetValue("DerniereFaction", _derniereFaction) as string ?? _derniereFaction;
            }
        }

        public void SaveRegistryParams()
        {
            using (RegistryKey key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(REGISTRY_KEY))
            {
                if (key == null)
                    return;

                key.SetValue("DataFolderPath", _dataFolderPath);
                key.SetValue("Language", _language);
                key.SetValue("DerniereFaction", _derniereFaction);
            }
        }

        public void ResetToDefaults()
        {
            _dataFolderPath = @"C:\WarhammerAOS\Data";
            _language = "fr";
            _derniereFaction = string.Empty;

            SaveRegistryParams();
        }

        public override string ToString()
        {
            return $"Dossier: {_dataFolderPath} | Langue: {_language} | Dernière faction: {_derniereFaction}";
        }
    }
}