using System.Windows;
using WarhammerAOS.Registry;
using Microsoft.Win32;

namespace WarhammerAOS.WPF
{
    public partial class ParametresWindow : Window
    {
        // ── Champ privé ──────────────────────────────────────────────
        private MyAppParamManager _params;

        // ── Constructeur ─────────────────────────────────────────────
        public ParametresWindow(MyAppParamManager param)
        {
            InitializeComponent();
            _params = param;
            DataContext = _params;
        }

        // ── Événements des boutons ───────────────────────────────────

        private void BtnParcourir_Click(object sender, RoutedEventArgs e)
        {
            // Ouvre une boîte de dialogue pour choisir un dossier
            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Title = "Choisir le dossier de données";

            if (dialog.ShowDialog() == true)
            {
                _params.DataFolderPath = dialog.FolderName;
            }
        }

        private void BtnOK_Click(object sender, RoutedEventArgs e)
        {
            // Sauvegarde les paramètres dans le registre et ferme
            _params.SaveRegistryParams();
            this.Close();
        }

        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            // Ferme sans sauvegarder
            this.Close();
        }
    }
}