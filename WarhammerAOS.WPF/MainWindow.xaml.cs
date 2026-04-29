using System.Windows;
using System.Windows.Controls;
using WarhammerAOS.Data;
using WarhammerAOS.Registry;
using WarhammerAOS.WPF.ViewModels;

namespace WarhammerAOS.WPF
{
    public partial class MainWindow : Window
    {
        // ── Champs privés ────────────────────────────────────────────
        private MainViewModel _viewModel;
        private MyAppParamManager _params;

        // ── Constructeur ─────────────────────────────────────────────
        public MainWindow()
        {
            InitializeComponent();

            _params = new MyAppParamManager();
            _viewModel = new MainViewModel(_params);
            DataContext = _viewModel;
        }

        // ── Menu ─────────────────────────────────────────────────────

        private void MenuSauvegarder_Click(object sender, RoutedEventArgs e)
        {
            // Force la validation de la ligne en cours d'édition dans la DataGrid
            DataGridProfils.CommitEdit(DataGridEditingUnit.Row, true);

            _viewModel.SauvegarderDonnees();
            MessageBox.Show("Données sauvegardées avec succès.", "Sauvegarde",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void MenuQuitter_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void MenuParametres_Click(object sender, RoutedEventArgs e)
        {
            ParametresWindow fenetre = new ParametresWindow(_params);
            fenetre.Owner = this;
            fenetre.ShowDialog();
        }

        // ── TreeView ─────────────────────────────────────────────────

        private void TreeViewFactions_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is Faction faction)
            {
                _viewModel.SelectedFaction = faction;
                _viewModel.SelectedWarscroll = null;
            }
            else if (e.NewValue is Warscroll warscroll)
            {
                _viewModel.SelectedWarscroll = warscroll;

                // Retrouve la faction parente
                foreach (Faction f in _viewModel.Factions)
                {
                    if (f.Units.Contains(warscroll))
                    {
                        _viewModel.SelectedFaction = f;
                        break;
                    }
                }
            }
        }

        // ── Boutons Faction ──────────────────────────────────────────

        private void BtnAjouterFaction_Click(object sender, RoutedEventArgs e)
        {
            Faction nouvelleFaction = new Faction();
            _viewModel.AjouterFaction(nouvelleFaction);
        }

        private void BtnSupprimerFaction_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedFaction == null)
            {
                MessageBox.Show("Veuillez sélectionner une faction.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Supprimer la faction '{_viewModel.SelectedFaction.Name}' ?",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                _viewModel.SupprimerFaction();
        }

        // ── Boutons Warscroll ────────────────────────────────────────

        private void BtnAjouterWarscroll_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedFaction == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner une faction.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Warscroll nouveauWarscroll = new Warscroll();
            _viewModel.SelectedFaction.AjouterUnite(nouveauWarscroll);
            _viewModel.SelectedWarscroll = nouveauWarscroll;
        }

        private void BtnSupprimerWarscroll_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedWarscroll == null)
            {
                MessageBox.Show("Veuillez sélectionner un warscroll.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Supprimer le warscroll '{_viewModel.SelectedWarscroll.Name}' ?",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                _viewModel.SupprimerWarscroll();
        }

        private void BtnSimuler_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedWarscroll == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un warscroll.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SimulationWindow fenetre = new SimulationWindow(_viewModel.SelectedWarscroll);
            fenetre.Owner = this;
            fenetre.ShowDialog();
        }

        // ── Boutons Profil ───────────────────────────────────────────

        private void BtnAjouterProfil_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedWarscroll == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un warscroll.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ProfilAttaque nouveauProfil = new ProfilAttaque();
            _viewModel.SelectedWarscroll.AjouterProfil(nouveauProfil);
        }

        private void BtnSupprimerProfil_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedWarscroll == null || DataGridProfils.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un profil.", "Attention",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ProfilAttaque profil = (ProfilAttaque)DataGridProfils.SelectedItem;
            _viewModel.SelectedWarscroll.SupprimerProfil(profil);
        }

        // ── Fermeture ────────────────────────────────────────────────

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Voulez-vous sauvegarder avant de quitter ?",
                "Quitter", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                _viewModel.SauvegarderDonnees();
            else if (result == MessageBoxResult.Cancel)
                e.Cancel = true;
        }
    }
}