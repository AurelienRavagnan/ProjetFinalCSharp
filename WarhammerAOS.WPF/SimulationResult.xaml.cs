using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using WarhammerAOS.Data;

namespace WarhammerAOS.WPF
{
    public partial class SimulationWindow : Window
    {
        // ── Champs privés ────────────────────────────────────────────
        private Warscroll _warscroll;
        private List<SimulationResult> _resultats;

        // ── Constructeur ─────────────────────────────────────────────
        public SimulationWindow(Warscroll warscroll)
        {
            InitializeComponent();
            _warscroll = warscroll;
            _resultats = new List<SimulationResult>();

            TxtTitreWarscroll.Text = $"Simulation pour : {_warscroll.Name}";
            TxtNombreFigs.Text = _warscroll.NumberFigs.ToString();

            // Remplir la ComboBox des profils
            CmbProfils.Items.Add("Tous les profils");
            foreach (ProfilAttaque profil in _warscroll.Profils)
                CmbProfils.Items.Add(profil.WeaponNames);
            CmbProfils.SelectedIndex = 0;
        }

        // ── Événements CheckBox Ward ─────────────────────────────────

        private void ChkWard_Checked(object sender, RoutedEventArgs e)
        {
            CmbWard.IsEnabled = true;
        }

        private void ChkWard_Unchecked(object sender, RoutedEventArgs e)
        {
            CmbWard.IsEnabled = false;
        }

        // ── Événements Bonus/Malus ───────────────────────────────────

        private void BtnPlusAttaques_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusAttaques, 1);
        }

        private void BtnMoinsAttaques_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusAttaques, -1);
        }

        private void BtnPlusHit_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusHit, 1);
        }

        private void BtnMoinsHit_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusHit, -1);
        }

        private void BtnPlusWound_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusWound, 1);
        }

        private void BtnMoinsWound_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusWound, -1);
        }

        private void BtnPlusRend_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusRend, 1);
        }

        private void BtnMoinsRend_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusRend, -1);
        }

        private void BtnPlusDegats_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusDegats, 1);
        }

        private void BtnMoinsDegats_Click(object sender, RoutedEventArgs e)
        {
            ModifierValeur(TxtBonusDegats, -1);
        }

        /// <summary>Incrémente ou décrémente la valeur d'un TextBox.</summary>
        private void ModifierValeur(TextBox txt, int delta)
        {
            if (int.TryParse(txt.Text, out int val))
                txt.Text = (val + delta).ToString();
        }

        // ── Calcul ───────────────────────────────────────────────────

        private void BtnCalculer_Click(object sender, RoutedEventArgs e)
        {
            // Validation sauvegarde adverse
            if (!int.TryParse(TxtSauvegarde.Text, out int sauvegarde) || sauvegarde < 2 || sauvegarde > 7)
            {
                MessageBox.Show("Veuillez entrer une sauvegarde valide entre 2 et 7.\n(7 = pas de sauvegarde)",
                                "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Récupération des bonus/malus
            int.TryParse(TxtBonusAttaques.Text, out int bonusAttaques);
            int.TryParse(TxtBonusHit.Text, out int bonusHit);
            int.TryParse(TxtBonusWound.Text, out int bonusWound);
            int.TryParse(TxtBonusRend.Text, out int bonusRend);
            int.TryParse(TxtBonusDegats.Text, out int bonusDegats);

            // Récupération de la ward save
            int? ward = null;
            if (ChkWard.IsChecked == true)
            {
                string wardStr = (CmbWard.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "6";
                ward = int.Parse(wardStr);
            }

            _resultats.Clear();

            // Détermine quels profils calculer
            List<ProfilAttaque> profilsACalculer = new List<ProfilAttaque>();

            if (CmbProfils.SelectedIndex == 0)
            {
                // Tous les profils
                foreach (ProfilAttaque p in _warscroll.Profils)
                    profilsACalculer.Add(p);
            }
            else
            {
                // Profil spécifique — index 0 = "Tous", donc profil = index - 1
                profilsACalculer.Add(_warscroll.Profils[CmbProfils.SelectedIndex - 1]);
            }

            foreach (ProfilAttaque profil in profilsACalculer)
            {
                SimulationResult resultat = CalculerProfil(
                    profil, sauvegarde, ward,
                    bonusAttaques, bonusHit, bonusWound, bonusRend, bonusDegats);
                _resultats.Add(resultat);
            }

            DataGridResultats.ItemsSource = null;
            DataGridResultats.ItemsSource = _resultats;
        }

        private SimulationResult CalculerProfil(ProfilAttaque profil, int sauvegarde, int? ward,
                                                 int bonusAttaques, int bonusHit, int bonusWound,
                                                 int bonusRend, int bonusDegats)
        {
            // Résolution des valeurs D3/D6 avec bonus
            double attaquesParFig = ResoudreValeur(profil.Attacks) + bonusAttaques;
            double degats = ResoudreValeur(profil.Damage) + bonusDegats;

            // Attaques totales
            double attaquesTotales = attaquesParFig * profil.NombreFigurines;

            // Hit effectif — +1 hit = toucher plus facile = seuil plus bas
            int hitEffectif = Math.Max(2, profil.Hit - bonusHit);
            int woundEffectif = Math.Max(2, profil.Wound - bonusWound);
            int rendEffectif = profil.Rend + bonusRend;

            // Probabilités
            double pToucher = Math.Max(0, (7 - hitEffectif)) / 6.0;
            double pBlesser = Math.Max(0, (7 - woundEffectif)) / 6.0;

            // Sauvegarde modifiée par le Rend
            int sauvegardeModifiee = sauvegarde + rendEffectif;
            double pRaterSave;

            if (sauvegardeModifiee > 6)
                pRaterSave = 1.0;
            else
                pRaterSave = (sauvegardeModifiee - 1) / 6.0;

            // Ward save
            double pRaterWard = 1.0;
            if (ward.HasValue)
                pRaterWard = (ward.Value - 1) / 6.0;

            // Dégâts moyens
            double moyenne = attaquesTotales * pToucher * pBlesser * pRaterSave * pRaterWard * degats;

            // Min et Max
            int min = 0;
            int max = (int)Math.Ceiling(attaquesTotales * degats);

            return new SimulationResult(
                weaponName: profil.WeaponNames,
                numberDiceRolled: (int)Math.Round(attaquesTotales),
                moyenne: Math.Round(moyenne, 2),
                min: min,
                max: max,
                profilAttaque: profil
            );
        }

        /// <summary>
        /// Résout une valeur fixe, D3 ou D6.
        /// D3 = moyenne 2, D6 = moyenne 3.5
        /// </summary>
        private double ResoudreValeur(string valeur)
        {
            if (string.IsNullOrWhiteSpace(valeur)) return 1;

            return valeur.Trim().ToUpper() switch
            {
                "D3" => 2.0,
                "D6" => 3.5,
                _ => double.TryParse(valeur, out double v) ? v : 1.0
            };
        }

        // ── Sauvegarde ───────────────────────────────────────────────

        private void BtnSauvegarder_Click(object sender, RoutedEventArgs e)
        {
            if (_resultats.Count == 0)
            {
                MessageBox.Show("Veuillez d'abord calculer les résultats.",
                                "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show($"{_resultats.Count} résultat(s) sauvegardé(s).",
                            "Sauvegarde", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ── Fermeture ────────────────────────────────────────────────

        private void BtnFermer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}